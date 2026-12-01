# 故障排除

<p align="center"><a href="index.md">文档</a> · <a href="../index.md">文档首页</a> · <a href="../en/troubleshooting.md">English</a> · <a href="../fr/troubleshooting.md">Français</a></p>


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
