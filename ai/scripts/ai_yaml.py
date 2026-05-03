#!/usr/bin/env python3
from __future__ import annotations

from pathlib import Path
from typing import Any


def load_yaml_file(path: Path) -> dict[str, Any]:
    """Load a YAML-ish task file. Prefer PyYAML, fall back to a small parser."""
    try:
        import yaml  # type: ignore
    except Exception:
        return _fallback_parse(path)
    data = yaml.safe_load(path.read_text(encoding="utf-8", errors="replace"))
    return data if isinstance(data, dict) else {}


def _strip_quotes(value: str) -> str:
    value = value.strip()
    if len(value) >= 2 and value[0] == value[-1] and value[0] in {'"', "'"}:
        return value[1:-1]
    return value


def _fallback_parse(path: Path) -> dict[str, Any]:
    lines = path.read_text(encoding="utf-8", errors="replace").splitlines()
    data: dict[str, Any] = {}
    i = 0
    while i < len(lines):
        raw = lines[i]
        if not raw.strip() or raw.startswith((" ", "\t")) or raw.lstrip().startswith("#"):
            i += 1
            continue
        if ":" not in raw:
            i += 1
            continue
        key, value = raw.split(":", 1)
        key = key.strip()
        value = value.strip()
        if value in {">", ">-", "|", "|-"}:
            block: list[str] = []
            i += 1
            while i < len(lines) and (not lines[i].strip() or lines[i].startswith((" ", "\t"))):
                stripped = lines[i].strip()
                if stripped:
                    block.append(stripped)
                i += 1
            data[key] = " ".join(block)
            continue
        if value == "":
            items: list[Any] = []
            mapping: dict[str, Any] = {}
            i += 1
            while i < len(lines) and (not lines[i].strip() or lines[i].startswith((" ", "\t"))):
                stripped = lines[i].strip()
                if not stripped or stripped.startswith("#"):
                    i += 1
                    continue
                if stripped.startswith("-"):
                    item = stripped[1:].strip()
                    if not item:
                        items.append({})
                    elif ":" in item:
                        k, v = item.split(":", 1)
                        items.append({k.strip(): _strip_quotes(v)})
                    else:
                        items.append(_strip_quotes(item))
                elif ":" in stripped and not items:
                    k, v = stripped.split(":", 1)
                    mapping[k.strip()] = _strip_quotes(v)
                i += 1
            data[key] = items if items else mapping
            continue
        data[key] = _strip_quotes(value)
        i += 1
    return data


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
