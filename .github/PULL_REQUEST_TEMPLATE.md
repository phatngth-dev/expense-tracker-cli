## Summary

<!-- What changed and why (Conventional Commits subject line goes in the PR title). -->

## Change type

- [ ] feat — new user-facing behavior
- [ ] fix — bug fix
- [ ] refactor / perf — no behavior change
- [ ] test — tests only
- [ ] docs — documentation only
- [ ] ci / build — workflows, Makefile, tooling
- [ ] chore — maintenance

## Verification

Makefile is the sole task runner — run the same checks as CI:

- [ ] `make ci` passes (restore + format check + build + tests with coverage gate)
- [ ] `make coverage` meets 90% line / 80% branch, or N/A
- [ ] `make smoke` passes (required when CLI commands/output change)
- [ ] Docs updated (`README.md`, `docs/`, `CONTRIBUTING.md`) or N/A

## Notes

<!-- Breaking changes, migration notes, screenshots of CLI output, linked issues (Closes #…). -->
