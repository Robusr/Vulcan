# 演示与媒体工具

无需提供商密钥即可复现 README 素材。

## 确定性演示 LLM

`tools/demo_llm.py` 是一个兼容 OpenAI 的模拟服务，会根据提示词中的关键词返回一棵固定的特征树，支持普通响应与 SSE 流式响应。

```bat
python tools\demo_llm.py --port 5055
set QINIU_API_KEY=demo
set QINIU_BASE_URL=http://127.0.0.1:5055/v1
set QINIU_MODEL=vulcan-demo
python server\app.py
```

## 真实的 SolidWorks 截图

`SwVerify --capture <dir>` 会为每个场景保存一张截图，测试集覆盖 33 个场景。

```bat
msbuild tools\SolidWorksVerify\SwVerify.csproj /p:Configuration=Release /p:Platform=x64
tools\SolidWorksVerify\bin\SwVerify.exe --capture build\captures
python tools\build_feature_gifs.py --captures build\captures --out docs\assets
```

## 界面截图与 GIF

`tools/UiShot` 会把生产环境使用的 WPF 控件渲染成 PNG 帧。当前 README 的界面图片与工作流 GIF 截取自实际安装的插件；UiShot 仍适用于可复现的界面回归截图。

```bat
dotnet build tools\UiShot\UiShot.csproj
tools\UiShot\bin\Debug\net48\UiShot.exe build\ui-frames docs\assets
```

## 新增功能演示

1. 在 `tools/demo_llm.py` 中为提示词添加一棵确定性的特征树。
2. 在任务窗格中添加示例按钮；若文档类型不同，还要补充对应的可用性规则。
3. 添加一个 `SwVerify` 场景及截图名称。
4. 使用 `build_feature_gifs.py` 重新生成对应的功能 GIF。
5. 同步更新三份 README 中的功能画廊与图注。
