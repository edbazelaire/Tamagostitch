# Stratégie de validation Unity pour agents IA

## Objectif

Un agent ne doit jamais terminer une tâche sur la base d'une impression. Il doit produire des preuves : tests, logs, diff, captures si nécessaire.

## Niveaux de validation

### Niveau 1 : compilation

Unity doit compiler sans erreur. Le script `ai/scripts/validate_unity_task.sh` lance Unity en batchmode et récupère les logs.

### Niveau 2 : EditMode tests

À utiliser pour :

- validation de prefabs,
- structure de scènes,
- références sérialisées,
- import settings,
- scripts Editor,
- logique pure C#.

### Niveau 3 : PlayMode tests

À utiliser pour :

- interaction utilisateur,
- collision,
- animation runtime,
- état gameplay,
- scènes chargées.

### Niveau 4 : build mobile smoke test

À ajouter une fois les tests locaux stables :

- Android en premier.
- iOS ensuite, sur runner macOS ou Unity Build Automation.

### Niveau 5 : revue IA

Un reviewer séparé lit :

- tâche YAML,
- diff,
- résumé de tests,
- logs d'erreurs,
- screenshots si présents.

Il vérifie les critères d'acceptation, pas seulement la compilation.

## Format de sortie reviewer

```text
STATUS: PASS | FAIL | NEEDS_HUMAN_REVIEW
SUMMARY: ...
EVIDENCE:
- ...
BLOCKERS:
- ...
FOLLOW_UP:
- ...
```
