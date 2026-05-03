#!/usr/bin/env python3
from __future__ import annotations

import argparse
from pathlib import Path
import sys

from tasklib import DONE_STATUSES, group_status, group_tasks, scan_groups, scan_tasks


def checkbox(status: str) -> str:
    return "x" if status in DONE_STATUSES else " "


def one_line(text: str, limit: int = 140) -> str:
    value = " ".join(text.split())
    if len(value) <= limit:
        return value
    return value[: limit - 3].rstrip() + "..."


def render_group_todo(group, tasks) -> str:
    items = group_tasks(group, tasks)
    done_count = sum(1 for item in items if item.status in DONE_STATUSES)
    status = group_status(group, tasks)
    lines = [
        f"# {group.title}",
        "",
        f"- Group id: `{group.id}`",
        f"- Status: `{status}`",
        f"- Progress: `{done_count}/{len(items)}` tasks done",
    ]
    if group.summary:
        lines.append(f"- Summary: {one_line(group.summary)}")
    if group.depends_on:
        lines.append("- Depends on:")
        for dependency in group.depends_on:
            lines.append(f"  - `{dependency.kind}:{dependency.value}`")
    lines.extend(["", "## Tasks", ""])

    for task in sorted(items, key=lambda item: (item.index or 9999, item.id)):
        index = f"{task.index:03d}" if task.index else "---"
        lines.append(
            f"- [{checkbox(task.status)}] {index} `{task.id}` "
            f"({task.status}, {task.priority}) - {task.title}"
        )
        if task.summary:
            lines.append(f"  - {one_line(task.summary)}")
    lines.extend([
        "",
        "## Update Rule",
        "",
        "After changing a task status or adding a sub-task, run:",
        "",
        "```bash",
        "python ai/scripts/update_task_tracking.py",
        "```",
        "",
    ])
    return "\n".join(lines)


def render_global_todo(groups, tasks) -> str:
    lines = [
        "# AI Task Tracking",
        "",
        "This file is generated from `ai/tasks/*/TASK_GROUP.yaml` and task YAML status fields.",
        "Update task statuses in YAML, then regenerate this file with `python ai/scripts/update_task_tracking.py`.",
        "",
        "## Groups",
        "",
    ]
    for group in groups:
        items = group_tasks(group, tasks)
        done_count = sum(1 for item in items if item.status in DONE_STATUSES)
        status = group_status(group, tasks)
        lines.append(
            f"- [{checkbox(status)}] `{group.id}` ({status}) - "
            f"{group.title} [{done_count}/{len(items)}]"
        )
        lines.append(f"  - Folder: `{group.path.as_posix()}`")
        if group.summary:
            lines.append(f"  - {one_line(group.summary)}")
    lines.extend([
        "",
        "## Next Task",
        "",
        "Use `python ai/scripts/select_next_task.py --format json` to select the next ready task with satisfied dependencies.",
        "",
    ])
    return "\n".join(lines)


def write_if_changed(path: Path, content: str, check: bool) -> bool:
    old = path.read_text(encoding="utf-8", errors="replace") if path.exists() else ""
    if old == content:
        return False
    if check:
        print(f"Out of date: {path}")
        return True
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(content, encoding="utf-8")
    print(f"Updated {path}")
    return True


def main() -> int:
    parser = argparse.ArgumentParser(description="Regenerate AI task TODO tracking files.")
    parser.add_argument("--tasks-root", default="ai/tasks")
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()

    root = Path(args.tasks_root)
    groups = scan_groups(root)
    tasks = scan_tasks(root)

    changed = False
    changed |= write_if_changed(root / "TODO.md", render_global_todo(groups, tasks), args.check)
    for group in groups:
        changed |= write_if_changed(group.path / "TODO.md", render_group_todo(group, tasks), args.check)

    if args.check and changed:
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
