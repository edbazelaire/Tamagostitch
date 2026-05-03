#!/usr/bin/env python3
from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path
import re


DONE_STATUSES = {"done", "completed"}
IGNORED_TASK_FILES = {"TASK_GROUP.yaml", "task-template.yaml", "task-group-template.yaml"}
PRIORITY_WEIGHT = {
    "critical": 500,
    "high": 400,
    "medium_high": 350,
    "medium-high": 350,
    "medium": 300,
    "low": 200,
    "backlog": 100,
}


@dataclass(frozen=True)
class Dependency:
    kind: str
    value: str


@dataclass(frozen=True)
class TaskRecord:
    path: Path
    id: str
    legacy_id: str
    status: str
    priority: str
    agent: str
    group: str
    task_type: str
    index: int
    title: str
    summary: str
    depends_on: tuple[Dependency, ...]


@dataclass(frozen=True)
class GroupRecord:
    path: Path
    id: str
    status: str
    priority: str
    index: int
    title: str
    summary: str
    depends_on: tuple[Dependency, ...]


def _clean_scalar(value: str) -> str:
    value = value.strip()
    if len(value) >= 2 and value[0] == value[-1] and value[0] in {"'", '"'}:
        return value[1:-1]
    return value


def _read_block(lines: list[str], start: int) -> tuple[str, int]:
    values: list[str] = []
    index = start
    while index < len(lines):
        line = lines[index]
        if line.strip() and not line.startswith((" ", "\t")):
            break
        stripped = line.strip()
        if stripped:
            values.append(stripped)
        index += 1
    return " ".join(values), index


def _read_dependencies(lines: list[str], start: int) -> tuple[list[Dependency], int]:
    dependencies: list[Dependency] = []
    current: dict[str, str] | None = None
    index = start
    while index < len(lines):
        line = lines[index].rstrip()
        if line.strip() and not line.startswith((" ", "\t")):
            break
        stripped = line.strip()
        if not stripped:
            index += 1
            continue

        item_match = re.match(r"^-\s*(.*)$", stripped)
        if item_match:
            item = item_match.group(1).strip()
            current = None
            if not item:
                current = {}
            elif ":" in item:
                key, value = item.split(":", 1)
                current = {key.strip(): _clean_scalar(value)}
                kind, dep_value = _dependency_from_mapping(current)
                if dep_value:
                    dependencies.append(Dependency(kind, dep_value))
            else:
                dependencies.append(Dependency("task", _clean_scalar(item)))
            index += 1
            continue

        field_match = re.match(r"^([A-Za-z_][A-Za-z0-9_-]*):\s*(.*)$", stripped)
        if current is not None and field_match:
            current[field_match.group(1)] = _clean_scalar(field_match.group(2))
            kind, dep_value = _dependency_from_mapping(current)
            if dep_value:
                if dependencies and dependencies[-1].value == dep_value:
                    dependencies[-1] = Dependency(kind, dep_value)
                else:
                    dependencies.append(Dependency(kind, dep_value))
        index += 1
    return dependencies, index


def _dependency_from_mapping(mapping: dict[str, str]) -> tuple[str, str]:
    if mapping.get("group"):
        return "group", mapping["group"]
    if mapping.get("folder"):
        return "group", mapping["folder"]
    if mapping.get("task"):
        return "task", mapping["task"]
    if mapping.get("id"):
        return "task", mapping["id"]
    return "task", ""


def parse_yaml_header(path: Path) -> dict[str, object]:
    lines = path.read_text(encoding="utf-8", errors="replace").splitlines()
    data: dict[str, object] = {}
    index = 0
    while index < len(lines):
        line = lines[index].rstrip()
        if not line.strip() or line.lstrip().startswith("#") or line.startswith((" ", "\t")):
            index += 1
            continue

        match = re.match(r"^([A-Za-z_][A-Za-z0-9_-]*):(?:\s*(.*))?$", line)
        if not match:
            index += 1
            continue

        key = match.group(1)
        value = (match.group(2) or "").strip()
        if key in {"depends_on", "depend_on"} and value == "":
            dependencies, index = _read_dependencies(lines, index + 1)
            data["depends_on"] = dependencies
            continue
        if value in {">", ">-", "|", "|-"}:
            block, index = _read_block(lines, index + 1)
            data[key] = block
            continue
        data[key] = _clean_scalar(value)
        index += 1
    return data


def _int_value(value: object, default: int = 0) -> int:
    try:
        return int(str(value))
    except (TypeError, ValueError):
        return default


def sort_index(value: int) -> int:
    return value if value > 0 else 9999


def parse_task_file(path: Path) -> TaskRecord:
    data = parse_yaml_header(path)
    task_id = str(data.get("id") or path.stem)
    return TaskRecord(
        path=path,
        id=task_id,
        legacy_id=str(data.get("legacy_id") or ""),
        status=str(data.get("status") or "planned"),
        priority=str(data.get("priority") or "medium"),
        agent=str(data.get("agent") or ""),
        group=str(data.get("group") or path.parent.name.upper().replace("-", "_")),
        task_type=str(data.get("type") or task_id.split("-", 1)[0]),
        index=_int_value(data.get("index"), 0),
        title=str(data.get("title") or task_id),
        summary=str(data.get("summary") or data.get("goal") or ""),
        depends_on=tuple(data.get("depends_on") or ()),
    )


