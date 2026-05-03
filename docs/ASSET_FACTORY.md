# Asset Factory IA pour Unity 2D

## Objectif

Générer des assets à la volée sans polluer le projet ni perdre la traçabilité.

## Structure recommandée

```text
Assets/Generated/
├── Backgrounds/
├── Props/
├── UI/
├── Characters/
└── _metadata/
```

Chaque génération doit produire :

```text
asset.png
asset.meta généré par Unity
asset.asset.json
```

Exemple `asset.asset.json` :

```json
{
  "id": "kitchen-cupboard-door-closed-v001",
  "prompt": "cartoon 2D mobile game cupboard door, pink and white style, no background",
  "negative_prompt": "text, watermark, photorealistic",
  "model": "gpt-image-2 or scenario or comfyui workflow name",
  "seed": 12345,
  "size": "1024x1024",
  "created_for_task": "ASSET-KITCHEN_GAME-042",
  "license_notes": "internal generated asset; verify commercial usage before release"
}
```

## Import Unity recommandé

Pour sprites 2D :

- Texture Type: Sprite
- Sprite Mode: Single ou Multiple
- Pixels Per Unit: défini par convention projet
- Compression: selon cible mobile
- Filter Mode: Point ou Bilinear selon style

## Règle

L'agent peut générer des propositions, mais un humain valide le style tant que la direction artistique n'est pas parfaitement codifiée.
