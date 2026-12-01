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
</p>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.zh-CN.md"><strong>简体中文</strong></a> ·
  <a href="README.fr.md">Français</a>
</p>

<p align="center">
  <a href="#系统总览">系统总览</a> ·
  <a href="#名称由来">名称由来</a> ·
  <a href="#它能做什么">它能做什么</a> ·
  <a href="#能力一览">能力一览</a> ·
  <a href="#系统架构">系统架构</a> ·
  <a href="#json-契约">JSON 契约</a> ·
  <a href="#快速开始">快速开始</a> ·
  <a href="#操作演练">操作演练</a> ·
  <a href="#安装升级与卸载">安装/卸载</a> ·
  <a href="#测试">测试</a> ·
  <a href="#配置说明">配置</a> ·
  <a href="#api-参考">API</a> ·
  <a href="#版本说明">版本说明</a> ·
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
- **`client/` 与 `server/`**——当前维护的架构。大模型返回类型化的 JSON 特征树，由 C# 插件确定性执行。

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
  <img src="docs/assets/feature-configurations.gif" alt="尺寸驱动配置 L80、W40、H12" width="49%">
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
  <img src="docs/assets/ui-command-tour.gif" alt="命令巡览：圆柱示例填入提示词，安装板示例替换提示词，状态命令打开运行状态窗口" width="100%">
</p>

<p align="center">
  <sub>命令巡览：一键填入可直接运行的示例，状态命令打开包含实时服务端健康与最近运行的状态窗口。</sub>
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

## 请求生命周期

<p align="center">
  <img src="docs/assets/pipeline.svg" alt="跨客户端、服务端与模型三条泳道的七阶段请求生命周期，包含延迟与确认闸门" width="100%">
</p>

<p align="center">
  <sub>请求生命周期。七个阶段分布在三条泳道；模型调用占据主要延迟，人工确认是进入 COM 之前的最后一道闸门。</sub>
</p>

1. **请求。** 插件把 `{ "prompt": "..." }` 发送到 Flask 服务端。若当前打开了文档，还会附带只读的 `context` 快照：单位、包围盒、现有特征名和当前选中对象。
2. **提示词组装。** 服务端在用户文本前拼接版本化的 SolidWorks 领域提示词。
3. **模型调用。** 任意 OpenAI 兼容端点返回 JSON 特征树。默认参数为 `temperature 0.05`、`top_p 0.95`、`max_tokens 2048`，超时 30 秒。客户端优先使用 SSE 端点并显示流式进度；流式失败时回退到非流式端点。Anthropic 适配器只发送 `max_tokens`，因为当前 Claude 模型不接受 `temperature` 与 `top_p`。
4. **恢复。** 服务端去除 Markdown 代码围栏，再截取第一个 `{` 到最后一个 `}` 后解析。
5. **校验。** Flask 检查响应信封并校验特征参数；校验失败时，服务端会把错误和上一次输出回灌给模型重试一次（`MAX_REPAIR_ATTEMPTS`）。C# 客户端把信封反序列化为类型化模型类，再从参数字典读取参数并应用建模器默认值。
6. **预览、编辑与修改。** 插件打开可编辑的 JSON 窗口；确认之前不会写入文档。在同一窗口继续输入修改指令时，客户端发送 `current_tree`，并用服务端返回的完整修改后树替换预览。
7. **执行。** `SwModeler` 绘制草图、选中草图，并调用原生特征 API，包括 `FeatureExtrusion3`、`FeatureCut4`、`FeatureRevolve`、`FeatureFillet3` 和 `InsertFeatureChamfer`。拉伸或贯穿切除失败时，键盘驱动的兜底方案会打开 SolidWorks 原生特征面板；盲切失败则中止本次运行，保留草图而不写入切除。

模型调用占据绝大部分延迟；其余步骤都在本地，通常在毫秒级。

## JSON 契约

<p align="center">
  <img src="docs/assets/contract.svg" alt="带注释的 JSON 特征树：信封、特征顺序、形状参数、单位与放置，以及特征库" width="100%">
</p>

<p align="center">
  <sub>数据契约。十九行响应足以描述一棵有序、参数化的特征树。</sub>
</p>

### 信封

响应可以是单个特征：

```json
{
  "feature_type": "extrude",
  "name": "Cylinder",
  "params": {
    "plane": "前视基准面",
    "shape": "circle",
    "diameter": 50,
    "depth": 100
  }
}
```

