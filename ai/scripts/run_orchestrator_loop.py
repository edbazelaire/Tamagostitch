#!/usr/bin/env python3
from __future__ import annotations

import argparse
from datetime import datetime, timezone
import json
from pathlib import Path
import shutil
import subprocess
import sys
from typing import Any

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from tasklib import ready_tasks, scan_groups, scan_tasks, task_artifacts_dir, update_task_status_file
from ai_yaml import load_yaml_file


def run(cmd: list[str], cwd: Path, output_path: Path | None = None) -> subprocess.CompletedProcess[str]:
    result = subprocess.run(cmd, cwd=str(cwd), text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, check=False)
    if output_path:
        output_path.parent.mkdir(parents=True, exist_ok=True)
        output_path.write_text(result.stdout, encoding="utf-8")
    if result.stdout:
        print(result.stdout, end="" if result.stdout.endswith("\n") else "\n")
    return result


def record_run(run_file: Path, data: dict[str, Any]) -> None:
    run_file.parent.mkdir(parents=True, exist_ok=True)
    run_file.write_text(json.dumps(data, indent=2, ensure_ascii=False), encoding="utf-8")


def update_tracking(project_root: Path) -> int:
    result = run([sys.executable, "ai/scripts/update_task_tracking.py"], project_root)
    return result.returncode


def select_task(project_root: Path, tasks_root: Path, group_filter: str = ""):
    groups = scan_groups(tasks_root)
    tasks = scan_tasks(tasks_root)
    candidates = ready_tasks(tasks, groups)
    if group_filter:
        requested = group_filter.replace("\\", "/")
        candidates = [
            task for task in candidates
            if task.group == group_filter
            or task.path.parent.name == group_filter
            or str(task.path.parent).replace("\\", "/") == requested
        ]
    return candidates[0] if candidates else None


def reviewer_status(text: str) -> str:
    upper = text.upper()
    if "STATUS: PASS" in upper:
        return "PASS"
    if "STATUS: FAIL" in upper:
        return "FAIL"
    if "STATUS: NEEDS_HUMAN_REVIEW" in upper:
        return "NEEDS_HUMAN_REVIEW"
    return "UNKNOWN"


