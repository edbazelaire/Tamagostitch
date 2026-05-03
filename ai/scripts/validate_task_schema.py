#!/usr/bin/env python3
from __future__ import annotations

import argparse
from pathlib import Path
import re
import sys
from typing import Any

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from ai_yaml import as_list, get_nested_list, load_yaml_file
from tasklib import IGNORED_TASK_FILES, VALID_STATUSES

TASK_REQUIRED = [
    "id", "status", "priority", "agent", "group", "type", "index",
    "title", "summary", "goal", "allowed_paths", "acceptance_criteria", "validation",
]
GROUP_REQUIRED = ["id", "status", "priority", "index", "title", "summary"]
ALLOWED_PRIORITIES = {"critical", "high", "medium_high", "medium-high", "medium", "low", "backlog"}
ALLOWED_AGENTS = {"planner", "code", "asset", "asset_generator", "test", "reviewer", "orchestrator", "qa", "ui", "ux", "vfx", "ui_planner", "visual_critic"}
TASK_ID_RE = re.compile(r"^[A-Z]+-[A-Z0-9_]+-[0-9]{3,}$")
GROUP_ID_RE = re.compile(r"^[A-Z0-9_]+$")


def _is_blank(value: Any) -> bool:
    return value is None or value == "" or value == [] or value == {}


def _status(data: dict[str, Any]) -> str:
    return str(data.get("status") or "planned")


def validate_task_file(path: Path, include_templates: bool = False) -> list[str]:
    data = load_yaml_file(path)
    errors: list[str] = []
    status = _status(data)
    if status in {"template", "example"} and not include_templates:
        return errors

    for key in TASK_REQUIRED:
        if _is_blank(data.get(key)):
            errors.append(f"missing required field: {key}")

    task_id = str(data.get("id") or "")
    if task_id and not TASK_ID_RE.match(task_id):
        errors.append("id must match TYPE-GROUP_NAME-001, for example CODE-KITCHEN_GAME-001")

    if status not in VALID_STATUSES:
        errors.append(f"unsupported status: {status}")
    priority = str(data.get("priority") or "")
    if priority and priority not in ALLOWED_PRIORITIES:
        errors.append(f"unsupported priority: {priority}")
    agent = str(data.get("agent") or "")
    if agent and agent not in ALLOWED_AGENTS:
        errors.append(f"unsupported agent: {agent}")

    try:
        index = int(str(data.get("index") or "0"))
        if index < 1:
            errors.append("index must be >= 1")
    except ValueError:
        errors.append("index must be an integer")

    allowed_paths = as_list(data, "allowed_paths")
    if status in {"ready", "in_progress", "validation_failed", "review", "review_failed", "done", "completed"} and not allowed_paths:
        errors.append("active tasks must define non-empty allowed_paths")

    acceptance = as_list(data, "acceptance_criteria")
    if status in {"ready", "in_progress", "validation_failed", "review", "review_failed", "done", "completed"} and len(acceptance) < 1:
        errors.append("active tasks must define at least one acceptance_criteria item")

    validation_commands = get_nested_list(data, "validation", "commands")
    if status in {"ready", "in_progress", "validation_failed", "review", "review_failed", "done", "completed"} and not validation_commands:
        errors.append("active tasks must define validation.commands")

    return [f"{path}: {message}" for message in errors]


def validate_group_file(path: Path, include_templates: bool = False) -> list[str]:
    data = load_yaml_file(path)
    errors: list[str] = []
    status = _status(data)
    if status in {"template", "example"} and not include_templates:
        return errors

    for key in GROUP_REQUIRED:
        if _is_blank(data.get(key)):
            errors.append(f"missing required field: {key}")

    group_id = str(data.get("id") or "")
    if group_id and not GROUP_ID_RE.match(group_id):
        errors.append("id must be uppercase snake case, for example PET_VISUAL_STATES")
    if status not in VALID_STATUSES:
        errors.append(f"unsupported status: {status}")
    priority = str(data.get("priority") or "")
    if priority and priority not in ALLOWED_PRIORITIES:
        errors.append(f"unsupported priority: {priority}")
    try:
        index = int(str(data.get("index") or "0"))
        if index < 1:
            errors.append("index must be >= 1")
    except ValueError:
        errors.append("index must be an integer")

    return [f"{path}: {message}" for message in errors]


def iter_task_files(root: Path) -> list[Path]:
    return [p for p in sorted(root.rglob("*.yaml")) if p.name not in IGNORED_TASK_FILES]


def main() -> int:
    parser = argparse.ArgumentParser(description="Validate AI task and task-group YAML structure.")
    parser.add_argument("paths", nargs="*", help="Task files, group files, or directories. Defaults to ai/tasks.")
    parser.add_argument("--tasks-root", default="ai/tasks")
    parser.add_argument("--include-templates", action="store_true")
    args = parser.parse_args()

    candidates = [Path(p) for p in args.paths] if args.paths else [Path(args.tasks_root)]
    errors: list[str] = []
    checked = 0

    for candidate in candidates:
        if candidate.is_dir():
            for group_file in sorted(candidate.rglob("TASK_GROUP.yaml")):
                errors.extend(validate_group_file(group_file, args.include_templates))
                checked += 1
            for task_file in iter_task_files(candidate):
                errors.extend(validate_task_file(task_file, args.include_templates))
                checked += 1
        elif candidate.name == "TASK_GROUP.yaml":
            errors.extend(validate_group_file(candidate, args.include_templates))
            checked += 1
        elif candidate.suffix in {".yaml", ".yml"}:
            errors.extend(validate_task_file(candidate, args.include_templates))
            checked += 1
        else:
            errors.append(f"{candidate}: unsupported path")

    if errors:
        print("AI task schema validation failed:")
        for error in errors:
            print(f"- {error}")
        return 1

    print(f"AI task schema validation passed ({checked} file(s) checked).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
