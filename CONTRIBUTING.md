# Contributing

## Branch model

- `main` is always releasable.
- `develop` integrates ongoing work.
- `feature/*`, `fix/*` and `chore/*` branches are short-lived and merged by pull
  request.

## Local checks

Run the same checks as CI before opening a pull request:

```bash
make ci          # or: just ci
```

`make` (Makefile) and `just` (justfile) run identical targets: `restore`,
`format`, `build`, `test`, `coverage`, `clean`. CI uses the Make targets.

Coverage is enforced at 90% line / 80% branch for the application and CLI
assemblies (`make coverage` / `just coverage`):

```bash
dotnet coverage collect \
  "dotnet test expense-tracker-cli.slnx -c Release --no-build --no-restore" \
  -s coverage.runsettings \
  -o artifacts/coverage/coverage.xml \
  -f cobertura
python3 scripts/check-coverage.py artifacts/coverage/coverage.xml --line 90 --branch 80
```

## Commit style

Use [Conventional Commits](https://www.conventionalcommits.org/), for example:

```text
feat(cli): add monthly budget warnings
fix(storage): preserve ids across restarts
test(summary): cover month and year filters
```
