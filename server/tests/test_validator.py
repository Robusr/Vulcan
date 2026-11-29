from services.feature_validator import validate_feature, validate_feature_tree


def plate_feature():
    return {
        "feature_type": "extrude",
        "name": "Base",
        "params": {
            "plane": "前视基准面",
            "shape": "rectangle",
            "length": 200,
            "width": 100,
            "depth": 20,
        },
    }


def test_valid_single_feature():
    assert validate_feature_tree(plate_feature()) == []


def test_valid_multi_feature_tree():
    tree = {
        "model_name": "Plate",
        "features": [
            plate_feature(),
            {
                "feature_type": "cut",
                "params": {
                    "plane": "前视基准面",
                    "shape": "circle",
                    "diameter": 10,
                    "through_all": True,
                    "center_x": 90,
                    "center_y": 40,
                },
            },
            {"feature_type": "fillet", "params": {"radius": 3}},
            {"feature_type": "chamfer", "params": {"distance": 2}},
        ],
    }
    assert validate_feature_tree(tree) == []


def test_unknown_feature_type():
    errors = validate_feature({"feature_type": "teleport", "params": {}})
    assert any("不支持的特征类型" in error for error in errors)


def test_missing_params():
    errors = validate_feature({"feature_type": "extrude"})
    assert errors


def test_negative_diameter():
    feature = plate_feature()
    feature["params"] = {
        "plane": "前视基准面",
        "shape": "circle",
        "diameter": -1,
        "depth": 20,
    }
    assert any("diameter" in error for error in validate_feature(feature))


def test_cut_through_all_without_depth():
    feature = {
        "feature_type": "cut",
        "params": {
            "plane": "前视基准面",
            "shape": "circle",
            "diameter": 10,
            "through_all": True,
            "center_x": 10,
            "center_y": 10,
        },
    }
    assert validate_feature(feature) == []


def test_cut_blind_requires_depth():
    feature = {
        "feature_type": "cut",
        "params": {
            "plane": "前视基准面",
            "shape": "circle",
            "diameter": 10,
            "center_x": 10,
            "center_y": 10,
        },
    }
    assert any("depth" in error for error in validate_feature(feature))


def test_fillet_requires_radius():
    assert validate_feature({"feature_type": "fillet", "params": {}})


def test_chamfer_requires_distance():
    assert validate_feature({"feature_type": "chamfer", "params": {}})


def test_revolve_profile_must_off_axis():
    feature = {
        "feature_type": "revolve",
        "params": {
            "plane": "前视基准面",
            "shape": "rectangle",
            "length": 50,
            "width": 100,
            "center_x": 0,
            "center_y": 0,
        },
    }
    assert any("旋转轴" in error for error in validate_feature(feature))


def test_valid_revolve():
    feature = {
        "feature_type": "revolve",
        "params": {
            "plane": "前视基准面",
            "shape": "rectangle",
            "length": 50,
            "width": 100,
            "center_x": 25,
            "center_y": 0,
            "axis": "y",
            "angle": 360,
        },
    }
    assert validate_feature(feature) == []


def test_invalid_polygon_sides():
    feature = {
        "feature_type": "extrude",
        "params": {
            "plane": "前视基准面",
            "shape": "polygon",
            "diameter": 50,
            "sides": 2,
            "depth": 20,
        },
    }
    assert any("sides" in error for error in validate_feature(feature))


def test_valid_linear_pattern():
    feature = {
        "feature_type": "linear_pattern",
        "params": {"direction": "x", "count": 3, "spacing": 25},
    }
    assert validate_feature(feature) == []


def test_linear_pattern_requires_count():
    feature = {
        "feature_type": "linear_pattern",
        "params": {"direction": "x", "spacing": 10},
    }
    assert any("count" in error for error in validate_feature(feature))


def test_linear_pattern_second_direction_pair():
    feature = {
        "feature_type": "linear_pattern",
        "params": {"direction": "x", "count": 2, "spacing": 10, "count2": 2},
    }
    errors = validate_feature(feature)
    assert any("count2" in error and "spacing2" in error for error in errors)


def test_valid_circular_pattern():
    feature = {
        "feature_type": "circular_pattern",
        "params": {"axis": "z", "count": 6, "angle": 360},
    }
    assert validate_feature(feature) == []


