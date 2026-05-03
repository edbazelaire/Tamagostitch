#!/usr/bin/env python3
from __future__ import annotations

import argparse
import fnmatch
from pathlib import Path
import subprocess
import sys
from typing import Iterable

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from ai_yaml import as_list, load_yaml_file


def normalize(path: str) -> str:
    return path.replace("\\", "/").lstrip("./")


def matches_any(path: str, patterns: Iterable[str]) -> bool:
    path = normalize(path)
    for pattern in patterns:
        pattern = normalize(str(pattern))
        if not pattern:
            continue
        if pattern.endswith("/**"):
            prefix = pattern[:-3]
            if path == prefix.rstrip("/") or path.startswith(prefix):
                return True
        if fnmatch.fnmatch(path, pattern):
            return True
    return False


def changed_files_from_git(base: str) -> list[str]:
    files: set[str] = set()
    diff_cmds = [
        ["git", "diff", "--name-only", "--diff-filter=ACMRTUXB", base, "--"],
        ["git", "diff", "--name-only", "--cached", "--diff-filter=ACMRTUXB", base, "--"],
    ]
    for cmd in diff_cmds:
        result = subprocess.run(cmd, text=True, stdout=subprocess.PIPE, stderr=subprocess.PIPE, check=False)
        if result.returncode == 0:
            files.update(normalize(line) for line in result.stdout.splitlines() if line.strip())

    status = subprocess.run(["git", "status", "--porcelain"], text=True, stdout=subprocess.PIPE, stderr=subprocess.PIPE, check=False)
    if status.returncode == 0:
        for line in status.stdout.splitlines():
            if not line.strip():
                continue
            # Handles normal, renamed, and untracked porcelain output.
            item = line[3:] if len(line) > 3 else line.strip()
            if " -> " in item:
                item = item.split(" -> ", 1)[1]
            files.add(normalize(item))
    return sorted(files)


def check_scope(task_file: Path, changed_files: list[str]) -> tuple[list[str], list[str]]:
    data = load_yaml_file(task_file)
    allowed = [str(item) for item in as_list(data, "allowed_paths")]
    disallowed = [str(item) for item in as_list(data, "disallowed_paths")]
    violations: list[str] = []
    warnings: list[str] = []

    if not changed_files:
        warnings.append("No changed files detected.")
        return violations, warnings
    if not allowed:
        violations.append("Task has no allowed_paths, so diff scope cannot be checked safely.")
        return violations, warnings

    for file_path in changed_files:
        if matches_any(file_path, disallowed):
            violations.append(f"{file_path} matches disallowed_paths")
        elif not matches_any(file_path, allowed):
            violations.append(f"{file_path} is outside allowed_paths")
    return violations, warnings


def main() -> int:
    parser = argparse.ArgumentParser(description="Check that changed files stay within a task's allowed_paths.")
    parser.add_argument("task_file")
    parser.add_argument("--base", default="HEAD")
    parser.add_argument("--changed-files", help="Optional newline-delimited file list to check instead of git diff.")
    args = parser.parse_args()

    task_file = Path(args.task_file)
    if args.changed_files:
        changed_files = [normalize(line) for line in Path(args.changed_files).read_text(encoding="utf-8").splitlines() if line.strip()]
    else:
        changed_files = changed_files_from_git(args.base)

    violations, warnings = check_scope(task_file, changed_files)
    for warning in warnings:
        print(f"[diff-scope] warning: {warning}")
    if violations:
        print("Task diff scope check failed:")
        for violation in violations:
            print(f"- {violation}")
        return 1
    print(f"Task diff scope check passed ({len(changed_files)} changed file(s)).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
