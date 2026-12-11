# Expense Tracker CLI

[![CI](https://github.com/phatngth-dev/expense-tracker-cli/actions/workflows/ci.yml/badge.svg)](https://github.com/phatngth-dev/expense-tracker-cli/actions/workflows/ci.yml)
[![Release](https://github.com/phatngth-dev/expense-tracker-cli/actions/workflows/release.yml/badge.svg)](https://github.com/phatngth-dev/expense-tracker-cli/actions/workflows/release.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

A small command-line expense tracker built with .NET 11,
`System.CommandLine`, [`ErrorOr`](https://www.nuget.org/packages/ErrorOr) and
Microsoft dependency injection. Expenses and monthly budgets are persisted in a
local JSON file.

Built for the [roadmap.sh Expense Tracker project](https://roadmap.sh/projects/expense-tracker),
following the layered vertical-slice pattern of
[`task-tracker-cli`](https://github.com/phatngth-dev/task-tracker-cli).

## Features

- Add an expense with a description, amount, category and date.
- Update any subset of an expense's fields.
- Delete an expense by numeric ID.
- List all expenses or filter by month, year and category.
- Summarise all expenses or a specific month/year.
- Group summaries by category.
- Set a monthly budget and get a warning when spending exceeds it.
- Export expenses to CSV, with the same month/year/category filters.
- Friendly validation, not-found, usage and corrupted-JSON errors.
- Numeric IDs that never get reused after a restart.
- Storage inspection and initialisation commands.
- Layered domain/application/CLI design with a railway-oriented application API.
- Unit, CLI and integration test suites built with xUnit v3, AwesomeAssertions,
  theory data and parameterized cases.
- CI enforces 90% line and 80% branch coverage on the shipped assemblies.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/) or later.

## Install

Download a self-contained single-file binary for Linux, macOS or Windows from
the [releases page](https://github.com/phatngth-dev/expense-tracker-cli/releases).
Extract the archive and run `expense-cli`.

The project is distributed as source and release binaries only. It is **not
published to NuGet.org or GitHub Packages**; no package-publishing workflow is
configured.
## Build

```bash
make restore
make build
```

Run from source:

```bash
make run ARGS='add --description "Lunch" --amount 20'
```

Run the built executable:

```bash
make build CONFIG=Debug
./src/ExpenseTracker.Cli/bin/Debug/net11.0/expense-cli help   # expense-cli.exe on Windows
```

## Test

```bash
make test
```

Coverage is collected and enforced (90% line / 80% branch) by the Make
target, which invokes `scripts/check-coverage.py`:

```bash
make coverage   # writes artifacts/coverage/coverage.xml, enforces 90% line / 80% branch
```

The repository opts in to the Microsoft Testing Platform runner through
`global.json`. Test projects:

```text
tests/
  ExpenseTracker.Unit.Tests/          Handler, validation, filter and error tests
  ExpenseTracker.Cli.Tests/           Routing, parsing, formatting, output and exit-code tests
  ExpenseTracker.Integration.Tests/   JSON repository, DI and CLI workflow tests
```

## Documentation

The full manual lives in [`docs/`](docs/index.html) and is published to GitHub
Pages from the `docs/` folder (see `.github/workflows/pages.yml`). Preview it
locally with `make docs`, then open http://localhost:8000. The manual includes
step-by-step install instructions ([Getting started](docs/getting-started.html)),
a [Releases](docs/releases.html) page (assets, checksum verification, per-version
notes), and a [Changelog](docs/changelog.html) page mirroring `CHANGELOG.md`.

## Publish an executable

Self-contained single-file publish (Linux x64 example; output in
`staging/linux-x64/`):

```bash
make publish RID=linux-x64
./staging/linux-x64/expense-cli help
```

The published executable is named `expense-cli`.

## Usage

```text
Usage:
  expense-cli add --description <text> --amount <amount> [--category <name>] [--date <yyyy-MM-dd>]
  expense-cli list [--month <1-12>] [--year <yyyy>] [--category <name>]
  expense-cli update --id <id> [--description <text>] [--amount <amount>] [--category <name>] [--date <yyyy-MM-dd>]
  expense-cli delete --id <id>
  expense-cli summary [--month <1-12>] [--year <yyyy>]
  expense-cli export [--output <path>] [--month <1-12>] [--year <yyyy>] [--category <name>]
  expense-cli budget set --month <1-12> [--year <yyyy>] --amount <amount>
  expense-cli budget list [--year <yyyy>]
  expense-cli budget remove --month <1-12> [--year <yyyy>]
  expense-cli storage [info]
  expense-cli storage path
  expense-cli storage init
  expense-cli help
```

### Roadmap example

```bash
expense-cli add --description "Lunch" --amount 20 --date 2026-08-06
# [SUCCESS] Expense added successfully (ID: 1).

expense-cli add --description "Dinner" --amount 10 --date 2026-08-06
# [SUCCESS] Expense added successfully (ID: 2).

expense-cli list
# ID    DATE        DESCRIPTION                   CATEGORY                AMOUNT
# ----  ----------  ----------------------------  ----------------  ------------
# 1     2026-08-06  Lunch                         general                    $20
# 2     2026-08-06  Dinner                        general                    $10

expense-cli summary
# Total expenses: $30
# Expense count: 2
# Totals by category:
#   general                     $30

expense-cli delete --id 2
# [SUCCESS] Expense 2 deleted.

expense-cli summary
# Total expenses: $20

expense-cli summary --month 8
# Total expenses for August: $20
```

### Categories, dates and budgets

```bash
expense-cli add --description "Coffee" --amount 5.50 --category Food --date 2026-08-06
expense-cli list --category food

expense-cli budget set --month 8 --amount 100
# [SUCCESS] Budget for August 2026 set to $100.

expense-cli summary --month 8
# Total expenses for August: $5.5
# Expense count: 1
# Totals by category:
#   Food                       $5.5
# Budget: $100 (remaining: $94.5)

expense-cli add --description "Dinner" --amount 120 --category Food --date 2026-08-07
expense-cli summary --month 8
# [WARNING] Budget exceeded by $25.5 (budget: $100, spent: $125.5).
```

### Export to CSV

```bash
expense-cli export --output august.csv --month 8
# [SUCCESS] Exported 2 expense(s) to /path/to/august.csv.
```

CSV columns are `Id,Date,Description,Amount,Category`. Descriptions and
categories containing commas or quotes are escaped correctly.

### Built-in help

```bash
expense-cli --help
expense-cli add --help
expense-cli budget --help
expense-cli --version
```

## Data storage

By default the CLI reads and writes `expenses.json` in the current working
directory. Override the path with `EXPENSETRACKER_DATA_FILE`:

```bash
EXPENSETRACKER_DATA_FILE=~/expense-tracker/expenses.json expense-cli list
```

Paths are resolved with `System.IO.Path`, so the same build works on Windows,
Linux and macOS:

- Relative paths resolve against the current working directory.
- Absolute paths are used as supplied.
- A leading `~` expands to the current user's profile directory.
- `~/data/expenses.json` and `~\data\expenses.json` are both accepted and mixed
  separators are normalised for the current OS.

Use the `storage` commands to inspect or prepare the data file:

```bash
expense-cli storage          # Same as: expense-cli storage info
expense-cli storage info     # Path, directory, file name, existence, size, modified
expense-cli storage path     # Raw absolute path, suitable for scripts
expense-cli storage init     # Create the parent directory and file when missing
```

`storage init` is safe to run repeatedly: when the file already exists it
reports that and leaves the existing data untouched.

A missing or empty file is treated as an empty expense list. The file is created
automatically the first time an expense or budget is written:

```json
{
  "version": 1,
  "nextExpenseId": 3,
  "expenses": [
    {
      "id": 1,
      "description": "Lunch",
      "amount": 20,
      "category": "general",
      "date": "2026-08-06",
      "createdAt": "2026-08-06T12:00:00Z",
      "updatedAt": "2026-08-06T12:00:00Z"
    }
  ],
  "budgets": [
    {
      "year": 2026,
      "month": 8,
      "amount": 100,
      "createdAt": "2026-08-06T12:00:00Z",
      "updatedAt": "2026-08-06T12:00:00Z"
    }
  ]
}
```

The repository also accepts a legacy bare expense array when reading, so files
written by a simpler version keep working. Malformed JSON produces a storage
error and does not overwrite the file.

## Exit codes

| Code | Meaning |
| ---- | ------- |
| `0`  | Success |
| `1`  | Validation, not-found, conflict or storage failure |
| `2`  | Invalid usage, such as a malformed amount, month, date or expense ID |

Command-line parse errors (unknown commands) are reported by
`System.CommandLine` with a non-zero exit code and usage text.

### Output labels

Messages are grouped in `ExpenseConstants.Messages` in the application layer and
are prefixed with a label derived from the exit status code:

| Status code | Label | Meaning |
| ----------- | ----- | ------- |
| `0` | `[SUCCESS]` | Command completed successfully |
| `1` | `[ERROR]` | Validation, not-found, conflict or storage failure |
| `2` | `[USAGE]` | Invalid usage, such as a malformed amount or ID |
| - | `[WARNING]` | A monthly budget has been exceeded |

Budget warnings are advisory: a summary that exceeds its budget still exits
with `0`, so scripts can render the warning without treating it as a failure.

## Architecture

The codebase is organised as vertical slices. Each feature owns its request
handler, validation and business rule; the CLI only parses input, renders output
and composes the handlers.

```text
src/
  ExpenseTracker.Application/                    Business logic, domain and persistence
    DependencyInjection.cs                       AddApplication composition root
    Abstractions/IExpenseTrackerRepository.cs     Composed facade over both repository contracts (+ FilePath)
    Domain/                                      Resource-owned domain model (no project of its own)
      Expenses/Expense.cs                        Expense entity
      Expenses/ExpenseConstraints.cs             Description, amount, category, month/year limits
      Expenses/ExpenseErrors.cs                  Expense validation errors (+ inline Repository counterpart)
      Expenses/ExpenseValidation.cs              Expense field validation
      Expenses/ExpenseMessages.cs                Expense user-facing messages
      Expenses/ExpenseLogger.cs                  Expense source-generated log messages
      Expenses/ExpenseFilter.cs                  Month/year/category filter
      Expenses/IExpenseRepository.cs               Expense persistence contract
      Budgets/Budget.cs                          Monthly budget entity
      Budgets/BudgetConstraints.cs               Budget amount limits
      Budgets/BudgetErrors.cs                    Budget validation errors (+ inline Repository counterpart)
      Budgets/BudgetValidation.cs                Budget amount validation
      Budgets/BudgetMessages.cs                  Budget user-facing messages
      Budgets/BudgetLogger.cs                    Budget source-generated log messages
      Budgets/IBudgetRepository.cs                 Monthly budget persistence contract
      Common/CalendarErrors.cs                   Shared month/year validation errors
      Common/CalendarValidation.cs               Shared month/year validation
    Common/                                      Genuinely shared / application-wide concerns
      Errors/RequestErrors.cs                    Request-required error shared by all handlers
      Messages/SummaryMessages.cs                Summary/report templates
      Messages/MessageFormatter.cs               Labelled message formatting ([SUCCESS]/[ERROR]/...)
      Messages/OutputLabels.cs                   Status labels and exit codes
    Features/
      DependencyInjection.cs                     AddFeatures handler registration
      Expenses/AddExpense.cs                     static AddExpense { Request, Handler }
      Expenses/ListExpenses.cs                   static ListExpenses { Request, Handler }
      Expenses/UpdateExpense.cs                  static UpdateExpense { Request, Handler }
      Expenses/DeleteExpense.cs                  static DeleteExpense { Request, Handler }
      Expenses/SummarizeExpenses.cs              static SummarizeExpenses { Request, ExpenseSummary, Handler }
      Exports/ExportExpenses.cs                  static ExportExpenses { Request, Result, Handler }
      Exports/ExportMessages.cs + ExportLogger.cs Export feature messages/loggers
      Budgets/SetBudget.cs                       static SetBudget { Request, Handler }
      Budgets/ListBudgets.cs                     static ListBudgets { Handler }
      Budgets/RemoveBudget.cs                    static RemoveBudget { Request, Handler }
    Infrastructure/
      Configuration/ExpenseTrackerStorage.cs     Cross-platform data-file path resolution
      Persistence/JsonExpenseRepository.cs       Core: fields, cache, constructor (partial)
      Persistence/JsonExpenseRepository.Expenses.cs Expense queries/mutations/validation/clone
      Persistence/JsonExpenseRepository.Budgets.cs Budget queries/mutations/validation/clone
      Persistence/JsonExpenseRepository.Persistence.cs Load/save, document validation, serializer
      Persistence/ExpenseStoreDocument.cs        Versioned on-disk document
      Persistence/StorageErrors.cs               JSON document rejection errors (ErrorOr + constraints)
      DependencyInjection.cs                     AddInfrastructure registration
  ExpenseTracker.Cli/                            Presentation only
    ExpenseTrackerCli.cs                         Command tree composition and help
    ExpenseTrackerCli.Expenses.cs                Add/list/update/delete/summary/export commands
    ExpenseTrackerCli.Budgets.cs                 Budget command group
    ExpenseTrackerCli.Storage.cs                 Storage command group
    CliDependencyInjection.cs                    CLI service registration
    ExitCodes.cs                                 Exit codes shared with labels
    Commands/ExpenseCliCommandHandler.cs         Shared CLI helpers
    Commands/ExpenseCliCommandHandler.Expenses.cs Expense actions and rendering
    Commands/ExpenseCliCommandHandler.Budgets.cs  Budget actions and rendering
    Commands/ExpenseCliCommandHandler.Storage.cs  Storage inspection/initialisation
    Formatting/ExpenseFormatter.cs               Renders tables, summaries and money
    Messages/CliMessages.cs                      CLI prompts and storage output
    Messages/UsageText.cs                        Usage banner
    Parsing/ExpenseOptionParser.cs               Parses CLI values into domain types
    Program.cs                                   Startup, configuration and DI
tests/
  ExpenseTracker.Unit.Tests/                     Handler, validation, filter and error tests
  ExpenseTracker.Cli.Tests/                      Routing, parsing, formatting, output and exit codes
  ExpenseTracker.Integration.Tests/              JSON repository, DI and CLI workflows
```

### Responsibilities

| Concern | Location |
| ------- | -------- |
| Parse commands and read arguments | `ExpenseTracker.Cli` with `System.CommandLine` |
| Show help and display expenses/budgets | `ExpenseTracker.Cli` |
| Validate description, amount, category, date, month, year and IDs | `Domain/Expenses/ExpenseValidation`, `Domain/Budgets/BudgetValidation`, `Domain/Common/CalendarValidation` |
| Assign numeric expense IDs | `JsonExpenseRepository` through `NextExpenseId` |
| Create, list, update, delete, summarise, export and budget operations | Feature slices under `Features/` |
| Define repository interfaces (per resource + facade) | `Domain/Expenses/IExpenseRepository`, `Domain/Budgets/IBudgetRepository`, `Abstractions/IExpenseTrackerRepository` |
| Define entities, constraints, errors, validation, messages and loggers per resource | `Application/Domain/Expenses`, `Application/Domain/Budgets` (shared calendar rules in `Domain/Common`) |
| Serialize/deserialize JSON and legacy arrays | `Infrastructure/Persistence/JsonExpenseRepository` |
| Resolve storage paths cross-platform | `Infrastructure/Configuration/ExpenseTrackerStorage` |
| Inspect/init the storage file | `storage` commands in `ExpenseTracker.Cli` |
| Group labels and shared formatting | `Common/Messages/MessageFormatter`, `SummaryMessages` and `OutputLabels`; resource messages live with each domain resource |
| Define CLI prompts and usage text | `Cli/Messages` |
| Wire dependencies at startup | `ApplicationDependencyInjection.AddApplication` and `CliDependencyInjection.AddCli` |

Slice handlers return `ErrorOr<T>` instead of throwing for expected failures.
Validation and handler pipelines use switch expressions and railway-style
composition (`Then` / `ThenAsync` / `ThenDo` / `ElseDo`) instead of long
`if`/`else` chains. The CLI composes and renders those results, while
unexpected failures are surfaced at the process boundary.

### Task runner

`Makefile` is the sole task runner; CI calls the same Make targets so local
and CI commands cannot drift:

```bash
make ci        # restore + format check + build + tests with coverage gate
make smoke     # end-to-end CLI smoke test (Unix shells)
make help      # list all targets
```

Targets: `restore`, `format`, `format-fix`, `build`, `run` (`ARGS=...`),
`test`, `coverage`, `ci`, `clean`, `publish` (`RID=... VERSION=...`), `smoke`,
`sdk-version`, `changelog` (`VERSION=...`).

## CI/CD

| Workflow | Trigger | What it does |
| -------- | ------- | ------------ |
| `CI` | Push or PR to `main`/`develop`/`dev`, manual dispatch | One Ubuntu job running the Makefile targets (`make restore/format/build/coverage`) with the 90/80 coverage gate and a coverage artifact. A Windows compatibility job runs the same Make targets (GNU Make installed via Chocolatey with a Git Bash shell) only on main pushes or manual dispatch. |
| `Release` | Tag `v*.*.*` or manual dispatch | Verifies with `make restore/build/test`, publishes self-contained single-file binaries via `make publish` for `linux-x64`, `osx-arm64` and `win-x64`, generates `SHA256SUMS` and creates a GitHub release. |

The pipelines are intentionally small to stay within free-tier GitHub Actions
minutes: no macOS matrix, no duplicate restore/build jobs, no package
publishing, and documentation-only changes are ignored. Specifically:

- superseded CI runs are cancelled via workflow concurrency
- NuGet packages are cached between runs
- the Windows job (2× minute multiplier) runs only on `main` pushes or manual dispatch
- job timeouts (5–10 min) are sized to observed ~1–2 min runs, so a hung job stops early
- artifact retention is short: coverage reports 3 days, intermediate release
  artifacts 1 day (release assets themselves are permanent)
- Dependabot runs monthly with grouped minor/patch updates (one PR per group:
  `microsoft-extensions`, `test-stack`, `runtime`, `github-actions`), majors as
  individual PRs, at most one open PR per ecosystem, labelled so dependency
  bumps group correctly in the release notes

Create a release by pushing a semantic-version tag:

```bash
git tag v0.1.0
git push origin v0.1.0
```

### Release notes and changelog

GitHub release notes are auto-generated from PR titles — Conventional Commits,
grouped by the label-based categories in `.github/release.yml` (Features,
Bug Fixes, Dependencies, Build & CI/CD, …). On every tag, the release workflow
also maintains [`CHANGELOG.md`](CHANGELOG.md): it runs
`make changelog VERSION=<version>`, which folds the Conventional Commits since
the previous tag into a new `## [version]` section (clearing the
`## [Unreleased]` staging notes), regenerates the manual's changelog page
(`docs/changelog.html`) from it, then commits both files to `main` as
`chore(release): add changelog for v<version>` and dispatches the Pages
workflow so the live manual updates in the same run. That bot push uses
`GITHUB_TOKEN`, which does not trigger workflows, so it costs no CI minutes.
Preview a section locally with
`python3 scripts/update-changelog.py --version <version> --dry-run`; the
generator is idempotent — re-running it for an existing version is a no-op.

Branch and release conventions are documented in
[CONTRIBUTING.md](CONTRIBUTING.md).

## License

[MIT](LICENSE)