也可以是有序的多特征模型：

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
    },
    {
      "feature_type": "cut",
      "name": "Hole 1",
      "params": {
        "plane": "前视基准面",
        "shape": "circle",
        "diameter": 10,
        "depth": 20,
        "through_all": true,
        "center_x": 90,
        "center_y": 40
      }
    }
  ]
}
```

这里只展示四个孔中的一个；完整响应会重复 `cut` 特征，填入其余三个角的坐标。

### 特征类型

| 类型 | 用途 | 关键参数 |
|---|---|---|
| `extrude` | 创建基体或添加材料。 | `plane`、`shape`、`depth`；可选 `end_condition`（`blind` 或 `mid_plane`）、`depth2`、`plane_offset`、`seed` |
| `cut` / `hole` | 从当前实体移除材料。 | `plane`、`shape`、`depth`，除非 `through_all` / `through_next`；可选 `end_condition`、`depth2`、`plane_offset`、`seed`、`thread`、`hole_style`、`fit` |
| `revolve` | 让偏离旋转轴的轮廓绕轴旋转。 | `plane`、`shape`、轮廓尺寸，以及偏离轴的 `center_x` 或 `center_y` |
| `fillet` | 对选中的边倒圆。 | `radius`；可选 `edges` |
| `chamfer` | 对选中的边等距倒角。 | `distance`；可选 `edges` |
| `linear_pattern` | 沿指定方向重复当前实体。 | `direction`、`count`、`spacing`；可选 `count2`、`spacing2`、`seed`、`flip` |
| `circular_pattern` | 绕指定轴重复当前实体。 | `axis`、`count`、`angle`；可选 `equal_spacing`、`seed`、`flip` |
| `mirror` | 按基准面镜像当前实体。 | `plane`；可选 `seed`、`merge` |
| `shell` | 按壁厚抽壳。 | `thickness`；可选 `remove_faces`、`outward` |
| `draft` | 对选定面施加拔模角。 | `angle`；可选 `faces`、`neutral_plane`、`propagation` |
| `sweep` | 沿路径扫掠圆形轮廓。 | `diameter`、`path_length`；可选 `path_plane`、`path_shape` |
| `loft` | 在两个截面之间放样。 | `height`、`profile1`、`profile2`；可选 `plane` |
| `rib` | 由开放草图生成筋。 | `thickness`、`length`；可选 `plane`、`center_x`、`center_y`、`draft_angle`、`two_sided` |
| `counterbore` | 生成沉孔。 | `hole_diameter`、`counterbore_diameter`（更大）、`counterbore_depth`；通孔 `depth` 或 `through_all` |
| `countersink` | 生成埋头孔。 | `hole_diameter`、`countersink_diameter`（更大）、可选 `countersink_angle`；通孔 `depth` 或 `through_all` |
| `hole_array` | 生成一排相同的孔。 | `diameter`（或 `thread`）、`count`、`spacing`；可选 `hole_style`、`fit`、`direction`、`angle`；通孔 `depth` 或 `through_all` |
| `sketch` | 绘制自由草图，供后续拉伸/切除引用。 | `plane`、`segments`；可选 `plane_offset`、`closed` |
| `note` | 添加工程图注释，仅工程图。 | `text`；可选 `x`、`y`、`height` |
| `insert_component` | 插入零件或子装配，仅装配体。 | `path`（`.sldprt` 或 `.sldasm`）；可选 `x`、`y`、`z`、`fixed` |
| `drawing_view` | 在工程图插入模型视图，仅工程图。 | `model_path`（`.sldprt` 或 `.sldasm`）；可选 `view`、`x`、`y`、`scale` |
| `base_flange` | 创建钣金基体法兰，仅零件。 | `plane`、`shape`、形状尺寸、`thickness`；可选 `radius`、`plane_offset`、`center_x`、`center_y`、`reverse` |
| `edit_dimension` | 修改已存在的驱动尺寸。 | `dimension`（上下文中的精确 `full_name`）、`value`（毫米）；可选 `target` |

### 配置（configurations）

零件族请求可以在 `features` 旁增加顶层 `configurations` 数组：

```json
{
  "features": [
    {
      "feature_type": "extrude",
      "name": "Base",
      "params": {
        "plane": "前视基准面",
        "shape": "rectangle",
        "length": 100,
        "width": 60,
        "depth": 20
      }
    }
  ],
  "configurations": [
    { "name": "L80", "overrides": { "Base.length": 80 } },
    { "name": "W40", "overrides": { "Base.width": 40 } }
  ]
}
```

- `name` 唯一，最多 128 个字符；一次最多 20 个配置。
- `overrides` 将 `"特征名.参数"` 映射到毫米值；被引用特征必须有 `name`。
- 支持的角色：`extrude` 矩形 `length`/`width`、`extrude` 圆 `diameter`、`cut`/`hole` 圆 `diameter`。
- 客户端在基础特征树建好后逐个创建配置、激活、只在该配置内改尺寸、重建，最后切回基础配置。
- 回滚会删除本次创建的配置，以及特征和尺寸修改。

### 特征模式

| 字段 | 类型 | 必填 | 说明 |
|---|---|---|---|
| `feature_type` | string | 是 | 特征类型表中的任一类型 |
| `name` | string | 否 | 用于日志和配置覆盖键的可读名称 |
| `configurations` | array | 否 | `features` 的顶层同级字段；尺寸驱动配置 |
| `configurations[].name` | string | 是 | 唯一配置名，最多 128 个字符 |
| `configurations[].overrides` | object | 是 | `Feature.parameter` 到毫米值，不能为空 |
| `params.model_path` | string | 仅 `drawing_view` | `.sldprt` 或 `.sldasm` 的完整路径 |
| `params.view` | string | 否 | 视图方向：`front`（默认）、`back`、`left`、`right`、`top`、`bottom`、`isometric`、`trimetric`、`dimetric`、`current` |
| `params.scale` | number | 否 | 工程图视图比例 0.01–100；省略时使用图纸比例 |
| `params.plane` | string | 草图特征必填 | 请求的基准面；支持前视、上视、右视 |
| `params.shape` | string | 草图特征必填 | `circle`、`rectangle`、`polygon`、`ellipse` 或 `slot` |
| `params.depth` | number | `blind` / `mid_plane` 必填；`through_all` / `through_next` 可省略 | 深度，毫米 |
| `params.through_all` | boolean | 否 | `end_condition=through_all` 的旧版快捷字段；为 true 时双向切除 |
| `params.end_condition` | string | 否 | `extrude` 支持 `blind`（默认）或 `mid_plane`；切除还支持 `through_all` 或 `through_next` |
| `params.depth2` | number | 否 | 双向盲特征的第二方向深度；不能与 `mid_plane` 同时使用 |
| `params.plane_offset` | number | 否 | 沿基准面法向的偏移，毫米，可正可负 |
| `params.seed` | string | 否 | 引用 `sketch` 特征的名称；使用时省略 `plane` 与 `shape` |
| `params.thread` | string | 否 | 标准米制螺纹：`M3`–`M24`；替代 `diameter` |
| `params.hole_style` | string | 否 | `clearance`（默认）或 `tapped`（底孔） |
| `params.fit` | string | 否 | 间隙孔配合：`close`、`normal`（默认）、`loose` |
| `params.segments` | array | 仅 `sketch` | 线段、圆弧、圆或折线，毫米 |
| `params.closed` | boolean | 否 | 自动闭合自由草图轮廓 |
| `params.edges` | string | 否 | 圆角/倒角边筛选：`all`（默认）、`axis_x`、`axis_y`、`axis_z` 或 `circular` |
| `params.center_x` | number | 多孔切除、旋转轮廓 | 草图中心在第一个草图轴上的坐标，毫米 |
| `params.center_y` | number | 多孔切除、旋转轮廓 | 草图中心在第二个草图轴上的坐标，毫米 |
| `params.thickness` | number | 仅 `base_flange` | 钣金厚度，毫米；抽壳使用自己的 `thickness` |
| `params.radius` | number | 仅圆角 | 圆角半径或钣金折弯半径，毫米 |
| `params.reverse` | boolean | 否 | 钣金基体法兰反向加厚 |
| `params.distance` | number | 仅倒角 | 等距倒角距离，毫米；作用于选中的边 |
| `params.angle` | number | 否 | 旋转角度，度；默认 360 |
| `params.axis` | string | 否 | 旋转轴，`x` 或 `y`；默认 `y` |
| `params.draft_angle` | number | 否 | 拉伸/切除的拔模角度，度 |
| `params.dimension` | string | 仅 `edit_dimension` | `context.features[].dimensions` 中的精确 `full_name` |
| `params.value` | number | 仅 `edit_dimension` | 新尺寸值，毫米 |
| `params.target` | string | 否 | 所属特征名，仅用于说明 |

### 草图形状参数

| 形状 | 必填字段 | 说明 |
|---|---|---|
| `circle` | `diameter` | 毫米 |
| `rectangle` | `length`、`width` | 以 `center_x`、`center_y` 为中心 |
| `polygon` | `diameter`、`sides` | `sides` 限制在 3–100 |
| `ellipse` | `major_axis`、`minor_axis` | 毫米 |
| `slot` | `length`、`width` | 直槽口；宽度即两端圆弧直径 |

补充特征参数：

- **`revolve`：** 轮廓必须偏离旋转轴。把 `center_x` 或 `center_y` 设为非零值，可选 `axis` 为 `x` 或 `y`，`angle` 为 1 到 360 度。
- **`end_condition` / `depth2`：** `blind` 使用 `depth`；`mid_plane` 关于草图面对称；切除还支持 `through_all` 和 `through_next`，两者忽略 `depth`；提供 `depth2` 时盲特征变为双向特征。单实体上 `through_next` 无法解析下一面时，会退化为完全贯穿切除。
- **`plane_offset`：** 在基准面法向创建平行偏移面并在其上草图；`extrude` 与 `cut`/`hole` 均支持，正负偏移沿基准面法向。
- **`fillet`：** 必填 `radius`；对选中的边应用等半径圆角。`edges` 默认 `all`；`axis_x`、`axis_y`、`axis_z` 按模型轴向选边，`circular` 选择圆形边。
- **`chamfer`：** 必填 `distance`；使用同样的 `edges` 筛选对选中的边应用等距倒角。
- **`draft_angle`：** `extrude` 和 `cut` 可选，单位为度，范围 -89 到 89。
- **`edit_dimension`：** 修改已存在的驱动尺寸。`dimension` 必须是 `context.features[].dimensions` 中的精确 `full_name`；客户端负责解析、重建并记录旧值，以便回滚恢复。不要用它表示新特征。
- **`sketch`：** 用 `segments`（`line`、`arc`、`circle` 或 `polyline`）绘制自由轮廓。给草图设置 `name`；`extrude`/`cut` 用 `seed` 引用它并省略 `plane`/`shape`。`closed` 会自动补上闭合线段。
- **`thread` / `hole_style` / `fit`：** 标准米制孔。间隙孔按 ISO 273（`fit` 选择 close/normal/loose）；`tapped` 使用常用粗牙底孔直径。暂不生成装饰螺纹，只切出正确的孔几何。
- **`configurations`：** 尺寸驱动零件族。每项命名一个 SolidWorks 配置，并按 `"特征名.参数"` 覆盖轮廓尺寸；仅支持 `extrude` 矩形 `length`/`width`、`extrude` 圆 `diameter`、`cut`/`hole` 圆 `diameter`。配置在基础树之后创建，回滚会删除。
- **`drawing_view`：** 在当前工程图插入已保存模型的视图。`model_path` 必须是存在的 `.sldprt` 或 `.sldasm`；`view` 选择标准方向。客户端会打开模型读取其本地化标准视图名，因此兼容中文、英文和法文 SolidWorks。工程图视图暂不参与模型特征回滚。
- **`base_flange`：** 用与拉伸相同的闭合轮廓创建钣金基体法兰。`thickness` 必填；`radius` 默认等于厚度。SolidWorks 同时生成钣金与平板型式特征。边线法兰与焊件尚未实现。
- **`linear_pattern` / `circular_pattern` / `mirror` / `shell` / `draft`：** 作用于当前实体。`seed` 可引用同一响应中前面特征的 `name`，客户端会映射到 SolidWorks 实际生成的特征名。
- **`sweep`：** 使用 `diameter` 指定的圆形轮廓，路径画在 `path_plane` 上；`path_shape` 为 `line` 或 `arc`，`path_length` 单位为毫米。
- **`loft`：** 两个截面分别位于 `plane` 与相距 `height` 毫米的偏移面上；`profile1`、`profile2` 使用与草图特征相同的形状字段。
- **`rib`：** `length` 是所选基准面上草图线段的长度；`direction` 为该平面内的 `x` 或 `y`，默认 `y`；`two_sided` 默认 `true`。线段必须横跨型腔，两端接触已有壁面。

### 关系型与高级特征

| 类型 | 必填参数 | 可选参数 |
|---|---|---|
| `linear_pattern` | `direction`、`count`、`spacing` | `seed`、`count2`、`spacing2`、`flip` |
| `circular_pattern` | `axis`、`count`、`angle` | `seed`、`equal_spacing`、`flip` |
| `mirror` | `plane` | `seed`、`merge` |
| `shell` | `thickness` | `remove_faces`、`outward` |
| `draft` | `angle` | `faces`、`neutral_plane`、`propagation` |
| `sweep` | `diameter`、`path_length` | `path_plane`、`path_shape`、`path_center_x`、`path_center_y` |
| `loft` | `height`、`profile1`、`profile2` | `plane` |
| `rib` | `thickness`、`length` | `plane`、`center_x`、`center_y`、`direction`、`draft_angle`、`two_sided` |

`seed` 匹配同一响应中前面特征的 `name`，客户端会映射到 SolidWorks 实际生成的特征名。`sweep` 使用圆形轮廓，`path_shape` 为 `line` 或 `arc`。`loft` 会在 `plane` 的 `height` 毫米偏移处自动创建基准面。`rib` 的草图线段必须横跨型腔，两端接触已有壁面。

```json
{
  "features": [
    { "feature_type": "extrude", "name": "Base", "params": { "plane": "前视基准面", "shape": "rectangle", "length": 120, "width": 80, "depth": 12 } },
    { "feature_type": "extrude", "name": "Boss", "params": { "plane": "前视基准面", "shape": "circle", "diameter": 16, "depth": 10, "center_x": -30, "center_y": 0 } },
    { "feature_type": "mirror", "name": "Boss mirror", "params": { "seed": "Boss", "plane": "right" } }
  ]
}
```

### 坐标与单位

- **前视基准面：** 草图轴为 X、Y；`center_x` 对应 X，`center_y` 对应 Y。
- **上视基准面：** 草图轴为 X、Z；`center_y` 对应 Z，且必须落在基体厚度内。
- **右视基准面：** 草图轴为 Y、Z；`center_x` 对应 Y，`center_y` 对应 Z。
- **多特征模型：** 先读取基体的 `length`、`width`、`depth`，再计算后续坐标。不要把多个相同特征堆在 `(0, 0)`。
- **单位：** JSON 中所有尺寸均为毫米；建模器在 COM 边界转换为米。

### 实现说明

当前 release 建模器会把草图绘制到请求的基准面，并能在中文、英文、法文界面中解析前视、上视、右视。对于四角孔，当用户用中文或英文明确要求“四角”“4个”“四个”“4通孔”或“four corners”时，客户端还会在前视 X/Y 坐标中按 `±(length / 2 − 10)` 与 `±(width / 2 − 10)` 自动分配孔位。

## 设计取舍

<p align="center">
  <img src="docs/assets/approach.svg" alt="Beta 代码生成路线与 Rebuild JSON 契约路线的对比" width="100%">
</p>

<p align="center">
  <sub>设计演进。Beta 执行生成的代码；Rebuild 执行经过校验的数据。</sub>
</p>

### 用 JSON 参数，而不是生成代码

Beta 版本让大模型直接输出 Python 代码，由客户端用 `exec()` 执行。这种方式在演示中很灵活，也很惊艳，但工程上很脆弱：幻觉生成的 API 调用可能让 SolidWorks 崩溃，错误恢复几乎不可能，调试意味着阅读一段没人写过的代码。

Rebuild 版本把大模型当作**由模式驱动的参数填充器**。模型只负责填充一个小而类型化的模板，C# 客户端掌握执行权。JSON 合法且参数通过校验，特征调用就是良构的；否则服务端会在触及 SolidWorks 之前拒绝响应。release 客户端中没有 `exec()`，也没有代码注入面。

### 薄客户端，可移植服务端

1. **默认把密钥留在服务端。** 把大模型 API 密钥嵌入客户端宏不可接受。当用户选择自带密钥时，插件会用 Windows DPAPI 在本机加密保存，并只在单次请求期间转发给用户自己的 Vulcan 服务端。
2. **提示词可以快速迭代。** 更新服务端提示词只需几秒；发布新插件则需要重新构建和安装。
3. **服务端可以无头运行。** 这为批处理、CI 检查和未来的 Web 前端保留了空间。

### 一套工作流，多个薄宿主

`ModelingWorkflow` 负责完整闭环：请求、校验、预览、COM 执行、历史与回滚。任务窗格和模态回退只是薄宿主，注入预览、确认、状态与忙碌回调。`IGenerationClient`、`IModelingBackend` 和 `IRunHistory` 是客户端无依赖测试使用的接缝。服务端 `app.py` 只保留鉴权、路由与 SSE 封装；请求解析与生成/修复分别位于 `services/request_parser.py` 和 `services/generation.py`。

### 领域提示词，而不是通用提示词

通用模型在 CAD 任务上表现不佳，不是因为不够聪明，而是因为缺少上下文。它们不知道前视基准面和上视基准面的区别，也不知道切除特征的 Z 坐标必须落在基体厚度内。

Vulcan 通过 [`system_prompt.py`](server/prompts/system_prompt.py) 提供这些上下文：基准面与坐标轴的映射、特征模式、形状专属字段、输出纪律，以及多特征模型的防重叠规则。

### API 优先，UI 兜底

SolidWorks 互操作接口对版本很敏感。建模器直接调用原生特征 API，包括 `FeatureExtrusion3`、`FeatureCut4`、`FeatureRevolve`、`FeatureFillet3` 和 `InsertFeatureChamfer`。如果拉伸或贯穿切除调用失败，兜底方案会激活 `RunCommand`，用模拟按键填写原生特征面板。盲切刻意不兜底：运行会在草图处停止，避免模拟深度切穿零件。

兜底方案是务实的，不是优雅的。生成模型时请保持 SolidWorks 在前台；如果兜底频繁触发，应视为需要更新互操作参数的信号。

## 提示词工程

提示词位于 [`server/prompts/`](server/prompts/)，版本为 `PROMPT_VERSION = "3.7.0"`。中文、英文和法文提示词都是原生编写，而不是运行时翻译；服务端根据可选的 `language` 字段（`zh`、`en` 或 `fr`）选择，或从请求文本自动识别。每份提示词都编码五件事：

1. **输出纪律。** 只输出 JSON——没有 Markdown、没有解释、没有代码围栏。
2. **坐标规则。** 逐基准面的轴映射，并给出 200 × 100 × 20 基体与四个孔的完整示例。
3. **特征模式。** 所有受支持特征类型的必填/可选字段，以及形状专属参数。
4. **防重叠约束。** 多个相同特征必须使用不同坐标，绝不能堆在原点。
5. **基准面词汇。** 各语言提示词输出客户端可在任意 SolidWorks 界面解析的名称：中文 `前视基准面` / `上视基准面` / `右视基准面`，英文 `front` / `top` / `right`，法文 `front` / `dessus` / `droite`。

提示词与业务逻辑刻意分离，因此可以独立迭代，不必改动服务端。模型调用使用较低的温度，因为这项任务奖励一致性，而不是创造力。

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

## 操作演练

这一节逐项说明从安装包到特征树会接触到的每个实体。

### 1. 安装

1. 运行 `Vulcan-Setup-1.4.0.exe`，在 UAC 提示中允许管理员权限，阅读 GPLv3 许可页，保留默认安装目录 `{autopf}\Vulcan`。
2. 安装包复制插件、依赖、图标资源以及 `install.bat` / `uninstall.bat`，随后以 `install.bat /quiet` 调用 `RegAsm` 注册 x64 插件。
3. 也可以解压 `Vulcan-1.4.0-portable.zip`，以管理员身份运行 `install.bat`。
4. 重启 SolidWorks。

### 2. 打开面板

| 实体 | 位置 | 作用 |
|---|---|---|
| `Vulcan AI` 标签页 | CommandManager 最后一个标签 | 8 个命令自左向右单行排列：面板、圆柱示例、安装板示例、设置、连接测试、状态、日志、关于 |
| `Vulcan AI` 工具栏 | SolidWorks 工具栏区域 | 同样 8 个命令，每个命令有独立图标 |
| `Vulcan AI` 任务窗格 | 右侧停靠 | 主提示界面，包含快捷操作、生成按钮与实时状态行 |
| 兜底面板 | SolidWorks 中央 | 仅在任务窗格创建失败时使用的 680 × 520 模态面板 |
| 状态窗口 | 由**状态**打开 | 服务端健康、最近操作、特征数量与最近错误 |

### 3. 配置服务端

点击面板右上角的齿轮按钮，对话框分为两个分组，包含六个输入项和四个按钮。

| 输入项 | 含义 |
|---|---|
| 服务端地址 | Vulcan 服务端地址，默认 `http://127.0.0.1:5000` |
| 服务端 Token | 服务端启用鉴权时对应 `VULCAN_API_TOKEN` |
| LLM API Key | 你自己的提供商密钥（BYOK）；留空则使用服务端密钥 |
| LLM Base URL | 提供商的 OpenAI 兼容 Base URL |
| 服务商 | `openai` 或 `anthropic`，决定发往提供商的请求格式 |
| 模型名称 | 例如 `gpt-4o-mini` |

