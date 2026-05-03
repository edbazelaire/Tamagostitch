#!/usr/bin/env bash
set -euo pipefail
if [[ $# -lt 3 ]]; then echo "Usage: $0 <project-root> <profile> <run-dir>" >&2; exit 2; fi
PROJECT_ROOT="$1"; PROFILE="$2"; RUN_DIR="$3"; SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"; UNITY_EXE="${UNITY_EXE:-}"
if [[ -z "$UNITY_EXE" ]]; then UNITY_EXE="$($SCRIPT_DIR/find_unity.sh || true)"; fi
if [[ -z "$UNITY_EXE" || ! -x "$UNITY_EXE" ]]; then echo "Unity executable not found. Set UNITY_EXE before running global QA capture." >&2; exit 1; fi
mkdir -p "$RUN_DIR/logs" "$RUN_DIR/screenshots" "$RUN_DIR/state" "$RUN_DIR/videos" "$RUN_DIR/reviews"
LOG_FILE="$RUN_DIR/logs/unity-global-qa.log"
"$UNITY_EXE" -batchmode -nographics -quit -projectPath "$PROJECT_ROOT" -executeMethod AI.GlobalQA.GlobalQARunner.RunFromCommandLine -qaProfile "$PROFILE" -qaRunDir "$RUN_DIR" -logFile "$LOG_FILE"
echo "$LOG_FILE"
