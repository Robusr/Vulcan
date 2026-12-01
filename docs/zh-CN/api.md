# API 参考

<p align="center"><a href="index.md">文档</a> · <a href="../index.md">文档首页</a> · <a href="../en/api.md">English</a> · <a href="../fr/api.md">Français</a></p>

机器可读规范：[openapi.yaml](https://github.com/Robusr/Vulcan/blob/main/docs/openapi.yaml)。


## 端点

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
