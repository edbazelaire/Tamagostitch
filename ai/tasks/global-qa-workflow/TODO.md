# Global end-user QA workflow

- Group id: `GLOBAL_QA_WORKFLOW`
- Status: `ready`
- Progress: `0/1` tasks done
- Summary: Add and validate the workflow that captures end-user QA evidence and generates follow-up tasks.

## Tasks

- [ ] 001 `QA-GLOBAL_QA_WORKFLOW-001` (ready, high) - Validate the Global QA smoke workflow in the real Unity project
  - Run the new Global QA pipeline inside the connected Unity project and verify that artifacts, review prompt, issues, and generated tasks a...

## Update Rule

After changing a task status or adding a sub-task, run:

```bash
python ai/scripts/update_task_tracking.py
```
