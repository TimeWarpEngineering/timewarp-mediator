# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-mediator
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-mediator/master (branch master)
- Host task: 058 (kanban/to-do/058-repository-review-of-timewarp-mediator)

## Snapshot identity

- Reviewed revision: 202c76e825cb208e3b0d8bf054fad6eed3c573db
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/058-repository-review-of-timewarp-mediator
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-mediator/task-058-repository-review-of-timewarp-mediator at 9c418d69eb148348dbb0feb09dd7cb10bfcdd9fb

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Boundaries

Paths are repo-relative in the source checkout. Risk order is review order: public dispatch
correctness first. Tests sit with the code they cover, so one reviewer can check both. A reviewer may
read a neighbour's files to follow an edge; those files stay owned by their own boundary.

| Order | Slug | Paths | Files | Neighbours to read |
|-------|------|-------|-------|--------------------|
| 1 | `emission` | `source/timewarp-mediator-generators/`: `mediator-emitter.cs`, `mediator-emitter.cache.cs`, `mediator-emitter.chain.cs`, `mediator-emitter.publish.cs`, `mediator-emitter.registration.cs`, `manifest-emitter.cs`, `emission-graph.cs`, `member-names.cs`, `type-order.cs`; all of `tests/timewarp-mediator-generators-tests/` | 38 | `type-model.cs`; host dispatch, chain lifetime, publish resume, and type switch tests in the compilation tests; core contracts |
| 2 | `discovery` | the other 19 files of `source/timewarp-mediator-generators/` (generator entry, `candidate-*`, `referenced-assembly-candidates.cs`, `type-model.cs`, `mediator-model.cs`, csproj, props, readme); all of `tests/timewarp-mediator-generators-compilation-tests/` | 40 | shared sources linked from `source/timewarp-mediator-analyzers/` |
| 3 | `analyzer` | all of `source/timewarp-mediator-analyzers/`; `tests/timewarp-mediator-analyzers-tests/`; `source/Directory.Build.props`; `tests/Directory.Build.props` | 27 | `candidate-graph*.cs` and `candidate-extractor*.cs` (the second implementation of the same graph rules) |
| 4 | `contracts` | all of `source/timewarp-mediator/`; `tests/timewarp-mediator-package-smoke/`; current docs: `readme.md`, `agent.md`, `glossary.md`, `skills/tw-mediator/SKILL.md`, `documentation/` `architecture.md`, `diagnostics.md`, `m2-named-pipelines.md`, `migration.md`, `overview.md`, `release-notes/15.0.0.md` | 40 | the code each document describes; docs are read last, for drift only |
| 5 | `tooling` | `tools/dev-cli/`; `.github/`; `.githooks/`; `.tools/`; `.agents/`; `.vscode/`; `msbuild/`; root `.editorconfig`, `.envrc`, `.gitattributes`, `.gitignore`, `BannedSymbols.txt`, `CLAUDE.md`, `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `timewarp-mediator.slnx` | 40 | product csproj files (packaging) |
| 6 | `hosts` | `samples/`; `tests/timewarp-mediator-benchmarks-comparison/`; `tests/timewarp-mediator-benchmarks-martinothamar-scoped/` | 38 | `tools/dev-cli/benchmarks/mediator-benchmarks.cs`, `verify-samples-command.cs` |

Owned by no boundary (40 files, listed in `coverage.md`): `documentation/archive/`,
`documentation/design/`, `documentation/posts/`, release notes other than `15.0.0.md`, `assets/`,
`notice`, `unlicense`. `kanban/` is outside the review as code. Its done kitchens are history that
`ganda why` cites.

The counts add up to the 263 tracked files outside `kanban/` (223 owned, 40 not).

## Budgets

The limits are the launcher's rows in `state.md`, kept unchanged. The boundary list fits them.

| Budget | Limit | Basis |
|--------|-------|-------|
| Boundary reviews | 6 | one per boundary above, one reviewer each |
| Files per boundary reviewer | 40 | the largest boundaries hold 40 owned files; neighbour reads are for following an edge |
| Challenge rounds | 2 | reference round cap |
| Debate iterations each | 3 | launcher default |
| Launcher units per run | 24 | launcher default |

The current model for this unit is `claude-opus-5-6`. The reference asks for more than one model
across boundaries where the launcher allows it.

Status: complete
