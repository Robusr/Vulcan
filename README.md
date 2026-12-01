<p align="center">
  <img src="docs/assets/logo.svg" alt="Vulcan logo" width="96" height="96">
</p>

<h1 align="center">Vulcan</h1>

<p align="center">
  <strong>Natural language in. Parametric SolidWorks geometry out.</strong><br>
  An AI add-in that turns a plain engineering request into editable SolidWorks features.
</p>

<p align="center">
  <a href="https://github.com/Robusr/Vulcan/stargazers"><img src="https://img.shields.io/github/stars/Robusr/Vulcan?style=flat-square&amp;color=e11d2e" alt="GitHub stars"></a>
  <a href="https://github.com/Robusr/Vulcan/network/members"><img src="https://img.shields.io/github/forks/Robusr/Vulcan?style=flat-square&amp;color=e11d2e" alt="GitHub forks"></a>
  <img src="https://img.shields.io/badge/SolidWorks-2025-e11d2e?style=flat-square" alt="SolidWorks 2025">
  <img src="https://img.shields.io/badge/.NET_Framework-4.8-512BD4?style=flat-square&amp;logo=dotnet&amp;logoColor=white" alt=".NET Framework 4.8">
  <img src="https://img.shields.io/badge/Python-3.10+-3776AB?style=flat-square&amp;logo=python&amp;logoColor=white" alt="Python 3.10+">
  <img src="https://img.shields.io/badge/Flask-3.1-000000?style=flat-square&amp;logo=flask&amp;logoColor=white" alt="Flask 3.1">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-GPLv3-blue?style=flat-square" alt="GPLv3"></a>
</p>

<p align="center">
  <a href="README.md"><strong>English</strong></a> ·
  <a href="README.zh-CN.md">简体中文</a> ·
  <a href="README.fr.md">Français</a>
</p>

<p align="center">
  <a href="#system-overview">Overview</a> ·
  <a href="#why-vulcan">Why Vulcan</a> ·
  <a href="#what-it-does">What it does</a> ·
  <a href="#capabilities">Capabilities</a> ·
  <a href="#system-architecture">Architecture</a> ·
  <a href="#the-json-contract">JSON contract</a> ·
  <a href="#quick-start">Quick start</a> ·
  <a href="#operation-walkthrough">Walkthrough</a> ·
  <a href="#install-upgrade-and-uninstall">Install</a> ·
  <a href="#testing">Testing</a> ·
  <a href="#configuration">Configuration</a> ·
  <a href="#api-reference">API</a> ·
  <a href="#release-notes">Release notes</a> ·
  <a href="#roadmap">Roadmap</a>
</p>

<p align="center">
  <img src="docs/assets/banner.svg" alt="Vulcan: natural language in, parametric geometry out" width="100%">
</p>

## System overview

<p align="center">
  <img src="docs/assets/system-overview.svg" alt="Vulcan system overview: describe on the client, parameterize on the server, execute deterministically in SolidWorks, with schema validation and human confirmation as the two gates" width="100%">
</p>

<p align="center">
  <sub>System overview. The model fills a typed schema; the server and client validate it, the client previews it, and the client executes native features. Two gates keep model output away from the document.</sub>
</p>

Vulcan is a closed loop with one contract in the middle. A request starts as a sentence in the SolidWorks task pane. The server turns it into a typed feature tree, the add-in shows that tree as editable JSON, and only a confirmed tree reaches the COM modeler. The model never executes code, and the document is never touched without a human confirmation.

## Why Vulcan

SolidWorks is precise, powerful, and famously click-heavy. A mounting plate with four holes can take a dozen operations: choose a plane, sketch a rectangle, add dimensions, exit the sketch, extrude, select a face, sketch circles, pattern them, and cut through all.

Vulcan compresses that sequence into one sentence. The name comes from the Roman god of fire and metalworking — the forge where raw material meets deliberate intent. Here the raw material is language, and the intent is a parametric feature tree.

The repository contains two generations of the idea:

- **`archive/beta/`** — the original proof of concept. The LLM generated Python code and the client executed it with `exec()`.
- **`client/` and `server/`** — the maintained architecture. The LLM returns a typed JSON feature tree and a C# add-in executes it deterministically.

This README focuses on `client/` and `server/`. The beta track is archived under `archive/beta/` for reference and design history.

## What it does

<p align="center">
  <img src="docs/assets/demo.svg" alt="Three panels: a Chinese prompt in the Vulcan panel, the editable JSON preview, and the resulting native cylinder feature tree" width="100%">
</p>

<p align="center">
  <sub>Worked example. A sentence becomes an editable JSON tree, then a native feature. The same contract accepts a base extrude followed by an ordered list of cuts.</sub>
</p>

<p align="center">
  <img src="docs/assets/solidworks-plate.gif" alt="Real SolidWorks 2025 output: a 200 x 100 x 20 mm mounting plate with four through holes and filleted edges" width="100%">
</p>

<p align="center">
  <sub>Real SolidWorks 2025 output: a 200 × 100 × 20 mm plate with four 10 mm through holes and filleted edges. Captured from the local test harness.</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-workflow.gif" alt="Vulcan task pane with feature examples, a busy state, and a colored success status" width="42%">
</p>

<p align="center">
  <sub>The refreshed task pane: feature examples, quick tools, busy progress, and colored status. The task-pane, preview, result, and ribbon screenshots are captured from the running add-in in SolidWorks 2025; the feature gallery below uses real modeling runs.</sub>
</p>


1. **Describe the part.** Write a request in the add-in panel. Multilingual models handle Chinese, English, and French input; the system prompt itself is written in Chinese.
2. **The model fills a schema.** The server prepends a versioned SolidWorks domain prompt and calls any OpenAI-compatible endpoint. The model returns JSON, not code.
3. **The add-in builds it.** The C# client deserializes the tree, draws sketches, and calls the native SolidWorks feature APIs. The result is a native feature tree you can edit.

## Capabilities

