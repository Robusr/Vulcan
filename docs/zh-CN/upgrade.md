# 升级指南

<p align="center"><a href="index.md">文档</a> · <a href="../index.md">文档首页</a> · <a href="../en/upgrade.md">English</a> · <a href="../fr/upgrade.md">Français</a></p>


## 1.3 到 1.4

Vulcan 1.4 保持相同的顶层 JSON 信封：单特征对象或 `features` 数组。新增字段都是可选的，已有提示词和保存的特征树仍可校验通过。

- **注册修复。** 1.4 安装包会写入版本化 `InprocServer32` 子键的 `CodeBase`，并清理旧版本子键。缺少这一步时，即使 RegAsm 已注册 1.4.0，SolidWorks 2025 仍可能绑定旧程序集。
- **新特征类型。** 自由草图 `sketch`、标准孔 `thread`/`hole_style`/`fit`、`configurations`、`drawing_view` 与 `base_flange`。
- **提示词契约 3.7.0。** 中/英/法提示词已记录新类型、`seed` 与配置语法。
- **UI。** 任务面板新增示例、彩色状态与忙碌进度，预览/结果窗口也已刷新。

## 步骤

1. 关闭 SolidWorks。
2. 运行 `Vulcan-Setup-1.4.0.exe`，允许管理员权限。安装包会重新注册插件并清理旧版本子键。
3. 启动 SolidWorks 并打开零件，确认 **Vulcan AI** 标签页；任务面板通过 **面板** 打开。
4. 如果服务端地址、Token 或提供商有变化，重新检查设置对话框。设置保存在 `%APPDATA%\Vulcan\settings.json`。
5. 在生产中使用配置或工程图视图前，先阅读已知限制。

如果标签页仍不出现，确认当前用户的 `AddInsStartup` 已启用，然后重新运行安装包。不要手动修改旧的 `1.3.0.0` 子键；1.4 安装包会删除它。

## 回滚

运行卸载程序，再安装旧版本。`%APPDATA%\Vulcan` 下的本地设置、历史与快照不会被卸载程序删除；需要时自行备份或清理。
