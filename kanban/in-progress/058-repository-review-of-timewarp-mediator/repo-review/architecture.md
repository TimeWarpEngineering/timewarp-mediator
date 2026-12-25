# Architecture

Observed edges come from manifests and source. Intended rules come from enforced checks and Design regions.
The proposed diagram is a later output (`proposed-architecture.md`).

## Observed

```mermaid
flowchart LR
  subgraph product[source]
    core[timewarp-mediator]
    analyzers[timewarp-mediator-analyzers]
    generators[timewarp-mediator-generators]
  end
  subgraph hosts[samples and tests]
    samples[aot, named-pipelines, generated-requests]
    samplegen[generated-requests-generator]
    gentests[generators-tests]
    comptests[generators-compilation-tests]
    antests[analyzers-tests]
    bench[benchmarks-comparison]
    benchscoped[benchmarks-martinothamar-scoped]
    smoke[package-smoke]
  end
  subgraph tool[tools]
    devcli[dev-cli runfile]
  end
  nuru[(TimeWarp.Nuru package)]
  published[(TimeWarp.Mediator packages, published)]

  core -. "E1 build order and packed DLL" .-> analyzers
  generators -. "E2 11 linked source files" .-> analyzers
  generators -. "E3 by metadata name only" .-> core
  analyzers -. "E4 by metadata name only" .-> core
  samples --> core
  samples -. "analyzer reference" .-> generators
  samples -. "analyzer reference" .-> analyzers
  samples -. "analyzer reference" .-> samplegen
  gentests --> core
  gentests -. "analyzer reference" .-> generators
  gentests -. "analyzer reference" .-> analyzers
  gentests -. "one linked file" .-> comptests
  comptests --> core
  comptests --> generators
  comptests --> analyzers
  antests --> core
  antests --> analyzers
  bench --> core
  bench -. "analyzer reference" .-> generators
  bench -. "analyzer reference" .-> analyzers
  bench --> benchscoped
  smoke == "packed nupkgs" ==> core
  smoke == "packed nupkgs" ==> generators
  devcli --> nuru
  nuru --> published
  devcli -. "transitive use" .-> published
```

Solid: compile reference. Dotted: not a compile reference, or a use with no direct reference. Thick: a package
packed from this tree. The `samples` node stands for three projects; only generated-requests references `samplegen`.

### Edge list

| Edge | Evidence |
|------|----------|
| E1 core to analyzers: `ReferenceOutputAssembly="false" PrivateAssets="all"`, then a target packs the DLL | `source/timewarp-mediator/timewarp-mediator.csproj:15`, `:23-30` |
| E2 generators to analyzers: `Compile Include` links, no project reference | `source/timewarp-mediator-generators/timewarp-mediator-generators.csproj:34-44` |
| E3 generators to core: names in strings; no project or package reference | `referenced-assembly-candidates.cs:22-25`, `mediator-emitter.cs:90`, `:104`, `:118` |
| E3b generators to DI abstractions: names in strings; no package dependency (`SuppressDependenciesWhenPacking`) | `referenced-assembly-candidates.cs:23-25`; `timewarp-mediator-generators.csproj:14` |
| E4 analyzers to core: names in strings | `membership.cs:20-22`, `message-graph-builder.cs:42-49`, `handler-type-name.cs:49`, `request-pattern.cs:79-80` |
| `InternalsVisibleTo`: generators to the compilation tests, the only entry in the repository | `timewarp-mediator-generators.csproj:51` |
| aot sample | `timewarp-mediator-examples-aot.csproj:24`, `:27-29` |
| named-pipelines sample | `timewarp-mediator-examples-named-pipelines.csproj:12`, `:15-17` |
| generated-requests sample | `timewarp-mediator-examples-generated-requests.csproj:12`, `:15-19` |
| generators-tests, plus linked `manifest-document.cs` | `timewarp-mediator-generators-tests.csproj:11`, `:14-16`, `:21` |
| generators-compilation-tests | `timewarp-mediator-generators-compilation-tests.csproj:19-21` |
| analyzers-tests | `timewarp-mediator-analyzers-tests.csproj:10-11` |
| benchmarks-comparison | `timewarp-mediator-benchmarks-comparison.csproj:13`, `:29-35` |
| package-smoke to the two packed packages | `timewarp-mediator-package-smoke.csproj:14-15`; version from `Directory.Packages.props:20-23` |
| dev-cli to `TimeWarp.Nuru`, `TimeWarp.Nuru.DevCli`, `TimeWarp.Amuru`, `TimeWarp.Amuru.Tools`, `TimeWarp.Terminal` | `tools/dev-cli/Directory.Build.props:31-35` |
| dev-cli uses namespace `TimeWarp.Mediator` with no direct package reference | `tools/dev-cli/global-usings.cs:23` |
| `TimeWarp.Nuru` 4.0.0-beta.28 depends on `TimeWarp.Mediator` and `TimeWarp.Mediator.Generators` 15.0.0-beta.13 | restored `timewarp.nuru.nuspec` in the local NuGet cache |
| Build-time only, every project that imports the root props: `TimeWarp.Build.Tasks`, `TimeWarp.SourceGenerators` | `Directory.Build.props:32`, `:36` |
| `TimeWarp.SourceGenerators` removed again in the Roslyn components, two test hosts, and the sample generator | `timewarp-mediator-analyzers.csproj:26`, `timewarp-mediator-generators.csproj:27`, `timewarp-mediator-analyzers-tests.csproj:17`, `timewarp-mediator-generators-compilation-tests.csproj:28`, `timewarp-mediator-examples-generated-requests-generator.csproj:19` |

### Cycles

