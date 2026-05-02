# Design d'orchestration IA

## MVP recommandé

Commence simple :

```text
Humain / ChatGPT orchestrateur
  -> lit ai/tasks/*.yaml
  -> assigne une tâche à Claude Code ou Codex
  -> agent modifie repo + Unity via MCP
  -> script de validation Unity
  -> reviewer IA
  -> commit / PR
```

## Rôles

### Orchestrateur

Responsabilités :

- choisir la prochaine tâche,
- découper si trop gros,
- choisir l'agent,
- définir les chemins autorisés,
- exiger preuves de validation,
- décider merge / retry / humain.

### Agent code

Responsabilités :

- modifier scripts C#,
- modifier scènes/prefabs via MCP ou scripts Editor,
- ajouter tests,
- lancer validation,
- expliquer le diff.

### Reviewer

Responsabilités :

- lire critères d'acceptation,
- inspecter diff et logs,
- chercher omissions,
- refuser si tests manquants ou scope dépassé.

## Évolution plus tard

Quand le MVP marche :

1. Remplacer l'orchestration manuelle par un graphe LangGraph ou script maison.
2. Ajouter plusieurs worktrees Git pour le parallélisme.
3. Ajouter CI GameCI ou Unity Build Automation.
4. Ajouter l'Asset Factory.
5. Ajouter reporting automatique dans GitHub Issues / Linear.
