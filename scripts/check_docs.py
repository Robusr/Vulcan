#!/usr/bin/env python3
"""Validate documentation links, anchors, translations, and changelog parity.

Checks local links and image references, that every English page has a Chinese
and French translation with the same heading structure, and that the changelog
version headings match across the root CHANGELOG.md and the localized copies.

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
VERSION_RE = re.compile(r"^### (\d+\.\d+\.\d+)\s*$", re.M)
LANGS = ("en", "zh", "fr")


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


def heading_levels(path: Path) -> list[int]:
    levels: list[int] = []
    in_fence = False
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.strip().startswith("```"):
            in_fence = not in_fence
            continue
        if in_fence:
            continue
        match = HEADING_RE.match(line)
        if match:
            levels.append(len(match.group(1)))
    return levels


def check_translations(docs: Path, errors: list[str]) -> None:
    pages = sorted(path.name for path in (docs / "en").glob("*.md"))
    for name in pages:
        for lang in LANGS:
            if not (docs / lang / name).exists():
                errors.append(
                    f"docs/{lang}/{name}: missing translation of docs/en/{name}"
                )
                continue
        present = [lang for lang in LANGS if (docs / lang / name).exists()]
        if len(present) != len(LANGS):
            continue
        seqs = {lang: heading_levels(docs / lang / name) for lang in LANGS}
        distinct = {tuple(seq) for seq in seqs.values()}
        if len(distinct) > 1:
            detail = ", ".join(f"{lang}={len(seq)}" for lang, seq in seqs.items())
            errors.append(
                f"docs/*/{name}: heading structure diverges across "
                f"translations ({detail} headings)"
            )


def check_changelogs(root: Path, errors: list[str]) -> None:
    files = [root / "CHANGELOG.md"] + [
        root / "docs" / lang / "changelog.md" for lang in LANGS
    ]
    versions = {
        path: VERSION_RE.findall(path.read_text(encoding="utf-8"))
        for path in files
        if path.exists()
    }
    if not versions:
        return
    baseline_path, baseline = next(iter(versions.items()))
    for path, found in versions.items():
        if found != baseline:
            errors.append(
                f"{path.relative_to(root)}: changelog versions {found} differ "
                f"from {baseline_path.relative_to(root)} {baseline}"
            )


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

    check_translations(ROOT / "docs", errors)
    check_changelogs(ROOT, errors)

    print(
        f"Checked {len(DOC_FILES)} markdown files, {checked} local targets, "
        f"and {len(LANGS)} translations."
    )
    if errors:
        print(f"{len(errors)} problem(s):")
        for error in errors:
            print("  - " + error)
        return 1
    print("Documentation links, anchors, translations, and changelogs are valid.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
