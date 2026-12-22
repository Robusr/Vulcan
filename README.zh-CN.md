> [!IMPORTANT]
> **Vulcan 已归档。** 自 2026-12-22 起，本仓库为只读状态，不再维护：不会再有新版本、缺陷修复、依赖更新或安全补丁，1.4.0 是最终版本。随着 2026 年 12 月 OpenAI 的 GPT-Ada 与 Anthropic 的 Claude Opus 5.6 发布，Robusr Guo（GitHub：[@Robusr](https://github.com/Robusr)）认为，是时候让这座连接语言模型与 SolidWorks 的提示词契约之桥歇一歇了。代码、文档与版本历史继续保留，可在 GPLv3 下参考和 Fork。归档原因、自行运行或 Fork 的方式以及不再支持的内容见 [ARCHIVE.md](ARCHIVE.md)。

<p align="center">
  <img src="docs/assets/logo.svg" alt="Vulcan 标志" width="96" height="96">
</p>

<h1 align="center">Vulcan</h1>

<p align="center">
  <strong>自然语言输入，参数化 SolidWorks 几何输出。</strong><br>
  一款把工程师的自然语言需求直接转化为可编辑 SolidWorks 特征的 AI 插件。
</p>

<p align="center">
  <a href="https://github.com/Robusr/Vulcan/stargazers"><img src="https://img.shields.io/github/stars/Robusr/Vulcan?style=flat-square&amp;color=e11d2e" alt="GitHub 星标"></a>
  <a href="https://github.com/Robusr/Vulcan/network/members"><img src="https://img.shields.io/github/forks/Robusr/Vulcan?style=flat-square&amp;color=e11d2e" alt="GitHub Fork"></a>
  <img src="https://img.shields.io/badge/SolidWorks-2025-e11d2e?style=flat-square" alt="SolidWorks 2025">
  <img src="https://img.shields.io/badge/.NET_Framework-4.8-512BD4?style=flat-square&amp;logo=dotnet&amp;logoColor=white" alt=".NET Framework 4.8">
  <img src="https://img.shields.io/badge/Python-3.10+-3776AB?style=flat-square&amp;logo=python&amp;logoColor=white" alt="Python 3.10+">
  <img src="https://img.shields.io/badge/Flask-3.1-000000?style=flat-square&amp;logo=flask&amp;logoColor=white" alt="Flask 3.1">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-GPLv3-blue?style=flat-square" alt="GPLv3"></a>
  <img src="https://img.shields.io/badge/status-archived-lightgrey?style=flat-square" alt="已归档">
</p>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.zh-CN.md"><strong>简体中文</strong></a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="https://robusr.github.io/Vulcan/"><strong>文档站</strong></a>
</p>

<p align="center">
  <a href="#系统总览">系统总览</a> ·
  <a href="#名称由来">名称由来</a> ·
  <a href="#它能做什么">它能做什么</a> ·
  <a href="#能力一览">能力一览</a> ·
  <a href="#功能画廊">功能画廊</a> ·
  <a href="#系统架构">系统架构</a> ·
  <a href="#快速开始">快速开始</a> ·
  <a href="#文档">文档</a> ·
  <a href="#路线图">路线图</a>
</p>

<p align="center">
  <img src="docs/assets/banner.zh.svg" alt="Vulcan：自然语言输入，参数化几何输出" width="100%">
</p>


## 系统总览

<p align="center">
  <img src="docs/assets/system-overview.svg" alt="Vulcan 系统总览：客户端描述需求，服务端参数化，SolidWorks 内确定性执行，并以模式校验与人工确认为两道闸门" width="100%">
</p>

<p align="center">
  <sub>系统总览。模型只填充类型化模式；服务端与客户端负责校验，客户端预览并执行。两道闸门把模型输出挡在文档之外。</sub>
</p>

Vulcan 是一个以同一份契约为中心的闭环：需求从 SolidWorks 任务窗格中的一句话开始，服务端把它变成类型化特征树，插件以可编辑 JSON 展示，只有确认后的特征树才会进入 COM 建模器。模型从不执行代码，未经人工确认也不会改动文档。


## 名称由来

SolidWorks 精确、强大，也以点击繁多著称。一块带四个孔的安装板，往往要经历十几次操作：选择基准面、绘制矩形、标注尺寸、退出草图、拉伸、选择表面、绘制圆、做阵列、完全贯穿切除。

Vulcan 把这一串操作压缩成一句话。名字来自罗马神话中的火神与锻冶之神伏尔甘（Vulcan）——熔炉是原材料与刻意意图相遇的地方。在这里，原材料是语言，意图是一棵参数化特征树。

仓库保留了两代实现：

- **`archive/beta/`**——最初的概念验证。大模型生成 Python 代码，客户端用 `exec()` 执行。
- **`client/` 与 `server/`**——最终版本的架构（1.4.0）。大模型返回类型化的 JSON 特征树，由 C# 插件确定性执行。

本 README 以根目录的 `client/` 与 `server/` 为主；beta 已归档到 `archive/beta/`，作为参考与设计演进的记录保留。


## 它能做什么

<p align="center">
  <img src="docs/assets/demo.svg" alt="三联图：Vulcan 面板中的中文需求、可编辑 JSON 预览、SolidWorks 中生成的原生圆柱特征树" width="100%">
</p>

<p align="center">
  <sub>实例演示。一句话变成可编辑 JSON，再变成原生特征；同一份契约可以承载一个基础拉伸和一组有序切除。</sub>
</p>

<p align="center">
  <img src="docs/assets/solidworks-plate.gif" alt="SolidWorks 2025 真实输出：200 × 100 × 20 毫米、带四个通孔和圆角的安装板" width="100%">
</p>

<p align="center">
  <sub>SolidWorks 2025 真实输出：200 × 100 × 20 毫米、四角 10 毫米通孔、边缘带圆角的安装板。由本地测试程序生成并截图。</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-workflow.gif" alt="SolidWorks 2025 中的 Vulcan 实机流程：提示词、流式生成、预览、原生模型、结果与状态" width="100%">
</p>

<p align="center">
  <sub>SolidWorks 2025 中的实机插件流程：选择功能示例，流式生成 JSON 并显示忙碌状态，检查预览，执行原生特征，查看结果快照，并在状态窗口检查服务端健康。任务面板、预览、结果、状态与功能区截图均截取自运行中的插件。</sub>
</p>


1. **描述零件。** 在插件面板中输入需求。多语言模型可以理解中文、英文和法文；系统提示词本身以中文编写。
2. **模型填充模式。** 服务端拼接版本化的 SolidWorks 领域提示词，调用任意 OpenAI 兼容端点。模型返回 JSON，而不是代码。
3. **插件完成建模。** C# 客户端反序列化特征树，绘制草图并调用 SolidWorks 原生特征 API。结果是原生、可编辑的特征树。


## 能力一览

| 能力 | 说明 |
|---|---|
| 自然语言建模 | 一句需求变成有序特征树：先基础特征，后续特征依次叠加。 |
| 原生输出 | 生成可编辑的 SolidWorks 特征，而不是网格、宏或脚本。 |
| 结构化契约 | JSON 信封承载拉伸、切除、旋转、圆角、倒角、阵列、镜像、抽壳、拔模、扫掠、放样、筋、孔、工程图注释与装配插入；JSON 用毫米，COM 边界转换为米。 |
| 草图形状库 | 圆形、矩形、正多边形、椭圆、直槽口。 |
| 特征库 | 拉伸、切除、旋转、圆角、倒角、线性/圆周阵列、镜像、抽壳、拔模、扫掠、放样、筋、沉头孔、锥形沉孔、孔阵列、工程图注释与装配插入。 |
| 终止条件与边筛选 | 支持盲、中面、完全贯穿、成形到下一面，以及双向深度；圆角和倒角可按所有边、单轴或圆形边筛选。 |
| 现有尺寸编辑 | 从文档上下文读取驱动尺寸，用 `edit_dimension` 修改并重建，无需重建整个零件；回滚会恢复旧值。 |
| 参考几何 | 沿基准面法向创建偏移面，并在其上拉伸或切除。 |
| 自由草图与标准孔 | 绘制线段/圆弧/圆/折线轮廓并用 `seed` 拉伸或切除；通过 `thread` 支持 ISO 273 间隙孔与常用米制底孔。 |
| 配置与零件族 | 从一棵特征树生成尺寸驱动的 SolidWorks 配置，按 `Feature.parameter` 覆盖尺寸，并随运行一起回滚。 |
| 工程图视图 | 在当前工程图中插入已保存零件/装配体的前视、上视、右视或等轴测视图。 |
| 钣金基体法兰 | 用闭合轮廓、厚度和折弯半径创建钣金基体法兰，并由 SolidWorks 生成钣金与平板型式特征。 |
| 运行验证与快照 | 每次运行后记录实体数、包围盒、体积和 BMP 快照；缺少实体、包围盒为空或体积变化与特征类型矛盾时会给出提示。 |
| 孔位控制 | 显式 `center_x`、`center_y`、`through_all`，以及会读取原始中文、英文或法文提示词的四角孔启发式。 |
| 提供商自由 | OpenAI、Anthropic、DeepSeek、通义千问、七牛云、vLLM、Ollama 或任意兼容端点。 |
| 服务端可移植 | 本地、Docker 或隧道后运行；只有客户端需要 Windows。 |
| 可调试管线 | release 版本没有 `exec()`；每个阶段都有日志和类型。 |
| API 优先执行 | 优先调用原生特征 API；拉伸和贯穿切除失败时，使用键盘驱动的原生面板兜底；盲切失败则中止本次运行，避免模拟深度切穿零件。 |
| 自带密钥 | 在插件设置对话框中填写提供商密钥、Base URL 和模型。密钥用 Windows DPAPI 在本机加密，仅在一次请求期间发送到你自己的 Vulcan 服务端。 |
| 可编辑预览 | 每份响应都会打开可编辑的 JSON 预览，确认之前不会写入 SolidWorks。 |
| 多轮修改 | 在预览窗口继续输入修改指令；服务端接收当前特征树并返回完整的修改后树，而不是增量。 |
| 文档上下文 | 单位、包围盒、现有特征名和当前选中对象随请求发送，让模型理解“这个零件”“选中的面”等指代。 |
| 自动修正 | 模型输出未通过校验时，把错误和上一次输出回灌给模型重试一次，并在响应中报告修正次数。 |
| 运行历史与回滚 | 本机保存最近 50 次运行，可重放历史特征树；一次运行创建的特征可通过一个回滚动作全部移除。 |
| CommandManager 工具 | Vulcan AI 标签页与工具栏提供 8 个命令（面板、两个示例、设置、连接测试、状态、日志、关于），任务窗格提供快捷操作，状态窗口显示实时健康与最近运行。 |
| 静默安装与卸载 | 安装包自动提权，静默调用 `RegAsm` 注册 x64 插件，卸载时干净移除注册。 |


## 功能画廊

以下 GIF 全部由 `SwVerify` 在真实 SolidWorks 2025 中逐场景截取，每帧都显示完成的模型与原生特征树。

<p align="center">
  <img src="docs/assets/feature-basic.gif" alt="基础建模：圆柱、四孔安装板、中面/双向拉伸、切除、槽、多边形、旋转、椭圆、扫掠、沉孔、埋头孔与孔阵列" width="49%">
  <img src="docs/assets/feature-edit-rollback.gif" alt="编辑与回滚：驱动尺寸、孔径修改、偏移基准面、运行时验证与一键回滚" width="49%">
</p>

<p align="center">
  <img src="docs/assets/feature-freeform-holes.gif" alt="自由折线草图经 seed 拉伸，以及 ISO 273 间隙孔与底孔" width="49%">
  <img src="docs/assets/feature-configurations.png" alt="尺寸驱动配置 L80、W40、H12" width="49%">
</p>

<p align="center">
  <img src="docs/assets/feature-drawing-sheetmetal.gif" alt="工程图注释、本地化标准视图与钣金基体法兰" width="49%">
  <img src="docs/assets/feature-finishing-assembly.gif" alt="选择性圆角、圆形边倒角与装配体插入" width="49%">
</p>

<p align="center">
  <sub>基础建模、编辑与回滚、自由草图与标准孔、配置、工程图与钣金、收尾与装配。每组独立成 GIF，便于单独引用。</sub>
</p>


## 系统架构

[系统总览](#系统总览)展示概念闭环；本节描述实际部署的组件。

<p align="center">
  <img src="docs/assets/architecture.svg" alt="Vulcan 系统架构：Windows 客户端、Python 服务端、大模型提供商，由同一份类型化契约连接" width="100%">
</p>

<p align="center">
  <sub>组件视图。三个进程由同一份类型化契约连接；客户端始终运行在 SolidWorks 旁。</sub>
</p>

| 层次 | 技术栈 | 职责 |
|---|---|---|
| 客户端 | C# / WPF / .NET Framework 4.8 | `Vulcan AI` 功能区标签页、任务窗格、状态窗口、DPAPI 设置、可编辑 JSON 预览、COM 执行 |
| 传输 | HTTP REST / JSON | `POST /api/v1/generate`，以及 `POST /api/v1/generate/stream` 的 SSE 流式接口 |
| 服务端 | Python 3.10+ / Flask 3 | 提示词组装、上游大模型调用、信封与参数校验、错误映射 |
| 模型 | OpenAI 兼容 API 或 Anthropic Messages API | JSON 特征树生成 |
| 部署 | Docker、反向代理或裸机 | 服务端任意部署；客户端与 SolidWorks 同机 |

插件会在零件、装配和工程图中注册 `Vulcan AI` 功能区标签页，并提供工具栏、菜单命令和停靠式任务窗格。每个命令都有独立图标。主入口是任务窗格；如果窗格创建失败，会回退到模态 WPF 面板。

<p align="center">
  <img src="docs/assets/ui-toolbar-ribbon.png" alt="Vulcan AI 功能区标签页的八个命令，以及显示安装板提示词的任务窗格" width="100%">
</p>

<p align="center">
  <sub>SolidWorks 2025 中的 Vulcan AI 标签页与命令组。每个命令都会打开任务窗格、对话框、日志目录或状态视图。</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-task-pane.png" alt="刷新后的 Vulcan 任务窗格：功能示例、快捷工具、提示词、生成按钮与彩色状态横幅" width="36%">
  <img src="docs/assets/ui-status-window.png" alt="Vulcan 状态窗口：服务端地址、提供商、连接状态、最近操作、特征数量与更新时间" width="54%">
</p>

<p align="center">
  <sub>任务窗格让功能示例与健康检查触手可及；状态窗口记录最近操作、特征数量与错误。截取自已安装插件。</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-preview.png" alt="可编辑 JSON 预览：校验、修改输入与执行/取消" width="49%">
  <img src="docs/assets/ui-result.png" alt="运行结果窗口：快照、几何检查、包围盒、体积与提示" width="49%">
</p>

<p align="center">
  <sub>预览窗口保持 JSON 可编辑并在执行前校验；结果窗口展示快照、几何检查与提示。截取自已安装插件。</sub>
</p>


## 快速开始

### 环境要求

| 组件 | 要求 |
|---|---|
| 服务端 | Python 3.10–3.11，以及一个 OpenAI 兼容 API 密钥 |
| 客户端 | Windows 10/11、SolidWorks 2025（已测试）、.NET Framework 4.8 |
| 构建工具 | Visual Studio 2022，含 .NET 桌面开发工作负载 |
| 网络 | 客户端能访问服务端；服务端能访问大模型提供商 |

### 1. 克隆仓库

```bash
git clone https://github.com/Robusr/Vulcan.git
cd Vulcan
```

### 2. 启动服务端

```bash
cd server

python -m venv venv
source venv/bin/activate   # Windows: venv\Scripts\activate

pip install -r requirements.txt
cp .env.example .env
# 编辑 .env：填入提供商密钥、Base URL 和模型名称

python app.py
# → http://127.0.0.1:5000
```

服务端默认绑定 `127.0.0.1:5000`，仅在 `FLASK_ENV=development` 时开启调试模式。只有放在可信反向代理之后时才设置 `HOST=0.0.0.0`，并在暴露服务前设置 `VULCAN_API_TOKEN`。

### 3. 或使用 Docker

```bash
cd server
docker build -t vulcan-server .
docker run --rm -p 5000:5000 --env-file .env vulcan-server
```

### 4. 验证 API

```bash
curl -s http://127.0.0.1:5000/api/v1/generate \
  -H "Content-Type: application/json" \
  -d '{"prompt":"前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔"}'
```

响应就是特征树本身，没有额外包装。如果设置了 `VULCAN_API_TOKEN`，请加上 `-H "Authorization: Bearer $VULCAN_API_TOKEN"`。第一次请求可能需要几秒钟等待模型返回。

### 5. 安装或构建客户端

**方案 A——预编译安装包。** 预编译安装包可以通过 GitHub Releases 分发，也可以在本地构建。先编译 `Release / x64`，然后在 `client\Vulcan.SolidWorksClient` 目录运行 `build_installer.ps1`；它会把负载暂存到 `dist/`，并生成 `Vulcan Setup/Output/Vulcan-Setup-1.4.0.exe`。安装包会自动请求管理员权限，静默调用 `RegAsm` 注册 x64 插件，不会留下挂起的控制台窗口。安装完成后启动 SolidWorks，在任务窗格或 Vulcan AI 标签页点击**设置**，填写服务端地址、可选的服务端 Token，以及（如果你想使用自己的密钥）LLM API Key、Base URL 和模型名称。设置保存在 `%APPDATA%\Vulcan\settings.json`，其中密钥由 Windows DPAPI 加密。

**方案 B——从源码构建。**

1. 在 Visual Studio 2022 中打开 `client/Vulcan.SolidWorksClient/Vulcan.SolidWorksClient.sln`。
2. 还原 NuGet 包（客户端使用 `Newtonsoft.Json`）。
3. 项目使用 `ReferenceDLL/` 中的 SolidWorks 互操作程序集；如果你的 SolidWorks 版本不同，请替换这些文件。
4. 构建 `Release / x64`。SolidWorks 是 64 位程序，不要发布 x86 构建。
5. 在 `client\Vulcan.SolidWorksClient` 目录运行 `build_installer.ps1` 暂存负载，然后以管理员身份执行 `dist\install.bat`，或直接运行 `RegAsm.exe Vulcan.SolidWorksClient.dll /codebase`。
6. 重启 SolidWorks，打开一个零件文档。`Vulcan AI` 标签页、工具栏和任务窗格应当出现。
7. 从任务窗格或 Vulcan AI 标签页打开**设置**，填写服务端地址，例如 `https://vulcan.example.com`；如果服务端启用了鉴权，再填写 `VULCAN_API_TOKEN`。等价的环境变量（`VULCAN_SERVER_URL`、`VULCAN_API_TOKEN`）仍然可用，并在设置对话框留空时作为兜底。

### 6. 生成第一个模型

打开 Vulcan 面板，尝试以下任一提示词：

```text
前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔
```

```text
Create a 200 x 100 x 20 mm base on the front plane, with a 10 mm through hole at each corner.
```

```text
Créez une base de 200 x 100 x 20 mm sur le plan de face, avec un trou traversant de 10 mm à chaque coin.
```

点击**开始生成**。插件获取特征树后会先打开可编辑的 JSON 预览：确认参数、修正模型理解有偏差的地方，再点击**执行建模**。此时才会写入 SolidWorks、自动缩放到合适视图，并留下可编辑的特征树；取消预览不会改动当前文档。


## 文档

详细指南位于 [`docs/zh/`](docs/zh/index.md)：

- [上手与安装](docs/zh/getting-started.md)：安装、配置客户端并运行第一个模型
- [架构与设计](docs/zh/architecture.md)：部署、请求生命周期与设计取舍
- [JSON 契约](docs/zh/contract.md)：信封、特征模式、坐标与单位
- [配置说明](docs/zh/configuration.md)与 [API 参考](docs/zh/api.md)
- [开发与测试](docs/zh/development.md)、[故障排除](docs/zh/troubleshooting.md)与[已知限制](docs/zh/limitations.md)
- [演示与媒体工具](docs/zh/media.md)与[发布检查清单](docs/zh/release.md)

版本历史：[docs/zh/changelog.md](docs/zh/changelog.md)。

## 路线图

- [x] 通用基准面路由。
- [x] 旋转、圆角、倒角特征。
- [x] 扫掠、放样和筋特征。
- [x] 线性/圆周阵列与镜像。
- [x] 孔向导与孔阵列增强。
- [x] 原生英文和法文系统提示词，而不只依赖模型的多语言能力。
- [x] 提供商适配器与流式响应。
- [x] 可选的 Bearer Token 鉴权和每 IP 限流。
- [x] 自带密钥的提供商设置，密钥经 Windows DPAPI 本地加密。
- [x] 执行前可编辑的 JSON 预览。
- [x] 自动提权的静默安装与卸载脚本。
- [x] 提示词回归测试和 Python CI 工作流。
- [x] 可在 CI 中运行的 COM 抽象层。
- [x] 用任务窗格替代模态面板。
- [x] 装配体级操作与工程图标注。
- [x] 在预览中基于当前特征树进行多轮修改。
- [x] 文档感知生成（单位、包围盒、特征名、选中对象）。
- [x] 模型输出未通过校验时自动修正。
- [x] 本机运行历史、重放与一键回滚。
- [x] 终止条件与圆角/倒角边筛选。
- [x] 现有尺寸编辑与回滚。
- [x] 偏移基准面用于草图、拉伸和切除。
- [x] 运行时几何验证与快照。
- [x] 自由草图与标准米制孔。
- [x] 尺寸驱动配置与零件族。
- [x] 工程图视图；装配体插入已存在。
- [x] 钣金基体法兰。
- [ ] 装配配合、钣金边线法兰与焊件。

路线图随归档冻结。除最后一项——装配配合、钣金边线法兰与焊件——之外均已实现；该项从未实现，也不再计划。


## 参与贡献

项目已归档，不再接受 Issue 或 Pull Request。如需继续开发，可在 GPLv3 条款下 Fork 本仓库。[CONTRIBUTING.md](CONTRIBUTING.md) 保留了开发、测试、文档与发布约定，供 Fork 后参考。

## 许可证

本项目遵循 **GNU General Public License v3.0** 分发。衍生作品必须同样以 GPLv3 开源。完整条款见 [LICENSE](LICENSE)。

---

<p align="center">
  <sub>由 <a href="https://github.com/Robusr">Robusr</a> 构建——因为学 SolidWorks 不应该需要一本 200 页的手册。</sub>
</p>
