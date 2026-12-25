# Proposed architecture

- Session: claude-opus-5-6 / b9ebc058-9b38-401c-bb88-4b45424915b3
- Compare with the observed diagram in `architecture.md`. Task numbers are from `recommendations.md`.

The project structure stays: two packages, one analyzer DLL inside `TimeWarp.Mediator`, and no new project
reference. The findings change what is shared between the analyzer and the generator, and what the gates prove.

## Proposed

```mermaid
flowchart LR
  subgraph product[source]
    core[timewarp-mediator]
    analyzers[timewarp-mediator-analyzers]
    generators[timewarp-mediator-generators]
  end
  subgraph hosts[samples and tests]
    samples["aot, named-pipelines, generated-requests (all published native)"]
    samplegen[generated-requests-generator]
    gentests[generators-tests]
    comptests[generators-compilation-tests]
    antests[analyzers-tests]
    bench["benchmarks-comparison (no native build)"]
    benchscoped[benchmarks-martinothamar-scoped]
    smoke[package-smoke]
    smokefail["package-smoke, second build (must fail with TWM004)"]
  end
  subgraph tool[tools]
    devcli[dev-cli runfile]
  end
  nuru[(TimeWarp.Nuru package)]
  published[(TimeWarp.Mediator packages, published)]

  core -. "E1 build order and packed DLL" .-> analyzers
  generators -. "E2 9 linked source files, no graph builder" .-> analyzers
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
  smokefail == "packed nupkgs" ==> core
  smokefail == "packed nupkgs" ==> generators
  devcli --> nuru
  nuru --> published
  devcli -. "transitive use" .-> published
```

Solid: compile reference. Dotted: not a compile reference, or a use with no direct reference. Thick: a package
packed from this tree. As in the observed diagram, only generated-requests references `samplegen`.

## What changes

| Part | Today | Proposed | Task | Finding |
|------|-------|----------|------|---------|
| E2, shared sources | 11 linked files, four of them a graph builder the generator does not run | Those four go. One small scope file and one shared helper file are added, which makes 9 | T8, T18 | RR-discovery-06, RR-analyzer-05 |
| Analyzer | Builds a full graph and reads a small part of it | Builds only what its diagnostics need | T8 | RR-analyzer-04 |
| Generator switch | `TimeWarpMediatorGenerator` is read only by the analyzer, and other repositories strip the generator by hand | `false` also stops emission (owner decides) | T11 | RR-discovery-04 |
| Generator detection | An emitted attribute that Nuru does not read | The two MSBuild properties that Nuru reads | T14 | RR-contracts-04 |
| Samples | One of three is published as a native binary | All three are | T15 | RR-hosts-04 |
| Benchmark program | Has a second, native build that no command runs | One build | T3 | RR-hosts-03 |
| Package smoke | Proves the packages load and run | Also proves the packed analyzer reports an error | T14 | RR-contracts-05 |
| Release (not a reference, so not drawn) | Rebuilds the packages without running tests | Publishes the packages from the green CI run | T13 | RR-tooling-04 |

## Machine checks added for the intended rules

Rule numbers are from the "Intended" table in `architecture.md`.

| Rule | Check today | After | Task |
|------|-------------|-------|------|
| I3, exact package contents | `lib/` is checked for `TimeWarp.Mediator` only | Generators must have no `lib/` folder | T12 |
| I6, both graph paths decide the same | scenario tests | one graph, or a test that compares both | T19 |

## Not decided

If T19 chooses one graph, the analyzer runs the generator's graph and the symbol walk goes away. The graph
sources would then be shared by both projects, and E2 changes again. That option is not drawn, because the
choice depends on what is left after T8.

Status: complete