def test_circular_pattern_angle_range():
    feature = {
        "feature_type": "circular_pattern",
        "params": {"axis": "z", "count": 4, "angle": 400},
    }
    assert any("angle" in error for error in validate_feature(feature))


def test_valid_mirror():
    feature = {"feature_type": "mirror", "params": {"plane": "right"}}
    assert validate_feature(feature) == []


def test_mirror_plane_validation():
    feature = {"feature_type": "mirror", "params": {"plane": "diagonal"}}
    assert any("plane" in error for error in validate_feature(feature))


def test_valid_shell():
    feature = {
        "feature_type": "shell",
        "params": {"thickness": 2, "remove_faces": "top"},
    }
    assert validate_feature(feature) == []


def test_shell_thickness_positive():
    feature = {"feature_type": "shell", "params": {"thickness": 0}}
    assert any("thickness" in error for error in validate_feature(feature))


def test_valid_draft():
    feature = {
        "feature_type": "draft",
        "params": {"angle": 3, "faces": "sides"},
    }
    assert validate_feature(feature) == []


def test_draft_angle_range():
    feature = {"feature_type": "draft", "params": {"angle": 95}}
    assert any("angle" in error for error in validate_feature(feature))


def test_valid_sweep():
    feature = {
        "feature_type": "sweep",
        "params": {
            "diameter": 10,
            "path_plane": "right",
            "path_shape": "arc",
            "path_length": 40,
        },
    }
    assert validate_feature(feature) == []


def test_sweep_requires_path_length():
    feature = {"feature_type": "sweep", "params": {"diameter": 10}}
    assert any("path_length" in error for error in validate_feature(feature))


def test_sweep_requires_diameter():
    feature = {"feature_type": "sweep", "params": {"path_length": 40}}
    assert any("diameter" in error for error in validate_feature(feature))


def test_valid_loft():
    feature = {
        "feature_type": "loft",
        "params": {
            "plane": "前视基准面",
            "height": 60,
            "profile1": {"shape": "circle", "diameter": 40},
            "profile2": {"shape": "circle", "diameter": 20},
        },
    }
    assert validate_feature(feature) == []


def test_loft_requires_profiles():
    feature = {"feature_type": "loft", "params": {"height": 60}}
    errors = validate_feature(feature)
    assert any("profile1" in error for error in errors)
    assert any("profile2" in error for error in errors)


def test_valid_rib():
    feature = {
        "feature_type": "rib",
        "params": {"plane": "上视基准面", "thickness": 3, "length": 30},
    }
    assert validate_feature(feature) == []


def test_rib_thickness_positive():
    feature = {"feature_type": "rib", "params": {"thickness": 0, "length": 30}}
    assert any("thickness" in error for error in validate_feature(feature))


def test_rib_direction_validation():
    feature = {
        "feature_type": "rib",
        "params": {"thickness": 3, "length": 30, "direction": "z"},
    }
    assert any("direction" in error for error in validate_feature(feature))


def plate_tree(extra_features):
    return {"model_name": "Plate", "features": [plate_feature()] + extra_features}


def test_cut_center_outside_base():
    tree = plate_tree(
        [
            {
                "feature_type": "cut",
                "params": {
                    "plane": "前视基准面",
                    "shape": "circle",
                    "diameter": 10,
                    "through_all": True,
                    "center_x": 99,
                    "center_y": 0,
                },
            }
        ]
    )
    assert any("超出基体范围" in error for error in validate_feature_tree(tree))


def test_cut_center_inside_base():
    tree = plate_tree(
        [
            {
                "feature_type": "cut",
                "params": {
                    "plane": "前视基准面",
                    "shape": "circle",
                    "diameter": 10,
                    "through_all": True,
                    "center_x": 90,
                    "center_y": 40,
                },
            }
        ]
    )
    assert validate_feature_tree(tree) == []


def test_top_plane_cut_bounded_by_depth():
    tree = plate_tree(
        [
            {
                "feature_type": "cut",
                "params": {
                    "plane": "上视基准面",
                    "shape": "circle",
                    "diameter": 10,
                    "through_all": True,
                    "center_x": 90,
                    "center_y": 15,
                },
            }
        ]
    )
    assert any("超出基体范围" in error for error in validate_feature_tree(tree))


def test_fillet_radius_too_large_for_base():
    tree = plate_tree([{"feature_type": "fillet", "params": {"radius": 11}}])
    assert any("圆角半径" in error for error in validate_feature_tree(tree))


