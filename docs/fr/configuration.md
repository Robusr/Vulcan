# Configuration

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Accueil</a> · <a href="../en/configuration.md">English</a> · <a href="../zh-CN/configuration.md">简体中文</a></p>


## Réglages

### Environnement serveur

```env
QINIU_API_KEY="sk-xxxxxxxxxxxxxxxx"
QINIU_BASE_URL="https://api.openai.com/v1"
QINIU_MODEL="gpt-4o-mini"
LLM_PROVIDER="openai"

HOST="127.0.0.1"
PORT="5000"
FLASK_ENV="production"
VULCAN_API_TOKEN=""
VULCAN_RATE_LIMIT_PER_MINUTE="60"
VULCAN_RATE_LIMIT_MAX_KEYS="10000"
VULCAN_TRUST_PROXY="false"
VULCAN_ALLOW_CUSTOM_LLM_BASE_URL="true"
MAX_PROMPT_LENGTH="4000"
MAX_TREE_LENGTH="32768"
MAX_CONTEXT_LENGTH="16384"
MAX_REPAIR_ATTEMPTS="1"
LLM_TIMEOUT="30"
LOG_LEVEL="INFO"
LOG_FILE="vulcan_server.log"
```

Les noms `QINIU_*` sont historiques : le premier déploiement utilisait Qiniu Cloud. Ils n’ont de sens que pour `config.py` ; `LLM_PROVIDER` choisit la famille de fournisseur.

| Variable | Valeur par défaut | Rôle |
|---|---|---|
| `QINIU_API_KEY` | aucune | Clé API du fournisseur |
| `QINIU_BASE_URL` | aucune | URL de base compatible OpenAI |
| `QINIU_MODEL` | `gpt-oss-120b` | Nom du modèle |
| `LLM_PROVIDER` | `openai` | Famille de fournisseur : `openai` (chat completions) ou `anthropic` (Messages API) |
| `HOST` | `127.0.0.1` | Adresse d’écoute ; n’utilisez `0.0.0.0` que derrière un proxy inverse de confiance |
| `PORT` | `5000` | Port du serveur |
| `FLASK_ENV` | `production` | Définissez `development` pour activer le mode debug Flask |
| `VULCAN_API_TOKEN` | aucune | Jeton Bearer optionnel exigé des clients |
| `VULCAN_RATE_LIMIT_PER_MINUTE` | `60` | Limite par IP pour l’endpoint de génération ; `0` la désactive |
| `VULCAN_RATE_LIMIT_MAX_KEYS` | `10000` | Nombre maximal de clés suivies ; les plus anciennes sont évincées |
| `VULCAN_TRUST_PROXY` | `false` | Fait confiance à un saut de proxy pour `X-Forwarded-For` et `X-Forwarded-Proto` |
| `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL` | `true` | Autorise la surcharge `X-LLM-Base-URL` par requête ; passez à `false` sur un serveur partagé |
| `MAX_LLM_API_KEY_LENGTH` | `512` | Longueur maximale acceptée pour une clé BYOK |
| `MAX_LLM_BASE_URL_LENGTH` | `512` | Longueur maximale acceptée pour une URL de base personnalisée |
| `MAX_PROMPT_LENGTH` | `4000` | Longueur maximale du prompt en caractères |
| `MAX_TREE_LENGTH` | `32768` | Nombre maximal de caractères pour `current_tree` en mode révision |
| `MAX_CONTEXT_LENGTH` | `16384` | Nombre maximal de caractères pour le `context` du document |
| `MAX_REPAIR_ATTEMPTS` | `1` | Nombre de nouvelles tentatives pour une sortie rejetée ; `0` désactive l’auto-réparation |
| `LLM_TIMEOUT` | `30` | Délai d’expiration de l’appel au fournisseur en secondes |
| `LOG_LEVEL` | `INFO` | Niveau de journalisation ; les prompts ne sont journalisés qu’en longueur à INFO |
| `LOG_FILE` | `vulcan_server.log` | Fichier de journal avec rotation |

