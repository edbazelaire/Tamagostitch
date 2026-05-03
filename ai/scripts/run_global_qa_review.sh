#!/usr/bin/env bash
set -euo pipefail
if [[ $# -lt 2 ]]; then echo "Usage: $0 <run-dir> <review-cli: claude|codex|none|skip>" >&2; exit 2; fi
RUN_DIR="$1"; REVIEW_CLI="$2"; PROMPT_FILE="$RUN_DIR/reviews/global_qa_prompt.md"; OUT_FILE="$RUN_DIR/reviews/global_qa_review.md"; mkdir -p "$RUN_DIR/reviews"
if [[ ! -f "$PROMPT_FILE" ]]; then echo "Missing prompt file: $PROMPT_FILE" >&2; exit 1; fi
case "$REVIEW_CLI" in
  claude) cat "$PROMPT_FILE" | claude > "$OUT_FILE" ;;
  codex) cat "$PROMPT_FILE" | codex exec - > "$OUT_FILE" ;;
  none|skip) cat > "$OUT_FILE" <<'EOF'
# Global QA Report

verdict: needs_human_review

No AI review was executed. Review `reviews/global_qa_prompt.md` manually or rerun with `--review-cli claude` / `--review-cli codex`.

## issues.yaml
```yaml
issues: []
```

## todo_candidates.md
No generated TODO candidates because no AI review was executed.
EOF
    ;;
  *) echo "Unsupported review cli: $REVIEW_CLI" >&2; exit 2 ;;
esac
echo "$OUT_FILE"
