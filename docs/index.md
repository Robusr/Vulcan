# Vulcan

<p align="center">
  <img src="assets/banner.svg" alt="Vulcan: natural language in, parametric geometry out" width="100%">
</p>

<p align="center">
  <strong>Natural language in. Parametric SolidWorks geometry out.</strong><br>
  An AI add-in that turns a plain engineering request into editable SolidWorks features.
</p>

<p align="center">
  <a href="en/index.md"><strong>English</strong></a> ·
  <a href="zh-CN/index.md">简体中文</a> ·
  <a href="fr/index.md">Français</a>
</p>

## Start here

<div class="grid cards" markdown>

- :material-rocket-launch: **Getting started**

    Install the add-in, start the server, and build the first model.

    [English](en/getting-started.md) · [简体中文](zh-CN/getting-started.md) · [Français](fr/getting-started.md)

- :material-file-code: **JSON contract**

    The typed envelope, feature schema, configurations, coordinates, and units.

    [English](en/contract.md) · [简体中文](zh-CN/contract.md) · [Français](fr/contract.md)

- :material-api: **API reference**

    REST generation, SSE streaming, request fields, and provider behavior.

    [English](en/api.md) · [简体中文](zh-CN/api.md) · [Français](fr/api.md)

- :material-shield-check: **Release and limits**

    What is implemented today, known limits, upgrade steps, and the release checklist.

    [Limitations](en/limitations.md) · [Upgrade](en/upgrade.md) · [Release](en/release.md)

</div>

## See it work

<p align="center">
  <img src="assets/ui-workflow.gif" alt="Real Vulcan add-in workflow in SolidWorks 2025" width="80%">
</p>

<p align="center">
  <sub>The real add-in in SolidWorks 2025: example prompt, streaming JSON, editable preview, native model, result snapshot, and status window.</sub>
</p>

<p align="center">
  <img src="assets/feature-basic.gif" alt="Core SolidWorks modeling captured from the verification harness" width="80%">
</p>

<p align="center">
  <sub>Core modeling, captured from real SolidWorks 2025 runs: cylinders, plates, holes, patterns, revolves, sweeps, and more.</sub>
</p>

## Documentation

| Language | Guides |
|---|---|
| English | [Documentation index](en/index.md) · [Architecture](en/architecture.md) · [Development](en/development.md) · [Troubleshooting](en/troubleshooting.md) |
| 简体中文 | [文档索引](zh-CN/index.md) · [架构](zh-CN/architecture.md) · [开发](zh-CN/development.md) · [故障排除](zh-CN/troubleshooting.md) |
| Français | [Index](fr/index.md) · [Architecture](fr/architecture.md) · [Développement](fr/development.md) · [Dépannage](fr/troubleshooting.md) |

## Project

- [Source code](https://github.com/Robusr/Vulcan)
- [Latest release](https://github.com/Robusr/Vulcan/releases)
- [Security policy](https://github.com/Robusr/Vulcan/blob/main/SECURITY.md)
- [Contributing](https://github.com/Robusr/Vulcan/blob/main/CONTRIBUTING.md)

Vulcan is GPLv3. The server is portable; the add-in and COM execution require Windows x64, .NET Framework 4.8, and SolidWorks 2025.