| 按钮 | 行为 |
|---|---|
| 测试连接 | 调用 `GET /health`，在对话框内显示响应 |
| 打开日志目录 | 打开桌面 `Vulcan_Logs` |
| 取消 | 关闭且不保存 |
| 保存 | 写入 `%APPDATA%\Vulcan\settings.json`；Token 与 BYOK 密钥由 DPAPI 加密 |

### 4. 描述零件

在白色输入卡片中输入需求，例如 `在前视基准面拉伸一个直径40，高度60的圆柱体`；聚焦时占位提示自动消失。上方的快捷操作可以填入圆柱或安装板示例、测试服务端、打开状态窗口或日志目录。点击**开始生成**会通过 `POST /api/v1/generate/stream` 流式获取结果并显示进度；流式失败时自动回退到非流式接口。

### 5. 检查并编辑 JSON

**检查并编辑建模参数**窗口展示原始需求、带实时校验的 JSON 编辑器，以及格式化、恢复原始、执行建模和取消按钮。

| 实体 | 行为 |
|---|---|
| JSON 编辑器 | 深色编辑器，实时校验；必须保留 `feature_type`（或 `features[]`）与合法的 `params` 对象 |
| 执行建模 | 校验修改后的 JSON，关闭预览并调用建模器 |
| 取消 | 关闭预览，文档保持不变 |

