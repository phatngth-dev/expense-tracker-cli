# Task runner (just). Mirrors Makefile - keep the two in sync.
# Usage: just <recipe> [config=Release] [version=0.1.0] [rid=linux-x64]
# Recipes are plain dotnet commands, so they work on Windows (PowerShell)
# as well as Unix shells. See Makefile for the POSIX/CI variant.

set dotenv-load := false

sln := "expense-tracker-cli.slnx"
config := "Release"
version := "0.1.0"
coverage-file := "artifacts/coverage/coverage.xml"

# Show available recipes
default:
    @just --list

# Restore dotnet tools and NuGet packages
restore:
    dotnet tool restore
    dotnet restore {{sln}}

# Fail if sources are not formatted
format:
    dotnet format {{sln}} --verify-no-changes --no-restore

# Apply formatting in place
format-fix:
    dotnet format {{sln}} --no-restore

# Build (version stamps the assembly)
build cfg=config ver=version:
    dotnet build {{sln}} -c {{cfg}} --no-restore -p:Version={{ver}}

# Run the test suite without rebuilding
test cfg=config:
    dotnet test {{sln}} -c {{cfg}} --no-build --no-restore

# Run tests under coverage and enforce 90% line / 80% branch
coverage cfg=config:
    dotnet tool restore
    dotnet coverage collect "dotnet test {{sln}} -c {{cfg}} --no-build --no-restore" -s coverage.runsettings -o {{coverage-file}} -f cobertura --nologo
    python scripts/check-coverage.py {{coverage-file}} --line 90 --branch 80

# Full CI pipeline: restore, format, build, tests+coverage gate
ci: restore format build coverage

# Remove build outputs
clean cfg=config:
    dotnet clean {{sln}} -c {{cfg}} --nologo -v q

# Publish a self-contained single-file CLI for a RID (used by release workflow)
publish rid="linux-x64" ver=version:
    dotnet publish src/ExpenseTracker.Cli/ExpenseTracker.Cli.csproj -c Release -r {{rid}} --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -p:Version={{ver}} -o staging/{{rid}}

# Serve the manual locally at http://localhost:8000
docs:
    python3 -m http.server 8000 --directory docs
