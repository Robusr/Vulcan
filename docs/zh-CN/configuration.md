# 配置说明

<p align="center"><a href="index.md">文档</a> · <a href="../index.md">文档首页</a> · <a href="../en/configuration.md">English</a> · <a href="../fr/configuration.md">Français</a></p>


## 设置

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

- [`providers.py`](https://github.com/Robusr/Vulcan/blob/main/server/services/providers.py) 中的 `temperature 0.05`、`top_p 0.95`、`max_tokens 2048` 控制模型调用。
- [`config.py`](https://github.com/Robusr/Vulcan/blob/main/server/config.py) 中的 `MAX_REPAIR_ATTEMPTS = 1` 控制校验失败后的回灌重试次数；设为 `0` 可关闭自动修正。
- [`config.py`](https://github.com/Robusr/Vulcan/blob/main/server/config.py) 中的 `LLM_TIMEOUT = 30` 控制服务端请求超时。
- `ApiClient` 使用 120 秒客户端超时，确保服务端能等完较慢的模型响应和一次自动修正。请保持它大于 `(MAX_REPAIR_ATTEMPTS + 1) * LLM_TIMEOUT`。