### 6. 查看结果

建模器创建原生特征（示例为 `凸台-拉伸1` 及其草图）、自动缩放视图，并在任务窗格保留**模型生成完成。**状态。客户端日志写入 `Vulcan_Logs\log_YYYYMMDD.txt`，服务端日志写入 `vulcan_server.log`。

## 安装、升级与卸载

### 环境要求

| 组件 | 要求 |
|---|---|
| 操作系统 | Windows 10/11，x64 |
| CAD | SolidWorks 2025（已测试）；旧版本可能需要 UI 兜底 |
| 运行时 | .NET Framework 4.8 |
| 服务端 | 正在运行的 Vulcan 服务端，本地或远程 |

### 安装

<p align="center">
  <img src="docs/assets/vulcan-install.gif" alt="Vulcan 安装向导：欢迎页、GPLv3 许可、目标目录与完成页" width="100%">
</p>

1. 运行 `Vulcan-Setup-1.4.0.exe`，在 UAC 提示中允许管理员权限。
2. 接受 GPLv3 许可，保留默认目录 `{autopf}\Vulcan` 或选择其他位置。
3. 安装包复制插件、依赖与图标，并以 `install.bat /quiet` 调用 `RegAsm` 注册 x64 插件。
4. 重启 SolidWorks，`Vulcan AI` 标签页、工具栏与任务窗格即可使用。