def parse_group_file(path: Path) -> GroupRecord:
    data = parse_yaml_header(path)
    group_id = str(data.get("id") or path.parent.name.upper().replace("-", "_"))
    return GroupRecord(
        path=path.parent,
        id=group_id,
        status=str(data.get("status") or "planned"),
        priority=str(data.get("priority") or "medium"),
        index=_int_value(data.get("index"), 0),
        title=str(data.get("title") or group_id),
        summary=str(data.get("summary") or ""),
        depends_on=tuple(data.get("depends_on") or ()),
    )


def scan_groups(tasks_root: Path) -> list[GroupRecord]:
    groups = [parse_group_file(path) for path in sorted(tasks_root.glob("*/TASK_GROUP.yaml"))]
    return sorted(groups, key=lambda item: (sort_index(item.index), item.id))


def scan_tasks(tasks_root: Path) -> list[TaskRecord]:
    tasks: list[TaskRecord] = []
    for path in sorted(tasks_root.rglob("*.yaml")):
        if path.name in IGNORED_TASK_FILES:
            continue
        record = parse_task_file(path)
        if record.status == "template":
            continue
        tasks.append(record)
    return sorted(tasks, key=lambda item: (item.group, sort_index(item.index), item.id))


def group_tasks(group: GroupRecord, tasks: list[TaskRecord]) -> list[TaskRecord]:
    return [
        task
        for task in tasks
        if task.group == group.id or task.path.parent.resolve() == group.path.resolve()
    ]


def group_status(group: GroupRecord, tasks: list[TaskRecord]) -> str:
    items = group_tasks(group, tasks)
    if not items:
        return group.status
    statuses = {item.status for item in items}
    if statuses <= DONE_STATUSES:
        return "done"
    for status in ("in_progress", "ready", "blocked", "review"):
        if status in statuses:
            return status
    return group.status


def task_lookup(tasks: list[TaskRecord]) -> dict[str, TaskRecord]:
    lookup: dict[str, TaskRecord] = {}
    for task in tasks:
        lookup[task.id] = task
        if task.legacy_id:
            lookup[task.legacy_id] = task
    return lookup


def group_lookup(groups: list[GroupRecord]) -> dict[str, GroupRecord]:
    lookup: dict[str, GroupRecord] = {}
    for group in groups:
        lookup[group.id] = group
        lookup[group.path.name] = group
        lookup[str(group.path).replace("\\", "/")] = group
    return lookup


def dependency_satisfied(
    dependency: Dependency,
    tasks: list[TaskRecord],
    groups: list[GroupRecord],
) -> bool:
    if dependency.kind == "group":
        group = group_lookup(groups).get(dependency.value)
        return bool(group and group_status(group, tasks) in DONE_STATUSES)
    task = task_lookup(tasks).get(dependency.value)
    return bool(task and task.status in DONE_STATUSES)


def dependencies_satisfied(
    task: TaskRecord,
    tasks: list[TaskRecord],
    groups: list[GroupRecord],
) -> bool:
    return all(dependency_satisfied(dep, tasks, groups) for dep in task.depends_on)


def priority_weight(priority: str) -> int:
    return PRIORITY_WEIGHT.get(priority.lower(), 0)


def ready_tasks(tasks: list[TaskRecord], groups: list[GroupRecord]) -> list[TaskRecord]:
    candidates = [
        task for task in tasks
        if task.status == "ready" and dependencies_satisfied(task, tasks, groups)
    ]
    return sorted(
        candidates,
        key=lambda item: (-priority_weight(item.priority), item.group, sort_index(item.index), item.id),
    )

VALID_STATUSES = {
    "template", "example", "planned", "ready", "in_progress",
    "validation_failed", "review", "review_failed", "blocked",
    "done", "completed", "cancelled",
}
ACTIVE_STATUSES = {"ready", "in_progress", "validation_failed", "review", "review_failed"}


def update_task_status_file(path: Path, new_status: str) -> None:
    """Replace or insert the top-level status field in a task YAML file."""
    if new_status not in VALID_STATUSES:
        raise ValueError(f"Unsupported task status: {new_status}")
    text = path.read_text(encoding="utf-8", errors="replace")
    pattern = re.compile(r"^(status:\s*).*$", re.MULTILINE)
    if pattern.search(text):
        text = pattern.sub(rf"\1{new_status}", text, count=1)
    else:
        text = f"status: {new_status}\n" + text
    path.write_text(text, encoding="utf-8")


def task_artifacts_dir(project_root: Path, task_id: str) -> Path:
    return project_root / "artifacts" / "ai-runs" / task_id
