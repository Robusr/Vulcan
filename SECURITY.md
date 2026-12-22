# Security Policy

> [!IMPORTANT]
> **Vulcan is archived (2026-12-22).** The project is no longer maintained and will not receive security fixes or dependency updates; with the December 2026 releases of OpenAI's GPT-Ada and Anthropic's Claude Opus 5.6, Robusr Guo (GitHub: [@Robusr](https://github.com/Robusr)) decided to let the project rest rather than keep pace with new frontier models. The guidance below is kept for operators of existing deployments and for forks; run the code at your own risk.

## Reporting a vulnerability

Vulcan is archived, so a report will not result in a patch. Do not open a public issue for security problems. If GitHub's private vulnerability reporting is still available for this repository you may use it to notify Robusr, but this is best-effort only. If you keep running a deployment, review the secrets and deployment guidance below and maintain your own fork.

## Secrets

- Never commit `.env` files, API keys, logs, or model responses.
- The repository previously tracked `.env` files in the root, `client/`, `rebuild/server/`, and the archived beta track, plus a server log. They have been removed from the tracked tree. Treat any key that appeared in git history as compromised: revoke it at the provider first, then purge history with `scripts/purge_secrets.sh`, force-push, and audit provider usage.
- The server logs prompt lengths instead of prompt bodies at INFO level. Set `LOG_LEVEL=DEBUG` only for local debugging.
- Bring-your-own-key settings live in `%APPDATA%\Vulcan\settings.json`. `ServerToken` and `LlmApiKey` are encrypted with Windows DPAPI under the current Windows user, so the file must not be copied between machines or accounts and must never be committed. The key is forwarded to the configured Vulcan server as `X-LLM-API-Key` for a single request and is not logged by the server.
- Local run history is written to `%APPDATA%\Vulcan\history.json` in plain text. It contains prompts, feature trees, and run metrics, never API keys, but treat it like the prompts it contains and clear it from the history window on shared machines.
- Runtime snapshots are BMP images of the current model view under `%APPDATA%\Vulcan\snapshots`, capped at 50 files. They contain no keys, but they do show the model; review them before sharing a workstation profile.
- Document context (document name, units, bounding box, top-level feature names, and selected-object geometry) is forwarded to the configured model provider with generate and revision requests. It never contains file contents, but review the provider's data policy before using Vulcan on confidential models.
- `insert_component` accepts only `.sldprt` and `.sldasm` paths from the model, but it runs with the signed-in Windows user's file permissions. Review assembly requests before executing them on a shared workstation.
- Set `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL=false` on a shared server to prevent clients from redirecting prompts and keys to an arbitrary provider endpoint.

## Deployment

- Set `VULCAN_API_TOKEN` and require `Authorization: Bearer <token>` on the server.
- Keep `HOST=127.0.0.1` unless a trusted reverse proxy terminates TLS in front of the service.
- Do not enable Flask debug mode in production. The Docker image runs gunicorn with `FLASK_ENV=production`.
- Per-IP rate limiting is in-memory and per worker, with a bounded key table. Use a shared store such as Redis when running multiple workers or replicas.
- Set `VULCAN_TRUST_PROXY=true` only when exactly one trusted reverse proxy terminates TLS in front of the service; the header is otherwise client-controlled.

## Related documentation

See [docs/en/configuration.md](docs/en/configuration.md) and [docs/en/architecture.md](docs/en/architecture.md) for deployment guidance, and [server/.env.example](server/.env.example) for the full environment template.
