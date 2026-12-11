#!/usr/bin/env python3
"""Generate a CHANGELOG.md section for a release from Conventional Commits.

Reads `git log` between the previous tag and this release (or HEAD when the
tag does not exist locally yet, e.g. in the release workflow), groups
subjects by type, and inserts a `## [version] - date` section directly
under `## [Unreleased]`. The staging bullets under `[Unreleased]` are
cleared, since the generated section now contains those commits.

Idempotent: if the version section already exists, the file is untouched.

Usage:
    python3 scripts/update-changelog.py --version 0.2.0
    python3 scripts/update-changelog.py --version v0.2.0 --dry-run
"""

from __future__ import annotations

import argparse
import html
import re
import subprocess
import sys
from datetime import date
from pathlib import Path

GROUPS: list[tuple[str, tuple[str, ...]]] = [
    ("Features", ("feat",)),
    ("Bug Fixes", ("fix",)),
    ("Performance", ("perf",)),
    ("Refactoring", ("refactor",)),
    ("Tests", ("test",)),
    ("Documentation", ("docs",)),
    ("Build & CI/CD", ("ci", "build")),
    ("Dependencies", ("deps",)),
    ("Other Changes", ("style", "revert", "chore", "")),
]

CONVENTIONAL = re.compile(r"^(\w+)(?:\(([^)]*)\))?(!)?:\s+(.*)$")
UNRELEASED_RE = re.compile(r"^## \[Unreleased\].*$", re.MULTILINE)
SECTION_RE = re.compile(r"^## \[.+\].*$", re.MULTILINE)


def git(*args: str) -> str:
    return subprocess.run(
        ["git", *args], capture_output=True, text=True, check=False
    ).stdout


def group_for(commit_type: str, scope: str) -> str:
    if scope == "deps" or commit_type == "deps":
        return "Dependencies"
    for title, types in GROUPS:
        if commit_type in types:
            return title
    return "Other Changes"


def collect_entries(end_ref: str, prev_tag: str | None) -> dict[str, list[str]]:
    range_spec = f"{prev_tag}..{end_ref}" if prev_tag else end_ref
    raw = git("log", "--no-merges", "--pretty=format:%s%x1f%h%x1e", range_spec)
    entries: dict[str, list[str]] = {title: [] for title, _ in GROUPS}
    for record in raw.split("\x1e"):
        record = record.strip()
        if not record:
            continue
        subject, _, short_hash = record.partition("\x1f")
        match = CONVENTIONAL.match(subject)
        if match:
            commit_type, scope, breaking, text = match.groups()
            scope = scope or ""
            if commit_type == "chore" and scope == "release":
                continue  # changelog bot commits from previous releases
            title = group_for(commit_type, scope)
            suffix = " **BREAKING**" if breaking else ""
        else:
            title, text, suffix = "Other Changes", subject, ""
        entries[title].append(f"- {text.strip()} ({short_hash.strip()}){suffix}")
    return {title: items for title, items in entries.items() if items}


def render_section(version: str, day: str, entries: dict[str, list[str]]) -> str:
    lines = [f"## [{version}] - {day}", ""]
    if not entries:
        lines += ["### Other Changes", "", "- No notable changes.", ""]
        return "\n".join(lines)
    for title, _ in GROUPS:
        if title not in entries:
            continue
        lines += [f"### {title}", "", *entries[title], ""]
    return "\n".join(lines)


PAGE_TEMPLATE = """<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Changelog — expense-cli manual</title>
<link rel="stylesheet" href="assets/style.css">
</head>
<body>
<header class="site-header">
  <a class="brand" href="index.html">expense-cli <span>manual</span></a>
  <nav>
    <a href="getting-started.html">Getting started</a>
    <a href="commands.html">Commands</a>
    <a href="storage.html">Data, budgets &amp; export</a>
    <a href="architecture.html">Architecture</a>
    <a href="development.html">Development &amp; CI/CD</a>
    <a href="releases.html">Releases</a>
    <a class="active" href="changelog.html">Changelog</a>
  </nav>
</header>
<main>
<h1>Changelog</h1>
<p>All notable changes to <code>expense-cli</code> are documented here, following
<a href="https://keepachangelog.com/en/1.1.0/">Keep a Changelog</a> and
<a href="https://semver.org">Semantic Versioning</a>. The source of truth is
<a href="https://github.com/phatngth-dev/expense-tracker-cli/blob/main/CHANGELOG.md">CHANGELOG.md</a>
in the repository; download assets and full per-version notes are on the
<a href="releases.html">Releases page</a> and on
<a href="https://github.com/phatngth-dev/expense-tracker-cli/releases">GitHub releases</a>.</p>
<p>Entries are generated from Conventional Commit subjects
(<code>make changelog VERSION=…</code>, run automatically by the release workflow on every
tag). Work in progress is staged under <strong>Unreleased</strong> below. This page is
regenerated from <code>CHANGELOG.md</code> by the same script.</p>
__CONTENT__
</main>
<footer>expense-cli manual · <a href="https://github.com/phatngth-dev/expense-tracker-cli">source on GitHub</a></footer>
</body>
</html>
"""


