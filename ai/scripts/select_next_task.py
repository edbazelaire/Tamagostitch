#!/usr/bin/env python3
from __future__ import annotations

import argparse
import json
from pathlib import Path

from tasklib import ready_tasks, scan_groups, scan_tasks


def main() -> int:
    parser = argparse.ArgumentParser(description="Select the next ready AI task.")
    parser.add_argument("--tasks-root", default="ai/tasks")
    parser.add_argument("--group", default="", help="Optional group id, folder name, or folder path.")
    parser.add_argument("--format", choices=["path", "json"], default="path")
    args = parser.parse_args()

    root = Path(args.tasks_root)
    groups = scan_groups(root)
    tasks = scan_tasks(root)
    candidates = ready_tasks(tasks, groups)

    if args.group:
        requested = args.group.replace("\\", "/")
        candidates = [
            task for task in candidates
            if task.group == args.group
            or task.path.parent.name == args.group
            or str(task.path.parent).replace("\\", "/") == requested
        ]

    if not candidates:
        print("No ready task with satisfied dependencies.")
        return 2

    selected = candidates[0]
    if args.format == "json":
        print(json.dumps({
            "path": str(selected.path).replace("\\", "/"),
            "id": selected.id,
            "group": selected.group,
            "index": selected.index,
            "type": selected.task_type,
            "title": selected.title,
            "summary": selected.summary,
            "priority": selected.priority,
        }, indent=2))
    else:
        print(str(selected.path).replace("\\", "/"))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
