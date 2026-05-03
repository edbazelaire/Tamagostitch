from __future__ import annotations

import sys
import tempfile
import unittest
from pathlib import Path

SCRIPT_DIR = Path(__file__).resolve().parents[1] / "scripts"
sys.path.insert(0, str(SCRIPT_DIR))

from tasklib import dependencies_satisfied, parse_task_file, ready_tasks, scan_groups, scan_tasks
from update_task_tracking import render_global_todo, render_group_todo


class TaskTrackingTests(unittest.TestCase):
    def test_parse_task_metadata_and_group_dependency(self) -> None:
        with tempfile.TemporaryDirectory() as temp_dir:
            path = Path(temp_dir) / "CODE-THING-001.yaml"
            path.write_text(
                "\n".join([
                    "id: CODE-THING-001",
                    "status: ready",
                    "priority: high",
                    "group: THING",
                    "type: CODE",
                    "index: 1",
                    "title: \"Build thing\"",
                    "summary: >",
                    "  Short summary.",
                    "depends_on:",
                    "  - group: OTHER",
                    "  - task: ORGA-THING-000",
                    "",
                ]),
                encoding="utf-8",
            )

            task = parse_task_file(path)

        self.assertEqual(task.id, "CODE-THING-001")
        self.assertEqual(task.index, 1)
        self.assertEqual(task.summary, "Short summary.")
        self.assertEqual([(dep.kind, dep.value) for dep in task.depends_on], [
            ("group", "OTHER"),
            ("task", "ORGA-THING-000"),
        ])

    def test_group_dependency_blocks_until_group_done(self) -> None:
        with tempfile.TemporaryDirectory() as temp_dir:
            root = Path(temp_dir) / "tasks"
            root.mkdir()
            first = root / "first"
            second = root / "second"
            first.mkdir()
            second.mkdir()
            (first / "TASK_GROUP.yaml").write_text("id: FIRST\nindex: 1\n", encoding="utf-8")
            (second / "TASK_GROUP.yaml").write_text("id: SECOND\nindex: 2\n", encoding="utf-8")
            (first / "CODE-FIRST-001.yaml").write_text(
                "id: CODE-FIRST-001\nstatus: done\ngroup: FIRST\nindex: 1\n",
                encoding="utf-8",
            )
            (second / "CODE-SECOND-001.yaml").write_text(
                "\n".join([
                    "id: CODE-SECOND-001",
                    "status: ready",
                    "priority: high",
                    "group: SECOND",
                    "index: 1",
                    "depends_on:",
                    "  - group: FIRST",
                    "",
                ]),
                encoding="utf-8",
            )

            groups = scan_groups(root)
            tasks = scan_tasks(root)
            selected = ready_tasks(tasks, groups)

        self.assertEqual([task.id for task in selected], ["CODE-SECOND-001"])
        self.assertTrue(dependencies_satisfied(selected[0], tasks, groups))

    def test_tracking_render_marks_done_group(self) -> None:
        with tempfile.TemporaryDirectory() as temp_dir:
            root = Path(temp_dir) / "tasks"
            group = root / "feature"
            group.mkdir(parents=True)
            (group / "TASK_GROUP.yaml").write_text(
                "id: FEATURE\nindex: 1\ntitle: Feature\nsummary: Demo group.\n",
                encoding="utf-8",
            )
            (group / "CODE-FEATURE-001.yaml").write_text(
                "id: CODE-FEATURE-001\nstatus: done\ngroup: FEATURE\nindex: 1\ntitle: Done task\n",
                encoding="utf-8",
            )

            groups = scan_groups(root)
            tasks = scan_tasks(root)
            global_todo = render_global_todo(groups, tasks)
            group_todo = render_group_todo(groups[0], tasks)

        self.assertIn("- [x] `FEATURE` (done)", global_todo)
        self.assertIn("- [x] 001 `CODE-FEATURE-001`", group_todo)


if __name__ == "__main__":
    unittest.main()
