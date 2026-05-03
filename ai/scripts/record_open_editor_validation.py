#!/usr/bin/env python3
from __future__ import annotations

import argparse
import datetime as dt
import json
from pathlib import Path
import xml.etree.ElementTree as ET


def result_status(result: str, failed: int) -> str:
    if failed > 0:
        return "Failed"
    normalized = result.strip().lower()
    if normalized in {"passed", "pass", "success", "successful"}:
        return "Passed"
    if normalized in {"failed", "fail", "failure"}:
        return "Failed"
    return result or "Unknown"


def write_result_xml(path: Path, result: str, total: int, passed: int, failed: int, skipped: int) -> None:
    root = ET.Element(
        "test-run",
        {
            "result": result_status(result, failed),
            "total": str(total),
            "passed": str(passed),
            "failed": str(failed),
            "skipped": str(skipped),
        },
    )
    ET.ElementTree(root).write(path, encoding="utf-8", xml_declaration=True)


def main() -> int:
    parser = argparse.ArgumentParser(description="Record Unity MCP/open-editor validation evidence.")
    parser.add_argument("--artifacts", default="artifacts/ai-validation")
    parser.add_argument("--task-file", default="")
    parser.add_argument("--source", default="Unity MCP tests-run")
    parser.add_argument("--edit-result", default="Passed")
    parser.add_argument("--edit-total", type=int, default=0)
    parser.add_argument("--edit-passed", type=int, default=0)
    parser.add_argument("--edit-failed", type=int, default=0)
    parser.add_argument("--edit-skipped", type=int, default=0)
    parser.add_argument("--play-result", default="Passed")
    parser.add_argument("--play-total", type=int, default=0)
    parser.add_argument("--play-passed", type=int, default=0)
    parser.add_argument("--play-failed", type=int, default=0)
    parser.add_argument("--play-skipped", type=int, default=0)
    args = parser.parse_args()

    artifacts = Path(args.artifacts)
    artifacts.mkdir(parents=True, exist_ok=True)

    edit_status = result_status(args.edit_result, args.edit_failed)
    play_status = result_status(args.play_result, args.play_failed)
    write_result_xml(
        artifacts / "EditMode-results.xml",
        edit_status,
        args.edit_total,
        args.edit_passed,
        args.edit_failed,
        args.edit_skipped,
    )
    write_result_xml(
        artifacts / "PlayMode-results.xml",
        play_status,
        args.play_total,
        args.play_passed,
        args.play_failed,
        args.play_skipped,
    )
    for log_name in (
        "unity-editmode.log",
        "unity-editmode-console.log",
        "unity-playmode.log",
        "unity-playmode-console.log",
    ):
        (artifacts / log_name).write_text(
            f"[Open Editor Validation] Test results recorded from {args.source}.\n",
            encoding="utf-8",
        )

    payload = {
        "mode": "open-editor",
        "source": args.source,
        "task_file": args.task_file,
        "generated_at": dt.datetime.now(dt.timezone.utc).isoformat(),
        "editmode": {
            "result": edit_status,
            "total": args.edit_total,
            "passed": args.edit_passed,
            "failed": args.edit_failed,
            "skipped": args.edit_skipped,
        },
        "playmode": {
            "result": play_status,
            "total": args.play_total,
            "passed": args.play_passed,
            "failed": args.play_failed,
            "skipped": args.play_skipped,
        },
    }
    (artifacts / "open-editor-validation.json").write_text(
        json.dumps(payload, indent=2),
        encoding="utf-8",
    )

    summary = [
        "# Unity AI Validation Summary",
        "",
        "## Open Editor Mode",
        f"- Source: {args.source}",
        f"- Task: `{args.task_file}`" if args.task_file else "- Task: not specified",
        "",
        "## EditMode",
        f"- Result: {edit_status}",
        f"- Total: {args.edit_total}",
        f"- Passed: {args.edit_passed}",
        f"- Failed: {args.edit_failed}",
        f"- Skipped/Inconclusive: {args.edit_skipped}",
        "",
        "## PlayMode",
        f"- Result: {play_status}",
        f"- Total: {args.play_total}",
        f"- Passed: {args.play_passed}",
        f"- Failed: {args.play_failed}",
        f"- Skipped/Inconclusive: {args.play_skipped}",
        "",
    ]
    (artifacts / "summary.md").write_text("\n".join(summary), encoding="utf-8")
    print(artifacts / "open-editor-validation.json")
    return 0 if edit_status == "Passed" and play_status == "Passed" else 1


if __name__ == "__main__":
    raise SystemExit(main())
