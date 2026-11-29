# Robusr Mar.27th
# Flask entry point: access control, routes, and SSE framing only.
import hmac
import json

from flask import Flask, Response, jsonify, request
from werkzeug.exceptions import RequestEntityTooLarge
from werkzeug.middleware.proxy_fix import ProxyFix

from config import Config
from services.generation import (
    DeltaEvent,
    ErrorEvent,
    GenerationService,
    ResultEvent,
    StatusEvent,
)
from services.llm_client import LLMClient
from services.providers import normalize_provider
from services.request_parser import RequestParseError, parse_generate_request
from utils.exceptions import APIConnectionError, LLMResponseError
from utils.logger import setup_logger
from utils.rate_limit import RateLimiter

logger = setup_logger(__name__)
app = Flask(__name__)
# Room for the prompt plus a maximum revision tree and document context.
app.config["MAX_CONTENT_LENGTH"] = 128 * 1024
if Config.TRUST_PROXY:
    app.wsgi_app = ProxyFix(  # type: ignore[method-assign]
        app.wsgi_app, x_for=1, x_proto=1, x_host=1
    )

llm_client = LLMClient()
generation_service = GenerationService(llm_client)
rate_limiter = RateLimiter(Config.RATE_LIMIT_PER_MINUTE, 60, Config.RATE_LIMIT_MAX_KEYS)


def _error(message, status):
    return jsonify({"message": message, "status": "error"}), status


def _sse(payload):
    return "data: " + json.dumps(payload, ensure_ascii=False) + "\n\n"


def _parse_generate_request():
    """Return (request, error_response)."""
    try:
        parsed = parse_generate_request(request.get_json(silent=True))
        return parsed, None
    except RequestParseError as exc:
        return None, _error(exc.message, exc.status)


def _request_provider():
    """Return (provider, error_response)."""
    raw = request.headers.get("X-LLM-Provider")
    if not raw:
        return None, None
    provider = normalize_provider(raw)
    if provider is None:
        return None, _error("不支持的服务商，可选 openai 或 anthropic", 400)
    return provider, None


def _request_options(language):
    return {
        "api_key": request.headers.get("X-LLM-API-Key"),
        "base_url": request.headers.get("X-LLM-Base-URL"),
        "model": request.headers.get("X-LLM-Model"),
        "language": language,
    }


@app.before_request
def enforce_access_controls():
    if request.path == "/health":
        return None

    if Config.API_TOKEN:
        expected = f"Bearer {Config.API_TOKEN}"
        provided = request.headers.get("Authorization", "")
        if not hmac.compare_digest(provided, expected):
            return _error("未授权", 401)

    if request.path in {"/api/v1/generate", "/api/v1/generate/stream"}:
        client_key = request.remote_addr or "unknown"
        if rate_limiter.is_limited(client_key):
            return _error("请求过于频繁，请稍后重试", 429)

    return None


@app.errorhandler(RequestEntityTooLarge)
def handle_large_request(_):
    return _error("请求体过大", 413)


@app.route("/health", methods=["GET"])
def health_check():
    return jsonify({"status": "ok", "model": Config.QINIU_MODEL}), 200


@app.route("/api/v1/generate", methods=["POST"])
def generate_model():
    try:
        parsed, error_response = _parse_generate_request()
        if error_response:
            return error_response

        provider, provider_error = _request_provider()
        if provider_error:
            return provider_error

        result = generation_service.generate(
            parsed.prompt,
            _request_options(parsed.language),
            provider,
            parsed.current_tree,
            parsed.context,
        )
        if result.error:
            return _error(result.error, 400)

        response = jsonify(result.model_data)
        if result.repair_attempts:
            response.headers["X-Vulcan-Repair-Attempts"] = str(result.repair_attempts)
        return response, 200

    except APIConnectionError as exc:
        logger.error("API连接错误: %s", exc)
        return _error(exc.message, exc.status_code)
    except LLMResponseError as exc:
        logger.error("LLM响应错误: %s", exc)
        return _error(exc.message, exc.status_code)
    except Exception:
        logger.exception("服务未知错误")
        return _error("服务内部错误", 500)


@app.route("/api/v1/generate/stream", methods=["POST"])
def generate_model_stream():
    parsed, error_response = _parse_generate_request()
    if error_response:
        return error_response

    provider, provider_error = _request_provider()
    if provider_error:
        return provider_error

    options = _request_options(parsed.language)

    def event_stream():
        for event in generation_service.stream(
            parsed.prompt,
            options,
            provider,
            parsed.current_tree,
            parsed.context,
        ):
            if isinstance(event, DeltaEvent):
                yield _sse({"type": "delta", "text": event.text})
            elif isinstance(event, StatusEvent):
                yield _sse(
                    {
                        "type": "status",
                        "message": event.message,
                        "attempt": event.attempt,
                    }
                )
            elif isinstance(event, ResultEvent):
                yield _sse(
                    {
                        "type": "result",
                        "data": event.model_data,
                        "meta": {"repair_attempts": event.repair_attempts},
                    }
                )
            elif isinstance(event, ErrorEvent):
                yield _sse(
                    {
                        "type": "error",
                        "message": event.message,
                        "status": event.status,
                    }
                )

    return Response(
        event_stream(),
        mimetype="text/event-stream",
        headers={"Cache-Control": "no-cache", "X-Accel-Buffering": "no"},
    )


if __name__ == "__main__":
    if not Config.API_TOKEN:
        logger.warning("VULCAN_API_TOKEN 未设置，服务端未启用鉴权。不要将服务暴露到公网。")
    app.run(host=Config.HOST, port=Config.PORT, debug=Config.DEBUG)
