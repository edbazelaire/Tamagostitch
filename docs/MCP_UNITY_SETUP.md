# Setup MCP Unity

## Pourquoi MCP

MCP sert de couche d'outillage entre l'agent IA et Unity. Au lieu de demander à l'agent de modifier des `.unity` ou `.prefab` YAML à la main, on lui donne des tools contrôlés : créer un GameObject, ajouter un composant, sauvegarder une scène, lancer les tests, lire les logs.

## Package recommandé pour commencer

Utilise `CoderGamester/mcp-unity` pour le MVP, car il expose déjà beaucoup d'actions utiles pour Unity Editor :

- `update_gameobject`
- `update_component`
- `create_prefab`
- `add_asset_to_scene`
- `run_tests`
- `get_console_logs`
- `get_scene_info`
- `save_scene`
- `create_scene`
- `load_scene`
- `delete_gameobject`
- `batch_execute`

## Installation Unity

Dans Unity :

```text
Window > Package Manager > + > Add package from git URL...
https://github.com/CoderGamester/mcp-unity.git
```

Puis :

```text
Tools > MCP Unity > Server Window > Start Server
```

## Configuration Claude Code

Créer `.mcp.json` à la racine :

```json
{
  "mcpServers": {
    "mcp-unity": {
      "command": "node",
      "args": [
        "ABSOLUTE/PATH/TO/mcp-unity/Server~/build/index.js"
      ]
    }
  }
}
```

Claude Code demande une validation avant d'utiliser des serveurs MCP définis au niveau projet. C'est normal.

## Configuration Codex CLI

Dans `~/.codex/config.toml` :

```toml
[mcp_servers.mcp-unity]
command = "node"
args = ["ABSOLUTE/PATH/TO/mcp-unity/Server~/build/index.js"]
```

## Sécurité

- Garde le serveur sur localhost.
- N'active pas les connexions distantes sauf besoin clair.
- N'ajoute que les MCP nécessaires à la tâche courante.
- Évite d'exposer des tokens dans `.mcp.json`; utilise des variables d'environnement.
- Préfère des tools Unity explicites plutôt qu'un shell libre quand l'agent manipule la scène.
