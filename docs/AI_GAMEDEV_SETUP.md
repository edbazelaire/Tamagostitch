# Setup AI pour développement Unity 2D mobile

Ce guide installe une boucle locale simple : planifier une tâche, lancer un agent de code, manipuler Unity via MCP, compiler/tester, puis faire vérifier le résultat.

## 0. Pré-requis

Installe :

- Unity 6 ou version du projet déjà validée.
- Git.
- Node.js 18+.
- Python 3.10+.
- Claude Code, si tu veux utiliser Claude comme agent local.
- Codex CLI, si tu veux utiliser OpenAI Codex comme agent local.

Crée une branche de travail avant tout test :

```bash
git checkout -b ai/setup-orchestration
```

## 1. Copier ce pack

Depuis ce dossier, copie les fichiers à la racine du projet Unity :

```bash
cp -R AGENTS.md CLAUDE.md ai docs unity-templates .github .mcp.json.example .codex /path/to/UnityProject/
```

Tu peux ensuite copier les templates Unity optionnels :

```bash
cp -R unity-templates/Assets/Editor/AiTools Assets/Editor/
cp -R unity-templates/Assets/Tests Assets/
```

Si ton projet n'a pas encore `Assets/Editor`, crée-le.

## 2. Installer MCP Unity

Dans Unity :

1. `Window > Package Manager`.
2. Bouton `+`.
3. `Add package from git URL...`.
4. Entre :

```text
https://github.com/CoderGamester/mcp-unity.git
```

5. Ouvre `Tools > MCP Unity > Server Window`.
6. Clique `Start Server`.

Le package MCP Unity indique qu'il nécessite Unity 6+, Node.js 18+ et npm 9+ pour le serveur. Il expose des tools utiles comme `update_gameobject`, `update_component`, `create_prefab`, `run_tests`, `get_console_logs`, `get_scene_info`, `save_scene`, etc.

## 3. Configurer Claude Code

Claude Code lit les instructions projet dans `./CLAUDE.md` ou `./.claude/CLAUDE.md`.

Option recommandée : garde `CLAUDE.md` à la racine du repo.

Pour MCP, copie `.mcp.json.example` vers `.mcp.json` :

```bash
cp .mcp.json.example .mcp.json
```

Puis remplace :

```text
ABSOLUTE/PATH/TO/mcp-unity/Server~/build/index.js
```

par le chemin exact affiché par `Tools > MCP Unity > Server Window`.

Claude Code peut aussi ajouter un serveur MCP en ligne de commande :

```bash
claude mcp add mcp-unity --scope project -- node ABSOLUTE/PATH/TO/mcp-unity/Server~/build/index.js
claude mcp list
```

## 4. Configurer Codex CLI

Copie le template :

```bash
mkdir -p ~/.codex
cp .codex/config.toml.example ~/.codex/config.toml
```

Puis remplace le chemin `ABSOLUTE/PATH/TO/...`.

Test :

```bash
codex mcp list
```

## 5. Créer une première tâche

Copie le template :

```bash
mkdir -p ai/tasks/test-mcp
cp ai/tasks/task-group-template.yaml ai/tasks/test-mcp/TASK_GROUP.yaml
cp ai/tasks/task-template.yaml ai/tasks/test-mcp/CODE-TEST_MCP-001.yaml
```

Remplis :

- `id`, `group`, `type`, `index`
- `title`
- `summary`
- `goal`
- `allowed_paths`
- `acceptance_criteria`
- `validation.commands`

Puis donne cette tâche à l'agent en utilisant le prompt :

```bash
python ai/scripts/update_task_tracking.py
cat ai/prompts/code-agent.md ai/tasks/test-mcp/CODE-TEST_MCP-001.yaml
```

## 6. Valider localement

Définis le chemin Unity si le script ne le trouve pas :

```bash
export UNITY_EXE="/Applications/Unity/Hub/Editor/6000.0.60f1/Unity.app/Contents/MacOS/Unity"
```

Puis lance :

```bash
chmod +x ai/scripts/validate_unity_task.sh
ai/scripts/validate_unity_task.sh . ai/tasks/test-mcp/CODE-TEST_MCP-001.yaml
```

Si Unity est deja ouvert, lance les tests via Unity MCP / l'editeur ouvert,
enregistre l'evidence avec `ai/scripts/record_open_editor_validation.py`, puis
relance le validateur. Le script detecte `Temp/UnityLockfile` pour eviter de
demarrer une seconde instance Unity sur le meme projet.

Le script produit :

```text
artifacts/ai-validation/EditMode-results.xml
artifacts/ai-validation/PlayMode-results.xml
artifacts/ai-validation/unity-editmode.log
artifacts/ai-validation/unity-playmode.log
artifacts/ai-validation/summary.md
```

## 7. Revue IA

Quand l'agent a terminé :

```bash
git diff --stat
git diff > artifacts/ai-validation/diff.patch
```

Puis fournis à un reviewer IA :

```bash
cat ai/prompts/reviewer.md artifacts/ai-validation/summary.md artifacts/ai-validation/diff.patch
```

Le reviewer doit répondre `PASS`, `FAIL` ou `NEEDS_HUMAN_REVIEW`.

## 8. Règles importantes

- Un agent ne modifie pas plusieurs grandes scènes en parallèle.
- Une tâche = une branche ou un worktree.
- Tout changement de prefab/scène doit être sauvegardé par Unity, pas modifié à la main si possible.
- Les assets générés doivent inclure un fichier de métadonnées : prompt, seed, modèle, source, licence.
- Aucun agent ne doit ignorer un test rouge.
