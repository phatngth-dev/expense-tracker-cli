#!/usr/bin/env python3
"""Fail a build when Cobertura coverage is below the configured thresholds."""

from __future__ import annotations

import argparse
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


def percentage(value: str | None) -> float:
    if value is None:
        return 0.0
    return float(value) * 100.0


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("report", type=Path, help="Cobertura XML report")
    parser.add_argument("--line", type=float, default=90.0)
    parser.add_argument("--branch", type=float, default=80.0)
    args = parser.parse_args()

    if not args.report.is_file():
        print(f"coverage report not found: {args.report}", file=sys.stderr)
        return 1

    root = ET.parse(args.report).getroot()
    line = percentage(root.get("line-rate"))
    branch = percentage(root.get("branch-rate"))

    print(f"line coverage:   {line:.2f}% (required {args.line:.2f}%)")
    print(f"branch coverage: {branch:.2f}% (required {args.branch:.2f}%)")

    for package in root.findall("packages/package"):
        name = package.get("name", "unknown")
        package_line = percentage(package.get("line-rate"))
        package_branch = percentage(package.get("branch-rate"))
        print(
            f"  {name}: line {package_line:.2f}% / branch {package_branch:.2f}%"
        )

    if line + 1e-9 < args.line or branch + 1e-9 < args.branch:
        print("coverage thresholds not met", file=sys.stderr)
        return 1

    print("coverage thresholds met")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
