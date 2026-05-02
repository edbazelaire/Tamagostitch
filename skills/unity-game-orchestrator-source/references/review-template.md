# Reviewer template

Review the implementation with this format.

```text
STATUS: PASS | FAIL | NEEDS_HUMAN_REVIEW
SUMMARY: ...
ACCEPTANCE_CRITERIA:
- [pass/fail] criterion: evidence
VALIDATION:
- EditMode: pass/fail/not run
- PlayMode: pass/fail/not run
- Build: pass/fail/not run
SCOPE:
- allowed paths respected: yes/no
BLOCKERS:
- ...
RISKS:
- ...
FOLLOW_UP:
- ...
```

Fail the review if:

- tests were skipped without explanation,
- console errors are present,
- acceptance criteria are not directly evidenced,
- the agent changed unrelated files,
- scene/prefab YAML was hand-edited without reason,
- generated assets lack metadata.
