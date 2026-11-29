# Parses and validates a generate/revise request body.
# Keeping this out of app.py lets the HTTP layer stay a thin route map and
# makes the request contract testable without Flask.

import json
from dataclasses import dataclass

from config import Config
from services.feature_validator import validate_feature_tree
from services.language import normalize_language

CONTEXT_FIELDS = {
    "document_type",
    "document_name",
    "units",
    "body_count",
    "feature_count",
    "bbox_mm",
    "features",
    "selection",
}
MAX_CONTEXT_FEATURES = 40
MAX_CONTEXT_SELECTION = 10
MAX_DOCUMENT_NAME_LENGTH = 260


class RequestParseError(Exception):
    """A client-visible request error with its HTTP status."""

    def __init__(self, message, status=400):
        super().__init__(message)
        self.message = message
        self.status = status


@dataclass
class GenerateRequest:
    prompt: str
    language: str | None
    current_tree: dict | None
    context: dict | None


def sanitize_context(raw_context):
    """Return a context with only known keys and bounded lists."""
    if not isinstance(raw_context, dict):
        raise RequestParseError("context 必须是 JSON 对象")

    context = {}
    for key in CONTEXT_FIELDS:
        if key not in raw_context:
            continue
        value = raw_context[key]
        if key == "features" and isinstance(value, list):
            value = value[:MAX_CONTEXT_FEATURES]
        elif key == "selection" and isinstance(value, list):
            value = value[:MAX_CONTEXT_SELECTION]
        elif key == "document_name" and isinstance(value, str):
            value = value[:MAX_DOCUMENT_NAME_LENGTH]
        context[key] = value

    if not context:
        return None

    encoded = json.dumps(context, ensure_ascii=False)
    if len(encoded) > Config.MAX_CONTEXT_LENGTH:
        raise RequestParseError(f"context 不能超过{Config.MAX_CONTEXT_LENGTH}个字符")
    return context


def parse_generate_request(request_data):
    """Parse a request body into a GenerateRequest or raise RequestParseError."""
    if not isinstance(request_data, dict) or "prompt" not in request_data:
        raise RequestParseError("缺少必要字段: prompt")

    raw_prompt = request_data.get("prompt")
    if not isinstance(raw_prompt, str):
        raise RequestParseError("prompt必须是字符串")

    user_prompt = raw_prompt.strip()
    if not user_prompt:
        raise RequestParseError("prompt不能为空")
    if len(user_prompt) > Config.MAX_PROMPT_LENGTH:
        raise RequestParseError(f"prompt长度不能超过{Config.MAX_PROMPT_LENGTH}个字符")

    raw_language = request_data.get("language")
    language = normalize_language(raw_language)
    if raw_language is not None and language is None:
        raise RequestParseError("language 仅支持 zh、en、fr")

    current_tree = request_data.get("current_tree")
    if current_tree is not None:
        if not isinstance(current_tree, dict):
            raise RequestParseError("current_tree 必须是 JSON 对象")
        encoded_tree = json.dumps(current_tree, ensure_ascii=False)
        if len(encoded_tree) > Config.MAX_TREE_LENGTH:
            raise RequestParseError(f"current_tree 不能超过{Config.MAX_TREE_LENGTH}个字符")
        tree_errors = validate_feature_tree(current_tree)
        if tree_errors:
            raise RequestParseError("current_tree 参数无效: " + "; ".join(tree_errors))

    context = None
    raw_context = request_data.get("context")
    if raw_context is not None:
        context = sanitize_context(raw_context)

    return GenerateRequest(
        prompt=user_prompt,
        language=language,
        current_tree=current_tree,
        context=context,
    )