静默安装：

```bat
Vulcan-Setup-1.4.0.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

便携方式：解压 `Vulcan-1.4.0-portable.zip`，以管理员身份运行 `install.bat`。

### 升级

在已有安装上直接运行新版安装包。安装程序沿用原目录并重新注册插件，不会改动 `%APPDATA%\Vulcan\settings.json`，服务端地址、Token 与 BYOK 配置都会保留。

### 卸载

<p align="center">
  <img src="docs/assets/vulcan-uninstall.gif" alt="Vulcan 卸载程序确认对话框" width="72%">
</p>

1. 打开 **设置 → 应用 → 已安装的应用**，找到 **Vulcan AI For SolidWorks** 并选择**卸载**；也可以运行 `C:\Program Files\Vulcan\unins000.exe`。
2. 确认移除。卸载程序执行 `uninstall.bat /quiet`，注销插件、删除安装目录，并清理 SolidWorks 插件注册表项。
3. 重启 SolidWorks。`%APPDATA%\Vulcan` 中的设置与桌面 `Vulcan_Logs` 中的日志会被保留；如需彻底清理请手动删除。

静默卸载：

```bat
"C:\Program Files\Vulcan\unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

## 测试

服务端测试使用 Flask 测试客户端和模拟的大模型客户端，覆盖多轮修改、文档上下文与自动修正。客户端带有无额外依赖的测试程序，检查校验器、请求序列化（修改特征树、上下文）、共享工作流、历史计数与建模顺序；GitHub Actions 工作流覆盖构建与两套测试，安装包通过 `build_installer.ps1` 在本地构建。

```bash
cd server
pip install -r requirements.txt -r requirements-dev.txt
pytest
pip-audit -r requirements.txt
```

```bat
msbuild client\tests\Vulcan.Client.Tests\Vulcan.Client.Tests.csproj /p:Configuration=Release /p:Platform=x64
client\tests\Vulcan.Client.Tests\bin\x64\Release\Vulcan.Client.Tests.exe
```

可选的 SolidWorks 冒烟验证会运行真实建模器，并验证文档上下文捕获、中面/双向几何、选择性边筛选、偏移基准面、尺寸编辑、自由草图、标准孔、尺寸驱动配置、工程图视图、钣金基体法兰、运行时验证与快照、一键回滚。它要求本机安装 SolidWorks 2025，会自动关闭自己创建的文档，并恢复修改过的提示偏好：

```bat
msbuild tools\SolidWorksVerify\SwVerify.csproj /p:Configuration=Release /p:Platform=x64
tools\SolidWorksVerify\bin\SwVerify.exe
```

加 `--capture <dir>` 可为每个场景保存一张 SolidWorks 截图；当前套件覆盖 **33 个场景**，包括工程图视图与钣金基体法兰。确定性演示 LLM 与媒体脚本无需 API Key 即可复现 README 素材：

```bat
python tools\demo_llm.py --port 5055
set QINIU_API_KEY=demo
set QINIU_BASE_URL=http://127.0.0.1:5055/v1
set QINIU_MODEL=vulcan-demo
python server\app.py
python tools\build_feature_gifs.py --captures <capture-dir> --out docs\assets
tools\UiShot\bin\Debug\net48\UiShot.exe <ui-frames-dir> docs\assets
```

## 配置说明

### 服务端环境变量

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

`QINIU_*` 是历史命名：第一次部署使用七牛云。这些名称只对 `config.py` 有意义，提供商类型由 `LLM_PROVIDER` 选择。

| 变量 | 默认值 | 用途 |
|---|---|---|
| `QINIU_API_KEY` | 无 | 提供商 API 密钥 |
| `QINIU_BASE_URL` | 无 | OpenAI 兼容 Base URL |
| `QINIU_MODEL` | `gpt-oss-120b` | 模型名称 |
| `LLM_PROVIDER` | `openai` | 提供商类型：`openai`（chat completions）或 `anthropic`（Messages API） |
| `HOST` | `127.0.0.1` | 绑定地址；仅在可信反向代理之后使用 `0.0.0.0` |
| `PORT` | `5000` | 服务端口 |
| `FLASK_ENV` | `production` | 设为 `development` 才开启 Flask 调试模式 |
| `VULCAN_API_TOKEN` | 无 | 可选的客户端 Bearer Token |
| `VULCAN_RATE_LIMIT_PER_MINUTE` | `60` | 生成接口的每 IP 每分钟限额；`0` 表示关闭 |
| `VULCAN_RATE_LIMIT_MAX_KEYS` | `10000` | 限流状态跟踪的客户端数量上限，超出后先淘汰最旧记录 |
| `VULCAN_TRUST_PROXY` | `false` | 信任一跳反向代理的 `X-Forwarded-For` 与 `X-Forwarded-Proto` |
| `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL` | `true` | 允许客户端按请求覆盖 `X-LLM-Base-URL`；共享服务端建议设为 `false` |
| `MAX_LLM_API_KEY_LENGTH` | `512` | 允许的 BYOK 密钥最大长度 |
| `MAX_LLM_BASE_URL_LENGTH` | `512` | 允许的自定义 Base URL 最大长度 |
| `MAX_PROMPT_LENGTH` | `4000` | 提示词最大字符数 |
| `MAX_TREE_LENGTH` | `32768` | 修改请求中 `current_tree` 的最大字符数 |
| `MAX_CONTEXT_LENGTH` | `16384` | 文档 `context` 的最大字符数 |
| `MAX_REPAIR_ATTEMPTS` | `1` | 模型输出未通过校验时的重试次数；`0` 表示关闭自动修正 |
| `LLM_TIMEOUT` | `30` | 上游请求超时秒数 |
| `LOG_LEVEL` | `INFO` | 日志级别；INFO 只记录提示词长度 |
| `LOG_FILE` | `vulcan_server.log` | 轮转日志文件 |

### 提供商示例

| 提供商 | `QINIU_BASE_URL` | 模型示例 |
|---|---|---|
| OpenAI | `https://api.openai.com/v1` | `gpt-4o-mini` |
| DeepSeek | `https://api.deepseek.com/v1` | `deepseek-chat` |
| 通义千问（DashScope 兼容模式） | `https://dashscope.aliyuncs.com/compatible-mode/v1` | `qwen-plus` |
| Ollama | `http://localhost:11434/v1` | 本地部署的模型 |
| vLLM | `http://localhost:8000/v1` | 你部署的模型 |
| Anthropic | `https://api.anthropic.com/v1`，服务商设为 `anthropic` | `claude-opus-5-5` |

建议选择指令遵循能力强、JSON 输出稳定的模型。较弱的模型通常会出现这些问题：Markdown 包裹、JSON 前后夹杂解释，或坐标重叠。

### 客户端设置

插件在自己的对话框中完成配置：在任务窗格或 Vulcan AI 标签页点击**设置**。

| 字段 | 用途 |
|---|---|
| 服务端地址 | Vulcan 服务端，例如 `https://vulcan.example.com` |
| 服务端 Token | 对应 `VULCAN_API_TOKEN`，服务端启用鉴权时填写 |
| LLM API Key | 你自己的提供商密钥；留空则使用服务端配置 |
| 服务商 | `openai` 或 `anthropic`，决定发往提供商的请求格式 |
| LLM Base URL | 提供商的 OpenAI 兼容 Base URL |
| 模型名称 | 例如 `gpt-4o-mini` |

