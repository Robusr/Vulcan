# Limitations and current scope

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Home</a> · <a href="../zh-CN/limitations.md">简体中文</a> · <a href="../fr/limitations.md">Français</a></p>


Vulcan executes only features covered by the typed contract. The following limits are intentional for 1.4.0:

- **Standard holes are geometry, not cosmetic threads.** Clearance holes use ISO 273 sizes; tapped holes use the coarse tap-drill diameter. Cosmetic thread annotations are not created.
- **Drawing views are standard views only.** Front/back/left/right/top/bottom/isometric/trimetric/dimetric/current are supported. Projected, section, detail, BOM, and dimension annotations are not. Drawing views are not part of model-feature rollback.
- **Configurations override profile dimensions only.** Supported roles are extrude rectangle `length`/`width`, extrude circle `diameter`, and cut/hole circle `diameter`. Depth, hole position, patterns, feature suppression, and design tables are not configurable yet.
- **Sheet metal covers the base flange only.** Edge flanges, bends, hems, and weldments are not implemented. SolidWorks generates the sheet-metal and flat-pattern features from the base flange.
- **Assembly insertion is supported; mates are not.** `insert_component` places a part or sub-assembly, but coincident/concentric/distance mates and component patterns are not exposed yet.
- **Freeform sketches are geometry-only.** Lines, arcs, circles, and polylines can be extruded or cut by `seed`; they do not receive automatic dimensions or constraints, and cannot drive configurations.
- **The client requires Windows x64, .NET Framework 4.8, and SolidWorks 2025.** The server is portable; the add-in and COM execution are not.
- **The model is probabilistic.** Review the preview before execution. The client validates the envelope and feature parameters, but it cannot prove engineering intent.
