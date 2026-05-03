#!/usr/bin/env python3
import argparse
import pathlib
import subprocess
import sys


def main() -> int:
    parser = argparse.ArgumentParser(description="Notify Discord that the AI orchestrator is idle.")
    parser.add_argument("--task-id", default="")
    parser.add_argument("--task-file", default="")
    parser.add_argument("--task-name", default="")
    parser.add_argument("--task-index", default="")
    parser.add_argument("--task-type", default="")
    parser.add_argument("--task-group", default="")
    parser.add_argument("--task-summary", default="")
    parser.add_argument("--reason", default="Waiting for validation or a new task.")
    parser.add_argument("--artifacts", default="artifacts/ai-validation")
    args = parser.parse_args()

    script_dir = pathlib.Path(__file__).resolve().parent
    notify_script = script_dir / "notify_ai_status.py"
    title = "Orchestrator idle"
    if args.task_id:
        title += f" - {args.task_id}"

    return subprocess.call(
        [
            sys.executable,
            str(notify_script),
            "--status",
            "info",
            "--project",
            "Tamagostitch",
            "--task-id",
            args.task_id,
            "--task-file",
            args.task_file,
            "--task-name",
            args.task_name,
            "--task-index",
            args.task_index,
            "--task-type",
            args.task_type,
            "--task-group",
            args.task_group,
            "--task-summary",
            args.task_summary,
            "--title",
            f"{title}: {args.reason}",
            "--artifacts",
            args.artifacts,
            "--webhook-env-var",
            "DISCORD_ORCHESTRATOR_WEBHOOK_URL",
            "--username",
            "Tamagostitch Orchestrator",
        ]
    )


if __name__ == "__main__":
    raise SystemExit(main())
