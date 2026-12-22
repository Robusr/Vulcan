# 开发与测试

> **已归档。** Vulcan 不再接受改动。本页作为 Fork 后的参考保留；下方的测试、工作流与约定对应最终版本 1.4.0。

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
│   ├── en/ zh/ fr/               #   各语言指南（MkDocs Material 站点）
│   └── assets/                   #   三份 README 共用的配图、截图与 GIF
├── overrides/                    # 主题覆盖：分享元数据
├── mkdocs.yml                    # 文档站配置：语言、导航、mike 版本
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