def test_chamfer_distance_too_large_for_base():
    tree = plate_tree([{"feature_type": "chamfer", "params": {"distance": 11}}])
    assert any("倒角距离" in error for error in validate_feature_tree(tree))


def test_shell_thickness_too_large_for_base():
    tree = plate_tree([{"feature_type": "shell", "params": {"thickness": 10}}])
    assert any("抽壳壁厚" in error for error in validate_feature_tree(tree))


def test_linear_pattern_extent_within_base():
    tree = plate_tree(
        [
            {
                "feature_type": "linear_pattern",
                "params": {"direction": "x", "count": 3, "spacing": 80},
            }
        ]
    )
    assert validate_feature_tree(tree) == []


def test_linear_pattern_extent_exceeds_base():
    tree = plate_tree(
        [
            {
                "feature_type": "linear_pattern",
                "params": {"direction": "x", "count": 3, "spacing": 120},
            }
        ]
    )
    assert any("阵列范围" in error for error in validate_feature_tree(tree))


def test_both_envelopes_rejected():
    model = plate_feature()
    model["features"] = [plate_feature()]
    assert any("不能同时包含" in error for error in validate_feature_tree(model))


def test_valid_counterbore():
    feature = {
        "feature_type": "counterbore",
        "params": {
            "plane": "前视基准面",
            "hole_diameter": 6,
            "counterbore_diameter": 11,
            "counterbore_depth": 6,
            "through_all": True,
            "center_x": 0,
            "center_y": 0,
        },
    }
    assert validate_feature(feature) == []


def test_counterbore_diameter_must_exceed_hole():
    feature = {
        "feature_type": "counterbore",
        "params": {
            "plane": "前视基准面",
            "hole_diameter": 10,
            "counterbore_diameter": 10,
            "counterbore_depth": 5,
            "through_all": True,
        },
    }
    errors = validate_feature(feature)
    assert any("counterbore_diameter" in error for error in errors)


def test_valid_countersink():
    feature = {
        "feature_type": "countersink",
        "params": {
            "plane": "前视基准面",
            "hole_diameter": 6,
            "countersink_diameter": 12,
            "countersink_angle": 90,
            "through_all": True,
        },
    }
    assert validate_feature(feature) == []


def test_countersink_angle_range():
    feature = {
        "feature_type": "countersink",
        "params": {
            "plane": "前视基准面",
            "hole_diameter": 6,
            "countersink_diameter": 12,
            "countersink_angle": 200,
            "through_all": True,
        },
    }
    assert any("countersink_angle" in error for error in validate_feature(feature))


def test_valid_hole_array():
    feature = {
        "feature_type": "hole_array",
        "params": {
            "plane": "前视基准面",
            "diameter": 6,
            "count": 4,
            "spacing": 15,
            "through_all": True,
            "center_x": -22.5,
            "center_y": 0,
        },
    }
    assert validate_feature(feature) == []


def test_hole_array_count_range():
    feature = {
        "feature_type": "hole_array",
        "params": {
            "plane": "前视基准面",
            "diameter": 6,
            "count": 1,
            "spacing": 15,
            "through_all": True,
        },
    }
    assert any("count" in error for error in validate_feature(feature))


def test_hole_array_bounds_against_base():
    tree = plate_tree(
        [
            {
                "feature_type": "hole_array",
                "params": {
                    "plane": "前视基准面",
                    "diameter": 10,
                    "count": 3,
                    "spacing": 15,
                    "through_all": True,
                    "center_x": 99,
                    "center_y": 0,
                },
            }
        ]
    )
    assert any("超出基体范围" in error for error in validate_feature_tree(tree))


def test_valid_note():
    feature = {
        "feature_type": "note",
        "params": {"text": "Vulcan 1.0", "x": 20, "y": 20, "height": 5},
    }
    assert validate_feature(feature) == []


def test_note_requires_text():
    assert validate_feature({"feature_type": "note", "params": {}})


def test_note_text_length_limit():
    feature = {"feature_type": "note", "params": {"text": "a" * 501}}
    assert any("500" in error for error in validate_feature(feature))


def test_valid_insert_component():
    feature = {
        "feature_type": "insert_component",
        "params": {"path": "C:/models/base.sldprt", "x": 0, "y": 0, "z": 0, "fixed": True},
    }
    assert validate_feature(feature) == []