| Capability | What it means |
|---|---|
| Natural-language modeling | One request becomes an ordered feature tree with a base and subsequent features. |
| Native output | Editable SolidWorks features, not a mesh, a macro, or a generated script. |
| Structured contract | A JSON envelope carrying extrude, cut, revolve, fillet, chamfer, patterns, mirror, shell, draft, sweep, loft, rib, holes, notes, and assembly inserts; millimetres in, metres at the COM boundary. |
| Shape library | Circle, rectangle, polygon, ellipse, and slot profiles. |
| Feature library | Extrude, cut, revolve, fillet, chamfer, linear and circular patterns, mirror, shell, draft, sweep, loft, rib, counterbore, countersink, hole arrays, drawing notes, and assembly inserts. |
| Termination and edge controls | Blind, mid-plane, through-all, and through-next termination; two-sided depths; fillets and chamfers can target all edges, one axis, or circular edges. |
| Existing dimension editing | Read driving dimensions from the document context and apply `edit_dimension` changes without rebuilding the part; rollback restores the previous values. |
| Reference geometry | Offset a datum plane along its normal and sketch on it for bosses and cuts. |
| Freeform sketches and standard holes | Draw line, arc, circle, and polyline profiles and extrude/cut them by seed; ISO 273 clearance holes and metric tap-drill sizes via `thread`. |
| Configurations and part families | Create dimension-driven SolidWorks configurations from one feature tree; override `Feature.parameter` values per configuration and roll them back with the run. |
| Drawing views | Insert a standard front/top/right/isometric view of a saved part or assembly on the current drawing sheet. |
| Sheet metal base flange | Create a base flange from a closed profile with a specified thickness and bend radius; SolidWorks generates the sheet-metal and flat-pattern features. |
| Runtime verification and snapshots | After each run, capture body count, bounding box, volume, and a BMP snapshot; warnings flag missing bodies, empty bounds, and volume changes that contradict the feature types. |
| Hole placement | Explicit `center_x` and `center_y`, `through_all`, and a four-corner heuristic that reads the original Chinese, English, or French prompt. |
| Provider freedom | OpenAI, Anthropic, DeepSeek, Qwen, Qiniu Cloud, vLLM, Ollama, or any compatible endpoint. |
| Portable server | Runs locally, in Docker, or behind a tunnel; only the client needs Windows. |
| Debuggable pipeline | No `exec()` in the release track; each stage is logged and typed. |
| API-first execution | Native feature APIs first. Extrusion and through-cut failures fall back to a keyboard-driven native panel; blind cuts stop instead, so a failed cut cannot silently cut through the part. |
| Bring your own key | Set the provider key, base URL, and model in the add-in settings dialog. The key is DPAPI-encrypted on your machine and sent only to your Vulcan server, for the duration of a request. |
| Editable preview | Every response opens in an editable JSON preview. Nothing reaches SolidWorks until you review and confirm the feature tree. |
| Iterative revision | Continue with a follow-up instruction in the preview window; the server receives the current tree and returns a complete revised tree, never a delta. |
| Document context | Units, bounding box, existing feature names, and the current selection travel with the request so the model can resolve references such as "this part" or "the selected face". |
| Self-repair | A rejected model output is retried once with the validator errors fed back; the response reports how many repairs ran. |
| Run history and rollback | The last 50 runs are stored locally. A past tree can be replayed, and the features created by a run can be removed in one rollback action. |
| CommandManager tools | Eight commands on the Vulcan AI tab and toolbar (pane, both examples, settings, connection test, status, logs, about), task pane quick actions, and a status window with live health and the last run. |
| Quiet install and uninstall | The installer self-elevates, registers the x64 add-in with `RegAsm`, and uninstalls cleanly without leaving a stale registration behind. |

## Feature gallery

Every GIF below is assembled from real SolidWorks 2025 captures produced by the `SwVerify` harness; each frame is a completed model with its native feature tree.

<p align="center">
  <img src="docs/assets/feature-basic.gif" alt="Core modeling: cylinder, plate with four holes, mid-plane and two-sided extrudes, cuts, slot, polygon, revolve, ellipse, sweep, counterbore, countersink, and hole array" width="49%">
  <img src="docs/assets/feature-edit-rollback.gif" alt="Editing and rollback: driving dimension edit, hole diameter edit, offset planes, runtime verification, and one-step rollback" width="49%">
</p>

<p align="center">
  <img src="docs/assets/feature-freeform-holes.gif" alt="Freeform polyline sketch extruded by seed, and ISO 273 clearance and tap-drill holes" width="49%">
  <img src="docs/assets/feature-configurations.gif" alt="Dimension-driven configurations L80, W40, and H12" width="49%">
</p>

<p align="center">
  <img src="docs/assets/feature-drawing-sheetmetal.gif" alt="Drawing annotation, localized standard drawing view, and sheet metal base flange" width="49%">
  <img src="docs/assets/feature-finishing-assembly.gif" alt="Selective fillet, circular-edge chamfer, and assembly component insert" width="49%">
</p>

<p align="center">
  <sub>Core modeling, editing and rollback, freeform and standard holes, configurations, drawing and sheet metal, finishing and assembly. Each group is a separate GIF so it can be read or embedded independently.</sub>
</p>

## System architecture

