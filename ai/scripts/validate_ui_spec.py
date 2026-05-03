#!/usr/bin/env python3
from __future__ import annotations

import argparse
from pathlib import Path
import sys
from typing import Any

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from ai_yaml import as_list, load_yaml_file

REQUIRED_FIELDS = [
    "task_id", "screen_name", "artifact_kind", "purpose", "style",
    "layout", "states_to_capture", "constraints", "acceptance_visual",
]
ALLOWED_KINDS = {"ui_screen", "popup", "sprite_integration", "animation", "particles", "background_interactive"}


def blank(value: Any) -> bool:
    return value is None or value == "" or value == [] or value == {}


def validate(path: Path) -> list[str]:
    data = load_yaml_file(path)
    errors: list[str] = []
    for field in REQUIRED_FIELDS:
        if blank(data.get(field)):
            errors.append(f"missing required field: {field}")
    kind = str(data.get("artifact_kind") or "")
    if kind and kind not in ALLOWED_KINDS:
        errors.append(f"unsupported artifact_kind: {kind}")
    states = as_list(data, "states_to_capture")
    if len(states) < 1:
        errors.append("states_to_capture must contain at least one state")
    visual = as_list(data, "acceptance_visual")
    if len(visual) < 1:
        errors.append("acceptance_visual must contain at least one visual acceptance criterion")
    constraints = data.get("constraints")
    if isinstance(constraints, dict):
        if constraints.get("no_placeholders") is not True:
            errors.append("constraints.no_placeholders must be true for final UI/UX tasks")
        min_tap = constraints.get("min_tap_target_px")
        try:
            if int(str(min_tap)) < 44:
                errors.append("constraints.min_tap_target_px should be at least 44 px; 88 px recommended at 1080x1920")
        except Exception:
            errors.append("constraints.min_tap_target_px must be an integer")
    return [f"{path}: {error}" for error in errors]


def main() -> int:
    parser = argparse.ArgumentParser(description="Validate a Tamagostitch UI spec YAML file.")
    parser.add_argument("paths", nargs="+", help="ui_spec.yaml files or directories containing them")
    args = parser.parse_args()

    files: list[Path] = []
    for item in args.paths:
        path = Path(item)
        if path.is_dir():
            files.extend(sorted(path.rglob("ui_spec.yaml")))
        else:
            files.append(path)

    errors: list[str] = []
    for file in files:
        if not file.exists():
            errors.append(f"{file}: file not found")
        else:
            errors.extend(validate(file))

    if errors:
        print("UI spec validation failed:")
        for error in errors:
            print(f"- {error}")
        return 1
    print(f"UI spec validation passed ({len(files)} file(s) checked).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
