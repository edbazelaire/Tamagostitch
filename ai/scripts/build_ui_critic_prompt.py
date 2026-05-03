#!/usr/bin/env python3
from __future__ import annotations

import json
import sys
from pathlib import Path
from typing import Any

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from ai_yaml import load_yaml_file
from tasklib import parse_task_file

IMAGE_EXTENSIONS = {".png", ".jpg", ".jpeg", ".webp"}
VIDEO_EXTENSIONS = {".mp4", ".mov", ".gif", ".webm"}


def read_optional(path: Path, max_chars: int = 16000) -> str:
    if not path.exists() or not path.is_file():
        return ""
    text = path.read_text(encoding="utf-8", errors="replace")
    if len(text) > max_chars:
        return text[:max_chars] + "\n\n[TRUNCATED]\n"
    return text


def section(title: str, content: str) -> str:
    if not content.strip():
        return ""
    return f"\n\n# {title}\n\n{content.rstrip()}\n"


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


def build_manifest(project_root: Path, task_file: Path, task_id: str, group: str) -> dict[str, Any]:
    data: dict[str, Any] = load_yaml_file(task_file)
    ui_validation = data.get("ui_validation") if isinstance(data.get("ui_validation"), dict) else {}
    spec_path = existing_file(str(ui_validation.get("spec") or ""), project_root)
    selected_reference = existing_file(str(ui_validation.get("selected_reference") or ""), project_root)
    screenshots_dir_value = str(ui_validation.get("screenshots_dir") or f"artifacts/ui-runs/{task_id}/screenshots")
    screenshots_dir = Path(screenshots_dir_value)
    if not screenshots_dir.is_absolute():
        screenshots_dir = project_root / screenshots_dir
    media = collect_media(screenshots_dir)
    manifest = {
        "task_id": task_id,
        "task_file": rel(task_file, project_root),
        "group": group,
        "spec": rel(spec_path, project_root) if spec_path else None,
        "selected_reference": rel(selected_reference, project_root) if selected_reference else None,
        "screenshots_dir": rel(screenshots_dir, project_root),
        "screenshots": [rel(p, project_root) for p in media if p.suffix.lower() in IMAGE_EXTENSIONS],
        "videos": [rel(p, project_root) for p in media if p.suffix.lower() in VIDEO_EXTENSIONS],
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
    if not media:
        manifest["warnings"].append("no screenshots/videos found; capture Unity render before final review")
    run_dir = project_root / "artifacts" / "ui-runs" / task_id
    run_dir.mkdir(parents=True, exist_ok=True)
    (run_dir / "manifest.json").write_text(json.dumps(manifest, indent=2, ensure_ascii=False), encoding="utf-8")
    return manifest


def get_arg(argv: list[str], name: str, default: str = "") -> str:
    if name not in argv:
        return default
    index = argv.index(name)
    return argv[index + 1] if index + 1 < len(argv) else default


def main(argv: list[str]) -> int:
    if len(argv) < 2 or argv[1] in {"-h", "--help"}:
        print("Usage: build_ui_critic_prompt.py TASK_FILE [--project-root .] [--output path]")
        return 0 if len(argv) >= 2 else 2
    task_file = Path(argv[1])
    project_root = Path(get_arg(argv, "--project-root", ".")).resolve()
    output_arg = get_arg(argv, "--output", "")
    if not task_file.is_absolute():
        task_file = project_root / task_file
    task = parse_task_file(task_file)
    manifest = build_manifest(project_root, task_file, task.id, task.group)

    prompt_parts: list[str] = []
    prompt_parts.append(read_optional(project_root / "ai/prompts/ui-critic.md"))
    prompt_parts.append(section("Task YAML", read_optional(task_file)))
    spec_path = project_root / str(manifest.get("spec") or "")
    prompt_parts.append(section("UI spec", read_optional(spec_path)))
    prompt_parts.append(section("Design tokens", read_optional(project_root / "ai/ui-system/design_tokens.yaml")))
    prompt_parts.append(section("Component library", read_optional(project_root / "ai/ui-system/component_library.yaml")))
    prompt_parts.append(section("Style guide", read_optional(project_root / "ai/ui-system/style_guide.md")))
    prompt_parts.append(section("Review rubric", read_optional(project_root / "ai/ui-system/review_rubric.yaml")))
    prompt_parts.append(section("Artifact manifest", json.dumps(manifest, indent=2, ensure_ascii=False)))

    media_lines: list[str] = []
    if manifest.get("selected_reference"):
        media_lines.append(f"Selected reference image: `{manifest['selected_reference']}`")
    for screenshot in manifest.get("screenshots", []):
        media_lines.append(f"Unity screenshot: `{screenshot}`")
    for video in manifest.get("videos", []):
        media_lines.append(f"Unity video/GIF: `{video}`")
    if not media_lines:
        media_lines.append("No screenshot/video was found. This should normally be a FAIL unless the task explicitly allows dry review.")
    prompt_parts.append(section("Visual evidence paths", "\n".join(media_lines)))
    prompt_parts.append("""
# Review instruction

Compare the selected reference against the Unity screenshots/videos listed above. If your CLI cannot inspect images directly, still produce a strict review based on available metadata and mark `NEEDS_HUMAN_REVIEW` or `FAIL` when visual evidence is insufficient.

Return exactly the YAML-like output required by `ai/prompts/ui-critic.md`.
""")

    output = Path(output_arg) if output_arg else project_root / "artifacts" / "ui-runs" / task.id / "ui-critic-prompt.md"
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text("\n".join(p for p in prompt_parts if p.strip()), encoding="utf-8")
    print(str(output))
    return 0


if __name__ == "__main__":
    raise SystemExit(main(sys.argv))
