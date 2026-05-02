# Unity validation guidance

## Minimum validation

Run Unity in batchmode with:

```bash
Unity -batchmode -nographics -quit -projectPath . -runTests -testPlatform EditMode -testResults artifacts/ai-validation/EditMode-results.xml -logFile artifacts/ai-validation/unity-editmode.log
Unity -batchmode -nographics -quit -projectPath . -runTests -testPlatform PlayMode -testResults artifacts/ai-validation/PlayMode-results.xml -logFile artifacts/ai-validation/unity-playmode.log
```

## Failure triage

1. Compilation errors first.
2. Missing serialized references second.
3. Failed tests third.
4. Console warnings only after errors are fixed.

## Evidence expectations

A completion report should include:

- validation command run,
- result files produced,
- test count and failure count,
- relevant log excerpt if failed,
- changed files summary.
