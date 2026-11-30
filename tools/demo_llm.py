"""Deterministic OpenAI-compatible LLM for Vulcan demos and GIF capture.

Run:
    python tools/demo_llm.py --port 5055

The server returns a fixed feature tree chosen from keywords in the last user
message. It supports both normal and SSE streaming responses so the real
Vulcan server and SolidWorks add-in can exercise their normal code paths.
"""

import argparse
import json
import re
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


def p(**values):
    return values


CYLINDER = {
    "feature_type": "extrude",
    "name": "Cylinder",
    "params": p(
        plane="前视基准面",
        shape="circle",
        diameter=50,
        depth=100,
    ),
}

PLATE = {
    "model_name": "Mounting plate",
    "features": [
        {
            "feature_type": "extrude",
            "name": "Base",
            "params": p(
                plane="前视基准面",
                shape="rectangle",
                length=200,
                width=100,
                depth=20,
            ),
        },
        {
            "feature_type": "cut",
            "name": "Hole 1",
            "params": p(
                plane="前视基准面",
                shape="circle",
                diameter=10,
                through_all=True,
                center_x=90,
                center_y=40,
            ),
        },
        {
            "feature_type": "cut",
            "name": "Hole 2",
            "params": p(
                plane="前视基准面",
                shape="circle",
                diameter=10,
                through_all=True,
                center_x=90,
                center_y=-40,
            ),
        },
        {
            "feature_type": "cut",
            "name": "Hole 3",
            "params": p(
                plane="前视基准面",
                shape="circle",
                diameter=10,
                through_all=True,
                center_x=-90,
                center_y=40,
            ),
        },
        {
            "feature_type": "cut",
            "name": "Hole 4",
            "params": p(
                plane="前视基准面",
                shape="circle",
                diameter=10,
                through_all=True,
                center_x=-90,
                center_y=-40,
            ),
        },
    ],
}

STANDARD_HOLES = {
    "model_name": "Standard-hole plate",
    "features": [
        {
            "feature_type": "extrude",
            "name": "Base",
            "params": p(
                plane="前视基准面",
                shape="rectangle",
                length=120,
                width=80,
                depth=10,
            ),
        },
        {
            "feature_type": "cut",
            "name": "M8 clearance 1",
            "params": p(
                plane="前视基准面",
                thread="M8",
                hole_style="clearance",
                fit="normal",
                through_all=True,
                center_x=40,
                center_y=25,
            ),
        },
        {
            "feature_type": "cut",
            "name": "M8 clearance 2",
            "params": p(
                plane="前视基准面",
                thread="M8",
                hole_style="clearance",
                fit="normal",
                through_all=True,
                center_x=40,
                center_y=-25,
            ),
        },
        {
            "feature_type": "cut",
            "name": "M8 clearance 3",
            "params": p(
                plane="前视基准面",
                thread="M8",
                hole_style="clearance",
                fit="normal",
                through_all=True,
                center_x=-40,
                center_y=25,
            ),
        },
        {
            "feature_type": "cut",
            "name": "M8 clearance 4",
            "params": p(
                plane="前视基准面",
                thread="M8",
                hole_style="clearance",
                fit="normal",
                through_all=True,
                center_x=-40,
                center_y=-25,
            ),
        },
    ],
}

FREEFORM = {
    "model_name": "Freeform profile",
    "features": [
        {
            "feature_type": "sketch",
            "name": "Profile",
            "params": p(
                plane="前视基准面",
                closed=True,
                segments=[
                    {
                        "type": "polyline",
                        "points": [[-20, -20], [20, -20], [20, 20], [-20, 20]],
                    }
                ],
            ),
        },
        {
            "feature_type": "extrude",
            "name": "Profile boss",
            "params": p(seed="Profile", depth=20),
        },
    ],
}

CONFIGURATIONS = {
    "features": [
        {
            "feature_type": "extrude",
            "name": "Base",
            "params": p(
                plane="前视基准面",
                shape="rectangle",
                length=100,
                width=60,
                depth=20,
            ),
        },
        {
            "feature_type": "cut",
            "name": "Hole",
            "params": p(
                plane="前视基准面",
                shape="circle",
                diameter=8,
                through_all=True,
                center_x=0,
                center_y=0,
            ),
        },
    ],
    "configurations": [
        {"name": "L80", "overrides": {"Base.length": 80}},
        {"name": "W40", "overrides": {"Base.width": 40}},
        {"name": "H12", "overrides": {"Hole.diameter": 12}},
    ],
}

SHEET_METAL = {
    "feature_type": "base_flange",
    "name": "Sheet base",
    "params": p(
        plane="前视基准面",
        shape="rectangle",
        length=100,
        width=60,
        thickness=2,
        radius=1,
    ),
}

FILLET = {
    "feature_type": "fillet",
    "name": "Edge fillet",
    "params": p(radius=3, edges="all"),
}