The [system overview](#system-overview) shows the conceptual loop; this section describes the deployed components.

<p align="center">
  <img src="docs/assets/architecture.svg" alt="Vulcan system architecture: Windows client, Python server, LLM provider, joined by one typed contract" width="100%">
</p>

<p align="center">
  <sub>Component view. Three processes joined by one typed contract; the client always runs beside SolidWorks.</sub>
</p>

| Layer | Stack | Responsibility |
|---|---|---|
| Client | C# / WPF / .NET Framework 4.8 | `Vulcan AI` CommandManager tab, task pane, status window, DPAPI settings, editable JSON preview, COM execution |
| Transport | HTTP REST / JSON | `POST /api/v1/generate`, plus SSE streaming at `POST /api/v1/generate/stream` |
| Server | Python 3.10+ / Flask 3 | Prompt assembly, LLM call, envelope and parameter validation, error mapping |
| Model | OpenAI-compatible API or Anthropic Messages API | JSON feature tree generation |
| Deployment | Docker, reverse proxy, or bare metal | Server anywhere; client beside SolidWorks |

The add-in registers a `Vulcan AI` CommandManager tab for parts, assemblies, and drawings, with a toolbar, menu commands, and a docked task pane. Each command has its own icon. The task pane is the primary entry point; if it cannot be created, the add-in falls back to a modal WPF panel.

<p align="center">
  <img src="docs/assets/ui-toolbar-ribbon.png" alt="Vulcan AI CommandManager tab with eight commands and the docked task pane showing a plate prompt" width="100%">
</p>

<p align="center">
  <sub>The Vulcan AI tab and command group in SolidWorks 2025. Each command opens the task pane, a dialog, the log folder, or a status view.</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-command-tour.gif" alt="Command tour: cylinder example fills the prompt, plate example replaces it, and the status command opens the run status window" width="100%">
</p>

<p align="center">
  <sub>Command tour: one click fills a ready-to-run example, and the status command opens a window with live server health and the last run.</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-task-pane.png" alt="Refreshed Vulcan task pane with feature examples, quick tools, prompt, generate button, and colored status banner" width="36%">
  <img src="docs/assets/ui-status-window.png" alt="Vulcan status window showing server address, provider, connection health, last action, feature count, and update time" width="54%">
</p>

<p align="center">
  <sub>The docked task pane keeps feature examples and health checks one click away; the status window records the last action, feature count, and errors. Captured from the installed add-in.</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-preview.png" alt="Editable JSON preview with validation, revision input, and execute/cancel actions" width="49%">
  <img src="docs/assets/ui-result.png" alt="Run result window with a snapshot, geometry checks, bounding box, volume, and warnings" width="49%">
</p>

<p align="center">
  <sub>The preview window keeps the JSON editable and validates it before execution; the result window shows the snapshot, geometry checks, and warnings after a run. Captured from the installed add-in.</sub>
</p>

## Request lifecycle

<p align="center">
  <img src="docs/assets/pipeline.svg" alt="Seven-stage request lifecycle across client, server, and model lanes, with latency and the confirmation gate" width="100%">
</p>

<p align="center">
  <sub>Request lifecycle. Seven stages across three lanes; the model call dominates latency, and confirmation is the last gate before COM.</sub>
</p>

1. **Request.** The add-in sends `{ "prompt": "..." }` to the Flask server. When a document is open, it also sends a read-only `context` snapshot: units, bounding box, existing feature names, and the current selection.
2. **Prompt assembly.** The server prepends the versioned SolidWorks domain prompt to the user text.
3. **Model call.** Any OpenAI-compatible endpoint returns a JSON feature tree. The default request uses `temperature 0.05`, `top_p 0.95`, `max_tokens 2048`, and a 30-second timeout. The client uses the SSE endpoint and shows streamed progress; if streaming fails, it retries the non-streaming endpoint. The Anthropic adapter sends only `max_tokens`, because current Claude models reject `temperature` and `top_p`.
4. **Recovery.** The server strips markdown code fences, then extracts the first `{` through the last `}` before parsing.
5. **Validation.** Flask checks the envelope and validates feature parameters. If validation fails, the server retries once with the errors and the previous output fed back to the model (`MAX_REPAIR_ATTEMPTS`). The C# client deserializes the envelope into typed model classes, then reads parameters from a dictionary and applies modeler defaults.
6. **Preview, edit, and refine.** The add-in opens the feature tree in an editable JSON window; nothing is written until you confirm. A follow-up instruction in the same window sends `current_tree` and replaces the preview with the complete revised tree.
7. **Execution.** `SwModeler` draws the sketch, selects it, and calls the native feature APIs, including `FeatureExtrusion3`, `FeatureCut4`, `FeatureRevolve`, `FeatureFillet3`, and `InsertFeatureChamfer`. Extrusion and through-cut failures use a keyboard-driven fallback to the native SolidWorks feature panel. A blind cut that fails at the API stops the run instead of falling back, because a simulated cut could go through the part.

The model call dominates latency. Everything else is local and usually measured in milliseconds.

## The JSON contract

<p align="center">
  <img src="docs/assets/contract.svg" alt="Annotated JSON feature tree with envelope, feature order, shape parameters, units and placement, and the feature library" width="100%">
</p>

<p align="center">
  <sub>Data contract. A nineteen-line response is enough to describe an ordered, parametric feature tree.</sub>
</p>

### Envelope

A response is either a single feature:

```json
{
  "feature_type": "extrude",
  "name": "Cylinder",
  "params": {
    "plane": "前视基准面",
    "shape": "circle",
    "diameter": 50,
    "depth": 100
  }
}
```

or an ordered multi-feature model:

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
    },
    {
      "feature_type": "cut",
      "name": "Hole 1",
      "params": {
        "plane": "前视基准面",
        "shape": "circle",
        "diameter": 10,
        "depth": 20,
        "through_all": true,
        "center_x": 90,
        "center_y": 40
      }
    }
  ]
}
```

One of the four holes is shown. The full response repeats the `cut` feature with the other corner coordinates.

### Feature types

| Type | Purpose | Key parameters |
|---|---|---|
| `extrude` | Creates the base or adds material. | `plane`, `shape`, `depth`; optional `end_condition` (`blind` or `mid_plane`), `depth2`, `plane_offset`, `seed` |
| `cut` / `hole` | Removes material from the current solid. | `plane`, `shape`, `depth` unless `through_all` / `through_next`; optional `end_condition`, `depth2`, `plane_offset`, `seed`, `thread`, `hole_style`, `fit` |
| `revolve` | Revolves an offset profile around an axis. | `plane`, `shape`, profile dimensions, and `center_x` or `center_y` offset from the axis |
| `fillet` | Rounds selected edges of the current solid. | `radius`; optional `edges` |
| `chamfer` | Applies an equal-distance chamfer to selected edges. | `distance`; optional `edges` |
| `linear_pattern` | Repeats the current solid along a direction. | `direction`, `count`, `spacing`; optional `count2`, `spacing2`, `seed`, `flip` |
| `circular_pattern` | Repeats the current solid around an axis. | `axis`, `count`, `angle`; optional `equal_spacing`, `seed`, `flip` |
| `mirror` | Mirrors the current solid across a datum plane. | `plane`; optional `seed`, `merge` |
| `shell` | Hollows the solid with a wall thickness. | `thickness`; optional `remove_faces`, `outward` |
| `draft` | Applies a draft angle to selected faces. | `angle`; optional `faces`, `neutral_plane`, `propagation` |
| `sweep` | Sweeps a circular profile along a path. | `diameter`, `path_length`; optional `path_plane`, `path_shape` |
| `loft` | Lofts between two profiles. | `height`, `profile1`, `profile2`; optional `plane` |
| `rib` | Inserts a rib from an open sketch. | `thickness`, `length`; optional `plane`, `center_x`, `center_y`, `draft_angle`, `two_sided` |
| `counterbore` | Cuts a counterbored hole. | `hole_diameter`, `counterbore_diameter` (larger), `counterbore_depth`; hole `depth` or `through_all` |
| `countersink` | Cuts a countersunk hole. | `hole_diameter`, `countersink_diameter` (larger), optional `countersink_angle`; hole `depth` or `through_all` |
| `hole_array` | Cuts a row of identical holes. | `diameter` (or `thread`), `count`, `spacing`; optional `hole_style`, `fit`, `direction`, `angle`; hole `depth` or `through_all` |
| `sketch` | Draws a freeform sketch for a later extrude/cut. | `plane`, `segments`; optional `plane_offset`, `closed` |
| `note` | Adds a drawing annotation. Drawing documents only. | `text`; optional `x`, `y`, `height` |
| `insert_component` | Inserts a part or sub-assembly. Assembly documents only. | `path` (`.sldprt` or `.sldasm`); optional `x`, `y`, `z`, `fixed` |
| `drawing_view` | Inserts a model view on a drawing sheet. Drawing documents only. | `model_path` (`.sldprt` or `.sldasm`); optional `view`, `x`, `y`, `scale` |
| `base_flange` | Creates a sheet metal base flange. Part documents only. | `plane`, `shape`, shape dimensions, `thickness`; optional `radius`, `plane_offset`, `center_x`, `center_y`, `reverse` |
| `edit_dimension` | Changes a driving dimension that already exists. | `dimension` (exact `full_name` from context), `value` (mm); optional `target` |

### Configurations

A part-family request can add a top-level `configurations` array next to `features`:

```json
{
  "features": [
    {
      "feature_type": "extrude",
      "name": "Base",
      "params": {
        "plane": "front",
        "shape": "rectangle",
        "length": 100,
        "width": 60,
        "depth": 20
      }
    }
  ],
  "configurations": [
    { "name": "L80", "overrides": { "Base.length": 80 } },
    { "name": "W40", "overrides": { "Base.width": 40 } }
  ]
}
```

- `name` is unique and at most 128 characters; the response supports up to 20 configurations.
- `overrides` maps `"FeatureName.parameter"` to a millimetre value. The referenced feature must have a `name`.
- Supported roles are `extrude` rectangle `length`/`width`, `extrude` circle `diameter`, and `cut`/`hole` circle `diameter`.
- The client creates each configuration after the base tree, activates it, applies the overrides in that configuration only, rebuilds, and returns to the base configuration.
- Rollback deletes configurations created by the run together with its features and dimension edits.

### Feature schema

| Field | Type | Required | Notes |
|---|---|---|---|
| `feature_type` | string | yes | One of the types in the feature types table |
| `name` | string | no | Human-readable label used in logs and configuration override keys |
| `configurations` | array | no | Top-level sibling of `features`; dimension-driven configuration specs |
| `configurations[].name` | string | yes | Unique configuration name, at most 128 characters |
| `configurations[].overrides` | object | yes | `Feature.parameter` to millimetre value; non-empty |
| `params.model_path` | string | `drawing_view` only | Full path to a `.sldprt` or `.sldasm` model |
| `params.view` | string | no | Drawing view orientation: `front` (default), `back`, `left`, `right`, `top`, `bottom`, `isometric`, `trimetric`, `dimetric`, or `current` |
| `params.scale` | number | no | Drawing-view scale from 0.01 to 100; omit to use the sheet scale |
| `params.plane` | string | yes for sketch features | Requested datum plane; front, top, and right are supported |
| `params.shape` | string | yes for sketch features | `circle`, `rectangle`, `polygon`, `ellipse`, or `slot` |
| `params.depth` | number | yes for `blind` / `mid_plane`; optional for `through_all` / `through_next` | Depth in millimetres |
| `params.seed` | string | no | Name of a `sketch` feature to extrude/cut; omit `plane` and `shape` when used |
| `params.thread` | string | no | Standard metric thread: `M3`, `M4`, `M5`, `M6`, `M8`, `M10`, `M12`, `M16`, `M20`, or `M24`; replaces `diameter` |
| `params.hole_style` | string | no | `clearance` (default) or `tapped` (tap-drill diameter) |
| `params.fit` | string | no | `close`, `normal` (default), or `loose` for clearance holes |
| `params.segments` | array | `sketch` only | Line, arc, circle, or polyline segments in millimetres |
| `params.closed` | boolean | no | Close the freeform contour automatically |
| `params.through_all` | boolean | no | Legacy shortcut for `end_condition=through_all`; cuts in both directions when true |
| `params.end_condition` | string | no | `blind` (default) or `mid_plane` for `extrude`; `blind`, `mid_plane`, `through_all`, or `through_next` for cuts |
| `params.depth2` | number | no | Second-direction depth for a two-sided blind feature; not valid with `mid_plane` |
| `params.plane_offset` | number | no | Offset from the datum plane along its normal in millimetres; positive or negative |
| `params.edges` | string | no | Fillet/chamfer edge filter: `all` (default), `axis_x`, `axis_y`, `axis_z`, or `circular` |
| `params.center_x` | number | cuts in multi-hole models; revolve profiles | Sketch centre on the first sketch axis, in millimetres |
| `params.center_y` | number | cuts in multi-hole models; revolve profiles | Sketch centre on the second sketch axis, in millimetres |
| `params.thickness` | number | `base_flange` only | Sheet thickness in millimetres; shell uses its own `thickness` |
| `params.radius` | number | fillet only | Fillet radius or base-flange bend radius in millimetres |
| `params.reverse` | boolean | no | Thicken the base flange in the opposite direction |
| `params.distance` | number | chamfer only | Equal-distance chamfer in millimetres; applies to the selected edges |
| `params.angle` | number | no | Revolve angle in degrees; defaults to 360 |
| `params.axis` | string | no | Revolve axis, `x` or `y`; defaults to `y` |
| `params.draft_angle` | number | no | Draft angle in degrees for extrude/cut |
| `params.dimension` | string | `edit_dimension` only | Exact `full_name` from `context.features[].dimensions` |
| `params.value` | number | `edit_dimension` only | New dimension value in millimetres |
| `params.target` | string | no | Owning feature name, for readability |

### Shape parameters

| Shape | Required fields | Notes |
|---|---|---|
| `circle` | `diameter` | Millimetres |
| `rectangle` | `length`, `width` | Centred on `center_x`, `center_y` |
| `polygon` | `diameter`, `sides` | `sides` is clamped to 3–100 |
| `ellipse` | `major_axis`, `minor_axis` | Millimetres |
| `slot` | `length`, `width` | Straight slot; width is the end diameter |

Additional feature parameters:

- **`revolve`:** requires a sketch profile offset from the revolution axis. Set `center_x` or `center_y` to a non-zero value, and optionally set `axis` to `x` or `y` and `angle` to a value from 1 to 360 degrees.
- **`end_condition` / `depth2`:** `blind` uses `depth`; `mid_plane` is symmetric about the sketch plane; cuts also accept `through_all` and `through_next`, which ignore `depth`; `depth2` turns a blind feature into a two-sided feature. On a single solid body, `through_next` falls back to a through-all cut when SolidWorks cannot resolve the next face.
- **`plane_offset`:** creates a parallel datum plane at that offset and sketches there; `extrude` and `cut`/`hole` accept it. Positive and negative offsets follow the datum normal.
- **`fillet`:** requires `radius`; applies a constant-radius fillet to the selected edges. `edges` defaults to `all`; `axis_x`, `axis_y`, and `axis_z` select edges along that model axis, and `circular` selects circular edges.
- **`chamfer`:** requires `distance`; applies an equal-distance chamfer to the selected edges with the same `edges` filter.
- **`draft_angle`:** optional on `extrude` and `cut`, in degrees from -89 to 89.
- **`edit_dimension`:** changes a driving dimension that already exists. `dimension` must be the exact `full_name` from `context.features[].dimensions`; the client resolves it, rebuilds, and records the old value so rollback can restore it. Do not emit this type for a new feature.
- **`sketch`:** draws a freeform profile from `segments` (`line`, `arc`, `circle`, or `polyline`). Give the sketch a `name`; an `extrude` or `cut` references it with `seed` and omits `plane`/`shape`. `closed` adds the closing segment.
- **`thread` / `hole_style` / `fit`:** standard metric holes. Clearance holes follow ISO 273 (`fit` selects close, normal, or loose); `tapped` uses the common coarse tap-drill diameter. Cosmetic thread annotations are not created yet; only the correct hole geometry is cut.
- **`configurations`:** dimension-driven part families. Each entry names a SolidWorks configuration and overrides profiles by `"FeatureName.parameter"`; only `extrude` rectangle `length`/`width`, `extrude` circle `diameter`, and `cut`/`hole` circle `diameter` are supported. Configurations are created after the base tree, and rollback removes them.
- **`drawing_view`:** inserts a view of a saved model on the current drawing. `model_path` must be an existing `.sldprt` or `.sldasm`; `view` selects the standard orientation. The client opens the model to read its localized standard-view names, so it works on Chinese, English, and French SolidWorks installs. Drawing views are not part of model-feature rollback yet.
- **`base_flange`:** creates a sheet metal base flange from the same closed profiles as extrude. `thickness` is required; `radius` defaults to the thickness. SolidWorks also creates the sheet-metal and flat-pattern features. Edge flanges and weldments are not implemented yet.
- **`linear_pattern` / `circular_pattern` / `mirror` / `shell` / `draft`:** operate on the current solid. `seed` may reference the `name` of an earlier feature in the same response; the client maps it to the generated SolidWorks feature name.
- **`sweep`:** the sweep uses a circular profile of `diameter`. The path is drawn on `path_plane`, with `path_shape` set to `line` or `arc`; `path_length` is in millimetres.
- **`loft`:** two profiles are sketches on `plane` and on an offset plane `height` millimetres away. `profile1` and `profile2` use the same shape fields as sketch features.
- **`rib`:** `length` is the sketch line length in the chosen plane. `direction` is `x` or `y` in that plane and defaults to `y`; `two_sided` defaults to `true`. The line must span the cavity so both ends meet existing walls.

### Relational and advanced features

| Type | Required parameters | Optional parameters |
|---|---|---|
| `linear_pattern` | `direction`, `count`, `spacing` | `seed`, `count2`, `spacing2`, `flip` |
| `circular_pattern` | `axis`, `count`, `angle` | `seed`, `equal_spacing`, `flip` |
| `mirror` | `plane` | `seed`, `merge` |
| `shell` | `thickness` | `remove_faces`, `outward` |
| `draft` | `angle` | `faces`, `neutral_plane`, `propagation` |
| `sweep` | `diameter`, `path_length` | `path_plane`, `path_shape`, `path_center_x`, `path_center_y` |
| `loft` | `height`, `profile1`, `profile2` | `plane` |
| `rib` | `thickness`, `length` | `plane`, `center_x`, `center_y`, `direction`, `draft_angle`, `two_sided` |

`seed` matches the `name` of an earlier feature in the same response, and the client maps it to the generated SolidWorks feature name. `sweep` uses a circular profile; `path_shape` is `line` or `arc`. `loft` creates an offset plane `height` millimetres from `plane`. For `rib`, the sketch line must span the cavity so both ends meet existing walls.

```json
{
  "features": [
    { "feature_type": "extrude", "name": "Base", "params": { "plane": "前视基准面", "shape": "rectangle", "length": 120, "width": 80, "depth": 12 } },
    { "feature_type": "extrude", "name": "Boss", "params": { "plane": "前视基准面", "shape": "circle", "diameter": 16, "depth": 10, "center_x": -30, "center_y": 0 } },
    { "feature_type": "mirror", "name": "Boss mirror", "params": { "seed": "Boss", "plane": "right" } }
  ]
}
```

### Coordinates and units

- **Front plane:** sketch axes are X and Y; `center_x` maps to X and `center_y` to Y.
- **Top plane:** sketch axes are X and Z; `center_y` maps to Z and must fall inside the base thickness.
- **Right plane:** sketch axes are Y and Z; `center_x` maps to Y and `center_y` to Z.
- **Multi-feature models:** read the base `length`, `width`, and `depth` first, then compute later coordinates. Never place several identical features at `(0, 0)`.
- **Units:** every dimension in the JSON is millimetres. The modeler converts to metres at the COM boundary.

### Implementation note

The release modeler routes sketches to the requested datum plane and resolves front, top, and right planes on Chinese, English, and French UIs. For a four-corner request, the client also has a heuristic that places cuts at `±(length / 2 − 10)` and `±(width / 2 − 10)` in front-plane X/Y when the prompt explicitly asks for corner holes in Chinese or English.

## Design decisions

<p align="center">
  <img src="docs/assets/approach.svg" alt="Beta code-generation track versus the Rebuild JSON-contract track" width="100%">
</p>

<p align="center">
  <sub>Design evolution. Beta executed generated code; Rebuild executes validated data.</sub>
</p>

### JSON parameters instead of generated code

The Beta track let the LLM emit Python code that the client ran with `exec()`. It was flexible and impressive in a demo, but fragile in practice: a hallucinated API call could crash SolidWorks, error recovery was nearly impossible, and debugging meant reading code nobody wrote.

The Rebuild track treats the LLM as a **schema-driven parameterizer**. The model fills a small, typed template. The C# client owns execution. If the JSON is valid and the parameters pass validation, the feature calls are well-formed. Otherwise, the server rejects the response before SolidWorks is touched. There is no `exec()` and no code-injection surface in the release client.

### A thin client and a portable server

1. **Keys stay server-side by default.** Embedding an LLM API key in a client-side macro is not acceptable. When a user chooses to bring their own key, the add-in stores it locally with Windows DPAPI and forwards it to their Vulcan server only for the duration of a request.
2. **Prompts iterate quickly.** Updating a server prompt takes seconds; shipping a new add-in requires a rebuild and reinstall.
3. **The server can run headless.** That keeps the door open for batch processing, CI checks, and a future web front end.

### One workflow, thin hosts

`ModelingWorkflow` owns the whole loop: request, validation, preview, COM execution, history, and rollback. The task pane and the modal fallback are thin hosts that inject preview, confirmation, status, and busy callbacks. `IGenerationClient`, `IModelingBackend`, and `IRunHistory` are the seams used by the dependency-free client tests. On the server, `app.py` is only access control, routes, and SSE framing; request parsing and generation/repair live in `services/request_parser.py` and `services/generation.py`.

### A domain prompt, not a generic one

General models fail at CAD not because they lack intelligence, but because they lack context. They do not know the difference between a front plane and a top plane, or that a cut's Z coordinate must fall inside the base thickness.

Vulcan supplies that context through [`system_prompt.py`](server/prompts/system_prompt.py): plane-to-axis mappings, feature schemas, shape-specific fields, output discipline, and an anti-overlap rule for multi-feature models.

### API first, UI fallback second

SolidWorks interop is version-sensitive. The modeler calls the native feature APIs directly, including `FeatureExtrusion3`, `FeatureCut4`, `FeatureRevolve`, `FeatureFillet3`, and `InsertFeatureChamfer`. If an extrusion or through-cut call fails, the fallback activates `RunCommand` and fills the native feature panel with simulated keystrokes. Blind cuts deliberately do not fall back: the run stops with the sketch in place, so a simulated depth cannot cut through the part.

The fallback is pragmatic, not elegant. Keep SolidWorks focused while a model is generated, and treat a fallback that runs often as a signal to update the interop parameters.

## Prompt engineering

The prompts live in [`server/prompts/`](server/prompts/) and are versioned with `PROMPT_VERSION = "3.7.0"`. Chinese, English, and French prompts are native, not translations at runtime; the server selects one from an optional `language` field (`zh`, `en`, or `fr`) or detects it from the request text. Each prompt encodes five things:

1. **Output discipline.** JSON only — no markdown, no prose, no code fences.
2. **Coordinate rules.** Per-plane axis mappings, with a worked example for a 200 × 100 × 20 base and four holes.
3. **Feature schema.** Required and optional fields for every supported feature type, plus shape-specific parameters.
4. **Anti-overlap constraint.** Multiple identical features must use distinct coordinates; never stack them at the origin.
5. **Plane vocabulary.** Each prompt emits the plane names its language resolves on any SolidWorks UI: Chinese `前视基准面` / `上视基准面` / `右视基准面`, English `front` / `top` / `right`, and French `front` / `dessus` / `droite`.

The prompt is deliberately separate from business logic so it can be iterated without touching the server. The model call uses a low temperature because the task rewards consistency, not creativity.

## Quick start

### Prerequisites

| Component | Requirement |
|---|---|
| Server | Python 3.10–3.11 and an OpenAI-compatible API key |
| Client | Windows 10/11, SolidWorks 2025 (tested), .NET Framework 4.8 |
| Build tools | Visual Studio 2022 with the .NET desktop workload |
| Network | The client must reach the server; the server must reach the LLM provider |

### 1. Clone the repository

```bash
git clone https://github.com/Robusr/Vulcan.git
cd Vulcan
```

### 2. Start the server

```bash
cd server

