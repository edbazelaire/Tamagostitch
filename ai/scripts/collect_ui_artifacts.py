#!/usr/bin/env python3
from __future__ import annotations

import argparse
import json
from pathlib import Path
import sys
from typing import Any

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from ai_yaml import load_yaml_file
from tasklib import parse_task_file

IMAGE_EXTENSIONS = {".png", ".jpg", ".jpeg", ".webp"}
VIDEO_EXTENSIONS = {".mp4", ".mov", ".gif", ".webm"}


def rel(path: Path, root: Path) -> str:
    try:
        return str(path.resolve().relative_to(root.resolve())).replace("\\", "/")
    except Exception:
        return str(path).replace("\\", "/")


def existing_file(path_value: str | None, root: Path) -> Path | None:
    if not path_value:
        return None
    p = Path(path_value)
    if not p.is_absolute():
        p = root / p
    return p if p.exists() else None


def collect_media(directory: Path | None) -> list[Path]:
    if not directory or not directory.exists():
        return []
    return sorted([p for p in directory.rglob("*") if p.suffix.lower() in IMAGE_EXTENSIONS | VIDEO_EXTENSIONS])


def main() -> int:
    parser = argparse.ArgumentParser(description="Collect UI validation artifacts for a task into a manifest.")
    parser.add_argument("task_file")
    parser.add_argument("--project-root", default=".")
    parser.add_argument("--output")
    args = parser.parse_args()

    project_root = Path(args.project_root).resolve()
    task_file = Path(args.task_file)
    if not task_file.is_absolute():
        task_file = project_root / task_file
    task = parse_task_file(task_file)
    data: dict[str, Any] = load_yaml_file(task_file)
    ui_validation = data.get("ui_validation") if isinstance(data.get("ui_validation"), dict) else {}

    spec_path = existing_file(str(ui_validation.get("spec") or ""), project_root)
    selected_reference = existing_file(str(ui_validation.get("selected_reference") or ""), project_root)
    screenshots_dir_value = str(ui_validation.get("screenshots_dir") or f"artifacts/ui-runs/{task.id}/screenshots")
    screenshots_dir = Path(screenshots_dir_value)
    if not screenshots_dir.is_absolute():
        screenshots_dir = project_root / screenshots_dir

    run_dir = project_root / "artifacts" / "ui-runs" / task.id
    run_dir.mkdir(parents=True, exist_ok=True)
    screenshot_files = collect_media(screenshots_dir)

    manifest = {
        "task_id": task.id,
        "task_file": rel(task_file, project_root),
        "group": task.group,
        "spec": rel(spec_path, project_root) if spec_path else None,
        "selected_reference": rel(selected_reference, project_root) if selected_reference else None,
        "screenshots_dir": rel(screenshots_dir, project_root),
        "screenshots": [rel(p, project_root) for p in screenshot_files if p.suffix.lower() in IMAGE_EXTENSIONS],
        "videos": [rel(p, project_root) for p in screenshot_files if p.suffix.lower() in VIDEO_EXTENSIONS],
        "design_system": {
            "design_tokens": "ai/ui-system/design_tokens.yaml",
            "component_library": "ai/ui-system/component_library.yaml",
            "style_guide": "ai/ui-system/style_guide.md",
            "review_rubric": "ai/ui-system/review_rubric.yaml",
        },
        "warnings": [],
    }
    if not spec_path:
        manifest["warnings"].append("ui_spec.yaml not found")
    if not selected_reference:
        manifest["warnings"].append("selected reference image not found")
    if not screenshot_files:
        manifest["warnings"].append("no screenshots/videos found; capture Unity render before final review")

    output = Path(args.output) if args.output else run_dir / "manifest.json"
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(manifest, indent=2, ensure_ascii=False), encoding="utf-8")
    print(str(output))
    if manifest["warnings"]:
        print("Warnings:")
        for warning in manifest["warnings"]:
            print(f"- {warning}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
