import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
REPO = ROOT.parent


class GlobalQAToolTests(unittest.TestCase):
    def run_cmd(self, args, cwd=None):
        return subprocess.run(args, cwd=str(cwd or REPO), text=True, stdout=subprocess.PIPE, stderr=subprocess.PIPE, check=True)

    def test_collect_artifacts_writes_manifest(self):
        with tempfile.TemporaryDirectory() as tmp:
            run_dir = Path(tmp) / 'run'
            (run_dir / 'screenshots').mkdir(parents=True)
            (run_dir / 'screenshots' / 'home.png').write_text('not-real-image')
            self.run_cmd([sys.executable, 'ai/scripts/collect_global_qa_artifacts.py', str(run_dir)])
            self.assertTrue((run_dir / 'manifest.json').exists())

    def test_global_qa_to_tasks_from_issue(self):
        with tempfile.TemporaryDirectory() as tmp:
            tmp = Path(tmp)
            issues = tmp / 'issues.yaml'
            issues.write_text('issues:\n  - id: QA-001\n    category: visual\n    severity: high\n    location: Home\n    description: Button overlaps pet.\n    expected: Button should not overlap pet.\n    recommended_agent: ui\n    suggested_task_title: Fix home button overlap\n')
            out = tmp / 'tasks'
            self.run_cmd([sys.executable, 'ai/scripts/global_qa_to_tasks.py', str(issues), '--tasks-root', str(out), '--qa-run', 'artifacts/global-qa/test'])
            files = list(out.rglob('*.yaml'))
            self.assertTrue(any(p.name.startswith('POLISH-GLOBAL_QA_FINDINGS') for p in files))

    def test_run_global_qa_dry_run(self):
        with tempfile.TemporaryDirectory() as tmp:
            run_dir = Path(tmp) / 'qa-run'
            self.run_cmd([sys.executable, 'ai/scripts/run_global_qa.py', '--profile', 'smoke', '--review-cli', 'none', '--generate-tasks', '--dry-run', '--run-dir', str(run_dir)])
            self.assertTrue((run_dir / 'manifest.json').exists())
            self.assertTrue((run_dir / 'reviews' / 'global_qa_prompt.md').exists())
            self.assertTrue((run_dir / 'reviews' / 'global_qa_review.md').exists())

if __name__ == '__main__':
    unittest.main()