### Exemples de fournisseurs

| Fournisseur | `QINIU_BASE_URL` | Exemple de modèle |
|---|---|---|
| OpenAI | `https://api.openai.com/v1` | `gpt-4o-mini` |
| DeepSeek | `https://api.deepseek.com/v1` | `deepseek-chat` |
| Qwen (mode compatible DashScope) | `https://dashscope.aliyuncs.com/compatible-mode/v1` | `qwen-plus` |
| Ollama | `http://localhost:11434/v1` | un modèle servi localement |
| vLLM | `http://localhost:8000/v1` | votre modèle servi |
| Anthropic | `https://api.anthropic.com/v1` avec le fournisseur `anthropic` | `claude-opus-5-5` |

Utilisez un modèle fort en suivi d’instructions et fiable en sortie JSON. Les modèles faibles produisent les échecs classiques : balises Markdown, prose avant le JSON ou coordonnées qui se chevauchent.

### Réglages du client

L’add-in se configure dans sa propre boîte de dialogue : cliquez sur **设置** dans le volet ou dans l’onglet Vulcan AI.

| Champ | Rôle |
|---|---|
| URL du serveur | Le serveur Vulcan, par exemple `https://vulcan.example.com` |
| Jeton du serveur | Correspond à `VULCAN_API_TOKEN` lorsque le serveur exige un jeton Bearer |
| Clé API LLM | Votre propre clé de fournisseur ; laissez vide pour utiliser celle du serveur |
| URL de base LLM | URL de base compatible OpenAI de votre fournisseur |
| Fournisseur | `openai` ou `anthropic` ; détermine le format de requête envoyé au fournisseur |
| Modèle | Nom du modèle, par exemple `gpt-4o-mini` |

La boîte de dialogue propose aussi **测试连接** (test de santé), **打开日志目录** (ouvrir le dossier des journaux), **取消** (annuler) et **保存** (enregistrer). Les réglages sont écrits dans `%APPDATA%\Vulcan\settings.json` ; `ServerToken` et `LlmApiKey` sont chiffrés par Windows DPAPI pour l’utilisateur courant, donc le fichier n’est pas portable d’une machine ou d’un compte à l’autre et ne doit jamais être versionné.

L’ordre de résolution de l’URL du serveur est : argument explicite du constructeur → boîte de dialogue → `VULCAN_SERVER_URL` → `http://127.0.0.1:5000`. Le jeton suit le même ordre. Les remplacements LLM sont envoyés au serveur via les en-têtes `X-LLM-API-Key`, `X-LLM-Base-URL`, `X-LLM-Model` et `X-LLM-Provider` ; les champs vides sont omis et le serveur retombe sur sa configuration `QINIU_*` et `LLM_PROVIDER`.

Les variables d’environnement restent utiles pour les déploiements scriptés ou partagés :

```bat
setx VULCAN_SERVER_URL "https://vulcan.example.com"
setx VULCAN_API_TOKEN "your-shared-token"
```

Les hôtes non locaux doivent utiliser HTTPS, sauf si `VULCAN_ALLOW_INSECURE=true` est défini pour un réseau local de confiance.

### Réglages

- `temperature 0.05`, `top_p 0.95`, `max_tokens 2048` dans [`providers.py`](https://github.com/Robusr/Vulcan/blob/main/server/services/providers.py) contrôlent l’appel au modèle.
- `MAX_REPAIR_ATTEMPTS = 1` dans [`config.py`](https://github.com/Robusr/Vulcan/blob/main/server/config.py) contrôle le nombre de renvois d’une sortie rejetée. `0` désactive l’auto-réparation.
- `LLM_TIMEOUT = 30` dans [`config.py`](https://github.com/Robusr/Vulcan/blob/main/server/config.py) contrôle le délai côté serveur.
- `ApiClient` utilise un délai client de 120 secondes pour laisser le serveur attendre une réponse lente du modèle et une tentative de réparation. Gardez-le au-dessus de `(MAX_REPAIR_ATTEMPTS + 1) * LLM_TIMEOUT`.