python -m venv venv
source venv/bin/activate   # Windows: venv\Scripts\activate

pip install -r requirements.txt
cp .env.example .env
# Edit .env: provider key, base URL, and model name

python app.py
# → http://127.0.0.1:5000
```

The server binds `127.0.0.1:5000` by default and keeps debug mode off unless `FLASK_ENV=development`. Set `HOST=0.0.0.0` only behind a trusted reverse proxy, and set `VULCAN_API_TOKEN` before exposing the server.

### 3. Or run it with Docker

```bash
cd server
docker build -t vulcan-server .
docker run --rm -p 5000:5000 --env-file .env vulcan-server
```

### 4. Verify the API

```bash
curl -s http://127.0.0.1:5000/api/v1/generate \
  -H "Content-Type: application/json" \
  -d '{"prompt":"前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔"}'
```

The response is the feature tree itself, not a wrapper. If `VULCAN_API_TOKEN` is set, add `-H "Authorization: Bearer $VULCAN_API_TOKEN"`. The first request may take a few seconds while the model runs.

### 5. Install or build the client

**Option A — prebuilt installer.** Prebuilt installers can be distributed through GitHub Releases, or built locally. From `client\Vulcan.SolidWorksClient`, run `build_installer.ps1` after building `Release | x64`; it stages the payload in `dist/` and produces `Vulcan Setup/Output/Vulcan-Setup-1.4.0.exe`. The installer requests elevation, registers the x64 add-in with `RegAsm` silently, and leaves no console window open. After it finishes, start SolidWorks and configure the client: click **设置** in the task pane or on the Vulcan AI tab, then enter the server URL, an optional shared token, and, if you want to use your own provider key, the LLM API key, base URL, and model. Settings are stored in `%APPDATA%\Vulcan\settings.json` with the secrets encrypted by Windows DPAPI.

**Option B — build from source.**

1. Open `client/Vulcan.SolidWorksClient/Vulcan.SolidWorksClient.sln` in Visual Studio 2022.
2. Restore NuGet packages (the client uses `Newtonsoft.Json`).
3. The project references the SolidWorks interop assemblies in `ReferenceDLL/`. Replace those files if your SolidWorks version differs.
4. Build `Release | x64`. SolidWorks is 64-bit; do not ship an x86 build.
5. From `client\Vulcan.SolidWorksClient`, run `build_installer.ps1` to stage the payload, then execute `dist\install.bat` from an elevated command prompt, or run `RegAsm.exe Vulcan.SolidWorksClient.dll /codebase` directly.
6. Restart SolidWorks and open a Part document. The `Vulcan AI` tab, toolbar, and task pane should appear.
7. Open **设置** from the task pane or the Vulcan AI tab and enter your server URL, for example `https://vulcan.example.com`, plus `VULCAN_API_TOKEN` if the server requires one. The equivalent Windows environment variables (`VULCAN_SERVER_URL`, `VULCAN_API_TOKEN`) remain as a fallback when the dialog is empty.