对话框还提供**测试连接**（健康检查）、**打开日志目录**、**取消**和**保存**。设置写入 `%APPDATA%\Vulcan\settings.json`，其中 `ServerToken` 和 `LlmApiKey` 使用 Windows DPAPI 按当前用户加密，因此文件不能跨机器或跨账户复制，也不能提交到仓库。

服务端地址的优先级为：构造函数显式参数 → 设置对话框 → `VULCAN_SERVER_URL` 环境变量 → `http://127.0.0.1:5000`；Token 遵循同样的顺序。LLM 覆盖项以 `X-LLM-API-Key`、`X-LLM-Base-URL`、`X-LLM-Model` 请求头发送给服务端，留空的字段不会发送，服务端会回退到自己的 `QINIU_*` 配置。

环境变量仍然适用于脚本化或共享部署：

```bat
setx VULCAN_SERVER_URL "https://vulcan.example.com"
setx VULCAN_API_TOKEN "your-shared-token"
```

非本机地址必须使用 HTTPS，除非在可信局域网内设置 `VULCAN_ALLOW_INSECURE=true`。

### 参数调节

- [`providers.py`](server/services/providers.py) 中的 `temperature 0.05`、`top_p 0.95`、`max_tokens 2048` 控制模型调用。
- [`config.py`](server/config.py) 中的 `MAX_REPAIR_ATTEMPTS = 1` 控制校验失败后的回灌重试次数；设为 `0` 可关闭自动修正。
- [`config.py`](server/config.py) 中的 `LLM_TIMEOUT = 30` 控制服务端请求超时。
- `ApiClient` 使用 120 秒客户端超时，确保服务端能等完较慢的模型响应和一次自动修正。请保持它大于 `(MAX_REPAIR_ATTEMPTS + 1) * LLM_TIMEOUT`。

## API 参考

### `GET /health`

无需鉴权的存活检查，插件中的**测试连接**按钮会调用它。响应返回当前配置的模型名称，且不要求 Bearer Token。

```json
{"status": "ok", "model": "gpt-oss-120b"}
```

### `POST /api/v1/generate`

请求：

```json
{
  "prompt": "前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔"
}
```

| 字段 | 类型 | 必填 | 说明 |
|---|---|---|---|
| `prompt` | string | 是 | 自然语言需求；超过 `MAX_PROMPT_LENGTH` 会被拒绝 |
| `language` | string | 否 | `zh`、`en` 或 `fr`；省略时从提示词自动识别 |
| `current_tree` | object | 否 | 开启修改模式。当前有效的特征树；服务端返回完整的修改后树。受 `MAX_TREE_LENGTH` 限制，并按模型响应的同一规则校验。 |
| `context` | object | 否 | 只读文档快照：`document_type`、`document_name`、`units`、`body_count`、`feature_count`、`bbox_mm`、`features` 和 `selection`。未知字段会被丢弃，受 `MAX_CONTEXT_LENGTH` 限制。 |

修改请求会附带当前特征树，并可选附带文档上下文：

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

成功——`200 OK`，返回特征树：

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

错误使用统一信封：

```json
{
  "message": "缺少必要字段: prompt",
  "status": "error"
}
```

| 状态码 | 触发条件 |
|---|---|
| `400` | 缺少、非字符串、过长或为空的 `prompt`；没有有效的特征信封；特征参数无效；或 `current_tree` / `context` 无效或超长 |
| `401` | 设置了 `VULCAN_API_TOKEN`，但 Bearer Token 缺失或错误 |
| `429` | 超过每 IP 限流 |
| `503` | 大模型提供商不可达，或请求超时 |
| `500` | 大模型响应无法解析，或其他服务端未知错误 |

**自带密钥请求头（可选）。** 插件可以针对单次请求覆盖服务端的提供商：

| 请求头 | 用途 |
|---|---|
| `X-LLM-API-Key` | 提供商密钥，仅用于本次请求 |
| `X-LLM-Base-URL` | OpenAI 兼容 Base URL；`VULCAN_ALLOW_CUSTOM_LLM_BASE_URL=false` 时忽略 |
| `X-LLM-Model` | 模型名称 |
| `X-LLM-Provider` | `openai` 或 `anthropic`，选择请求体格式；省略时回退到 `LLM_PROVIDER` |

未提供的请求头回退到 `QINIU_*` 与 `LLM_PROVIDER`。取值有长度上限，Base URL 必须以 `http` 或 `https` 开头，密钥和提示词都不会写入服务端日志。

### `POST /api/v1/generate/stream`

请求体和请求头与 `/api/v1/generate` 相同。响应为 `text/event-stream`，每个事件是一行 `data:`，内容为一个 JSON 对象。

| 事件 | 负载 |
|---|---|
| `delta` | `{"type":"delta","text":"..."}`，每个提供商的文本片段 |
| `status` | `{"type":"status","message":"...","attempt":1}`，服务端正在自动修正未通过校验的输出时 |
| `result` | `{"type":"result","data":{...},"meta":{"repair_attempts":0}}`，校验通过的特征树 |
| `error` | `{"type":"error","message":"...","status":400}`，请求或模型输出无效时 |

服务端会累积文本、解析 JSON，并执行与非流式端点相同的包络和特征校验。非流式响应通过 `X-Vulcan-Repair-Attempts` 响应头报告修正次数。

**隐私提示。** 可选的文档上下文会发送给所配置的模型提供商。它包含文档名、单位、包围盒、顶层特征名和选中对象的几何信息，不包含文件内容。

**安全提示。** 服务端支持可选的 Bearer Token 和每 IP 限流，但不终止 TLS，也没有用户账户。请保持 `HOST=127.0.0.1`，或放在 TLS 反向代理之后，设置 `VULCAN_API_TOKEN`，并且不要在生产环境开启 Flask 调试模式。

## 项目结构

```text
Vulcan/
├── README.md                     # 英文（默认）
├── README.zh-CN.md               # 简体中文
├── README.fr.md                  # 法文
├── SECURITY.md                   # 安全策略与密钥轮换
├── pyproject.toml                # Ruff、Black 与 mypy 配置
├── client/                       # 当前 C# / WPF 客户端
│   ├── Vulcan.SolidWorksClient/
│   │   ├── Core/                 #   SwAddIn——COM 注册与生命周期
│   │   ├── Models/               #   ModelData、DocumentContext——请求/响应类型
│   │   ├── Services/             #   ApiClient、ModelingWorkflow、SwModeler 分部类、
│   │   │                         #   ModelingEngine、运行历史、VulcanStatus、校验器
│   │   ├── UI/                   #   MainWindow、任务窗格、Settings、Preview、History、Status
│   │   ├── icons/                #   品牌图标与命令图标条
│   │   ├── ReferenceDLL/         #   SolidWorks 互操作程序集
│   │   ├── Vulcan Setup/         #   Inno Setup 安装包
│   │   ├── packaging/            #   install/uninstall 脚本
│   │   └── build_installer.ps1   #   暂存 dist 并构建安装包
│   └── tests/Vulcan.Client.Tests/ #   无额外依赖的校验器、工作流、请求与历史测试程序（CI）
├── server/                       # 当前 Flask 服务端
│   ├── app.py                    #   Flask 路由、鉴权与 SSE 封装
│   ├── config.py                 #   环境配置
│   ├── .env.example              #   提供商、鉴权与服务端配置模板
│   ├── Dockerfile                #   python:3.11-slim + gunicorn 镜像
│   ├── prompts/                  #   版本化的中/英/法系统提示词
│   ├── services/                 #   生成编排、请求解析、大模型客户端与特征校验器
│   ├── tests/                    #   pytest 测试
│   └── utils/                    #   日志、限流、语言识别与自定义异常
├── archive/                      # 历史代码归档
│   └── beta/                     #   旧版代码生成路线
│       ├── client-csharp-beta/   #     早期命令组/功能区原型
│       ├── client-python-beta/   #     使用 exec() 的 PyQt5 客户端
│       └── server-python-beta/   #     FastAPI + AsyncOpenAI 服务端
├── docs/
│   └── assets/                   #   三份 README 共用的配图、截图与 GIF
├── scripts/                      # 维护脚本
└── tools/                        # SolidWorksVerify 与演示媒体工具
```

