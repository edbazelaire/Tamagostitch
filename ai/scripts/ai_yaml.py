#!/usr/bin/env python3
from __future__ import annotations

from pathlib import Path
from typing import Any


def load_yaml_file(path: Path) -> dict[str, Any]:
    """Load a YAML-ish task file. Prefer PyYAML, fall back to a small parser."""
    text = path.read_text(encoding="utf-8", errors="replace")
    if text.startswith("\ufeff"):
        text = text[1:]
    try:
        import yaml  # type: ignore
    except Exception:
        return _fallback_parse_text(text)
    data = yaml.safe_load(text)
    return data if isinstance(data, dict) else {}


def _strip_quotes(value: str) -> str:
    value = value.strip()
    if len(value) >= 2 and value[0] == value[-1] and value[0] in {'"', "'"}:
        return value[1:-1]
    return value


def _fallback_parse_text(text: str) -> dict[str, Any]:
    lines = text.splitlines()
    parsed, _ = _parse_mapping(lines, 0, 0)
    return parsed


def _indent(raw: str) -> int:
    return len(raw) - len(raw.lstrip(" "))


def _next_content_line(lines: list[str], index: int) -> int:
    while index < len(lines):
        stripped = lines[index].strip()
        if stripped and not stripped.startswith("#"):
            break
        index += 1
    return index


def _parse_scalar(value: str) -> Any:
    value = _strip_quotes(value)
    if value == "true":
        return True
    if value == "false":
        return False
    return value


def _parse_block_scalar(lines: list[str], index: int, parent_indent: int) -> tuple[str, int]:
    block: list[str] = []
    while index < len(lines):
        raw = lines[index]
        stripped = raw.strip()
        if stripped and _indent(raw) <= parent_indent:
            break
        if stripped:
            block.append(stripped)
        index += 1
    return " ".join(block), index


def _parse_node(lines: list[str], index: int, indent: int) -> tuple[Any, int]:
    index = _next_content_line(lines, index)
    if index >= len(lines) or _indent(lines[index]) < indent:
        return {}, index
    stripped = lines[index].strip()
    if stripped.startswith("-"):
        return _parse_list(lines, index, _indent(lines[index]))
    return _parse_mapping(lines, index, _indent(lines[index]))


def _parse_mapping(lines: list[str], index: int, indent: int) -> tuple[dict[str, Any], int]:
    data: dict[str, Any] = {}
    while index < len(lines):
        raw = lines[index]
        stripped = raw.strip()
        if not stripped or stripped.startswith("#"):
            index += 1
            continue
        current_indent = _indent(raw)
        if current_indent < indent:
            break
        if current_indent > indent:
            index += 1
            continue
        if stripped.startswith("-") or ":" not in stripped:
            break

        key, value = stripped.split(":", 1)
        key = key.strip()
        value = value.strip()
        if value in {">", ">-", "|", "|-"}:
            data[key], index = _parse_block_scalar(lines, index + 1, current_indent)
            continue
        if value == "":
            next_index = _next_content_line(lines, index + 1)
            if next_index < len(lines) and _indent(lines[next_index]) > current_indent:
                data[key], index = _parse_node(lines, next_index, _indent(lines[next_index]))
            else:
                data[key] = {}
                index += 1
            continue
        data[key] = _parse_scalar(value)
        index += 1
    return data, index


def _parse_list(lines: list[str], index: int, indent: int) -> tuple[list[Any], int]:
    items: list[Any] = []
    while index < len(lines):
        raw = lines[index]
        stripped = raw.strip()
        if not stripped or stripped.startswith("#"):
            index += 1
            continue
        current_indent = _indent(raw)
        if current_indent < indent:
            break
        if current_indent > indent:
            index += 1
            continue
        if not stripped.startswith("-"):
            break

        item_text = stripped[1:].strip()
        if not item_text:
            next_index = _next_content_line(lines, index + 1)
            if next_index < len(lines) and _indent(lines[next_index]) > current_indent:
                item, index = _parse_node(lines, next_index, _indent(lines[next_index]))
            else:
                item = {}
                index += 1
            items.append(item)
            continue

        if ":" in item_text:
            key, value = item_text.split(":", 1)
            item_map: dict[str, Any] = {}
            key = key.strip()
            value = value.strip()
            if value in {">", ">-", "|", "|-"}:
                item_map[key], index = _parse_block_scalar(lines, index + 1, current_indent)
            elif value == "":
                next_index = _next_content_line(lines, index + 1)
                if next_index < len(lines) and _indent(lines[next_index]) > current_indent:
                    item_map[key], index = _parse_node(lines, next_index, _indent(lines[next_index]))
                else:
                    item_map[key] = {}
                    index += 1
            else:
                item_map[key] = _parse_scalar(value)
                index += 1

            while index < len(lines):
                follow = lines[index]
                follow_stripped = follow.strip()
                if not follow_stripped or follow_stripped.startswith("#"):
                    index += 1
                    continue
                follow_indent = _indent(follow)
                if follow_indent <= current_indent:
                    break
                if ":" not in follow_stripped or follow_stripped.startswith("-"):
                    break
                follow_key, follow_value = follow_stripped.split(":", 1)
                item_map[follow_key.strip()] = _parse_scalar(follow_value.strip())
                index += 1
            items.append(item_map)
            continue

        items.append(_parse_scalar(item_text))
        index += 1
    return items, index


def as_list(data: dict[str, Any], key: str) -> list[Any]:
    value = data.get(key)
    if value is None:
        return []
    if isinstance(value, list):
        return value
    return [value]


def get_nested_list(data: dict[str, Any], parent: str, key: str) -> list[Any]:
    value = data.get(parent)
    if isinstance(value, dict):
        nested = value.get(key)
        if isinstance(nested, list):
            return nested
        if nested is not None:
            return [nested]
    return []
