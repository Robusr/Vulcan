# 发布检查清单

本地或 GitHub 发布都按此清单执行。

> **已归档。** 1.4.0 是最终版本，不再发布新版本。本清单作为 Fork 后的参考保留。

## 1. 准备版本

- 递增客户端中的 `AssemblyVersion`/`AssemblyFileVersion`。
- 递增 `Vulcan setup.iss` 中的 `AppVersion`、`OutputBaseFilename` 与 `VersionInfo*`。
- 更新主窗口的版本标签。
- 更新三份 README 中的安装包名称，以及 `CHANGELOG.md` 中的版本号。
- 确认提示词版本以及客户端/服务端的测试用例数量。

## 2. 验证

```bat
msbuild client\Vulcan.SolidWorksClient\Vulcan.SolidWorksClient.sln /p:Configuration=Release /p:Platform=x64
client\tests\Vulcan.Client.Tests\bin\x64\Release\Vulcan.Client.Tests.exe
python -m pytest server\tests -q
tools\SolidWorksVerify\bin\SwVerify.exe
python scripts\check_docs.py
```

## 3. 构建产物

```bat
cd client\Vulcan.SolidWorksClient
powershell -ExecutionPolicy Bypass -File .\build_installer.ps1
```

从 `client\Vulcan.SolidWorksClient\dist` 生成 `Vulcan-<version>-portable.zip`。

只要改动过 `packaging\install.bat`，就必须重新构建安装包。它会写入带版本号的 `InprocServer32` `CodeBase` 并清理过期的版本子键；否则 SolidWorks 2025 可能继续绑定旧版本的程序集。

## 4. 校验和与 tag

```powershell
Get-FileHash "client\Vulcan.SolidWorksClient\Vulcan Setup\Output\Vulcan-Setup-<version>.exe" -Algorithm SHA256
Get-FileHash "client\Vulcan.SolidWorksClient\Vulcan Setup\Output\Vulcan-<version>-portable.zip" -Algorithm SHA256
git tag -a v<version> -m "Vulcan <version>"
```

## 5. GitHub 发布（可选）

先创建 **草稿** Release，上传两个资产，核对下载后的校验和，再正式发布。不要为了修正资产而删除已发布的 Release：在不可变发布规则下，删除 Release 会使对应 tag 永久不可用。推送发布 tag 也会把该版本的文档部署到文档站；`latest` 版本跟随 `main`。

## 6. 发布之后

- 确认 README 中的链接指向已发布的资产。
- 在发布说明中保留安装包与便携包的校验和。
- 记录提示词版本、默认模型与已知限制。
