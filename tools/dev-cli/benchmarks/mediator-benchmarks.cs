#region Purpose
// Mediator's named benchmarks for the shared `dev benchmark` contract (kanban task 038).
#endregion
#region Design
// Each name is one TimeWarp row of tests/timewarp-mediator-benchmarks-comparison.
// ReportedMetricBenchmark builds that project once per side and reads `ns=`, the
// in-process nanoseconds per call. The row name is the `--metric` argument, and it
// matches MetricBenchmark in that project.
//
// The BenchmarkDotNet table (no `--metric`) stays a manual run. It answers how
// Mediator ranks against MediatR and martinothamar, which is not a base-versus-head
// cost, so it is not a name in this list. Stored baselines are not read or written.
// Use the commit that raised the metric host to 5,000,000 calls (task 062) or
// a later commit for `--base`. Each side builds its own harness, so an older
// base can give a false win even when dispatch costs are unchanged.
#endregion

namespace DevCli;

internal static partial class DevBenchmarks
{
  private const string ComparisonProject =
    "tests/timewarp-mediator-benchmarks-comparison/timewarp-mediator-benchmarks-comparison.csproj";

  private const string ComparisonAssembly = "timewarp-mediator-benchmarks-comparison";

  static partial void AddRepoBenchmarks(List<IDevBenchmark> benchmarks)
  {
    Add(benchmarks, "interface-send", "Generated ISender.Send of Ping, nanoseconds per call, in the comparison host");
    Add(benchmarks, "monomorphic-send", "Generated Mediator.Send of Ping, nanoseconds per call");
    Add(benchmarks, "object-send", "Generated ISender.Send(object) of Ping, nanoseconds per call");
    Add(benchmarks, "interface-send-unit", "Generated ISender.Send of a void request, nanoseconds per call");
    Add(benchmarks, "monomorphic-send-unit", "Generated Mediator.Send of a void request, nanoseconds per call");
    Add(benchmarks, "scoped-send", "Scoped ISender.Send of ScopedPing, nanoseconds per call");
    Add(benchmarks, "interface-publish", "IPublisher.Publish of an unscoped notification, nanoseconds per call");
    Add(benchmarks, "scoped-publish", "Scoped IPublisher.Publish, nanoseconds per call");
    Add(benchmarks, "many-requests", "ISender.Send of the last of 100 requests, nanoseconds per call");
    Add(benchmarks, "one-send-per-scope", "One State pipeline Send per new DI scope, nanoseconds per call");
    Add(benchmarks, "state-pipeline", "State-shaped pipeline Send, nanoseconds per call");
    Add(benchmarks, "architecture-send", "Architecture pipeline Send of UpdateProfile, nanoseconds per call");
  }

  private static void Add(List<IDevBenchmark> benchmarks, string name, string description)
  {
    benchmarks.Add
    (
      new ReportedMetricBenchmark
      (
        name: name,
        description: description,
        unit: "ns",
        path: ComparisonProject,
        assemblyName: ComparisonAssembly,
        metricKey: "ns",
        arguments: ["--metric", name]
      )
    );
  }
}
