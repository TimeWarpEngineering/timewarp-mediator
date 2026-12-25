# Coverage

Living index. Each boundary unit adds the rows for its own files. The rows below are areas no boundary owns.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `documentation/archive/` | none | skipped | historical; describes superseded designs |
| `documentation/design/` | none | skipped | dated design and review records, not current documentation |
| `documentation/posts/` | none | skipped | announcement drafts and media |
| `documentation/release-notes/` except `15.0.0.md` | none | skipped | notes for versions already published |
| `assets/` | none | skipped | images and one short overview |
| `notice`, `unlicense` | none | skipped | license text; packing them is checked under `tooling` |
| `kanban/` | none | skipped | task history, not product; used only through `ganda why` |
| `source/timewarp-mediator-generators/`: `mediator-emitter*.cs` (5), `manifest-emitter.cs`, `emission-graph.cs`, `member-names.cs`, `type-order.cs` | emission | examined | read every file |
| `tests/timewarp-mediator-generators-tests/` | emission | examined | read all 29 files; tests were not run |
| `source/timewarp-mediator-generators/`: the other 19 files (generator entry, `candidate-*.cs`, `referenced-assembly-candidates.cs`, `type-model.cs`, `mediator-model.cs`, `equatable-array.cs`, `tracking-names.cs`, `global-usings.cs`, launch settings, csproj, props, readme) | discovery | examined | read every file |
| `tests/timewarp-mediator-generators-compilation-tests/` | discovery | examined | read all 21 files; tests were not run |
| `source/timewarp-mediator-analyzers/` | analyzer | examined | read all 18 files |
| `tests/timewarp-mediator-analyzers-tests/` | analyzer | examined | read all 7 files; tests were not run |
| `source/Directory.Build.props`, `tests/Directory.Build.props` | analyzer | examined | read both files |
| `source/timewarp-mediator/` | contracts | examined | read all 26 files |
| `tests/timewarp-mediator-package-smoke/` | contracts | examined | read all 4 files; the smoke was not run |
| `readme.md`, `agent.md`, `glossary.md`, `skills/tw-mediator/SKILL.md`, `documentation/` `architecture.md`, `diagnostics.md`, `m2-named-pipelines.md`, `migration.md`, `overview.md`, `release-notes/15.0.0.md` | contracts | examined | read all 10 files last, for drift only |
| `tools/dev-cli/` | tooling | examined | read all 14 files; no command was run except the capability list |
| `.github/`, `.githooks/`, `.tools/`, `.agents/`, `.vscode/`, `msbuild/` | tooling | examined | read all 15 files |
| root `.editorconfig`, `.envrc`, `.gitattributes`, `.gitignore`, `BannedSymbols.txt`, `CLAUDE.md`, `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `timewarp-mediator.slnx` | tooling | examined | read all 11 files |
| `samples/` | hosts | examined | read all 19 files; named-pipelines and generated-requests were published and run in a scratch copy; the aot sample was not run |
| `tests/timewarp-mediator-benchmarks-comparison/` | hosts | examined | read all 15 files; the native build and `interface-send` were run in a scratch copy, the BenchmarkDotNet table was not |
| `tests/timewarp-mediator-benchmarks-martinothamar-scoped/` | hosts | examined | read all 4 files |
