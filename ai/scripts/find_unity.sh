#!/usr/bin/env bash
set -euo pipefail

if [[ -n "${UNITY_EXE:-}" && -x "${UNITY_EXE:-}" ]]; then
  echo "$UNITY_EXE"
  exit 0
fi

if [[ -n "${UNITY_EXE:-}" ]] && command -v cygpath >/dev/null 2>&1; then
  UNITY_EXE_UNIX="$(cygpath -u "$UNITY_EXE" 2>/dev/null || true)"
  if [[ -n "$UNITY_EXE_UNIX" && -x "$UNITY_EXE_UNIX" ]]; then
    echo "$UNITY_EXE_UNIX"
    exit 0
  fi
fi

candidates=(
  "/d/Logiciels/6000.3.8f1/Editor/Unity.exe"
  "/c/Program Files/Unity/Hub/Editor/"*"/Editor/Unity.exe"
  "/d/Unity/Hub/Editor/"*"/Editor/Unity.exe"
  "/Applications/Unity/Hub/Editor/6000.0.60f1/Unity.app/Contents/MacOS/Unity"
  "/Applications/Unity/Hub/Editor/6000.0.0f1/Unity.app/Contents/MacOS/Unity"
  "/Applications/Unity/Hub/Editor/2022.3.*/Unity.app/Contents/MacOS/Unity"
  "/opt/unity/Editor/Unity"
  "/usr/bin/unity-editor"
  "/usr/local/bin/unity"
)

for pattern in "${candidates[@]}"; do
  for candidate in $pattern; do
    if [[ -x "$candidate" ]]; then
      echo "$candidate"
      exit 0
    fi
  done
done

if command -v unity >/dev/null 2>&1; then
  command -v unity
  exit 0
fi

cat >&2 <<'EOF'
Unity executable not found.
Set it explicitly, for example:
export UNITY_EXE="/Applications/Unity/Hub/Editor/6000.0.60f1/Unity.app/Contents/MacOS/Unity"
On Windows Git Bash, use a path like:
export UNITY_EXE="/d/Logiciels/6000.3.8f1/Editor/Unity.exe"
EOF
exit 1
