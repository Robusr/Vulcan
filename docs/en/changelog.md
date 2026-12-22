# Changelog

Release history. See the [release checklist](release.md) for packaging and tagging.

## Archive

- 2026-12-22: The repository was archived and made read-only. With the December 2026 releases of OpenAI's GPT-Ada and Anthropic's Claude Opus 5.6, the maintainer decided to let the project rest at its last complete release rather than keep pace with new frontier models. Version 1.4.0 is the final release; no further features, fixes, dependency updates, or security patches will be published. The code and guides remain available for reference and for forking under the GPLv3; see `ARCHIVE.md` in the repository root.

## Versions

### 1.4.0

- Split the documentation into a trilingual `docs/en`, `docs/zh`, and `docs/fr` site with a portal, JSON Schema, OpenAPI spec, changelog, contributing guide, upgrade guide, and docs link checker.
- Fixed add-in registration for SolidWorks 2025: the installer now writes the versioned `InprocServer32` `CodeBase` and removes stale version subkeys, which previously made SolidWorks bind to an older assembly.
- Added iterative revision: the preview window accepts follow-up instructions and sends `current_tree`; the server returns and validates the complete revised tree.
- Generate and revision requests can carry a document context (units, bounding box, feature names, selection) for reference resolution.
- The server retries a rejected model output once with the validator errors (`MAX_REPAIR_ATTEMPTS`), reports `X-Vulcan-Repair-Attempts`, and streams a `status` event.
- Added local run history (last 50) with replay, prompt reuse, JSON copy, and per-run status.
- Added one-step rollback of the last generation by removing the features the run created, in reverse order. It does not rely on SolidWorks API undo, which faults on grouped feature creation in SolidWorks 2025. **修改本次结果** rolls back and reopens the preview.
- Added termination controls (`mid_plane`, `through_all`, `through_next`, and two-sided `depth2`) plus selective fillet/chamfer edges (`axis_x/y/z`, `circular`).
- Added `edit_dimension` for changing existing driving dimensions from the document context; rollback restores the previous values. The context now includes feature dimensions.
- Added `plane_offset` for offset datum planes; extrusion and cuts can sketch on the offset plane, and rollback removes it.
- Added runtime geometry verification and BMP snapshots: each run records body count, bounding box, volume, and warnings; the result window shows the snapshot and metrics, and run history keeps the result.
- Added freeform sketches (`line`, `arc`, `circle`, `polyline`) that extrude/cut can reference with `seed`.
- Added standard metric holes: ISO 273 clearance sizes (`close`/`normal`/`loose`) and common tap-drill diameters via `thread`/`hole_style`; cosmetic thread annotations are not created yet.
- Added dimension-driven configurations: a top-level `configurations` array overrides named feature dimensions per SolidWorks configuration; rollback removes the configurations with the run.
- Added drawing views: `drawing_view` inserts a standard view of a saved part or assembly and resolves localized view names from the model.
- Added sheet metal base flanges: `base_flange` uses a closed profile, thickness, and bend radius, and lets SolidWorks generate the sheet-metal and flat-pattern features.
- The prompt contract is now `PROMPT_VERSION = "3.7.0"` with native revision, context, termination, edge-filter, dimension-edit, sketch, standard-hole, configuration, drawing-view, and base-flange guidance.
- Refreshed the task pane with feature examples for standard holes, freeform sketches, part families, sheet metal, and drawing views; added a colored status banner, busy progress bar, clear action, and Ctrl+Enter shortcut.
- Added a deterministic demo LLM, a six-GIF feature gallery from real SolidWorks runs, refreshed task-pane/preview/result screenshots, and reproducible media scripts.
- The task-pane and modal panels can cancel an in-flight request; generation and revision show when the server repaired its own output.
- Refactored the client around a shared `ModelingWorkflow` and split the 3,300-line modeler into focused partial files; split server request parsing and generation out of `app.py`.

### 1.3.0

- Added native `linear_pattern`, `circular_pattern`, `mirror`, `shell`, `draft`, `sweep`, `loft`, and `rib` features.
- Raised the prompt contract to `PROMPT_VERSION = "3.0.0"` and updated the English, Chinese, and French documentation.
- Refreshed the add-in UI with a shared theme, a resizable prompt panel with examples, a dark JSON editor with live validation, and a grouped settings dialog with masked secrets.
- Edited JSON is now validated client-side against the same rules as the server before SolidWorks is touched.
- Fixed draft `propagation`, blind-cut fallback, four-hole coordinate heuristics, part-document checks, shell verification, repeated-run feature naming, and the second direction of linear patterns.
- The server now rejects responses that mix `feature_type` with `features`, and validates simple geometry against the base block: hole bounds, fillet and chamfer size, shell thickness, and pattern extent.
- The client reports how many features were created when a run aborts, and Release builds no longer require an elevated COM registration step.
- Rate-limit state is bounded, an optional trusted-proxy mode fixes client IPs behind a reverse proxy, and CI now runs ruff, Black, mypy, and the client validator tests.
- Sketches now carry driving dimensions: circle diameter, rectangle length and width, polygon side length, slot radius and center-distance, and line length for rib and sweep paths. Profile position still comes from coordinates, and ellipse profiles stay geometry-only.
- Verified against SolidWorks 2025 SP0 with an automated COM smoke run (`tools/SolidWorksVerify`): requested sizes appear as dimensions and editing a diameter rebuilds the body.
- Added `counterbore`, `countersink`, and `hole_array` hole features, plus `insert_component` for assemblies and `note` for drawing annotations.
- Added native English and French prompts, an optional `language` field, provider adapters for `openai` and `anthropic`, and an SSE streaming endpoint with client-side progress.
- Extracted `ModelingEngine` behind an `IFeatureBackend` seam so client CI runs sequencing, seed resolution, and partial-failure checks with a fake backend.
- Added a task pane panel; the pane command opens the pane and falls back to the modal window when the pane is unavailable.
- Fixed blind cuts by using bidirectional `FeatureCut4` parameters with an opposite-direction retry.
- The task pane hosts the WPF panel through `SetParent` and stays interactive; the pane command falls back to the modal panel if hosting fails.
- During a modeling run the client temporarily disables SolidWorks’ dimension input dialog and restores the preference afterwards, so sketch dimensions are added without manual confirmation.
- Added a Vulcan CommandManager toolbar and ribbon tab with per-command icons (pane, examples, settings, connection test, status, logs, about), plus a task pane quick-action bar and a status window showing server health and the last run.
- The Vulcan AI tab now gives every command its own tab box, keeping all eight commands in one left-to-right row instead of collapsing into a grid; the command glyphs are also about 25% larger inside the fixed 20 px tiles.
- Refreshed the README media with real SolidWorks 2025 screenshots of the ribbon tab, task pane, and status window, plus command-tour and end-to-end generation GIFs.
- Unified the brand and UI around a black-and-red minimal system: new V mark, banners, command icons, installer artwork, WPF theme, and refreshed screenshots and GIFs.

### 1.2.1

- Branded multi-size icons on the ribbon, toolbar, and command buttons.
- Restyled prompt panel, settings dialog, and editable JSON preview.
- GPLv3 installer with a license page, modern wizard, silent registration, and uninstall cleanup.
- Bring-your-own-key settings stored with Windows DPAPI.
- Captioned install, workflow, and uninstall GIFs in this README.
