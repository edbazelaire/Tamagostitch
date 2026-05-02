# Tamagostitch - Claude Code project memory

Tu travailles sur un jeu mobile Unity 2D nommé Tamagostitch.

## Objectif général

Aider au développement Unity en tâches courtes, validées, traçables. Ne jamais considérer une tâche terminée sans preuve : tests, logs, diff Git, et screenshots si pertinent.

## Workflow obligatoire

1. Lire la tâche dans `ai/tasks/*.yaml`.
2. Reformuler brièvement le scope.
3. Vérifier `allowed_paths` avant toute modification.
4. Modifier le minimum de fichiers nécessaire.
5. Utiliser MCP Unity pour manipuler scènes, GameObjects, prefabs ou composants quand possible.
6. Ajouter ou mettre à jour les tests pertinents.
7. Lancer `ai/scripts/validate_unity_task.sh .`.
8. Corriger jusqu'à obtenir une validation verte ou expliquer précisément le blocage.
9. Résumer le diff, les tests et les risques restants.

## Règles Unity

- Ne pas éditer manuellement les fichiers `.unity`, `.prefab`, `.anim`, `.controller` si une action Unity/MCP/Editor script peut le faire.
- Ne pas faire de refactor large pendant une tâche gameplay ciblée.
- Ne pas déplacer ou renommer des assets sans raison explicite.
- Ne pas créer de dépendance réseau dans les tests.
- Garder les interactions mobile-first : tap, drag, feedback visuel simple.

## Règles C#

- Code simple, explicite, orienté composants Unity.
- Préférer des MonoBehaviours petits et testables.
- Séparer logique pure C# et glue Unity quand possible.
- Ajouter des guards pour les références sérialisées manquantes.
- Éviter les singletons globaux sauf convention existante du projet.

## Format de réponse final attendu

```text
Résumé:
- ...

Fichiers modifiés:
- ...

Validation:
- EditMode: pass/fail/not run
- PlayMode: pass/fail/not run
- Logs: ...

Risques / follow-up:
- ...
```
