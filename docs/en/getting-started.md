# Getting started

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Home</a> · <a href="../zh-CN/getting-started.md">简体中文</a> · <a href="../fr/getting-started.md">Français</a></p>

The five-minute quick start is in the README; this page covers the full walkthrough and install/upgrade path.


## Operation walkthrough

This section maps every entity you touch, from the installer to the feature tree.

### 1. Install

1. Run `Vulcan-Setup-1.4.0.exe`. Accept the administrator prompt, read the GPLv3 page, and keep the default `{autopf}\Vulcan` folder.
2. The installer copies the add-in, its dependencies, the icon set, and `install.bat` / `uninstall.bat`, then runs `install.bat /quiet` to register the x64 add-in with `RegAsm`.
3. Alternatively, extract `Vulcan-1.4.0-portable.zip` and run `install.bat` as administrator.
4. Restart SolidWorks.

### 2. Open the panel

| Entity | Where | What it does |
|---|---|---|
| `Vulcan AI` tab | CommandManager, last tab | Eight commands in a single left-to-right row: pane, cylinder example, plate example, settings, connection test, status, logs, and about |
| `Vulcan AI` toolbar | SolidWorks toolbar area | The same eight commands with per-command icons |
| `Vulcan AI` task pane | Right dock | Primary prompt surface with quick actions, the generate button, and a live status line |
| Fallback panel | Center of SolidWorks | Modal 680 × 520 panel used only when the task pane cannot be created |
| Status window | Opened by **状态** | Server health, last action, feature count, and last error |

### 3. Configure the server

Click the gear button (top-right of the panel). The dialog contains two grouped sections, six fields, and four buttons.

| Field | Meaning |
|---|---|
| 服务端地址 | Vulcan server URL; default `http://127.0.0.1:5000` |
| 服务端 Token | Matches `VULCAN_API_TOKEN` when the server requires a bearer token |
| LLM API Key | Your own provider key (BYOK); leave empty to use the server's key |
| LLM Base URL | OpenAI-compatible base URL for your provider |
| 服务商 | `openai` or `anthropic`; selects the request shape sent to your provider |
| 模型名称 | Model name, for example `gpt-4o-mini` |

| Button | Behavior |
|---|---|
| 测试连接 | Calls `GET /health` and prints the response in the dialog |
| 打开日志目录 | Opens `Desktop\Vulcan_Logs` |
| 取消 | Closes without saving |
| 保存 | Writes `%APPDATA%\Vulcan\settings.json`; the token and BYOK key are DPAPI-encrypted |

### 4. Describe the part

Type a request into the white input card, for example `在前视基准面拉伸一个直径40，高度60的圆柱体`. The quick-action chips above it fill the cylinder or plate example, test the server, open the status window, or open the log folder. **开始生成** streams `POST /api/v1/generate/stream` and reports progress; if streaming fails, the client falls back to the non-streaming endpoint.

### 5. Review and edit the JSON

The **检查并编辑建模参数** window shows the original request, a JSON editor with live validation, and the 格式化, 恢复原始, 执行建模, and 取消 buttons.

| Entity | Behavior |
|---|---|
| JSON editor | Dark editor with live validation; must keep `feature_type` (or `features[]`) and a valid `params` object |
| 执行建模 | Validates the edited JSON, closes the preview, and runs the modeler |
| 取消 | Closes the preview; the document is untouched |

### 6. Inspect the result

The modeler creates native features (for the example: `凸台-拉伸1` plus its sketch), zooms to fit, and leaves a **模型生成完成。** status in the pane. Client logs are written to `Vulcan_Logs\log_YYYYMMDD.txt`; server logs to `vulcan_server.log`.


## Install, upgrade, and uninstall

### Requirements

| Component | Requirement |
|---|---|
| Operating system | Windows 10/11, x64 |
| CAD | SolidWorks 2025 (tested); older releases may need the UI fallback |
| Runtime | .NET Framework 4.8 |
| Server | A running Vulcan server, local or remote |

### Install

<p align="center">
  <img src="../assets/vulcan-install.gif" alt="Vulcan installer: welcome page, GPLv3 license, destination folder, and completion" width="100%">
</p>

1. Run `Vulcan-Setup-1.4.0.exe` and approve the administrator prompt.
2. Accept the GPLv3 license and keep the default `{autopf}\Vulcan` folder, or choose another.
3. The installer copies the add-in, dependencies, and icons, then runs `install.bat /quiet` to register the x64 add-in with `RegAsm`.
4. Restart SolidWorks; the `Vulcan AI` tab, toolbar, and task pane are available.

Silent install:

```bat
Vulcan-Setup-1.4.0.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

Portable alternative: extract `Vulcan-1.4.0-portable.zip` and run `install.bat` as administrator.

### Upgrade

Run a newer installer over the existing installation. The installer keeps the previous folder and re-registers the add-in; `%APPDATA%\Vulcan\settings.json` is not touched, so server URL, token, and BYOK fields survive the upgrade.

### Uninstall

<p align="center">
  <img src="../assets/vulcan-uninstall.gif" alt="Vulcan uninstaller confirmation dialog" width="72%">
</p>

1. Open **Settings → Apps → Installed apps**, find **Vulcan AI For SolidWorks**, and choose **Uninstall**. You can also run `C:\Program Files\Vulcan\unins000.exe`.
2. Confirm the removal. The uninstaller runs `uninstall.bat /quiet`, unregisters the add-in, deletes the install folder, and removes the SolidWorks add-in keys.
3. Restart SolidWorks. Settings in `%APPDATA%\Vulcan` and logs in `Desktop\Vulcan_Logs` are intentionally kept; delete them manually for a full wipe.

Silent uninstall:

```bat
"C:\Program Files\Vulcan\unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```
