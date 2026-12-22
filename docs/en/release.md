# Release checklist

Use this checklist for every local or GitHub release.

> **Archived.** Version 1.4.0 is the final release and no further release will be published. This checklist is kept as a reference for forks.

## 1. Prepare the version

- Bump `AssemblyVersion`/`AssemblyFileVersion` in the client.
- Bump `AppVersion`, `OutputBaseFilename`, and `VersionInfo*` in `Vulcan setup.iss`.
- Update the main-window version label.
- Update installer names in the three READMEs and the version in `CHANGELOG.md`.
- Confirm the prompt version and the client/server test counts.

## 2. Verify

```bat
msbuild client\Vulcan.SolidWorksClient\Vulcan.SolidWorksClient.sln /p:Configuration=Release /p:Platform=x64
client\tests\Vulcan.Client.Tests\bin\x64\Release\Vulcan.Client.Tests.exe
python -m pytest server\tests -q
tools\SolidWorksVerify\bin\SwVerify.exe
python scripts\check_docs.py
```

## 3. Build artifacts

```bat
cd client\Vulcan.SolidWorksClient
powershell -ExecutionPolicy Bypass -File .\build_installer.ps1
```

Create `Vulcan-<version>-portable.zip` from `client\Vulcan.SolidWorksClient\dist`.

The installer must be rebuilt after any change to `packaging\install.bat`. It writes the versioned `InprocServer32` `CodeBase` and removes stale version subkeys; without this, SolidWorks 2025 can keep binding to an older assembly.

## 4. Checksums and tag

```powershell
Get-FileHash "client\Vulcan.SolidWorksClient\Vulcan Setup\Output\Vulcan-Setup-<version>.exe" -Algorithm SHA256
Get-FileHash "client\Vulcan.SolidWorksClient\Vulcan Setup\Output\Vulcan-<version>-portable.zip" -Algorithm SHA256
git tag -a v<version> -m "Vulcan <version>"
```

## 5. GitHub release (optional)

Create the release as a **draft** first, upload both assets, verify the downloaded checksums, then publish. Do not delete a published release just to fix an asset: deleting the release can make its tag unusable under immutable-release rules. Pushing the release tag also deploys that version's documentation to the docs site; the `latest` version tracks `main`.

## 6. Post-release

- Confirm the README links point at the published assets.
- Keep the installer and portable zip checksums in the release notes.
- Record the prompt version, default model, and known limitations.
