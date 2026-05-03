from __future__ import annotations

import subprocess
from pathlib import Path
import tempfile
import textwrap
import unittest

PROJECT_ROOT = Path(__file__).resolve().parents[2]


class UIValidationToolTests(unittest.TestCase):
    def run_cmd(self, args, cwd=PROJECT_ROOT):
        return subprocess.run(args, cwd=str(cwd), text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, check=False)

    def test_validate_example_ui_spec(self):
        result = self.run_cmd([
            "python3", "ai/scripts/validate_ui_spec.py",
            "ai/ui-tasks/UI_UX_VALIDATION_WORKFLOW/UI-UI_UX_VALIDATION_WORKFLOW-001/ui_spec.yaml",
        ])
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_build_ui_critic_prompt(self):
        with tempfile.TemporaryDirectory() as tmp:
            output = Path(tmp) / "critic.md"
            result = self.run_cmd([
                "python3", "ai/scripts/build_ui_critic_prompt.py",
                "ai/tasks/ui-ux-validation-workflow/UI-UI_UX_VALIDATION_WORKFLOW-001.yaml",
                "--project-root", str(PROJECT_ROOT),
                "--output", str(output),
            ])
            self.assertEqual(result.returncode, 0, result.stdout)
            text = output.read_text(encoding="utf-8")
            self.assertIn("UI/UX Visual Critic", text)
            self.assertIn("Artifact manifest", text)

    def test_score_ui_review_needs_human_review(self):
        with tempfile.TemporaryDirectory() as tmp:
            review = Path(tmp) / "review.md"
            review.write_text(textwrap.dedent("""
            STATUS: NEEDS_HUMAN_REVIEW
            scores:
              fidelity_to_reference: 0
              style_consistency: 0
              polish: 0
              layout_and_alignment: 0
              mobile_readability: 0
              asset_quality: 0
              animation_or_vfx_quality: 0
            blocking_issues: []
            prioritized_fixes: []
            next_action: human_review
            summary: dry run
            """), encoding="utf-8")
            result = self.run_cmd(["python3", "ai/scripts/score_ui_review.py", str(review)])
            self.assertEqual(result.returncode, 2, result.stdout)
            self.assertIn("needs human review", result.stdout)


if __name__ == "__main__":
    unittest.main()
