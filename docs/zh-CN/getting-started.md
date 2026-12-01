# 上手与安装

<p align="center"><a href="index.md">文档</a> · <a href="../index.md">文档首页</a> · <a href="../en/getting-started.md">English</a> · <a href="../fr/getting-started.md">Français</a></p>

五分钟快速开始见 README；本页覆盖完整操作演练与安装/升级路径。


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
  <img src="../assets/vulcan-install.gif" alt="Vulcan 安装向导：欢迎页、GPLv3 许可、目标目录与完成页" width="100%">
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
  <img src="../assets/vulcan-uninstall.gif" alt="Vulcan 卸载程序确认对话框" width="72%">
</p>

1. 打开 **设置 → 应用 → 已安装的应用**，找到 **Vulcan AI For SolidWorks** 并选择**卸载**；也可以运行 `C:\Program Files\Vulcan\unins000.exe`。
2. 确认移除。卸载程序执行 `uninstall.bat /quiet`，注销插件、删除安装目录，并清理 SolidWorks 插件注册表项。
3. 重启 SolidWorks。`%APPDATA%\Vulcan` 中的设置与桌面 `Vulcan_Logs` 中的日志会被保留；如需彻底清理请手动删除。

静默卸载：

```bat
"C:\Program Files\Vulcan\unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```
