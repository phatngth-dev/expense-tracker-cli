# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Release sections are generated from Conventional Commit subjects with
`make changelog VERSION=<version>` (also run automatically by the release
workflow on every tag). Add work-in-progress notes under
`## [Unreleased]`; the next release folds them, with the commit history,
into its own section.

## [Unreleased]

### Build & CI/CD

- standardize Makefile as the sole task runner; remove justfile
- add issue, PR and release-note templates
- run the windows-smoke job through Makefile targets
- optimize workflows and Dependabot for the GitHub free tier; automate changelog updates on release
- regenerate the manual changelog page and redeploy Pages automatically on release

## [0.1.0] - 2026-12-11

First release of `expense-cli`, a cross-platform .NET 11 expense tracker CLI
with local JSON storage. See the
[v0.1.0 release notes](https://github.com/phatngth-dev/expense-tracker-cli/releases/tag/v0.1.0)
for install instructions and checksums.

### Features

- add, update, delete and list expenses with description, amount, category and date; IDs are never reused
- filter and summarise expenses by month, year and category, with category summaries
- monthly budgets (`budget set/list/remove`) with over-budget warnings
- CSV export with the same month/year/category filters
- storage inspection and initialization commands
- friendly validation, not-found, usage and corrupted-JSON errors

### Build & CI/CD

- GitHub Actions CI (Ubuntu build/test with 90% line / 80% branch coverage gate, Windows smoke job)
- release workflow publishing self-contained single-file binaries for linux-x64, osx-arm64 and win-x64 with SHA256SUMS
- GitHub Pages manual deployment from `docs/`
- Makefile task runner for local and CI commands

### Documentation

- README with full usage, examples and CI/CD description
- static HTML manual in `docs/`, published to GitHub Pages
- CONTRIBUTING guide with Conventional Commits style

[Unreleased]: https://github.com/phatngth-dev/expense-tracker-cli/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/phatngth-dev/expense-tracker-cli/releases/tag/v0.1.0
