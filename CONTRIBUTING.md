# Contributing to Vulcan

> [!IMPORTANT]
> **Vulcan is archived (2026-12-22).** This repository is read-only: issues and pull requests are no longer accepted, and the project receives no bug fixes, dependency updates, or security patches. With the December 2026 releases of OpenAI's GPT-Ada and Anthropic's Claude Opus 5.6, Robusr Guo (GitHub: [@Robusr](https://github.com/Robusr)) decided to let the project rest rather than keep pace with new frontier models. You are welcome to fork the project under the GPLv3; the sections below are kept as a reference for forks. See [ARCHIVE.md](ARCHIVE.md).

## Development setup

- Windows x64, .NET Framework 4.8, and Visual Studio 2022 for the client.
- Python 3.10+ and the dependencies in `server/requirements.txt` for the server.
- SolidWorks 2025 for the COM smoke tests; the unit tests do not need it.
- Build the client with MSBuild `Release|x64`, then run the client test runner and pytest.

```bat
msbuild client\Vulcan.SolidWorksClient\Vulcan.SolidWorksClient.sln /p:Configuration=Release /p:Platform=x64
client\tests\Vulcan.Client.Tests\bin\x64\Release\Vulcan.Client.Tests.exe
python -m pytest server\tests -q
```

## Adding a feature

1. Add the parameter schema to both `server/services/feature_validator.py` and `client/Vulcan.SolidWorksClient/Services/FeatureTreeValidator.cs`.
2. Implement the native SolidWorks call in the appropriate `SwModeler` partial.
3. Document the type in the three prompts and the JSON contract.
4. Add a `SwVerify` scenario and a deterministic demo tree when useful.
5. Update `CHANGELOG.md` and the relevant docs page.

## Documentation

- `README*.md` are landing pages; detailed guides live under `docs/en`, `docs/zh`, and `docs/fr`.
- Keep the three language versions structurally aligned. Add a docs entry in all three indexes when adding a page.
- Run `python scripts/check_docs.py` before opening a pull request.
- Keep media in `docs/assets`; document capture commands in `docs/*/media.md`.

## Pull requests

The archived repository does not accept pull requests. In a fork:

- Keep changes focused and include tests for behavior changes.
- Do not commit `.env`, API keys, logs, build artifacts, or local snapshots.
- Derived works must remain open source under GPLv3.