def drawing_view(prompt):
    match = re.search(r"[A-Za-z]:\\[^\"'\n]+?\.sldprt", prompt, re.IGNORECASE)
    path = (
        match.group(0) if match else (r"C:\Users\Robus\AppData\Local\Temp\vulcan_demo_part.sldprt")
    )
    return {
        "feature_type": "drawing_view",
        "name": "Front view",
        "params": p(
            model_path=path,
            view="front",
            x=120,
            y=120,
            scale=1,
        ),
    }


def pick_tree(prompt):
    text = (prompt or "").lower()
    if "工程图" in prompt or "drawing" in text:
        return drawing_view(prompt)
    if "钣金" in prompt or "base flange" in text or "sheet metal" in text:
        return SHEET_METAL
    if "零件族" in prompt or "配置" in prompt or "configuration" in text:
        return CONFIGURATIONS
    if "自由草图" in prompt or "折线" in prompt or "freeform" in text:
        return FREEFORM
    if "标准孔" in prompt or "m8" in text or "thread" in text:
        return STANDARD_HOLES
    if "圆角" in prompt or "fillet" in text:
        return FILLET
    if "安装板" in prompt or "四角" in prompt or "plate" in text:
        return PLATE
    return CYLINDER


def completion_body(content):
    return {
        "id": "demo-completion",
        "object": "chat.completion",
        "created": int(time.time()),
        "model": "vulcan-demo",
        "choices": [
            {
                "index": 0,
                "message": {"role": "assistant", "content": content},
                "finish_reason": "stop",
            }
        ],
        "usage": {"prompt_tokens": 1, "completion_tokens": 1, "total_tokens": 2},
    }


class Handler(BaseHTTPRequestHandler):
    server_version = "VulcanDemoLLM/1.0"

    def log_message(self, fmt, *args):
        print("[demo-llm] " + (fmt % args), flush=True)

    def _read_body(self):
        length = int(self.headers.get("Content-Length", "0"))
        raw = self.rfile.read(length) if length else b"{}"
        return json.loads(raw.decode("utf-8"))

    def _send_json(self, body, status=200):
        data = json.dumps(body, ensure_ascii=False).encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def _send_stream(self, content):
        self.send_response(200)
        self.send_header("Content-Type", "text/event-stream; charset=utf-8")
        self.send_header("Cache-Control", "no-cache")
        self.end_headers()
        chunk_size = 48
        for index in range(0, len(content), chunk_size):
            chunk = {
                "id": "demo-chunk",
                "object": "chat.completion.chunk",
                "created": int(time.time()),
                "model": "vulcan-demo",
                "choices": [
                    {
                        "index": 0,
                        "delta": {"content": content[index : index + chunk_size]},
                        "finish_reason": None,
                    }
                ],
            }
            self.wfile.write(
                ("data: " + json.dumps(chunk, ensure_ascii=False) + "\n\n").encode("utf-8")
            )
            self.wfile.flush()
            time.sleep(0.015)
        final = {
            "id": "demo-chunk",
            "object": "chat.completion.chunk",
            "created": int(time.time()),
            "model": "vulcan-demo",
            "choices": [{"index": 0, "delta": {}, "finish_reason": "stop"}],
        }
        self.wfile.write(
            ("data: " + json.dumps(final, ensure_ascii=False) + "\n\n").encode("utf-8")
        )
        self.wfile.write(b"data: [DONE]\n\n")
        self.wfile.flush()

    def do_GET(self):
        if self.path.rstrip("/") in {"/health", "/v1/health"}:
            self._send_json({"status": "ok", "model": "vulcan-demo"})
            return
        self._send_json({"error": "not found"}, 404)

    def do_POST(self):
        if self.path.rstrip("/") not in {
            "/v1/chat/completions",
            "/chat/completions",
        }:
            self._send_json({"error": "not found"}, 404)
            return
        try:
            body = self._read_body()
        except Exception:
            self._send_json({"error": "invalid json"}, 400)
            return

        messages = body.get("messages") or []
        prompt = ""
        for message in reversed(messages):
            if message.get("role") == "user":
                prompt = message.get("content") or ""
                break
        tree = pick_tree(prompt)
        content = json.dumps(tree, ensure_ascii=False)
        print(
            "[demo-llm] prompt="
            + prompt[:80].replace("\n", " ")
            + " -> "
            + tree.get("feature_type", "features"),
            flush=True,
        )
        if body.get("stream"):
            self._send_stream(content)
        else:
            self._send_json(completion_body(content))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--host", default="127.0.0.1")
    parser.add_argument("--port", type=int, default=5055)
    args = parser.parse_args()
    server = ThreadingHTTPServer((args.host, args.port), Handler)
    print(f"Vulcan demo LLM on http://{args.host}:{args.port}/v1", flush=True)
    server.serve_forever()


if __name__ == "__main__":
    main()
