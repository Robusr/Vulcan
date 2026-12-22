# Vulcan — archived repository

> **Author:** Robusr Guo ([@Robusr](https://github.com/Robusr)) · **Status:** archived (read-only) on **2026-12-22** · **Final version:** 1.4.0 (`v1.4.0`) · **License:** GPLv3

This page explains what archiving means for Vulcan, what remains available, and how to keep using or forking the project.

- [English](#english)
- [简体中文](#简体中文)
- [Français](#français)

---

## English

### What archiving means

- The repository is **read-only**. No new commits, issues, pull requests, or releases will be accepted, and Robusr no longer provides support.
- There will be **no further bug fixes, dependency updates, or security patches**. Version 1.4.0 is the final release.
- Everything already published stays available: the full git history and tags, the source in `client/` and `server/`, the [documentation site](https://robusr.github.io/Vulcan/), the guides under [`docs/en/`](docs/en/index.md), [`docs/zh/`](docs/zh/index.md), and [`docs/fr/`](docs/fr/index.md), [CHANGELOG.md](CHANGELOG.md), and any GitHub Releases.
- The archived [`archive/beta/`](archive/beta) track stays as unmaintained design history, as before.

### Why it is archived

Vulcan was built as a bridge between a language model and SolidWorks: a hand-written prompt contract, a strict validator, and a native COM modeler that turn a plain engineering request into parametric features. It was a product of its time, designed around the expectation that a model needs a bespoke, versioned JSON contract and a large deterministic feature mapper before it can reach CAD.

In December 2026, OpenAI released GPT-Ada and Anthropic released Claude Opus 5.6. With these models, the frontier moved into a new phase, and maintaining this hand-built bridge no longer felt like the best use of effort. Rather than compete with that momentum, Robusr chose to let the project rest at its last complete release, 1.4.0, and to archive it with thanks to everyone who used, tested, and followed Vulcan.

### The final state

- [CHANGELOG.md](CHANGELOG.md) records what shipped in 1.4.0, the final release.
- The roadmap is frozen. Every planned item was implemented except **assembly mates, sheet metal edge flanges, and weldments**, which were never implemented and are not planned.
- The known limits of the final release are listed in [docs/en/limitations.md](docs/en/limitations.md). They are final.

### Running an existing deployment

The guides remain valid for 1.4.0:

- [Getting started](docs/en/getting-started.md) and [Configuration](docs/en/configuration.md) cover installation and server settings.
- [Troubleshooting](docs/en/troubleshooting.md) covers common failures.
- [SECURITY.md](SECURITY.md) remains the reference for secrets handling and deployment hardening. Because no security patches will be published, keep the server on `127.0.0.1` or behind a trusted TLS reverse proxy, set `VULCAN_API_TOKEN`, set `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL=false` on shared servers, and audit the Python and .NET dependencies yourself (`pip-audit -r server/requirements.txt`).
- Rotate any provider key that ever appeared in this repository's git history; treat it as compromised.

### Forking

- Vulcan is distributed under GPLv3. You may clone, fork, and continue the work, provided derivative works also stay open source under GPLv3 and keep the copyright and license notices. See [LICENSE](LICENSE).
- The git history, tags, and CI workflows under `.github/workflows/` come with the fork. Point `site_url`, `repo_url`, and `repo_name` in `mkdocs.yml` at your own repository before publishing your fork's docs.
- [CONTRIBUTING.md](CONTRIBUTING.md) keeps the development, test, documentation, and release conventions as a reference for forks.

### Documentation map

| Document | Purpose |
|---|---|
| [README.md](README.md) · [README.zh-CN.md](README.zh-CN.md) · [README.fr.md](README.fr.md) | Trilingual landing pages |
| [docs/en/index.md](docs/en/index.md) · [docs/zh/index.md](docs/zh/index.md) · [docs/fr/index.md](docs/fr/index.md) | Guides: getting started, architecture, contract, configuration, API, development, troubleshooting, limitations, media, release, upgrade |
| [CHANGELOG.md](CHANGELOG.md) | Release history, ending at 1.4.0 |
| [SECURITY.md](SECURITY.md) | Secrets handling and deployment hardening |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Development, test, documentation, and release conventions |
| [archive/README.md](archive/README.md) | The original proof of concept, kept for design history |

---

## 简体中文

### 归档意味着什么

- 本仓库处于**只读状态**：不再接受新的提交、Issue、Pull Request 或 Release，Robusr 也不再提供支持。
- 不再提供**任何缺陷修复、依赖更新或安全补丁**。1.4.0 是最终版本。
- 已发布的内容继续可用：完整的 git 历史与 tag、`client/` 与 `server/` 源码、[文档站](https://robusr.github.io/Vulcan/)、[`docs/zh/`](docs/zh/index.md) 等三语指南、[CHANGELOG.md](CHANGELOG.md)，以及已有的 GitHub Releases。
- [`archive/beta/`](archive/beta) 仍作为不维护的设计历史保留。

### 归档原因

Vulcan 的定位是语言模型与 SolidWorks 之间的一座桥：手写的提示词契约、严格的校验器，以及一套原生 COM 建模器，把一句自然的工程需求转换成参数化特征。它是那个阶段的产物——设计时默认的前提是：模型需要一份专门定制、带版本号的 JSON 契约，再加上一个体量可观的确定性特征映射器，才能真正触及 CAD。

2026 年 12 月，OpenAI 发布 GPT-Ada，Anthropic 发布 Claude Opus 5.6。随着这些模型的到来，前沿的水平进入了新的阶段，继续维护这座手工搭建的桥，已不再是最好的投入方式。与其去追逐这样的势头，Robusr 选择让项目停留在最后一个完整版本 1.4.0，并就此归档，同时向每一位使用、测试和关注过 Vulcan 的人致谢。

### 最终状态

- 1.4.0 的发布内容记录在 [CHANGELOG.md](CHANGELOG.md)。
- 路线图冻结。除**装配配合、钣金边线法兰与焊件**外，其余计划项均已实现；该三项从未实现，也不再计划。
- 最终版本的已知限制见 [docs/zh/limitations.md](docs/zh/limitations.md)，该范围不再变化。

### 继续运行现有部署

1.4.0 对应的指南仍然有效：

- [上手与安装](docs/zh/getting-started.md)与[配置说明](docs/zh/configuration.md)说明安装与服务端配置。
- [故障排除](docs/zh/troubleshooting.md)列出常见故障与修复。
- [SECURITY.md](SECURITY.md)仍是密钥处理与部署加固的参考。由于不再发布安全补丁，请把服务端保持在本机 `127.0.0.1` 或受信任的 TLS 反向代理之后，设置 `VULCAN_API_TOKEN`，在共享服务器上设置 `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL=false`，并自行审计 Python 与 .NET 依赖（`pip-audit -r server/requirements.txt`）。
- 任何曾出现在本仓库 git 历史中的提供商密钥都应视为已泄露，请立即轮换。

### Fork

- Vulcan 以 GPLv3 分发。你可以克隆、Fork 并继续开发，但衍生作品必须同样以 GPLv3 开源，并保留版权与许可证声明。详见 [LICENSE](LICENSE)。
- Fork 会带走 git 历史、tag 与 `.github/workflows/` 下的 CI 工作流。发布自己 Fork 的文档前，请先把 `mkdocs.yml` 中的 `site_url`、`repo_url` 与 `repo_name` 改为你自己的仓库。
- [CONTRIBUTING.md](CONTRIBUTING.md) 保留了开发、测试、文档与发布约定，供 Fork 后参考。

### 文档索引

| 文档 | 用途 |
|---|---|
| [README.md](README.md) · [README.zh-CN.md](README.zh-CN.md) · [README.fr.md](README.fr.md) | 三语落地页 |
| [docs/zh/index.md](docs/zh/index.md)（另有[英文](docs/en/index.md)、[法文](docs/fr/index.md)） | 指南：上手与安装、架构与设计、JSON 契约、配置、API、开发、故障排除、已知限制、演示与媒体、发布检查清单、升级指南 |
| [CHANGELOG.md](CHANGELOG.md) | 版本历史，止于 1.4.0 |
| [SECURITY.md](SECURITY.md) | 密钥处理与部署加固 |
| [CONTRIBUTING.md](CONTRIBUTING.md) | 开发、测试、文档与发布约定 |
| [archive/README.md](archive/README.md) | 最初的验证原型，作为设计历史保留 |

---

## Français

### Ce que signifie l’archivage

- Le dépôt est **en lecture seule** : aucun nouveau commit, aucune issue, aucune pull request et aucune release ne sera accepté, et Robusr ne fournit plus de support.
- Il n’y aura **aucune correction de bogue, mise à jour des dépendances ni correctif de sécurité**. La version 1.4.0 est la version finale.
- Tout ce qui a été publié reste disponible : l’historique git complet et les tags, les sources dans `client/` et `server/`, le [site de documentation](https://robusr.github.io/Vulcan/), les guides sous [`docs/fr/`](docs/fr/index.md) (et en anglais et en chinois), [CHANGELOG.md](CHANGELOG.md) et les GitHub Releases existantes.
- La piste archivée [`archive/beta/`](archive/beta) reste une trace de conception non maintenue, comme auparavant.

### Pourquoi le projet est archivé

Vulcan a été conçu comme un pont entre un modèle de langage et SolidWorks : un contrat de prompt écrit à la main, un validateur strict et un modeleur COM natif qui transforment une demande d’ingénierie en fonctions paramétriques. C’était un projet de son époque, pensé à un moment où l’on s’attendait à ce qu’un modèle ait besoin d’un contrat JSON sur mesure et versionné, ainsi que d’un vaste mappeur déterministe de fonctions, pour atteindre la CAO.

En décembre 2026, OpenAI a publié GPT-Ada et Anthropic a publié Claude Opus 5.6. Avec ces modèles, l’état de l’art a franchi une nouvelle étape, et entretenir ce pont construit à la main n’a plus paru le meilleur usage de l’effort. Plutôt que de rivaliser avec cette dynamique, Robusr a choisi de laisser le projet reposer à sa dernière version complète, la 1.4.0, et de l’archiver avec ses remerciements à toutes celles et ceux qui ont utilisé, testé et suivi Vulcan.

### L’état final

- [CHANGELOG.md](CHANGELOG.md) décrit ce qui a été livré dans la version 1.4.0, la version finale.
- La feuille de route est figée. Tous les éléments prévus ont été implémentés sauf **les contraintes d’assemblage, les plis de bord de tôlerie et les constructions soudées**, qui ne l’ont jamais été et ne sont plus prévus.
- Les limites connues de la version finale figurent dans [docs/fr/limitations.md](docs/fr/limitations.md). Elles sont définitives.

### Faire tourner un déploiement existant

Les guides restent valables pour la 1.4.0 :

- [Prise en main](docs/fr/getting-started.md) et [Configuration](docs/fr/configuration.md) couvrent l’installation et les réglages serveur.
- [Dépannage](docs/fr/troubleshooting.md) traite des échecs courants.
- [SECURITY.md](SECURITY.md) reste la référence pour les secrets et le durcissement du déploiement. Aucun correctif de sécurité n’étant publié, gardez le serveur sur `127.0.0.1` ou derrière un reverse proxy TLS de confiance, définissez `VULCAN_API_TOKEN`, définissez `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL=false` sur les serveurs partagés et auditez vous-même les dépendances Python et .NET (`pip-audit -r server/requirements.txt`).
- Révoquez toute clé de fournisseur ayant déjà figuré dans l’historique git de ce dépôt ; considérez-la comme compromise.

### Forker

- Vulcan est distribué sous GPLv3. Vous pouvez cloner, forker et poursuivre le travail, à condition que les œuvres dérivées restent open source sous GPLv3 et conservent les mentions de copyright et de licence. Voir [LICENSE](LICENSE).
- L’historique git, les tags et les workflows CI sous `.github/workflows/` accompagnent le fork. Adaptez `site_url`, `repo_url` et `repo_name` dans `mkdocs.yml` à votre dépôt avant de publier la documentation de votre fork.
- [CONTRIBUTING.md](CONTRIBUTING.md) conserve les conventions de développement, de test, de documentation et de publication comme référence pour les forks.

### Plan de la documentation

| Document | Rôle |
|---|---|
| [README.md](README.md) · [README.zh-CN.md](README.zh-CN.md) · [README.fr.md](README.fr.md) | Pages d’accueil trilingues |
| [docs/fr/index.md](docs/fr/index.md) (aussi en [anglais](docs/en/index.md) et [chinois](docs/zh/index.md)) | Guides : prise en main, architecture, contrat, configuration, API, développement, dépannage, limites, médias, publication, mise à niveau |
| [CHANGELOG.md](CHANGELOG.md) | Historique des versions, jusqu’à la 1.4.0 |
| [SECURITY.md](SECURITY.md) | Gestion des secrets et durcissement du déploiement |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Conventions de développement, de test, de documentation et de publication |
| [archive/README.md](archive/README.md) | La première preuve de concept, conservée comme trace de conception |
