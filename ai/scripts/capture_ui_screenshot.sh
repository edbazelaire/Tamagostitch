#!/usr/bin/env bash
set -euo pipefail

TASK_ID="${1:?Usage: ai/scripts/capture_ui_screenshot.sh TASK_ID [state] [width] [height]}"
STATE="${2:-default}"
WIDTH="${3:-1080}"
HEIGHT="${4:-1920}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/../.." && pwd)"

if [[ ! -f "$ROOT_DIR/Assets/Editor/AIUIScreenCapture.cs" ]]; then
  mkdir -p "$ROOT_DIR/Assets/Editor"
  cp "$ROOT_DIR/ai/ui-validation/unity/Editor/AIUIScreenCapture.cs" "$ROOT_DIR/Assets/Editor/AIUIScreenCapture.cs"
  echo "Installed Assets/Editor/AIUIScreenCapture.cs. Re-run after Unity compiles scripts if capture fails."
fi

UNITY_EXE="${UNITY_EXE:-}"
if [[ -z "$UNITY_EXE" ]]; then
  if [[ -x "$ROOT_DIR/ai/scripts/find_unity.sh" ]]; then
    UNITY_EXE="$($ROOT_DIR/ai/scripts/find_unity.sh || true)"
  else
    UNITY_EXE="Unity"
  fi
fi

OUTPUT_DIR="artifacts/ui-runs/$TASK_ID/screenshots"
"$UNITY_EXE" -batchmode -projectPath "$ROOT_DIR" -executeMethod AIUIScreenCapture.CaptureFromCommandLine -quit \
  -aiTaskId "$TASK_ID" -aiState "$STATE" -aiWidth "$WIDTH" -aiHeight "$HEIGHT" -aiOutputDir "$OUTPUT_DIR"
