# 版本说明

<p align="center"><a href="index.md">文档</a> · <a href="../index.md">文档首页</a> · <a href="../en/changelog.md">English</a> · <a href="../fr/changelog.md">Français</a></p>


版本历史。打包与打 tag 见[发布检查清单](release.md)。

## 版本

### 1.4.0

- 文档拆分为 `docs/en`、`docs/zh-CN`、`docs/fr` 三语站点，新增门户、JSON Schema、OpenAPI、CHANGELOG、贡献指南、升级指南与文档链接检查器。
- 修复 SolidWorks 2025 插件注册：安装脚本会写入版本化 `InprocServer32` 子键的 `CodeBase`，并清理旧版本子键，避免 SolidWorks 继续绑定旧程序集。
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
