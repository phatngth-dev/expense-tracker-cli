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
    return f"{path}: added [{version}] section."


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--version", required=True, help="Release version, e.g. 0.2.0 or v0.2.0")
    parser.add_argument("--date", default=date.today().isoformat())
    parser.add_argument("--changelog", type=Path, default=Path("CHANGELOG.md"))
    parser.add_argument("--repo", default="phatngth-dev/expense-tracker-cli")
    parser.add_argument("--dry-run", action="store_true", help="Print the section instead of writing")
    args = parser.parse_args()

    version = args.version.removeprefix("v")
    print(update_changelog(args.changelog, version, args.date, args.repo, args.dry_run))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
