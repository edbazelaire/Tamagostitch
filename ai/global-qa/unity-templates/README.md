# Unity Global QA templates

Copy this folder into the Unity project root so the C# files land under:

```text
Assets/Editor/AI/GlobalQA/
```

The included `GlobalQARunner.cs` is intentionally conservative. It dumps the current scene hierarchy, visible renderers, environment metadata, and a screenshot placeholder. Extend it with project-specific scene loading and journey execution once the base pipeline works.
