#!/usr/bin/env python3
from __future__ import annotations

import argparse
from pathlib import Path
import shutil
import sys

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from tasklib import parse_task_file


def main() -> int:
    parser = argparse.ArgumentParser(description="Create a UI artifact folder with spec/templates for a task.")
    parser.add_argument("task_file")
    parser.add_argument("--project-root", default=".")
    parser.add_argument("--force", action="store_true")
    args = parser.parse_args()

    project_root = Path(args.project_root).resolve()
    task_file = Path(args.task_file)
    if not task_file.is_absolute():
        task_file = project_root / task_file
    task = parse_task_file(task_file)
    out_dir = project_root / "ai" / "ui-tasks" / task.group / task.id
    out_dir.mkdir(parents=True, exist_ok=True)

    spec_template = project_root / "ai" / "ui-validation" / "templates" / "ui_spec.template.yaml"
    spec_out = out_dir / "ui_spec.yaml"
    if spec_out.exists() and not args.force:
        print(f"Exists: {spec_out}")
    else:
        text = spec_template.read_text(encoding="utf-8").replace("UI-GROUP_NAME-001", task.id).replace("GROUP_NAME", task.group)
        spec_out.write_text(text, encoding="utf-8")
        print(f"Wrote: {spec_out}")

    for name, content in {
        "concept_prompt.md": "# Concept prompt\n\nGenerate 3-6 polished visual directions for this UI/UX task. Match the Tamagostitch style guide and avoid placeholder UI.\n",
        "assets_needed.yaml": "assets: []\n",
        "implementation_notes.md": "# Implementation notes\n\nRecord Unity scene/prefab/component decisions here.\n",
    }.items():
        path = out_dir / name
        if not path.exists() or args.force:
            path.write_text(content, encoding="utf-8")
            print(f"Wrote: {path}")

    screenshots = project_root / "artifacts" / "ui-runs" / task.id / "screenshots"
    screenshots.mkdir(parents=True, exist_ok=True)
    print(f"Screenshots dir: {screenshots}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