def test_insert_component_requires_cad_file():
    feature = {"feature_type": "insert_component", "params": {"path": "C:/models/base.step"}}
    assert any("sldprt" in error for error in validate_feature(feature))


def test_extrude_mid_plane():
    feature = plate_feature()
    feature["params"]["end_condition"] = "mid_plane"
    assert validate_feature(feature) == []


def test_extrude_mid_plane_requires_depth():
    feature = plate_feature()
    feature["params"]["end_condition"] = "mid_plane"
    del feature["params"]["depth"]
    assert any("depth" in error for error in validate_feature(feature))


def test_extrude_two_sided_blind():
    feature = plate_feature()
    feature["params"]["depth2"] = 30
    assert validate_feature(feature) == []


def test_depth2_rejected_for_mid_plane():
    feature = plate_feature()
    feature["params"]["end_condition"] = "mid_plane"
    feature["params"]["depth2"] = 30
    assert any("depth2" in error for error in validate_feature(feature))


def test_cut_through_next_without_depth():
    feature = {
        "feature_type": "cut",
        "params": {
            "plane": "前视基准面",
            "shape": "circle",
            "diameter": 10,
            "end_condition": "through_next",
            "center_x": 10,
            "center_y": 10,
        },
    }
    assert validate_feature(feature) == []


def test_conflicting_end_condition_and_through_all():
    feature = {
        "feature_type": "cut",
        "params": {
            "plane": "前视基准面",
            "shape": "circle",
            "diameter": 10,
            "through_all": True,
            "end_condition": "mid_plane",
            "depth": 10,
            "center_x": 10,
            "center_y": 10,
        },
    }
    assert any("冲突" in error for error in validate_feature(feature))


def test_fillet_edge_filter():
    feature = {"feature_type": "fillet", "params": {"radius": 3, "edges": "axis_z"}}
    assert validate_feature(feature) == []


def test_fillet_rejects_unknown_edge_filter():
    feature = {"feature_type": "fillet", "params": {"radius": 3, "edges": "diagonal"}}
    assert any("edges" in error for error in validate_feature(feature))


def test_chamfer_circular_edges():
    feature = {"feature_type": "chamfer", "params": {"distance": 2, "edges": "circular"}}
    assert validate_feature(feature) == []


def test_extrude_rejects_through_all():
    feature = plate_feature()
    feature["params"]["through_all"] = True
    assert any("extrude" in error for error in validate_feature(feature))


def test_extrude_rejects_through_next():
    feature = plate_feature()
    feature["params"]["end_condition"] = "through_next"
    assert any("extrude" in error for error in validate_feature(feature))


def test_valid_edit_dimension():
    feature = {
        "feature_type": "edit_dimension",
        "params": {
            "dimension": "D1@Sketch1@Part.Part",
            "value": 12,
            "target": "Hole",
        },
    }
    assert validate_feature(feature) == []


def test_edit_dimension_requires_dimension():
    feature = {"feature_type": "edit_dimension", "params": {"value": 12}}
    assert any("dimension" in error for error in validate_feature(feature))


def test_edit_dimension_value_must_be_positive():
    feature = {
        "feature_type": "edit_dimension",
        "params": {"dimension": "D1@Sketch1@Part.Part", "value": -1},
    }
    assert any("value" in error for error in validate_feature(feature))


def test_extrude_plane_offset():
    feature = plate_feature()
    feature["params"]["plane_offset"] = 20
    assert validate_feature(feature) == []


def test_plane_offset_range():
    feature = plate_feature()
    feature["params"]["plane_offset"] = 20000
    assert any("plane_offset" in error for error in validate_feature(feature))


def test_valid_freeform_sketch():
    feature = {
        "feature_type": "sketch",
        "name": "Profile",
        "params": {
            "plane": "前视基准面",
            "closed": True,
            "segments": [
                {
                    "type": "polyline",
                    "points": [[-20, -20], [20, -20], [20, 20], [-20, 20]],
                }
            ],
        },
    }
    assert validate_feature(feature) == []


def test_freeform_sketch_requires_segments():
    feature = {"feature_type": "sketch", "params": {"plane": "前视基准面"}}
    assert any("segments" in error for error in validate_feature(feature))


