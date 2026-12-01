# Référence API

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Accueil</a> · <a href="../en/api.md">English</a> · <a href="../zh-CN/api.md">简体中文</a></p>

Spécification lisible par machine : [openapi.yaml](https://github.com/Robusr/Vulcan/blob/main/docs/openapi.yaml).


## Endpoints

### `GET /health`

Contrôle de disponibilité sans authentification, utilisé par le bouton **测试连接** de l’add-in. Il renvoie le nom du modèle configuré et n’exige pas de jeton Bearer.

```json
{"status": "ok", "model": "gpt-oss-120b"}
```

### `POST /api/v1/generate`

Requête :

```json
{
  "prompt": "前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔"
}
```

| Champ | Type | Obligatoire | Remarques |
|---|---|---|---|
| `prompt` | string | oui | Demande en langage naturel ; au-delà de `MAX_PROMPT_LENGTH`, la requête est refusée |
| `language` | string | non | `zh`, `en` ou `fr` ; détecté depuis le prompt s’il est omis |
| `current_tree` | object | non | Active le mode révision. Arbre de fonctions valide courant ; le serveur renvoie un arbre complet révisé. Limité par `MAX_TREE_LENGTH` et validé selon les mêmes règles qu’une réponse du modèle. |
| `context` | object | non | Instantané du document en lecture seule : `document_type`, `document_name`, `units`, `body_count`, `feature_count`, `bbox_mm`, `features` et `selection`. Les clés inconnues sont ignorées ; limité par `MAX_CONTEXT_LENGTH`. |

Une requête de révision ajoute l’arbre courant et, éventuellement, le contexte du document :

```json
{
  "prompt": "把四个孔改成直径 12mm，离边 15mm",
  "current_tree": {
    "features": [
      {
        "feature_type": "extrude",
        "params": { "plane": "前视基准面", "shape": "rectangle", "length": 200, "width": 100, "depth": 20 }
      }
    ]
  },
  "context": {
    "document_type": "part",
    "units": "mm",
    "body_count": 1,
    "feature_count": 5,
    "bbox_mm": [0, 0, 0, 200, 100, 20],
    "features": [
      {
        "name": "Boss-Extrude1",
        "type": "Extrusion",
        "dimensions": [
          { "full_name": "D1@Sketch1@Part.Part", "name": "D1@Sketch1", "value_mm": 50 }
        ]
      }
    ],
    "selection": [{ "type": "face", "normal": [0, 0, 1], "radius_mm": 5 }]
  }
}
```

Succès — `200 OK` avec l’arbre de fonctions :

```json
{
  "model_name": "Mounting plate",
  "features": [
    {
      "feature_type": "extrude",
      "name": "Base",
      "params": {
        "plane": "前视基准面",
        "shape": "rectangle",
        "length": 200,
        "width": 100,
        "depth": 20
      }
    }
  ]
}
```

Les erreurs utilisent une petite enveloppe :

```json
{
  "message": "缺少必要字段: prompt",
  "status": "error"
}
```

| Statut | Condition |
|---|---|
| `400` | `prompt` absent, non textuel, trop long ou vide ; aucune enveloppe de fonctions valide ; paramètres de fonction invalides ; ou `current_tree` / `context` invalide ou trop volumineux |
| `401` | `VULCAN_API_TOKEN` est défini et le jeton Bearer est absent ou incorrect |
| `429` | La limite par IP est dépassée |
| `503` | Le fournisseur LLM est injoignable ou la requête a expiré |
| `500` | La réponse du LLM est illisible, ou une erreur serveur inconnue est survenue |

**En-têtes de clé personnelle (facultatifs).** L’add-in peut remplacer le fournisseur du serveur pour une requête donnée :

| En-tête | Rôle |
|---|---|
| `X-LLM-API-Key` | Clé du fournisseur, utilisée pour cette requête uniquement |
| `X-LLM-Base-URL` | URL de base compatible OpenAI ; ignorée si `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL=false` |
| `X-LLM-Model` | Nom du modèle |
| `X-LLM-Provider` | `openai` ou `anthropic` ; choisit la forme de requête. Retombe sur `LLM_PROVIDER` si absent. |

Les en-têtes absents retombent sur `QINIU_*` et `LLM_PROVIDER`. Les valeurs sont limitées en longueur, l’URL de base doit commencer par `http` ou `https`, et ni les clés ni les prompts ne sont écrits dans le journal du serveur.

### `POST /api/v1/generate/stream`

Même corps de requête et mêmes en-têtes que `/api/v1/generate`. La réponse est `text/event-stream` ; chaque événement est une ligne `data:` contenant un objet JSON.

| Événement | Charge utile |
|---|---|
| `delta` | `{"type":"delta","text":"..."}` pour chaque fragment du fournisseur |
| `status` | `{"type":"status","message":"...","attempt":1}` pendant que le serveur répare une sortie rejetée |
| `result` | `{"type":"result","data":{...},"meta":{"repair_attempts":0}}` avec l’arbre de fonctions validé |
| `error` | `{"type":"error","message":"...","status":400}` si la requête ou la sortie est invalide |

Le serveur accumule le texte, analyse le JSON et applique la même validation que l’endpoint non streamé. Une réponse non streamée signale les réparations via l’en-tête `X-Vulcan-Repair-Attempts`.

**Confidentialité.** Le contexte de document optionnel est envoyé au fournisseur de modèle configuré. Il contient le nom du document, les unités, la boîte englobante, les noms des fonctions de premier niveau et la géométrie des objets sélectionnés ; il ne contient jamais le contenu des fichiers.

**Sécurité.** Le serveur prend en charge un jeton Bearer optionnel et une limitation par IP. Il ne termine pas TLS et n’a pas de comptes utilisateurs. Gardez `HOST=127.0.0.1` ou placez-le derrière un proxy inverse TLS, définissez `VULCAN_API_TOKEN`, et n’activez jamais le mode debug Flask en production.