- Project graph: none. `analyzers` references no project.
- Repository level: this repository's dev CLI builds on `TimeWarp.Nuru`, which depends on published
  `TimeWarp.Mediator` packages. No package depends on itself, because the dev CLI is not packed. It does put
  two versions of the generator on one build machine. `.github/workflows/workflow.yml:51-57` records an
  earlier failure from that and turns shared compilation off.

### Transitive leaks

- `TimeWarp.Mediator`: none found. Its public signatures use only `System` types and its own types, and the project
  has no package reference beyond the build-time ones.
- `TimeWarp.Mediator.Generators`: not a compile reference for consumers, so its Roslyn types do not leak. Its emitted
  code needs `TimeWarp.Mediator` and the DI abstractions, which the package does not declare (E3, E3b). TWM008
  reports a missing one.

## Intended

```mermaid
flowchart LR
  host[generator host]
  library[message library]
  core[TimeWarp.Mediator package]
  generators[TimeWarp.Mediator.Generators package]
  analyzer[analyzer DLL inside TimeWarp.Mediator]
  di[DI abstractions]
  host --> core
  host --> generators
  host --> di
  library --> core
  core -. carries .-> analyzer
```

Rule source kinds: `check` is an executed test, build step, or pack gate. `region` is a Design region.
`manifest comment` is reasoning written in a project file; it is weaker than a region and is labeled so.

| # | Rule | Source | Machine check |
|---|------|--------|---------------|
| I1 | The contracts library must not take the analyzer as a compile reference | manifest comment, `timewarp-mediator.csproj:14` | Proposed: assert no `Microsoft.CodeAnalysis` or analyzer reference in the built `TimeWarp.Mediator.dll` |
| I2 | The generator must not reference the analyzer DLL; it compiles the shared sources | manifest comment, `timewarp-mediator-generators.csproj:31-33` (CS8784 in a package consumer) | Existing, indirect: the package smoke build in `pack-command.cs:186-228` loads the packed generator |
| I3 | Exactly two nupkgs, with the analyzer inside `TimeWarp.Mediator` and exactly `lib/net11.0` | region, `repo-layout.cs:4-18` | Existing: `pack-command.cs:122-172`, `:230-253` |
| I4 | The shipped Roslyn components must not reference a compiler newer than the SDK's | check; region in `roslyn-compiler-tests.cs` | Existing: `ReferencedCompiler_IsNotNewerThanTheSdkCompiler` |
| I5 | The generator's model step must not take a `Compilation` | region, `mediator-model.cs:5-13`, `mediator-generator.cs:5-23` | Existing: `incremental-generator-tests.cs:16-31` asserts `Cached` |
| I6 | The fact path and the symbol walk make the same decisions | region, `candidate-graph.cs:6-13` | Partial: scenario tests in `review-findings-tests.cs`. Proposed: one test that runs both over the same sources and compares the graphs |
| I7 | TWM001 to TWM003 are reported once in a generator host, by the generator | region, `mediator-generator.cs:16-19`, `request-handler-analyzer.cs:20-26` | Not established here; the `discovery` and `analyzer` reviewers check it |
| I8 | Every emitted type is internal | region, `mediator-emitter.cs:53-54` | Existing: `host-visibility-tests.cs:18-22` |
| I9 | Only assemblies marked `MediatorAssembly`, plus the host, join the graph | region, `membership.cs:5-14`, `mediator-assembly-attribute.cs:5-10` | Existing coverage not traced in this unit |
| I10 | Scoped pipelines are disjoint: unscoped behaviors never run on scoped requests | region, `mediator-behavior-attribute.cs:10-11`, `message-graph-builder.cs:15-17` | Existing coverage not traced in this unit; `scoped-pipeline-tests.cs` is the place to look |
| I11 | `TimeWarp.SourceGenerators` does not run inside the Roslyn components or their test hosts | manifest comments at the five removals above | None. It rests on each project repeating the removal |
| I12 | The smoke project gets none of the repository's build settings | manifest comment, `tests/timewarp-mediator-package-smoke/Directory.Build.props:2-4` | None |

No forbidden edge was observed against these rules.

### Evidence gaps

- **Matching package versions.** Nothing in code says a host must use the same version of the two packages. The Generators package
  declares no dependency on `TimeWarp.Mediator`. Checked: both product csproj files, the props file, and the TWM008
  type list, which tests presence and not version. `documentation/architecture.md:18-19` and the
  Generators readme (line 14) state the rule, and documents are not intent. A home for it: a Design region
  in the generator entry file, or a version check beside TWM008.
- **Dev CLI's use of `TimeWarp.Mediator`.** No region says whether the transitive reference through Nuru is meant. A home for it:
  the Design region of `tools/dev-cli/dev.cs`.
- **Public types in the analyzer assembly.** `MessageGraph` and related types are public in an assembly with no
  package. No region gives a reason. A home for it: the Design region of `message-graph-builder.cs`.

## Documentation compared with the edges

The `contracts` reviewer checks these and gives them finding ids. Nothing here is a finding yet.

- `agent.md:99` says analyzer and generator `InternalsVisibleTo` entries stay. Only the generator project has one.
- `agent.md` lists the packed analyzer as TWM001 to TWM004 and TWM012. The analyzer also reports TWM013
  (`request-handler-analyzer.cs:44-47`). The `<Description>` in `timewarp-mediator.csproj:4` and
  `timewarp-mediator-analyzers.csproj:8`, and the comment in `repo-layout.cs:10-11`, stop short of TWM013 as well.
- `agent.md:114` says `TimeWarpMediatorAssemblyName` is removed. `membership-options.cs:51` still reads it.
- `documentation/architecture.md:9-19` matches the observed package edges. Its later text on line 18 names TWM012 and
  leaves out TWM013, which line 11 includes.

Status: complete
