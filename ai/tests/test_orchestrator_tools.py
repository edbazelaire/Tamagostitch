from __future__ import annotations

import sys
import tempfile
import unittest
from pathlib import Path

SCRIPT_DIR = Path(__file__).resolve().parents[1] / "scripts"
sys.path.insert(0, str(SCRIPT_DIR))

from check_task_diff_scope import check_scope
from tasklib import parse_task_file, update_task_status_file
from validate_task_schema import validate_task_file


VALID_TASK = """
id: CODE-FEATURE-001
status: ready
priority: high
agent: code
branch: feature/CODE-FEATURE-001
group: FEATURE
type: CODE
index: 1
title: "Feature"
summary: >
  Summary.
goal: >
  Goal.
allowed_paths:
  - ai/**
disallowed_paths:
  - Assets/**
acceptance_criteria:
  - "Criterion"
validation:
  commands:
    - "python -m unittest discover ai/tests"
"""


class OrchestratorToolTests(unittest.TestCase):
    def test_validate_ready_task_requires_scope_and_validation(self) -> None:
        with tempfile.TemporaryDirectory() as temp_dir:
            path = Path(temp_dir) / "CODE-FEATURE-001.yaml"
            path.write_text(VALID_TASK, encoding="utf-8")
            self.assertEqual(validate_task_file(path), [])

            broken = Path(temp_dir) / "CODE-FEATURE-002.yaml"
            broken.write_text(VALID_TASK.replace("allowed_paths:\n  - ai/**\n", ""), encoding="utf-8")
            errors = validate_task_file(broken)
            self.assertTrue(any("allowed_paths" in error for error in errors))

    def test_diff_scope_allows_and_blocks_expected_paths(self) -> None:
        with tempfile.TemporaryDirectory() as temp_dir:
            path = Path(temp_dir) / "CODE-FEATURE-001.yaml"
            path.write_text(VALID_TASK, encoding="utf-8")
            violations, warnings = check_scope(path, ["ai/scripts/tool.py"])
            self.assertEqual(violations, [])
            self.assertEqual(warnings, [])

            violations, _ = check_scope(path, ["Assets/Scripts/Game.cs"])
            self.assertTrue(any("disallowed_paths" in violation for violation in violations))

    def test_update_task_status_file(self) -> None:
        with tempfile.TemporaryDirectory() as temp_dir:
            path = Path(temp_dir) / "CODE-FEATURE-001.yaml"
            path.write_text(VALID_TASK, encoding="utf-8")
            update_task_status_file(path, "in_progress")
            self.assertEqual(parse_task_file(path).status, "in_progress")


if __name__ == "__main__":
    unittest.main()