### 6. Generate your first model

Open the Vulcan panel and try one of these:

```text
前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔
```

```text
Create a 200 x 100 x 20 mm base on the front plane, with a 10 mm through hole at each corner.
```

```text
Créez une base de 200 x 100 x 20 mm sur le plan de face, avec un trou traversant de 10 mm à chaque coin.
```

Click **开始生成** (Generate). The add-in fetches a feature tree and opens an editable JSON preview. Review the parameters, adjust anything the model got wrong, and click **执行建模** (Execute). Only then does the modeler build the features, zoom to fit, and leave the model as an editable feature tree. Cancelling the preview leaves SolidWorks untouched.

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
  <img src="docs/assets/vulcan-install.gif" alt="Vulcan installer: welcome page, GPLv3 license, destination folder, and completion" width="100%">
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
  <img src="docs/assets/vulcan-uninstall.gif" alt="Vulcan uninstaller confirmation dialog" width="72%">
</p>

1. Open **Settings → Apps → Installed apps**, find **Vulcan AI For SolidWorks**, and choose **Uninstall**. You can also run `C:\Program Files\Vulcan\unins000.exe`.
2. Confirm the removal. The uninstaller runs `uninstall.bat /quiet`, unregisters the add-in, deletes the install folder, and removes the SolidWorks add-in keys.
3. Restart SolidWorks. Settings in `%APPDATA%\Vulcan` and logs in `Desktop\Vulcan_Logs` are intentionally kept; delete them manually for a full wipe.