def inline_markup(text: str) -> str:
    escaped = html.escape(text)
    escaped = re.sub(r"\[([^\]]+)\]\(([^)\s]+)\)", r'<a href="\2">\1</a>', escaped)
    return re.sub(r"`([^`]+)`", r"<code>\1</code>", escaped)


def render_changelog_html(changelog_text: str) -> str:
    """Render the markdown subset used in CHANGELOG.md to page body HTML."""
    out: list[str] = []
    in_list = False
    started = False
    paragraph: list[str] = []

    def close_list() -> None:
        nonlocal in_list
        if in_list:
            out.append("</ul>")
            in_list = False

    def flush_paragraph() -> None:
        if paragraph:
            out.append(f"<p>{inline_markup(' '.join(paragraph))}</p>")
            paragraph.clear()

    for raw in changelog_text.splitlines():
        line = raw.strip()
        heading = re.match(r"^##\s+\[([^\]]+)\](?:\s*-\s*(.+))?$", line)
        if heading:
            started = True
            close_list()
            flush_paragraph()
            label, day = heading.groups()
            suffix = f" — {html.escape(day)}" if day else ""
            out += ["", f"<h2>[{html.escape(label)}]{suffix}</h2>"]
        elif not started or re.match(r"^\[.+\]:\s*https?://", line):
            continue
        elif line.startswith("### "):
            close_list()
            flush_paragraph()
            out += ["", f"<h3>{inline_markup(line[4:])}</h3>"]
        elif line.startswith("- "):
            flush_paragraph()
            if not in_list:
                out.append("<ul>")
                in_list = True
            out.append(f"  <li>{inline_markup(line[2:])}</li>")
        elif line:
            close_list()
            paragraph.append(line)
        else:
            close_list()
            flush_paragraph()
    close_list()
    flush_paragraph()
    return PAGE_TEMPLATE.replace("__CONTENT__", "\n".join(out).strip() + "\n")


def write_changelog_html(changelog_path: Path, changelog_text: str) -> Path | None:
    page = changelog_path.parent / "docs" / "changelog.html"
    if not page.parent.is_dir():
        return None
    page.write_text(render_changelog_html(changelog_text))
    return page


def update_changelog(
    path: Path, version: str, day: str, repo: str, dry_run: bool
) -> str:
    tag = f"v{version}"
    text = path.read_text() if path.is_file() else (
        "# Changelog\n\n"
        "All notable changes to this project are documented in this file.\n\n"
        "## [Unreleased]\n"
    )
    if re.search(rf"^## \[{re.escape(version)}\]", text, re.MULTILINE):
        return f"{path}: section [{version}] already exists, unchanged."

    tags = [t for t in git("tag", "--sort=-v:refname").splitlines() if t]
    prev_tag = next((t for t in tags if t != tag), None)
    end_ref = tag if git("rev-parse", "-q", "--verify", f"refs/tags/{tag}") else "HEAD"
    section = render_section(version, day, collect_entries(end_ref, prev_tag))

    if dry_run:
        return section

    # Fold the staging area: clear bullets under [Unreleased], then insert
    # the new version section right below the Unreleased header.
    header = UNRELEASED_RE.search(text)
    if header:
        following = SECTION_RE.search(text, header.end())
        head = text[: header.end()].rstrip() + "\n\n"
        tail = text[following.start():] if following else ""
        text = head + section + (("\n" + tail) if tail else "")
    else:
        text = text.rstrip() + "\n\n" + section

    # Refresh compare links at the end of the file.
    text = re.sub(rf"^\[(Unreleased|{re.escape(version)})\]:.*\n?", "", text, flags=re.MULTILINE)
    text = text.rstrip() + "\n"
    text += f"[Unreleased]: https://github.com/{repo}/compare/{tag}...HEAD\n"
    if prev_tag:
        text += f"[{version}]: https://github.com/{repo}/compare/{prev_tag}...{tag}\n"
    else:
        text += f"[{version}]: https://github.com/{repo}/releases/tag/{tag}\n"

    path.write_text(text)
    message = f"{path}: added [{version}] section."
    page = write_changelog_html(path, text)
    if page is not None:
        message += f" Regenerated {page}."
    return message


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--version", help="Release version, e.g. 0.2.0 or v0.2.0 (not needed with --html-only)")
    parser.add_argument("--date", default=date.today().isoformat())
    parser.add_argument("--changelog", type=Path, default=Path("CHANGELOG.md"))
    parser.add_argument("--repo", default="phatngth-dev/expense-tracker-cli")
    parser.add_argument("--dry-run", action="store_true", help="Print the section instead of writing")
    parser.add_argument("--html-only", action="store_true", help="Only regenerate docs/changelog.html from the existing changelog")
    args = parser.parse_args()

    if args.html_only:
        page = write_changelog_html(args.changelog, args.changelog.read_text())
        print(f"Regenerated {page}." if page else "docs/changelog.html not found; skipped.")
        return 0
    if not args.version:
        parser.error("--version is required unless --html-only is given")

    version = args.version.removeprefix("v")
    print(update_changelog(args.changelog, version, args.date, args.repo, args.dry_run))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
