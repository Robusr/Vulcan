import re

from prompts import (
    PROMPT_VERSION,
    SYSTEM_PROMPTS,
    get_context_prompt,
    get_revision_prompt,
)


def test_prompt_version_is_current():
    assert PROMPT_VERSION == "3.7.0"


def test_revision_prompt_references_the_tree_marker():
    for language in SYSTEM_PROMPTS:
        prompt = get_revision_prompt(language)
        assert "CURRENT_FEATURE_TREE" in prompt, language
        assert "complete" in prompt.lower() or "完整" in prompt or "complet" in prompt, language


def test_context_prompt_references_the_context_marker():
    for language in SYSTEM_PROMPTS:
        prompt = get_context_prompt(language)
        assert "DOCUMENT_CONTEXT" in prompt, language
        assert "selection" in prompt, language


def test_prompt_example_has_four_unique_holes():
    for language, prompt in SYSTEM_PROMPTS.items():
        pairs = re.findall(
            r'"center_x":\s*(-?\d+(?:\.\d+)?),\s*"center_y":\s*(-?\d+(?:\.\d+)?)',
            prompt,
        )
        corner_pairs = [pair for pair in pairs if pair[1] in {"40", "-40"}]
        assert len(corner_pairs) == 4, language
        assert len(set(corner_pairs)) == 4, language
        assert set(corner_pairs) == {
            ("90", "40"),
            ("90", "-40"),
            ("-90", "40"),
            ("-90", "-40"),
        }, language


def test_prompt_documents_new_feature_types():
    for language, prompt in SYSTEM_PROMPTS.items():
        for feature_type in ("extrude", "cut", "revolve", "fillet", "chamfer"):
            assert feature_type in prompt, (language, feature_type)


def test_prompt_documents_relational_feature_types():
    for language, prompt in SYSTEM_PROMPTS.items():
        for feature_type in (
            "linear_pattern",
            "circular_pattern",
            "mirror",
            "shell",
            "draft",
            "sweep",
            "loft",
            "rib",
            "counterbore",
            "countersink",
            "hole_array",
            "note",
            "insert_component",
        ):
            assert feature_type in prompt, (language, feature_type)


def test_prompt_documents_draft_angle():
    for language, prompt in SYSTEM_PROMPTS.items():
        assert "draft_angle" in prompt, language


def test_prompts_are_distinct_languages():
    assert "你是" in SYSTEM_PROMPTS["zh"]
    assert "You are" in SYSTEM_PROMPTS["en"]
    assert "Tu es" in SYSTEM_PROMPTS["fr"]


def test_prompt_documents_edit_dimension():
    for language, prompt in SYSTEM_PROMPTS.items():
        assert "edit_dimension" in prompt, language


def test_prompt_documents_freeform_sketch():
    for language, prompt in SYSTEM_PROMPTS.items():
        assert "sketch -" in prompt, language
        assert "segments" in prompt, language


def test_prompt_documents_configurations():
    for language, prompt in SYSTEM_PROMPTS.items():
        assert "configurations" in prompt, language
        assert "overrides" in prompt, language


def test_prompt_documents_drawing_view():
    for language, prompt in SYSTEM_PROMPTS.items():
        assert "drawing_view" in prompt, language


def test_prompt_documents_base_flange():
    for language, prompt in SYSTEM_PROMPTS.items():
        assert "base_flange" in prompt, language
