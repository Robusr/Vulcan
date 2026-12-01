#!/usr/bin/env python3
"""Validate local links, anchors, and image references in the documentation.

Run from the repository root:
    python scripts/check_docs.py
"""

from __future__ import annotations

import re
import sys
import unicodedata
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DOC_FILES = sorted(
    list(ROOT.glob("README*.md"))
    + [ROOT / "CHANGELOG.md", ROOT / "CONTRIBUTING.md", ROOT / "SECURITY.md"]
    + list((ROOT / "docs").glob("**/*.md"))
)
LINK_RE = re.compile(r"(!?)\[([^\]]*)\]\(([^)\s]+)(?:\s+\"[^\"]*\")?\)")
HTML_RE = re.compile(r'(?:src|href)="([^"]+)"')
HEADING_RE = re.compile(r"^(#{1,6})\s+(.+?)\s*$")


def github_slug(text: str) -> str:
    text = text.strip().lower()
    text = re.sub(r"`([^`]*)`", r"\1", text)
    text = re.sub(r"<[^>]+>", "", text)
    text = "".join(
        ch
        for ch in text
        if ch.isalnum() or ch in "-_ "
        or unicodedata.category(ch).startswith("L")
    )
    return text.replace(" ", "-").strip("-")


def headings(path: Path) -> set[str]:
    result: set[str] = set()
    in_fence = False
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.strip().startswith("```"):
            in_fence = not in_fence
            continue
        if in_fence:
            continue
        match = HEADING_RE.match(line)
        if match:
            result.add(github_slug(match.group(2)))
    return result


def strip_code(text: str) -> str:
    text = re.sub(r"```.*?```", "", text, flags=re.S)
    text = re.sub(r"`[^`\n]*`", "", text)
    return text


def normalize_target(target: str) -> str:
    return target.split("#", 1)[0].split("?", 1)[0]


def main() -> int:
    errors: list[str] = []
    checked = 0
    heading_cache: dict[Path, set[str]] = {}

    for path in DOC_FILES:
        if not path.exists():
            continue
        text = strip_code(path.read_text(encoding="utf-8"))
        targets = [m.group(3) for m in LINK_RE.finditer(text)]
        targets += HTML_RE.findall(text)
        for target in targets:
            if not target or target.startswith(("http://", "https://", "mailto:", "tel:")):
                continue
            if target.startswith("#"):
                anchor = target[1:]
                if anchor:
                    cached = heading_cache.setdefault(path, headings(path))
                    if anchor not in cached:
                        errors.append(f"{path.relative_to(ROOT)}: missing anchor #{anchor}")
                continue
            checked += 1
            path_part, _, anchor = target.partition("#")
            resolved = (path.parent / path_part).resolve()
            try:
                resolved.relative_to(ROOT)
            except ValueError:
                errors.append(f"{path.relative_to(ROOT)}: link escapes repository: {target}")
                continue
            if not resolved.exists():
                errors.append(f"{path.relative_to(ROOT)}: missing file {target}")
                continue
            if anchor and resolved.suffix.lower() == ".md":
                cached = heading_cache.setdefault(resolved, headings(resolved))
                if anchor not in cached:
                    errors.append(
                        f"{path.relative_to(ROOT)}: missing anchor {target}"
                    )

    print(f"Checked {len(DOC_FILES)} markdown files and {checked} local targets.")
    if errors:
        print(f"{len(errors)} broken reference(s):")
        for error in errors:
            print("  - " + error)
        return 1
    print("Documentation links and anchors are valid.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