Silent uninstall:

```bat
"C:\Program Files\Vulcan\unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

## Testing

The server suite uses Flask's test client and a mocked LLM client, including revision, document-context, and auto-repair cases. The client has a dependency-free runner that checks the validator, request serialization (revision tree, context), the shared workflow, history counting, and modeling sequencing; the GitHub Actions workflows cover the build and both test suites; the installer is built locally with `build_installer.ps1`.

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

An optional SolidWorks smoke run exercises the real modeler, including document-context capture, mid-plane and two-sided geometry, selective edge filters, offset planes, dimension editing, freeform sketches, standard holes, dimension-driven configurations, drawing views, sheet metal base flanges, runtime verification with snapshots, and one-step rollback. It requires SolidWorks 2025 on the machine, closes the documents it creates, and restores the prompt preferences it changes:

```bat
msbuild tools\SolidWorksVerify\SwVerify.csproj /p:Configuration=Release /p:Platform=x64
tools\SolidWorksVerify\bin\SwVerify.exe
```

Pass `--capture <dir>` to save one SolidWorks screenshot per scenario. The current suite covers **33 scenarios**, including the new drawing view and sheet metal base flange. The deterministic demo LLM and media helpers reproduce the README media without an API key:

```bat
python tools\demo_llm.py --port 5055
set QINIU_API_KEY=demo
set QINIU_BASE_URL=http://127.0.0.1:5055/v1
set QINIU_MODEL=vulcan-demo
python server\app.py
python tools\build_feature_gifs.py --captures <capture-dir> --out docs\assets
tools\UiShot\bin\Debug\net48\UiShot.exe <ui-frames-dir> docs\assets
```

## Configuration

### Server environment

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

The `QINIU_*` names are historical: the first deployment used Qiniu Cloud. They only matter to `config.py`; `LLM_PROVIDER` selects the provider family.

| Variable | Default | Purpose |
|---|---|---|
| `QINIU_API_KEY` | none | Provider API key |
| `QINIU_BASE_URL` | none | OpenAI-compatible base URL |
| `QINIU_MODEL` | `gpt-oss-120b` | Model name |
| `LLM_PROVIDER` | `openai` | Provider family: `openai` (chat completions) or `anthropic` (Messages API) |
| `HOST` | `127.0.0.1` | Bind address; use `0.0.0.0` only behind a trusted reverse proxy |
| `PORT` | `5000` | Server port |
| `FLASK_ENV` | `production` | Set to `development` to enable Flask debug mode |
| `VULCAN_API_TOKEN` | none | Optional bearer token required from clients |
| `VULCAN_RATE_LIMIT_PER_MINUTE` | `60` | Per-IP limit for the generate endpoint; `0` disables it |
| `VULCAN_RATE_LIMIT_MAX_KEYS` | `10000` | Upper bound on tracked client keys; oldest keys are evicted first |
| `VULCAN_TRUST_PROXY` | `false` | Trust one reverse-proxy hop for `X-Forwarded-For` and `X-Forwarded-Proto` |
| `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL` | `true` | Allow per-request `X-LLM-Base-URL` overrides; set `false` on shared servers |
| `MAX_LLM_API_KEY_LENGTH` | `512` | Maximum accepted BYOK key length |
| `MAX_LLM_BASE_URL_LENGTH` | `512` | Maximum accepted custom base URL length |
| `MAX_PROMPT_LENGTH` | `4000` | Maximum prompt length in characters |
| `MAX_TREE_LENGTH` | `32768` | Maximum characters in a revision `current_tree` |
| `MAX_CONTEXT_LENGTH` | `16384` | Maximum characters in the document `context` |
| `MAX_REPAIR_ATTEMPTS` | `1` | Retries for a rejected model output; `0` disables self-repair |
| `LLM_TIMEOUT` | `30` | Upstream request timeout in seconds |
| `LOG_LEVEL` | `INFO` | Log level; prompts are logged by length only at INFO |
| `LOG_FILE` | `vulcan_server.log` | Rotating log file |

### Provider examples

| Provider | `QINIU_BASE_URL` | Example model |
|---|---|---|
| OpenAI | `https://api.openai.com/v1` | `gpt-4o-mini` |
| DeepSeek | `https://api.deepseek.com/v1` | `deepseek-chat` |
| Qwen (DashScope compatible mode) | `https://dashscope.aliyuncs.com/compatible-mode/v1` | `qwen-plus` |
| Ollama | `http://localhost:11434/v1` | a model served locally |
| vLLM | `http://localhost:8000/v1` | your served model |
| Anthropic | `https://api.anthropic.com/v1` with provider `anthropic` | `claude-opus-5-5` |

Use a model with strong instruction-following and reliable JSON output. Weak models produce the classic failure modes: markdown wrappers, prose before the JSON, or coordinates that overlap.

### Client settings

The add-in is configured in its own dialog: click **设置** in the task pane or on the Vulcan AI tab.

