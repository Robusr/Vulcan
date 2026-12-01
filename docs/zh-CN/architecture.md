# 架构与设计

<p align="center"><a href="index.md">文档</a> · <a href="../index.md">文档首页</a> · <a href="../en/architecture.md">English</a> · <a href="../fr/architecture.md">Français</a></p>

README 展示部署组件；本页介绍请求生命周期、设计取舍与提示词工程。


## 请求生命周期

<p align="center">
  <img src="../assets/pipeline.svg" alt="跨客户端、服务端与模型三条泳道的七阶段请求生命周期，包含延迟与确认闸门" width="100%">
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


## 设计取舍

<p align="center">
  <img src="../assets/approach.svg" alt="Beta 代码生成路线与 Rebuild JSON 契约路线的对比" width="100%">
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

Vulcan 通过 [`system_prompt.py`](https://github.com/Robusr/Vulcan/blob/main/server/prompts/system_prompt.py) 提供这些上下文：基准面与坐标轴的映射、特征模式、形状专属字段、输出纪律，以及多特征模型的防重叠规则。

### API 优先，UI 兜底

SolidWorks 互操作接口对版本很敏感。建模器直接调用原生特征 API，包括 `FeatureExtrusion3`、`FeatureCut4`、`FeatureRevolve`、`FeatureFillet3` 和 `InsertFeatureChamfer`。如果拉伸或贯穿切除调用失败，兜底方案会激活 `RunCommand`，用模拟按键填写原生特征面板。盲切刻意不兜底：运行会在草图处停止，避免模拟深度切穿零件。

兜底方案是务实的，不是优雅的。生成模型时请保持 SolidWorks 在前台；如果兜底频繁触发，应视为需要更新互操作参数的信号。


## 提示词工程

提示词位于 [`server/prompts/`](https://github.com/Robusr/Vulcan/tree/main/server/prompts)，版本为 `PROMPT_VERSION = "3.7.0"`。中文、英文和法文提示词都是原生编写，而不是运行时翻译；服务端根据可选的 `language` 字段（`zh`、`en` 或 `fr`）选择，或从请求文本自动识别。每份提示词都编码五件事：

1. **输出纪律。** 只输出 JSON——没有 Markdown、没有解释、没有代码围栏。
2. **坐标规则。** 逐基准面的轴映射，并给出 200 × 100 × 20 基体与四个孔的完整示例。
3. **特征模式。** 所有受支持特征类型的必填/可选字段，以及形状专属参数。
4. **防重叠约束。** 多个相同特征必须使用不同坐标，绝不能堆在原点。
5. **基准面词汇。** 各语言提示词输出客户端可在任意 SolidWorks 界面解析的名称：中文 `前视基准面` / `上视基准面` / `右视基准面`，英文 `front` / `top` / `right`，法文 `front` / `dessus` / `droite`。

提示词与业务逻辑刻意分离，因此可以独立迭代，不必改动服务端。模型调用使用较低的温度，因为这项任务奖励一致性，而不是创造力。
