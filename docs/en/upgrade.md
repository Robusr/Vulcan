# Upgrade guide

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Home</a> · <a href="../zh-CN/upgrade.md">简体中文</a> · <a href="../fr/upgrade.md">Français</a></p>


## 1.3 to 1.4

Vulcan 1.4 keeps the same top-level JSON envelope: a single feature object or a `features` array. New fields are optional, so existing prompts and saved trees continue to validate.

- **Registration fix.** The 1.4 installer writes the versioned `InprocServer32` `CodeBase` and removes stale version subkeys. Without this, SolidWorks 2025 can keep binding to an older Vulcan assembly even after RegAsm registers 1.4.0.
- **New feature types.** Freeform `sketch`, standard-hole `thread`/`hole_style`/`fit`, `configurations`, `drawing_view`, and `base_flange`.
- **Prompt contract 3.7.0.** The zh/en/fr prompts document the new types and the `seed` and configuration syntax.
- **UI.** New task-pane examples, colored status, busy progress, and refreshed preview/result windows.

## Steps

1. Close SolidWorks.
2. Run `Vulcan-Setup-1.4.0.exe` and approve elevation. The installer re-registers the add-in and cleans old version subkeys.
3. Start SolidWorks and open a part. Confirm the **Vulcan AI** tab; the task pane opens from **面板**.
4. Re-check the settings dialog if the server URL, token, or provider changed. Settings remain in `%APPDATA%\Vulcan\settings.json`.
5. Review the known limitations before using configurations or drawing views in production.

If the tab is still missing, verify that the current user's `AddInsStartup` entry is enabled, then rerun the installer. Do not hand-edit an old `1.3.0.0` subkey; the 1.4 installer removes it.

## Rolling back

Run the uninstaller, then install the older package. Local settings, history, and snapshots under `%APPDATA%\Vulcan` are not deleted by the uninstaller; back them up or remove them explicitly.