**仓库说明。** 当前客户端位于 `client/Vulcan.SolidWorksClient`，其中 `Core/SwAddIn.cs` 负责 COM 注册与命令绑定。beta 已归档到 `archive/beta/`，不再维护。构建产物、日志、`.env` 和安装包负载都不进入 Git。

## 兼容性与当前范围

| 领域 | 状态 |
|---|---|
| SolidWorks | 已在 SolidWorks 2025 上构建并测试（`FeatureExtrusion3`、`FeatureCut4`、`FeatureRevolve`、`FeatureFillet3`、`InsertFeatureChamfer`）。旧版本可能需要调整参数或使用 UI 兜底，不在已测试矩阵内。 |
| 客户端平台 | 仅 Windows，x64，.NET Framework 4.8。 |
| 服务端平台 | Python 3.10–3.11；本地、Docker 或无头运行。 |
| 特征类型 | 已实现 `extrude`、`cut`、`revolve`、`fillet`、`chamfer`、`linear_pattern`、`circular_pattern`、`mirror`、`shell`、`draft`、`sweep`、`loft`、`rib`、`counterbore`、`countersink`、`hole_array`、`sketch`、`note`、`insert_component`、`drawing_view`、`base_flange`、`edit_dimension`；`configurations` 提供尺寸驱动零件族。 |
| 基准面 | 建模器支持前视、上视、右视基准面，并能解析中文、英文、法文名称。 |
| 校验 | 服务端检查响应信封并校验特征参数；信封反序列化和字段默认值位于 C# 客户端。 |
| 鉴权 | 支持可选的 Bearer Token（`VULCAN_API_TOKEN`）和每 IP 限流。TLS 与用户账户仍应由反向代理负责。 |
| 大模型质量 | 延迟和正确性取决于提供商；建议使用指令遵循能力强的模型。 |

## 故障排除

| 现象 | 可能原因 | 处理方式 |
|---|---|---|
| `Vulcan AI` 标签页不出现 | 插件未注册，或构建为 x86 | 构建 x64 Release 配置，以管理员身份运行 `install.bat` 或 `RegAsm`，重启 SolidWorks |
| “目标计算机积极拒绝连接” | 服务端未运行，或 `VULCAN_SERVER_URL` 错误 | 启动 `python app.py`；检查主机和端口；开放防火墙 |
| 没有活动文档 | SolidWorks 未打开零件 | 新建或打开零件文档后重试 |
| 草图出现但拉伸失败 | 互操作版本不匹配或 SolidWorks 状态异常 | 查看桌面 `Vulcan_Logs`；更新 `FeatureExtrusion3` 参数；生成时保持 SolidWorks 前台 |
| 圆角或倒角失败 | 半径/距离过大，或实体没有可选的边 | 减小数值，检查基体，并查看 `Vulcan_Logs` |
| 旋转失败 | 轮廓落在或穿过旋转轴 | 把 `center_x` 或 `center_y` 移离旋转轴 |
| 安装后服务端测试失败 | 缺少开发依赖 | 运行 `pip install -r requirements.txt -r requirements-dev.txt` |
| 大模型返回空或畸形响应 | 模型未遵守 JSON 契约 | 换用更强的模型，降低 `temperature`，检查 `vulcan_server.log` |
| 请求超时 | 模型耗时超过 30 秒 | 同时提高 `LLM_TIMEOUT` 和 `ApiClient` 超时 |
| 中文或法文需求理解偏差 | 模型缺乏多语言工程词汇 | 使用多语言模型；系统提示词为中文 |
| 构建时报 SolidWorks 引用错误 | `ReferenceDLL/` 与当前 SolidWorks 版本不匹配 | 用版本匹配的互操作程序集替换 `ReferenceDLL/` 中的文件 |
| 安装包注册失败 | SolidWorks 正在运行，或终端未提权 | 关闭 SolidWorks，以管理员身份重新运行安装包 |
| 设置对话框连不上服务端 | 地址错误、服务端未启动或 Token 不匹配 | 在对话框中使用**测试连接**；检查 `VULCAN_SERVER_URL` 与服务端控制台 |
| 提供商返回 `401` 或 `403` | 自带密钥无效、过期或无权访问该模型 | 在**设置**中重新填写密钥；检查提供商控制台 |
| 预览拒绝编辑后的 JSON | 修改后不再符合契约 | 保留 `feature_type`（或 `features`）和 `params` 对象；参见 JSON 契约 |
| 设置无法保存 | `%APPDATA%\Vulcan` 不可写，或 Windows 账户已切换 | 检查目录权限；密钥按 Windows 用户加密 |
| 重装后功能区不出现 | 旧注册仍指向之前的 DLL 路径 | 以管理员身份运行 `uninstall.bat` 后重新安装 |
| 命令图标空白或标签页为空 | DLL 旁缺少图标条，或 SolidWorks 缓存了旧命令组 | 重新运行安装包并确认 `icons\commands\strip_*.png` 存在；重启 SolidWorks |
| 模型生成但孔位不对 | 基准面或坐标约定与需求不一致 | 检查返回的 JSON；四角孔启发式按前视 X/Y 坐标工作 |

服务端日志写入工作目录下的 `vulcan_server.log`，按 5 MB 轮转，并且不进入 Git。INFO 级别只记录提示词长度；本地调试时可设置 `LOG_LEVEL=DEBUG` 记录完整内容。客户端日志写入桌面上的 `Vulcan_Logs/log_YYYYMMDD.txt`。

## 版本说明

README 保留版本说明，让文档描述与已发布代码保持一致。

### 1.4.0

