#!/usr/bin/env python3
from __future__ import annotations

import re
import sys
from pathlib import Path

SCORE_KEYS = [
    "fidelity_to_reference",
    "style_consistency",
    "polish",
    "layout_and_alignment",
    "mobile_readability",
    "asset_quality",
    "animation_or_vfx_quality",
]


def parse_status(text: str) -> str:
    match = re.search(r"^STATUS:\s*([A-Z_]+)\s*$", text, re.MULTILINE)
    return match.group(1) if match else "UNKNOWN"


def parse_scores(text: str) -> dict[str, float]:
    scores: dict[str, float] = {}
    for key in SCORE_KEYS:
        match = re.search(rf"^\s*{re.escape(key)}:\s*([0-9]+(?:\.[0-9]+)?)\s*$", text, re.MULTILINE)
        if match:
            scores[key] = float(match.group(1))
    return scores


def get_arg_value(args: list[str], name: str, default: float) -> float:
    if name not in args:
        return default
    index = args.index(name)
    try:
        return float(args[index + 1])
    except Exception:
        print(f"Invalid value for {name}", file=sys.stderr)
        raise SystemExit(2)


def main(argv: list[str]) -> int:
    if len(argv) < 2 or argv[1] in {"-h", "--help"}:
        print("Usage: score_ui_review.py REVIEW_FILE [--min-average 8.0] [--min-score 7.0]")
        return 0 if len(argv) >= 2 else 2
    args = argv[2:]
    path = Path(argv[1])
    min_average = get_arg_value(args, "--min-average", 8.0)
    min_score = get_arg_value(args, "--min-score", 7.0)

    text = path.read_text(encoding="utf-8", errors="replace")
    status = parse_status(text)
    scores = parse_scores(text)
    average = sum(scores.values()) / len(scores) if scores else 0.0

    print(f"UI review status: {status}")
    print(f"UI review average score: {average:.2f}")

    if status == "PASS" and len(scores) == len(SCORE_KEYS) and average >= min_average and min(scores.values()) >= min_score:
        print("UI review passed.")
        return 0
    if status == "NEEDS_HUMAN_REVIEW":
        print("UI review needs human review.")
        return 2
    print("UI review failed or is incomplete.")
    return 1


if __name__ == "__main__":
    raise SystemExit(main(sys.argv))
