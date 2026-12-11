# Contributing

## Branch model

- `main` is always releasable.
- `develop` integrates ongoing work.
- `feature/*`, `fix/*` and `chore/*` branches are short-lived and merged by pull
  request.

## Local checks

Run the same checks as CI before opening a pull request:

```bash
make ci
```

The `Makefile` is the sole task runner: `restore`, `format`, `format-fix`,
`build`, `run`, `test`, `coverage`, `ci`, `clean`, `publish`, `smoke`, `docs`.
CI uses the same Make targets, so local and CI commands cannot drift.

Coverage is enforced at 90% line / 80% branch for the application and CLI
assemblies:

```bash
make coverage   # writes artifacts/coverage/coverage.xml, enforces the gate
```

## Commit style

Use [Conventional Commits](https://www.conventionalcommits.org/), for example:

```text
feat(cli): add monthly budget warnings
fix(storage): preserve ids across restarts
test(summary): cover month and year filters
```

Commit subjects become release notes and `CHANGELOG.md` entries, grouped by
type/scope/labels (`.github/release.yml`). Add notable staging notes under
`## [Unreleased]` in `CHANGELOG.md` when a change deserves a human-readable
line. On release tags the workflow runs `make changelog VERSION=<version>`
and commits the generated section to `main` — you can preview it locally with
`python3 scripts/update-changelog.py --version <version> --dry-run`.
