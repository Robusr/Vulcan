import json

import pytest

from app import app, llm_client, rate_limiter
from config import Config

VALID_TREE = {
    "feature_type": "extrude",
    "name": "Cylinder",
    "params": {
        "plane": "前视基准面",
        "shape": "circle",
        "diameter": 50,
        "depth": 100,
    },
}

INVALID_TREE = {"foo": "bar"}


@pytest.fixture(autouse=True)
def reset_state(monkeypatch):
    app.config["TESTING"] = True
    rate_limiter.reset()
    monkeypatch.setattr(Config, "API_TOKEN", None)
    monkeypatch.setattr(rate_limiter, "limit", 60)
    monkeypatch.setattr(Config, "MAX_REPAIR_ATTEMPTS", 1)
    yield
    rate_limiter.reset()


@pytest.fixture
def client():
    return app.test_client()


def read_events(response):
    events = []
    for block in response.data.decode("utf-8").split("\n\n"):
        block = block.strip()
        if block.startswith("data:"):
            events.append(json.loads(block[len("data:") :].strip()))
    return events


def test_repair_retries_once_and_succeeds(client, monkeypatch):
    calls = []

    def fake(prompt, **kwargs):
        calls.append(prompt)
        return INVALID_TREE if len(calls) == 1 else VALID_TREE

    monkeypatch.setattr(llm_client, "call_model", fake)
    response = client.post("/api/v1/generate", json={"prompt": "a cylinder"})

    assert response.status_code == 200
    assert response.headers["X-Vulcan-Repair-Attempts"] == "1"
    assert len(calls) == 2
    assert "REPAIR_REQUIRED" in calls[1]
    assert response.get_json()["feature_type"] == "extrude"


def test_repair_disabled_when_attempts_is_zero(client, monkeypatch):
    monkeypatch.setattr(Config, "MAX_REPAIR_ATTEMPTS", 0)
    calls = []

    def fake(prompt, **kwargs):
        calls.append(prompt)
        return INVALID_TREE

    monkeypatch.setattr(llm_client, "call_model", fake)
    response = client.post("/api/v1/generate", json={"prompt": "a cylinder"})

    assert response.status_code == 400
    assert len(calls) == 1


def test_repair_gives_up_after_the_limit(client, monkeypatch):
    calls = []

    def fake(prompt, **kwargs):
        calls.append(prompt)
        return INVALID_TREE

    monkeypatch.setattr(llm_client, "call_model", fake)
    response = client.post("/api/v1/generate", json={"prompt": "a cylinder"})

    assert response.status_code == 400
    assert len(calls) == 2


def test_stream_repairs_and_emits_status(client, monkeypatch):
    calls = []

    def fake_stream(prompt, **kwargs):
        calls.append(prompt)
        if len(calls) == 1:
            yield json.dumps(INVALID_TREE)
        else:
            yield json.dumps(VALID_TREE)

    monkeypatch.setattr(llm_client, "stream_model", fake_stream)
    response = client.post("/api/v1/generate/stream", json={"prompt": "a cylinder"})

    events = read_events(response)
    types = [event["type"] for event in events]
    assert "status" in types
    assert types[-1] == "result"
    assert events[-1]["data"]["feature_type"] == "extrude"
    assert events[-1]["meta"]["repair_attempts"] == 1
    assert "REPAIR_REQUIRED" in calls[1]


def test_stream_parse_error_is_repaired(client, monkeypatch):
    calls = []

    def fake_stream(prompt, **kwargs):
        calls.append(prompt)
        if len(calls) == 1:
            yield "not json"
        else:
            yield json.dumps(VALID_TREE)

    monkeypatch.setattr(llm_client, "stream_model", fake_stream)
    response = client.post("/api/v1/generate/stream", json={"prompt": "a cylinder"})

    events = read_events(response)
    assert [event["type"] for event in events][-1] == "result"
    assert "not json" in calls[1]


def test_stream_repair_respects_the_limit(client, monkeypatch):
    monkeypatch.setattr(Config, "MAX_REPAIR_ATTEMPTS", 0)
    calls = []

    def fake_stream(prompt, **kwargs):
        calls.append(prompt)
        yield json.dumps(INVALID_TREE)

    monkeypatch.setattr(llm_client, "stream_model", fake_stream)
    response = client.post("/api/v1/generate/stream", json={"prompt": "a cylinder"})

    events = read_events(response)
    assert events[-1]["type"] == "error"
    assert len(calls) == 1
