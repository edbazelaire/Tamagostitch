# Checklist premier run

## Une seule fois

- [ ] Node.js 18+ installé : `node --version`.
- [ ] Unity ouvre le projet sans erreur.
- [ ] Package `mcp-unity` ajouté via Package Manager.
- [ ] `Tools > MCP Unity > Server Window > Start Server` fonctionne.
- [ ] `.mcp.json` créé depuis `.mcp.json.example`.
- [ ] `~/.codex/config.toml` créé si tu utilises Codex.
- [ ] `CLAUDE.md` et `AGENTS.md` sont à la racine.
- [ ] `ai/scripts/validate_unity_task.sh .` fonctionne.

## Pour chaque tâche

- [ ] Créer une branche.
- [ ] Créer ou choisir un YAML dans `ai/tasks/`.
- [ ] Lancer un seul agent code.
- [ ] Vérifier le diff.
- [ ] Lancer validation Unity.
- [ ] Faire une revue IA séparée.
- [ ] Commit seulement si les preuves sont correctes.
