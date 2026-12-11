# Task runner (GNU Make) - the sole task runner for local dev and CI.
# Usage: make <target> [CONFIG=Release] [VERSION=0.1.0] [RID=linux-x64] [ARGS="..."]

SHELL := /bin/bash
CONFIG ?= Release
VERSION ?= 0.1.0
RID ?= linux-x64
ARGS ?=
SLN := expense-tracker-cli.slnx
COVERAGE_DIR := artifacts/coverage
COVERAGE_FILE := $(COVERAGE_DIR)/coverage.xml

.PHONY: help sdk-version restore format format-fix build run test coverage ci clean publish smoke docs changelog

help: ## Show available targets
	@grep -E '^[a-zA-Z_-]+:.*?## .*$$' $(MAKEFILE_LIST) | sort | awk 'BEGIN {FS = ":.*?## "}; {printf "  %-12s %s\n", $$1, $$2}'

sdk-version: ## Print the installed .NET SDK version
	dotnet --version

restore: ## Restore dotnet tools and NuGet packages
	dotnet tool restore
	dotnet restore $(SLN)

format: ## Fail if sources are not formatted
	dotnet format $(SLN) --verify-no-changes --no-restore

format-fix: ## Apply formatting in place
	dotnet format $(SLN) --no-restore

build: ## Build Release (VERSION stamps the assembly)
	dotnet build $(SLN) -c $(CONFIG) --no-restore -p:Version=$(VERSION)

run: ## Run CLI from source (ARGS='add --description Lunch --amount 20')
	dotnet run --project src/ExpenseTracker.Cli -c $(CONFIG) -- $(ARGS)

test: build ## Build, then run the test suite
	dotnet test $(SLN) -c $(CONFIG) --no-build --no-restore

coverage: ## Run tests under coverage and enforce 90% line / 80% branch
	dotnet tool restore
	dotnet coverage collect \
		"dotnet test $(SLN) -c $(CONFIG) --no-build --no-restore" \
		-s coverage.runsettings \
		-o $(COVERAGE_FILE) \
		-f cobertura \
		--nologo
	python3 scripts/check-coverage.py $(COVERAGE_FILE) --line 90 --branch 80

ci: restore format build coverage ## Full CI pipeline: restore, format, build, tests+coverage gate

clean: ## Remove build outputs and coverage artifacts
	dotnet clean $(SLN) -c $(CONFIG) --nologo -v q
	rm -rf artifacts

publish: ## Publish a self-contained single-file CLI for RID (used by release workflow)
	dotnet publish src/ExpenseTracker.Cli/ExpenseTracker.Cli.csproj \
		-c Release \
		-r $(RID) \
		--self-contained true \
		-p:PublishSingleFile=true \
		-p:IncludeNativeLibrariesForSelfExtract=true \
		-p:EnableCompressionInSingleFile=true \
		-p:DebugType=None \
		-p:DebugSymbols=false \
		-p:Version=$(VERSION) \
		-o staging/$(RID)

docs: ## Serve the manual locally at http://localhost:8000
	python3 -m http.server 8000 --directory docs

changelog: ## Update CHANGELOG.md for VERSION from Conventional Commits since last tag
	python3 scripts/update-changelog.py --version $(VERSION)

smoke: build ## End-to-end CLI smoke test against a temporary data file (Unix shells)
	@set -e; \
	tmp=$$(mktemp -d); \
	trap 'rm -rf "$$tmp"' EXIT; \
	export EXPENSETRACKER_DATA_FILE="$$tmp/expenses.json"; \
	cli="./src/ExpenseTracker.Cli/bin/$(CONFIG)/net11.0/expense-cli"; \
	$$cli add --description Lunch --amount 20 --category Food --date 2026-08-06; \
	$$cli add --description Book --amount 10 --category Education --date 2026-08-10; \
	$$cli summary --month 8 | grep -F 'Total expenses for August: $$30'; \
	$$cli delete --id 2 | grep -F 'Expense deleted successfully (ID: 2).'; \
	$$cli summary | grep -F 'Total expenses: $$20'; \
	echo "smoke OK"
