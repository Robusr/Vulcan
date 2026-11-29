# Generation orchestration: one model call, optional self-repair, and the
# streaming event sequence. The HTTP layer only translates these events.

from dataclasses import dataclass

from config import Config
from services.feature_validator import validate_feature_tree
from services.llm_client import parse_feature_content
from services.request_builder import build_repair_note, build_user_input
from utils.exceptions import APIConnectionError, LLMResponseError
from utils.logger import setup_logger

logger = setup_logger(__name__)


@dataclass
class GenerationResult:
    model_data: dict | None
    error: str | None
    repair_attempts: int


@dataclass
class DeltaEvent:
    text: str


@dataclass
class StatusEvent:
    message: str
    attempt: int


@dataclass
class ResultEvent:
    model_data: dict
    repair_attempts: int


@dataclass
class ErrorEvent:
    message: str
    status: int


def model_error(model_data):
    """Return a validation error string, or None when the tree is usable."""
    if not isinstance(model_data, dict):
        return "模型返回格式错误"

    is_valid_single = model_data.get("feature_type") is not None
    features = model_data.get("features")
    is_valid_multi = isinstance(features, list) and len(features) > 0

    if not (is_valid_single or is_valid_multi):
        return "模型返回格式错误，缺少有效特征信息"

    validation_errors = validate_feature_tree(model_data)
    if validation_errors:
        return "模型返回参数无效: " + "; ".join(validation_errors)

    return None


class GenerationService:
    """Owns provider calls, validation, and the repair loop."""

    def __init__(self, llm_client):
        self.llm_client = llm_client

    def _once(
        self,
        instruction,
        options,
        provider,
        current_tree,
        context,
        repair_note=None,
    ):
        user_input = build_user_input(instruction, current_tree, context, repair_note)
        return self.llm_client.call_model(
            user_input,
            api_key=options["api_key"],
            base_url=options["base_url"],
            model=options["model"],
            language=options["language"],
            provider=provider,
            revision=current_tree is not None,
            has_context=context is not None,
            language_hint=instruction,
        )

    def generate(self, instruction, options, provider, current_tree, context):
        """Run one call plus up to MAX_REPAIR_ATTEMPTS repair calls."""
        model_data = self._once(instruction, options, provider, current_tree, context)
        error = model_error(model_data)
        attempts = 0

        while error and attempts < Config.MAX_REPAIR_ATTEMPTS:
            attempts += 1
            logger.info("模型输出未通过校验，进行第 %d 次自动修正", attempts)
            model_data = self._once(
                instruction,
                options,
                provider,
                current_tree,
                context,
                repair_note=build_repair_note(model_data, error),
            )
            error = model_error(model_data)

        return GenerationResult(
            model_data=model_data,
            error=error,
            repair_attempts=attempts,
        )

    def _stream_attempt(
        self,
        instruction,
        options,
        provider,
        current_tree,
        context,
        repair_note=None,
    ):
        """Yield text deltas and return the accumulated raw text."""
        user_input = build_user_input(instruction, current_tree, context, repair_note)
        chunks = []
        for text in self.llm_client.stream_model(
            user_input,
            api_key=options["api_key"],
            base_url=options["base_url"],
            model=options["model"],
            language=options["language"],
            provider=provider,
            revision=current_tree is not None,
            has_context=context is not None,
            language_hint=instruction,
        ):
            chunks.append(text)
            yield DeltaEvent(text)
        return "".join(chunks)

    def stream(self, instruction, options, provider, current_tree, context):
        """Yield Delta/Status/Result/Error events for the SSE endpoint."""
        try:
            raw_text = yield from self._stream_attempt(
                instruction, options, provider, current_tree, context
            )
            model_data, error_message = self._parse_and_validate(raw_text)
            attempts = 0

            while error_message and attempts < Config.MAX_REPAIR_ATTEMPTS:
                attempts += 1
                logger.info("流式输出未通过校验，进行第 %d 次自动修正", attempts)
                yield StatusEvent("输出未通过校验，正在自动修正...", attempts)
                raw_text = yield from self._stream_attempt(
                    instruction,
                    options,
                    provider,
                    current_tree,
                    context,
                    repair_note=build_repair_note(model_data, error_message, raw_text=raw_text),
                )
                model_data, error_message = self._parse_and_validate(raw_text)

            if error_message:
                yield ErrorEvent(error_message, 400)
                return

            yield ResultEvent(model_data, attempts)
        except APIConnectionError as exc:
            logger.error("流式 API 连接错误: %s", exc)
            yield ErrorEvent(exc.message, exc.status_code)
        except LLMResponseError as exc:
            logger.error("流式 LLM 响应错误: %s", exc)
            yield ErrorEvent(exc.message, exc.status_code)
        except Exception:
            logger.exception("流式服务未知错误")
            yield ErrorEvent("服务内部错误", 500)

    @staticmethod
    def _parse_and_validate(raw_text):
        try:
            model_data = parse_feature_content(raw_text)
            parse_error = None
        except LLMResponseError as exc:
            model_data = None
            parse_error = exc.message
        return model_data, parse_error or model_error(model_data)