def main() -> int:
    parser = argparse.ArgumentParser(description="Run the local AI orchestration loop over ready YAML tasks.")
    parser.add_argument("--project-root", default=".")
    parser.add_argument("--tasks-root", default="ai/tasks")
    parser.add_argument("--group", default="", help="Optional group id or folder name.")
    parser.add_argument("--max-tasks", type=int, default=1)
    parser.add_argument("--once", action="store_true", help="Alias for --max-tasks 1.")
    parser.add_argument("--agent-cli", choices=["claude", "codex", "none"], default="claude")
    parser.add_argument("--reviewer-cli", choices=["claude", "codex", "none"], default="none")
    parser.add_argument("--ui-review-cli", choices=["claude", "codex", "none", "skip"], default="skip", help="Run specialized UI visual review for tasks with ui_validation metadata.")
    parser.add_argument("--skip-validation", action="store_true")
    parser.add_argument("--skip-schema-check", action="store_true")
    parser.add_argument("--skip-diff-scope", action="store_true")
    parser.add_argument("--dry-run", action="store_true")
    args = parser.parse_args()

    project_root = Path(args.project_root).resolve()
    tasks_root = (project_root / args.tasks_root).resolve()
    max_tasks = 1 if args.once else max(1, args.max_tasks)

    if not tasks_root.exists():
        print(f"Tasks root not found: {tasks_root}", file=sys.stderr)
        return 1

    if not args.skip_schema_check:
        schema = run([sys.executable, "ai/scripts/validate_task_schema.py", str(tasks_root)], project_root)
        if schema.returncode != 0:
            return schema.returncode

    update_tracking(project_root)

    completed = 0
    for _ in range(max_tasks):
        task = select_task(project_root, tasks_root, args.group)
        if not task:
            print("[AI Orchestrator] No ready task with satisfied dependencies.")
            return 0

        artifacts = task_artifacts_dir(project_root, task.id)
        artifacts.mkdir(parents=True, exist_ok=True)
        run_file = artifacts / "run.json"
        task_rel = task.path.relative_to(project_root) if task.path.is_relative_to(project_root) else task.path
        print(f"[AI Orchestrator] Selected {task.id}: {task_rel}")

        state: dict[str, Any] = {
            "task_id": task.id,
            "task_file": str(task_rel).replace("\\", "/"),
            "started_at": datetime.now(timezone.utc).isoformat(),
            "agent_cli": args.agent_cli,
            "reviewer_cli": args.reviewer_cli,
            "ui_review_cli": args.ui_review_cli,
            "events": [],
        }
        record_run(run_file, state)

        if args.dry_run:
            run([sys.executable, "ai/scripts/build_agent_prompt.py", str(task.path), "--project-root", str(project_root)], project_root, artifacts / "build-prompt.log")
            state["events"].append({"event": "dry_run_prompt_built", "at": datetime.now(timezone.utc).isoformat()})
            record_run(run_file, state)
            continue

        shutil.copy2(task.path, artifacts / "input-task.yaml")
        update_task_status_file(task.path, "in_progress")
        update_tracking(project_root)
        state["events"].append({"event": "status_in_progress", "at": datetime.now(timezone.utc).isoformat()})
        record_run(run_file, state)

        agent_result = run(["bash", "ai/scripts/run_agent_task.sh", str(task.path), args.agent_cli], project_root, artifacts / "agent-run.log")
        state["agent_returncode"] = agent_result.returncode
        if agent_result.returncode != 0:
            update_task_status_file(task.path, "blocked")
            update_tracking(project_root)
            state["events"].append({"event": "agent_failed", "returncode": agent_result.returncode})
            record_run(run_file, state)
            return agent_result.returncode

        if not args.skip_diff_scope:
            scope_result = run([sys.executable, "ai/scripts/check_task_diff_scope.py", str(task.path)], project_root, artifacts / "diff-scope.log")
            state["diff_scope_returncode"] = scope_result.returncode
            if scope_result.returncode != 0:
                update_task_status_file(task.path, "validation_failed")
                update_tracking(project_root)
                state["events"].append({"event": "diff_scope_failed", "returncode": scope_result.returncode})
                record_run(run_file, state)
                return scope_result.returncode

        if not args.skip_validation:
            validation_result = run(["bash", "ai/scripts/validate_unity_task.sh", ".", str(task.path)], project_root, artifacts / "validation-run.log")
            state["validation_returncode"] = validation_result.returncode
            summary = project_root / "artifacts" / "ai-validation" / "summary.md"
            if summary.exists():
                shutil.copy2(summary, artifacts / "validation-summary.md")
            if validation_result.returncode != 0:
                status = "blocked" if validation_result.returncode == 2 else "validation_failed"
                update_task_status_file(task.path, status)
                update_tracking(project_root)
                state["events"].append({"event": status, "returncode": validation_result.returncode})
                record_run(run_file, state)
                return validation_result.returncode

        task_data = load_yaml_file(task.path)
        if args.ui_review_cli != "skip" and isinstance(task_data.get("ui_validation"), dict):
            ui_result = run(["bash", "ai/scripts/run_ui_review.sh", str(task.path), args.ui_review_cli], project_root, artifacts / "ui-review-run.log")
            state["ui_review_returncode"] = ui_result.returncode
            ui_source = project_root / "artifacts" / "ui-runs" / task.id / "ui-review.md"
            if ui_source.exists():
                shutil.copy2(ui_source, artifacts / "ui-review.md")
            # code 2 means the UI critic explicitly requested human review; keep task in review.
            if ui_result.returncode == 1:
                update_task_status_file(task.path, "review_failed")
                update_tracking(project_root)
                state["events"].append({"event": "ui_review_failed", "returncode": ui_result.returncode})
                record_run(run_file, state)
                return ui_result.returncode
            if ui_result.returncode == 2:
                state["events"].append({"event": "ui_review_needs_human_review", "returncode": ui_result.returncode})

        update_task_status_file(task.path, "review")
        update_tracking(project_root)
        state["events"].append({"event": "status_review", "at": datetime.now(timezone.utc).isoformat()})
        record_run(run_file, state)

        run([sys.executable, "ai/scripts/build_agent_prompt.py", str(task.path), "--project-root", str(project_root), "--role", "reviewer"], project_root, artifacts / "build-reviewer-prompt.log")

        if args.reviewer_cli == "none":
            print("[AI Orchestrator] Reviewer CLI is none. Task remains in status: review.")
            state["events"].append({"event": "reviewer_prompt_ready", "at": datetime.now(timezone.utc).isoformat()})
            record_run(run_file, state)
            return 0

        reviewer_result = run(["bash", "ai/scripts/run_reviewer_task.sh", str(task.path), args.reviewer_cli], project_root, artifacts / "reviewer-run.log")
        state["reviewer_returncode"] = reviewer_result.returncode
        reviewer_text = (artifacts / "reviewer-output.md").read_text(encoding="utf-8", errors="replace") if (artifacts / "reviewer-output.md").exists() else reviewer_result.stdout
        status = reviewer_status(reviewer_text)
        state["reviewer_status"] = status

        if reviewer_result.returncode != 0:
            update_task_status_file(task.path, "review_failed")
            update_tracking(project_root)
            state["events"].append({"event": "reviewer_failed", "returncode": reviewer_result.returncode})
            record_run(run_file, state)
            return reviewer_result.returncode
        if status == "PASS":
            update_task_status_file(task.path, "done")
            update_tracking(project_root)
            state["events"].append({"event": "status_done", "at": datetime.now(timezone.utc).isoformat()})
            completed += 1
            record_run(run_file, state)
            continue
        if status == "FAIL":
            update_task_status_file(task.path, "review_failed")
        else:
            update_task_status_file(task.path, "review")
        update_tracking(project_root)
        state["events"].append({"event": "review_not_pass", "status": status})
        record_run(run_file, state)
        return 1

    print(f"[AI Orchestrator] Completed {completed} task(s).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
