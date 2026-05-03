#!/usr/bin/env python3
from __future__ import annotations

import argparse
from datetime import datetime, timezone
from pathlib import Path
import subprocess
import sys
from typing import Any

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from ai_yaml import load_yaml_file
from tasklib import parse_task_file, task_artifacts_dir

ROLE_PROMPTS = {
    "planner": "orchestrator.md",
    "orchestrator": "orchestrator.md",
    "code": "code-agent.md",
    "qa": "code-agent.md",
    "test": "code-agent.md",
    "asset": "asset-agent.md",
    "asset_generator": "asset-generator.md",
    "ui": "ui-implementer.md",
    "ux": "ui-implementer.md",
    "vfx": "ui-implementer.md",
    "ui_planner": "ui-planner.md",
    "visual_critic": "ui-critic.md",
    "reviewer": "reviewer.md",
}


def run_capture(args: list[str], cwd: Path) -> str:
    result = subprocess.run(args, cwd=str(cwd), text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, check=False)
    return result.stdout.strip()


def read_optional(path: Path, max_chars: int = 20000) -> str:
    if not path.exists() or not path.is_file():
        return ""
    text = path.read_text(encoding="utf-8", errors="replace")
    if len(text) > max_chars:
        return text[:max_chars] + "\n\n[TRUNCATED]\n"
    return text


def section(title: str, content: str) -> str:
    if not content.strip():
        return ""
    return f"\n\n# {title}\n\n{content.rstrip()}\n"


def build_prompt(project_root: Path, task_file: Path, role: str | None = None) -> tuple[str, Path]:
    task_file = task_file if task_file.is_absolute() else project_root / task_file
    task = parse_task_file(task_file)
    task_data: dict[str, Any] = load_yaml_file(task_file)
    resolved_role = role or str(task_data.get("agent") or task.agent or "code")
    prompt_name = ROLE_PROMPTS.get(resolved_role, "code-agent.md")
    prompt_file = project_root / "ai" / "prompts" / prompt_name
    artifacts = task_artifacts_dir(project_root, task.id)
    artifacts.mkdir(parents=True, exist_ok=True)

    group_dir = task_file.parent
    pieces: list[str] = []
    pieces.append(read_optional(prompt_file))
    pieces.append(section("Current task", read_optional(task_file)))
    pieces.append(section("Task group", read_optional(group_dir / "TASK_GROUP.yaml")))
    pieces.append(section("Group tracking TODO", read_optional(group_dir / "TODO.md")))
    pieces.append(section("Task workflow reference", read_optional(project_root / "ai" / "tasks" / "README.md")))
    pieces.append(section("Project agent instructions", read_optional(project_root / "AGENTS.md")))
    pieces.append(section("Claude project memory", read_optional(project_root / "CLAUDE.md")))

    # UI/UX specialist context. Included when available so UI tasks get the same
    # design system and visual quality bar as the dedicated UI reviewer.
    pieces.append(section("UI design tokens", read_optional(project_root / "ai" / "ui-system" / "design_tokens.yaml")))
    pieces.append(section("UI component library", read_optional(project_root / "ai" / "ui-system" / "component_library.yaml")))
    pieces.append(section("UI style guide", read_optional(project_root / "ai" / "ui-system" / "style_guide.md")))
    pieces.append(section("UI review rubric", read_optional(project_root / "ai" / "ui-system" / "review_rubric.yaml")))

    ui_validation = task_data.get("ui_validation") if isinstance(task_data.get("ui_validation"), dict) else {}
    if ui_validation:
        spec_value = ui_validation.get("spec")
        reference_value = ui_validation.get("selected_reference")
        screenshots_value = ui_validation.get("screenshots_dir")
        if spec_value:
            spec_path = Path(str(spec_value))
            if not spec_path.is_absolute():
                spec_path = project_root / spec_path
            pieces.append(section("Task UI spec", read_optional(spec_path)))
        media_notes = []
        if reference_value:
            media_notes.append(f"Selected reference image: `{reference_value}`")
        if screenshots_value:
            media_notes.append(f"Expected screenshot directory: `{screenshots_value}`")
        pieces.append(section("Task UI visual artifacts", "\n".join(media_notes)))

    git_status = run_capture(["git", "status", "--short"], project_root)
    pieces.append(section("Git status before work", git_status or "Clean or git status unavailable."))

    if role == "reviewer" or resolved_role == "reviewer":
        diff = run_capture(["git", "diff", "--", ":(exclude)artifacts/"], project_root)
        if not diff:
            diff = run_capture(["git", "diff", "--cached", "--", ":(exclude)artifacts/"], project_root)
        pieces.append(section("Git diff for review", diff or "No diff detected."))

    validation_summary = read_optional(project_root / "artifacts" / "ai-validation" / "summary.md")
    pieces.append(section("Latest Unity validation summary", validation_summary))

    previous_run = read_optional(artifacts / "run.json")
    pieces.append(section("Previous run state", previous_run))

    instructions = f"""
# Execution contract

- Project root: `{project_root}`
- Task file: `{task_file.relative_to(project_root) if task_file.is_relative_to(project_root) else task_file}`
- Artifact directory: `{artifacts.relative_to(project_root)}`
- Timestamp UTC: `{datetime.now(timezone.utc).isoformat()}`

Follow the task's `allowed_paths` and `disallowed_paths`. When finished, provide the required completion format from the role prompt. Do not claim completion without concrete validation evidence.
"""
    pieces.append(instructions)
    prompt = "\n".join(piece for piece in pieces if piece.strip())
    return prompt, artifacts


def main() -> int:
    parser = argparse.ArgumentParser(description="Build a complete agent prompt for a YAML task.")
    parser.add_argument("task_file")
    parser.add_argument("--project-root", default=".")
    parser.add_argument("--role", choices=sorted(ROLE_PROMPTS.keys()))
    parser.add_argument("--output", help="Optional output path. Defaults to artifacts/ai-runs/<task-id>/agent-prompt.md.")
    args = parser.parse_args()

    project_root = Path(args.project_root).resolve()
    task_file = Path(args.task_file)
    prompt, artifacts = build_prompt(project_root, task_file, args.role)
    output = Path(args.output) if args.output else artifacts / ("reviewer-prompt.md" if args.role == "reviewer" else "agent-prompt.md")
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(prompt, encoding="utf-8")
    print(str(output))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