| Field | Purpose |
|---|---|
| Server URL | The Vulcan server, for example `https://vulcan.example.com` |
| Server token | Matches `VULCAN_API_TOKEN` when the server requires a bearer token |
| LLM API Key | Your own provider key; leave empty to use the server's key |
| LLM Base URL | OpenAI-compatible base URL for your provider |
| LLM Provider | `openai` or `anthropic`; selects the request shape sent to your provider |
| LLM Model | Model name, for example `gpt-4o-mini` |

The dialog also has **测试连接** (health check), **打开日志目录** (open the client log folder), **取消**, and **保存**. Settings are written to `%APPDATA%\Vulcan\settings.json`; `ServerToken` and `LlmApiKey` are encrypted with Windows DPAPI for the current user, so the file is not portable across machines or accounts and must never be committed.

Resolution order for the server URL is: explicit constructor argument → settings dialog → `VULCAN_SERVER_URL` → `http://127.0.0.1:5000`. The token follows the same order. The LLM overrides are sent to the server as `X-LLM-API-Key`, `X-LLM-Base-URL`, and `X-LLM-Model`; empty fields are omitted, so the server falls back to its own `QINIU_*` configuration.

The environment variables still work for scripted or shared deployments:

```bat
setx VULCAN_SERVER_URL "https://vulcan.example.com"
setx VULCAN_API_TOKEN "your-shared-token"
```

Non-loopback hosts must use HTTPS unless `VULCAN_ALLOW_INSECURE=true` is set for a trusted LAN.

### Tuning

- `temperature 0.05`, `top_p 0.95`, `max_tokens 2048` in [`providers.py`](server/services/providers.py) control the model call.
- `MAX_REPAIR_ATTEMPTS = 1` in [`config.py`](server/config.py) controls how many times a rejected output is fed back. `0` disables auto-repair.
- `LLM_TIMEOUT = 30` in [`config.py`](server/config.py) controls the server-side request timeout.
- `ApiClient` uses a 120-second client timeout so the server can wait out a slow model response plus one repair attempt. Keep it above `(MAX_REPAIR_ATTEMPTS + 1) * LLM_TIMEOUT`.

## API reference

### `GET /health`

Unauthenticated liveness check, used by the add-in's **测试连接** button. It returns the configured model name and never requires the bearer token.

```json
{"status": "ok", "model": "gpt-oss-120b"}
```

### `POST /api/v1/generate`

Request:

```json
{
  "prompt": "前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔"
}
```

| Field | Type | Required | Notes |
|---|---|---|---|
| `prompt` | string | yes | Natural-language request; prompts longer than `MAX_PROMPT_LENGTH` are rejected |
| `language` | string | no | `zh`, `en`, or `fr`; detected from the prompt when omitted |
| `current_tree` | object | no | Enables revision mode. The current valid feature tree; the server returns a complete revised tree. Limited by `MAX_TREE_LENGTH` and validated with the same rules as a model response. |
| `context` | object | no | Read-only document snapshot: `document_type`, `document_name`, `units`, `body_count`, `feature_count`, `bbox_mm`, `features`, and `selection`. Unknown keys are dropped; limited by `MAX_CONTEXT_LENGTH`. |

A revision request adds the current tree and, optionally, the document context:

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

Success — `200 OK` with the feature tree:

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

Errors use a small envelope:

```json
{
  "message": "缺少必要字段: prompt",
  "status": "error"
}
```

| Status | Condition |
|---|---|
| `400` | Missing, non-string, too long, or empty `prompt`; no valid feature envelope; invalid feature parameters; or an invalid or oversized `current_tree` / `context` |
| `401` | `VULCAN_API_TOKEN` is set and the bearer token is missing or wrong |
| `429` | The per-IP rate limit was exceeded |
| `503` | The LLM provider is unreachable or the request timed out |
| `500` | The LLM response could not be parsed, or an unknown server error occurred |

**Bring-your-own-key headers (optional).** The add-in can override the server's provider for a single request:

| Header | Purpose |
|---|---|
| `X-LLM-API-Key` | Provider key, used for this request only |
| `X-LLM-Base-URL` | OpenAI-compatible base URL; ignored when `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL=false` |
| `X-LLM-Model` | Model name |
| `X-LLM-Provider` | `openai` or `anthropic`; selects the request shape. Falls back to `LLM_PROVIDER` when omitted. |

Omitted headers fall back to `QINIU_*` and `LLM_PROVIDER`. Values are length-limited, the base URL must use `http` or `https`, and neither keys nor prompts are written to the server log.

### `POST /api/v1/generate/stream`

Same request body and headers as `/api/v1/generate`. The response is `text/event-stream`; each event is a `data:` line containing one JSON object.

| Event | Payload |
|---|---|
| `delta` | `{"type":"delta","text":"..."}` for each provider text chunk |
| `status` | `{"type":"status","message":"...","attempt":1}` while the server is repairing a rejected output |
| `result` | `{"type":"result","data":{...},"meta":{"repair_attempts":0}}` with the validated feature tree |
| `error` | `{"type":"error","message":"...","status":400}` when the request or model output is invalid |

The server accumulates the text, parses the JSON, and applies the same envelope and feature validation as the non-streaming endpoint. A non-streaming response reports repairs with the `X-Vulcan-Repair-Attempts` header.

**Privacy.** The optional document context is sent to the configured model provider. It contains the document name, units, bounding box, top-level feature names, and selected-object geometry; it never contains file contents.

**Security.** The server supports an optional bearer token and per-IP rate limiting. It does not terminate TLS and has no user accounts. Keep `HOST=127.0.0.1` or put it behind a TLS reverse proxy, set `VULCAN_API_TOKEN`, and never enable Flask debug mode in production.

## Project structure

```text
Vulcan/
├── README.md                     # English (default)
├── README.zh-CN.md               # 简体中文
├── README.fr.md                  # Français
├── SECURITY.md                   # Security policy and key rotation
├── pyproject.toml                # Ruff, Black, and mypy configuration
├── client/                       # Active C# / WPF client
│   ├── Vulcan.SolidWorksClient/
│   │   ├── Core/                 #   SwAddIn — COM registration and lifecycle
│   │   ├── Models/               #   ModelData, DocumentContext — request/response types
│   │   ├── Services/             #   ApiClient, ModelingWorkflow, SwModeler partials,
│   │   │                         #   ModelingEngine, RunHistory, VulcanStatus, validator
│   │   ├── UI/                   #   MainWindow, task pane, Settings, Preview, History, Status
│   │   ├── icons/                #   Brand icons and command icon strips
│   │   ├── ReferenceDLL/         #   SolidWorks interop assemblies
│   │   ├── Vulcan Setup/         #   Inno Setup installer
│   │   ├── packaging/            #   install/uninstall scripts
│   │   └── build_installer.ps1   #   Stages dist and builds the installer
│   └── tests/Vulcan.Client.Tests/ #   Dependency-free validator, workflow, request, history runner (CI)
├── server/                       # Active Flask server
│   ├── app.py                    #   Flask routes, access control, SSE framing
│   ├── config.py                 #   Environment configuration
│   ├── .env.example              #   Provider, auth, and server template
│   ├── Dockerfile                #   python:3.11-slim + gunicorn image
│   ├── prompts/                  #   Versioned zh/en/fr prompts
│   ├── services/                 #   Generation, request parsing, LLM client, feature validator
│   ├── tests/                    #   pytest suite
│   └── utils/                    #   Logging, rate limiting, exceptions
├── archive/                      # Historical code kept for reference
│   └── beta/                     #   Legacy code-generation track
│       ├── client-csharp-beta/   #     Early command-group / ribbon prototype
│       ├── client-python-beta/   #     PyQt5 client with exec() execution
│       └── server-python-beta/   #     FastAPI + AsyncOpenAI server
├── docs/
│   └── assets/                   # Shared figures, screenshots, and GIFs for the three READMEs
├── scripts/                      # Maintenance scripts
└── tools/                        # SolidWorksVerify and demo-media tooling
```