def test_freeform_sketch_rejects_unknown_segment():
    feature = {
        "feature_type": "sketch",
        "params": {
            "plane": "前视基准面",
            "segments": [{"type": "bezier"}],
        },
    }
    assert any("type" in error for error in validate_feature(feature))


def test_extrude_can_reference_a_sketch():
    feature = {
        "feature_type": "extrude",
        "params": {"seed": "Profile", "depth": 20},
    }
    assert validate_feature(feature) == []


def test_standard_clearance_hole_without_diameter():
    feature = {
        "feature_type": "cut",
        "params": {
            "plane": "前视基准面",
            "thread": "M8",
            "hole_style": "clearance",
            "fit": "normal",
            "through_all": True,
            "center_x": 0,
            "center_y": 0,
        },
    }
    assert validate_feature(feature) == []


def test_standard_tapped_hole_array():
    feature = {
        "feature_type": "hole_array",
        "params": {
            "plane": "前视基准面",
            "thread": "M6",
            "hole_style": "tapped",
            "count": 3,
            "spacing": 20,
            "through_all": True,
            "center_x": 0,
            "center_y": 0,
        },
    }
    assert validate_feature(feature) == []


def test_thread_rejects_non_circle_shape():
    feature = {
        "feature_type": "cut",
        "params": {
            "plane": "前视基准面",
            "shape": "rectangle",
            "length": 20,
            "width": 10,
            "thread": "M8",
            "through_all": True,
        },
    }
    assert any("circle" in error for error in validate_feature(feature))


def test_thread_conflicts_with_sketch_seed():
    feature = {
        "feature_type": "cut",
        "params": {"seed": "Profile", "thread": "M8", "through_all": True},
    }
    assert any("seed" in error for error in validate_feature(feature))


def test_valid_configurations():
    tree = {
        "features": [
            {
                "feature_type": "extrude",
                "name": "Base",
                "params": {
                    "plane": "前视基准面",
                    "shape": "rectangle",
                    "length": 100,
                    "width": 60,
                    "depth": 20,
                },
            }
        ],
        "configurations": [
            {"name": "L80", "overrides": {"Base.length": 80}},
            {"name": "W40", "overrides": {"Base.width": 40}},
        ],
    }
    assert validate_feature_tree(tree) == []


def test_configuration_names_must_be_unique():
    tree = {
        "features": [
            {
                "feature_type": "extrude",
                "name": "Base",
                "params": {
                    "plane": "前视基准面",
                    "shape": "rectangle",
                    "length": 100,
                    "width": 60,
                    "depth": 20,
                },
            }
        ],
        "configurations": [
            {"name": "L80", "overrides": {"Base.length": 80}},
            {"name": "L80", "overrides": {"Base.width": 40}},
        ],
    }
    assert any("name" in error for error in validate_feature_tree(tree))


def test_configuration_override_key_needs_feature_and_parameter():
    tree = {
        "features": [
            {
                "feature_type": "extrude",
                "name": "Base",
                "params": {
                    "plane": "前视基准面",
                    "shape": "rectangle",
                    "length": 100,
                    "width": 60,
                    "depth": 20,
                },
            }
        ],
        "configurations": [{"name": "L80", "overrides": {"Base": 80}}],
    }
    assert any("Feature.parameter" in error for error in validate_feature_tree(tree))


def test_valid_drawing_view():
    feature = {
        "feature_type": "drawing_view",
        "params": {
            "model_path": "C:/temp/part.SLDPRT",
            "view": "front",
            "x": 100,
            "y": 100,
            "scale": 1,
        },
    }
    assert validate_feature(feature) == []


def test_drawing_view_requires_a_part_or_assembly():
    feature = {
        "feature_type": "drawing_view",
        "params": {"model_path": "C:/temp/part.step"},
    }
    assert any(".sldprt" in error for error in validate_feature(feature))


def test_valid_base_flange():
    feature = {
        "feature_type": "base_flange",
        "params": {
            "plane": "前视基准面",
            "shape": "rectangle",
            "length": 100,
            "width": 60,
            "thickness": 2,
            "radius": 1,
        },
    }
    assert validate_feature(feature) == []


def test_base_flange_requires_thickness():
    feature = {
        "feature_type": "base_flange",
        "params": {
            "plane": "前视基准面",
            "shape": "rectangle",
            "length": 100,
            "width": 60,
        },
    }
    assert any("thickness" in error for error in validate_feature(feature))