- 新增多轮修改：预览窗口可以继续输入指令并发送 `current_tree`，服务端返回并校验完整的修改后特征树。
- 生成与修改请求可以附带文档上下文（单位、包围盒、特征名、选中对象），用于解析指代。
- 服务端在校验失败时把错误回灌给模型重试一次（`MAX_REPAIR_ATTEMPTS`），通过 `X-Vulcan-Repair-Attempts` 响应头报告次数，并在流式响应中发送 `status` 事件。
- 新增本机运行历史（最近 50 次），支持重放、复用需求、复制 JSON 和查看每次运行状态。
- 新增一键回滚最近一次生成：按创建顺序反向删除本次生成的特征。回滚不依赖 SolidWorks API undo；在 SolidWorks 2025 上，对分组创建的特征调用 API undo 会触发 `RPC_E_SERVERFAULT`。**修改本次结果**会先回滚再重新打开预览。
- 新增终止条件（`mid_plane`、`through_all`、`through_next`、双向 `depth2`）和圆角/倒角边筛选（`axis_x/y/z`、`circular`）。
- 新增 `edit_dimension`：从文档上下文读取驱动尺寸并修改，回滚恢复旧值；上下文现在包含特征尺寸。
- 新增 `plane_offset` 偏移基准面；拉伸和切除可在偏移面上草图，回滚会移除该基准面。
- 新增运行时几何验证与 BMP 快照：每次运行记录实体数、包围盒、体积和提示；结果窗口展示快照与指标，运行历史保留结果。
- 新增自由草图（`line`、`arc`、`circle`、`polyline`），拉伸/切除可通过 `seed` 引用。
- 新增标准米制孔：ISO 273 间隙孔（`close`/`normal`/`loose`）与常用底孔直径，通过 `thread`/`hole_style` 选择；暂不生成装饰螺纹。
- 新增尺寸驱动配置：顶层 `configurations` 按 `Feature.parameter` 覆盖命名特征尺寸；回滚会随运行删除这些配置。
- 新增工程图视图：`drawing_view` 插入已保存零件/装配体的标准视图，并从模型读取本地化视图名。
- 新增钣金基体法兰：`base_flange` 使用闭合轮廓、厚度和折弯半径，并由 SolidWorks 生成钣金与平板型式特征。
- 提示词契约升级为 `PROMPT_VERSION = "3.7.0"`，包含原生的修改、上下文、终止条件、边筛选、尺寸编辑、自由草图、标准孔、配置、工程图视图和钣金基体法兰提示。
- 任务面板新增标准孔、自由草图、零件族、钣金与工程图视图示例，并加入彩色状态横幅、忙碌进度、清空与 Ctrl+Enter 快捷键。
- 新增确定性演示 LLM、由真实 SolidWorks 运行生成的六组功能 GIF、任务面板/预览/结果截图，以及可复现的媒体脚本。
- 任务窗格与模态面板支持取消进行中的请求；生成与修改会提示服务端是否自动修正过输出。
- 客户端围绕共享的 `ModelingWorkflow` 重构，并把 3300 行建模器拆分为职责明确的 partial 文件；服务端把请求解析与生成从 `app.py` 拆分到独立服务。

### 1.3.0

- 新增原生 `linear_pattern`、`circular_pattern`、`mirror`、`shell`、`draft`、`sweep`、`loft`、`rib` 特征。
- 提示词契约升级到 `PROMPT_VERSION = "3.0.0"`，英文、中文、法文文档同步更新。
- 重做插件界面：共享主题、可缩放的提示面板（含示例与状态提示条）、带实时校验的深色 JSON 编辑器，以及分组显示、密钥默认掩码的设置对话框。
- 编辑后的 JSON 会在写入 SolidWorks 之前，按与服务端一致的规则在前端校验。
- 修复拔模 `propagation`、盲切兜底、四角孔坐标启发式、零件文档检查、抽壳结果校验、重复运行的 Feature 名称映射，以及线性阵列第二方向。
- 服务端拒绝同时包含 `feature_type` 与 `features` 的响应，并基于基体做简单几何校验：孔位范围、圆角与倒角尺寸、抽壳壁厚、阵列范围。
- 建模中止时客户端会报告已创建的特征数量；Release 构建不再需要管理员权限执行 COM 注册。
- 限流状态加入数量上限，新增可选可信代理模式修复反向代理下的客户端 IP，CI 加入 ruff、Black、mypy 和客户端校验器测试。
- 草图现在带驱动尺寸：圆直径、矩形长宽、多边形边长、槽口半径与中心距，以及筋和扫掠路径的线段长度。轮廓位置仍由坐标决定，椭圆轮廓暂只保留几何。
- 已在 SolidWorks 2025 SP0 上用自动化 COM 冒烟验证（`tools/SolidWorksVerify`）：请求尺寸会写为驱动尺寸，修改直径后重建几何同步更新。
- 新增 `counterbore`、`countersink`、`hole_array` 孔特征，以及装配体的 `insert_component` 和工程图的 `note`。
- 新增原生英文/法文提示词、可选 `language` 字段、`openai`/`anthropic` 提供商适配器，以及带客户端进度的 SSE 流式端点。
- 抽出 `ModelingEngine` 与 `IFeatureBackend` 接口，客户端 CI 可用假后端验证顺序、种子解析和部分失败报告。
- 新增任务窗格面板；面板命令优先打开窗格，窗格不可用时回退模态窗口。
- 修复盲切：使用双向 `FeatureCut4` 参数，并在失败时反向重试。
- 任务窗格通过 `SetParent` 承载 WPF 面板并可交互；面板命令在窗格不可用时回退模态面板。
- 建模期间客户端临时关闭 SolidWorks 的尺寸输入对话框，结束后恢复设置，草图尺寸无需手动确认。
- 新增 Vulcan CommandManager 工具栏与功能区标签页，为面板、示例、设置、连接测试、运行状态、日志、关于等命令提供独立图标，并在任务窗格加入快捷操作栏和显示服务端健康与最近运行的状态窗口。
- `Vulcan AI` 标签页改为每个命令独立分组，8 个命令自左向右单行排列，不再被折叠成多行网格；命令图标符号在固定 20px 方格内放大约 25%。
- README 配图更新为 SolidWorks 2025 实机截图（功能区标签页、任务窗格、状态窗口），并新增命令巡览与端到端生成 GIF。
- 品牌与界面统一为黑红极简体系：新的 V 标志、横幅、命令图标、安装向导配图与 WPF 主题，并同步更新截图和 GIF。

### 1.2.1

- 功能区、工具栏与命令按钮使用品牌多尺寸图标。
- 重绘提示面板、设置对话框与可编辑 JSON 预览。
- 安装包加入 GPLv3 许可页、现代向导、静默注册与卸载清理。
- 自带密钥（BYOK）设置使用 Windows DPAPI 加密保存。
- README 内嵌带说明条的安装、工作流与卸载 GIF。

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

路线图中的计划项已全部完成；后续工作通过 GitHub Issues 跟踪。

## 参与贡献

欢迎提交 Pull Request。重大改动请先开 Issue 讨论方案。

适合切入的方向：

- **特征：** 在 `SwModeler` 中增加新的特征类型和形状处理器。
- **提供商：** 进一步抽象 LLM 客户端，增加提供商适配器。
- **测试：** 扩展 Python 测试，并构建可在 CI 中运行的 COM 抽象。
- **文档：** 完善三份 README，或补充本地化截图与示例。

提交 PR 前，请运行 `pytest`、`pip-audit` 和客户端测试程序，至少完整跑通一条提示词，并确保 `.env`、日志和构建产物没有进入提交。项目采用 GPLv3，贡献按同一许可证接受。

## 许可证

本项目遵循 **GNU General Public License v3.0** 分发。衍生作品必须同样以 GPLv3 开源。完整条款见 [LICENSE](LICENSE)。

---

<p align="center">
  <sub>由 <a href="https://github.com/Robusr">Robusr</a> 构建——因为学 SolidWorks 不应该需要一本 200 页的手册。</sub>
</p>