**Repository notes.** The maintained client lives in `client/Vulcan.SolidWorksClient`; `Core/SwAddIn.cs` handles COM registration and command wiring. The beta track is archived under `archive/beta/` and is not maintained. Build artifacts, logs, `.env` files, and the installer payload are ignored by git.

## Compatibility and current scope

| Area | Status |
|---|---|
| SolidWorks | Built and tested against SolidWorks 2025 (`FeatureExtrusion3`, `FeatureCut4`, `FeatureRevolve`, `FeatureFillet3`, `InsertFeatureChamfer`). Older releases may need parameter updates or the UI fallback; they are not part of the tested matrix. |
| Client platform | Windows only, x64, .NET Framework 4.8. |
| Server platform | Python 3.10–3.11; local, Docker, or headless. |
| Feature types | `extrude`, `cut`, `revolve`, `fillet`, `chamfer`, `linear_pattern`, `circular_pattern`, `mirror`, `shell`, `draft`, `sweep`, `loft`, `rib`, `counterbore`, `countersink`, `hole_array`, `sketch`, `note`, `insert_component`, `drawing_view`, `base_flange`, and `edit_dimension` are implemented; `configurations` adds dimension-driven part families. |
| Planes | The modeler routes front, top, and right datum planes and resolves Chinese, English, and French plane names. |
| Validation | The server checks the envelope and validates feature parameters; envelope deserialization and field defaults live in the C# client. |
| Authentication | Optional bearer token (`VULCAN_API_TOKEN`) and per-IP rate limiting. TLS and user accounts still belong in a reverse proxy. |
| LLM quality | Latency and correctness depend on the provider. Use a strong instruction-following model. |

## Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `Vulcan AI` tab does not appear | The add-in is not registered, or the build is x86 | Build the x64 Release configuration, run `install.bat` or `RegAsm` as administrator, restart SolidWorks |
| "Target machine actively refused connection" | Server is not running, or `VULCAN_SERVER_URL` is wrong | Start `python app.py`; check the host and port; open the firewall |
| No active document | SolidWorks has no Part open | Create or open a Part document, then generate again |
| Sketch appears, extrusion fails | Interop version mismatch or a stale SolidWorks state | Check `Desktop/Vulcan_Logs`; update `FeatureExtrusion3` parameters; keep SolidWorks focused |
| Fillet or chamfer fails | The radius or distance is too large, or the body has no solid edges | Reduce the value, rebuild the base, and inspect `Vulcan_Logs` |
| Revolve fails | The profile lies on or crosses the revolution axis | Move `center_x` or `center_y` away from the axis |
| Server tests fail after install | Development dependencies are missing | Run `pip install -r requirements.txt -r requirements-dev.txt` |
| LLM returns an empty or malformed response | The model ignored the JSON contract | Switch to a stronger model, lower `temperature`, inspect `vulcan_server.log` |
| Request times out | The model is slower than 30 seconds | Raise `LLM_TIMEOUT` and the `ApiClient` timeout together |
| Chinese or French request is misunderstood | The model lacks multilingual engineering vocabulary | Use a multilingual model; the system prompt is Chinese |
| Build fails on SolidWorks references | `ReferenceDLL/` does not match your SolidWorks version | Replace the interop assemblies in `ReferenceDLL/` with matching ones |
| Installer registration fails | SolidWorks is running, or the shell is not elevated | Close SolidWorks and rerun the installer as administrator |
| Settings dialog cannot reach the server | Wrong URL, server down, or a token mismatch | Use **测试连接** in the dialog; check `VULCAN_SERVER_URL` and the server console |
| Provider returns `401` or `403` | The BYOK key is invalid, expired, or lacks access to the model | Re-enter the key in **设置**; check the provider console |
| Preview rejects the edited JSON | The edit no longer matches the contract | Keep `feature_type` (or `features`) and a `params` object; see the JSON contract |
| Settings do not persist | `%APPDATA%\Vulcan` is not writable, or the Windows profile changed | Check folder permissions; the secrets are DPAPI-encrypted per Windows user |
| Ribbon missing after reinstalling | An old registration still points at the previous DLL path | Run `uninstall.bat` as administrator, then reinstall |
| Command icons are blank or the tab is empty | Icon strips are missing next to the DLL, or SolidWorks cached an older command group | Rerun the installer and confirm `icons\commands\strip_*.png` exists; restart SolidWorks |
| Model appears but holes are in the wrong place | The plane or coordinate convention does not match the request | Inspect the returned JSON; the four-corner heuristic assumes front-plane X/Y |

Server logs are written to `vulcan_server.log` in the working directory, rotated at 5 MB, and ignored by git. Prompts are logged by length at INFO level; set `LOG_LEVEL=DEBUG` to include full content locally. Client logs are written to `Vulcan_Logs/log_YYYYMMDD.txt` on the desktop.

## Release notes

Release notes are kept in the README so the documented behavior and the shipped code stay in one place.

### 1.4.0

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

## Roadmap

- [x] General datum-plane routing.
- [x] Revolve, fillet, and chamfer features.
- [x] Sweep, loft, and rib features.
- [x] Linear/circular patterns and mirroring.
- [x] Hole Wizard and hole-array enhancements.
- [x] Native English and French system prompts, not only multilingual model behavior.
- [x] Provider adapters and streaming responses.
- [x] Optional bearer-token authentication and per-IP rate limiting.
- [x] Bring-your-own-key provider settings with local DPAPI storage.
- [x] Editable JSON preview before execution.
- [x] Self-elevating, quiet install and uninstall scripts.
- [x] Prompt regression tests and a Python CI workflow.
- [x] A mocked COM layer for client CI.
- [x] A task-pane UI instead of a modal panel.
- [x] Assembly-level operations and drawing annotations.
- [x] Iterative revision from the preview with the current feature tree.
- [x] Document-aware generation (units, bounding box, feature names, selection).
- [x] Automatic repair of rejected model output.
- [x] Local run history, replay, and one-step rollback.
- [x] Termination controls and selective fillet/chamfer edges.
- [x] Existing dimension editing with rollback.
- [x] Offset datum planes for sketches, bosses, and cuts.
- [x] Runtime geometry verification and snapshots.
- [x] Freeform sketches and standard metric holes.
- [x] Dimension-driven configurations and part families.
- [x] Drawing views; assembly insertion already exists.
- [x] Sheet metal base flange.
- [ ] Assembly mates, sheet metal edge flanges, and weldments.

All planned roadmap items are complete. New work is tracked in GitHub issues.

## Contributing

Pull requests are welcome. For significant changes, open an issue first so the approach can be discussed.

Good places to help:

- **Features:** add new feature types and shape handlers in `SwModeler`.
- **Providers:** abstract the LLM client further and add provider-specific adapters.
- **Testing:** extend the Python tests and build a COM abstraction that can run in CI.
- **Documentation:** improve the three READMEs or add localized screenshots and examples.

Before opening a pull request, run `pytest`, `pip-audit`, and the client test runner, exercise at least one prompt end to end, and keep `.env`, logs, and build artifacts out of the commit. The project is GPLv3; contributions are accepted under the same license.

## License

Distributed under the **GNU General Public License v3.0**. Derivative works must also be open-sourced under GPLv3. See [LICENSE](LICENSE) for the full text.

---

<p align="center">
  <sub>Built by <a href="https://github.com/Robusr">Robusr</a> — because learning SolidWorks shouldn't require a 200-page manual.</sub>
</p>
