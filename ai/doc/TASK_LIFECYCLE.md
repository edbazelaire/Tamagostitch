# Task lifecycle

## Standard states

```text
planned -> ready -> in_progress -> review -> done
                  -> validation_failed -> in_progress
                  -> review_failed -> in_progress
blocked
cancelled
```

## Required evidence before completion

A task should not be considered complete unless it has:

- implementation diff inside the allowed scope;
- Unity validation output or a documented reason why Unity could not be launched;
- reviewer output for non-trivial work;
- screenshots/video for UI/UX/VFX work;
- global QA evidence for end-user QA generated tasks.

## Generated tasks

Global QA and UI critics may generate new tasks. These should default to `ready` only when the issue is well evidenced, the fix scope is clear, the task has concrete acceptance criteria, and the agent type is obvious. Otherwise generate them as `planned` or `blocked` and request human triage.
