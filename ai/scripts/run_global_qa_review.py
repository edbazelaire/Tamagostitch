#!/usr/bin/env python3
"""Mirror of run_global_qa_review.sh for cross-platform Global QA (no bash required)."""
from __future__ import annotations

import argparse
import subprocess
import sys
from pathlib import Path

PLACEHOLDER_REVIEW = """# Global QA Report

verdict: needs_human_review

No AI review was executed. Review `reviews/global_qa_prompt.md` manually or rerun with `--review-cli claude` / `--review-cli codex`.

## issues.yaml
```yaml
issues: []
```

## todo_candidates.md
No generated TODO candidates because no AI review was executed.
"""


def main() -> int:
    ap = argparse.ArgumentParser(description="Run Global QA review step (claude / codex / none / skip).")
    ap.add_argument("run_dir", type=Path)
    ap.add_argument("review_cli", choices=["claude", "codex", "none", "skip"])
    args = ap.parse_args()
    run_dir: Path = args.run_dir.resolve()
    prompt_file = run_dir / "reviews" / "global_qa_prompt.md"
    out_file = run_dir / "reviews" / "global_qa_review.md"
    (run_dir / "reviews").mkdir(parents=True, exist_ok=True)
    if not prompt_file.is_file():
        print(f"Missing prompt file: {prompt_file}", file=sys.stderr)
        return 1
    cli = args.review_cli
    if cli == "claude":
        with prompt_file.open("r", encoding="utf-8", errors="replace") as f_in:
            proc = subprocess.run(["claude"], stdin=f_in, capture_output=True, text=True, check=False)
        if proc.returncode != 0:
            print(proc.stderr or proc.stdout, file=sys.stderr)
            return proc.returncode
        out_file.write_text(proc.stdout, encoding="utf-8")
    elif cli == "codex":
        with prompt_file.open("r", encoding="utf-8", errors="replace") as f_in:
            proc = subprocess.run(["codex", "exec", "-"], stdin=f_in, capture_output=True, text=True, check=False)
        if proc.returncode != 0:
            print(proc.stderr or proc.stdout, file=sys.stderr)
            return proc.returncode
        out_file.write_text(proc.stdout, encoding="utf-8")
    else:
        out_file.write_text(PLACEHOLDER_REVIEW, encoding="utf-8")
    print(out_file)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
