# Builds the user message for the model. Claims in the prompt stay language
# neutral: the feature tree and document context are anchored with ASCII
# markers so the native zh/en/fr system prompts can refer to them.

import json


def _compact_json(value):
    return json.dumps(value, ensure_ascii=False, separators=(",", ":"))


def build_user_input(instruction, current_tree=None, context=None, repair_note=None):
    """Compose the user instruction plus optional revision/context payloads."""
    parts = [instruction.strip()]
    if current_tree is not None:
        parts.append("CURRENT_FEATURE_TREE:\n" + _compact_json(current_tree))
    if context is not None:
        parts.append("DOCUMENT_CONTEXT:\n" + _compact_json(context))
    if repair_note:
        parts.append(repair_note.strip())
    return "\n\n".join(parts)


def build_repair_note(model_data, error, raw_text=None):
    """Ask the model to correct its previous output using the validator errors."""
    if model_data is None:
        previous = raw_text or ""
    else:
        try:
            previous = _compact_json(model_data)
        except (TypeError, ValueError):
            previous = raw_text or ""
    if len(previous) > 16000:
        previous = previous[:16000]
    return (
        "REPAIR_REQUIRED:\n"
        "The previous output failed server validation:\n"
        + str(error)
        + "\nPrevious output:\n"
        + previous
        + "\nReturn the complete corrected JSON only."
    )
