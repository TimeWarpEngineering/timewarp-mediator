#if !BENCHMARK_AOT
#region Purpose
// One in-process sample of a TimeWarp comparison row, for `dev benchmark run`.
#endregion

#region Design
// The shared runner builds this project and starts it once per sample with
// `--metric <name>`. Setup of the comparison host (TimeWarp, martinothamar, MediatR)
// stays outside the timed loop. The line `ns=` is nanoseconds per call. Lower is better.
// The runner owns the base-versus-head verdict, so this process does not compare
// anything and does not read a stored number.
// A name that is not a TimeWarp row exits 1. The manual BenchmarkDotNet comparison
// is the entry point with no `--metric` argument. Names match DevBenchmarks.
#endregion

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace MediatorBenchmarks;

internal static class MetricBenchmark
{
  private const int Warmup = 10_000;

  private const int Iterations = 100_000;

  internal static int Run(string name)
  {
    DispatchBenchmarks benchmarks = new();
    benchmarks.Setup();
    Action? invoke = Resolve(benchmarks, name);
    if (invoke is null)
    {
      Console.Error.WriteLine($"Unknown comparison row '{name}'.");
      return 1;
    }

    for (int index = 0; index < Warmup; index++)
    {
      invoke();
    }

    long started = Stopwatch.GetTimestamp();
    for (int index = 0; index < Iterations; index++)
    {
      invoke();
    }

    long elapsed = Stopwatch.GetTimestamp() - started;
    double nanoseconds = elapsed * (1_000_000_000d / Stopwatch.Frequency) / Iterations;
    Console.WriteLine("ns=" + nanoseconds.ToString("G17", CultureInfo.InvariantCulture));
    return 0;
  }

  private static Action? Resolve(DispatchBenchmarks benchmarks, string name) => name switch
  {
    "monomorphic-send" => () => Keep(benchmarks.TimeWarpGeneratedMonomorphicSend().GetAwaiter().GetResult()),
    "interface-send" => () => Keep(benchmarks.TimeWarpGeneratedInterfaceSend().GetAwaiter().GetResult()),
    "object-send" => () => Keep(benchmarks.TimeWarpGeneratedObjectSend().GetAwaiter().GetResult()),
    "interface-send-unit" => () => benchmarks.TimeWarpGeneratedInterfaceSendUnit().GetAwaiter().GetResult(),
    "monomorphic-send-unit" => () => Keep(benchmarks.TimeWarpGeneratedMonomorphicSendUnit().GetAwaiter().GetResult()),
    "call-site-inlining" => () => Keep(benchmarks.TimeWarpCallSiteInliningPrototype().GetAwaiter().GetResult()),
    "scoped-send" => () => Keep(benchmarks.TimeWarpGeneratedScopedSend().GetAwaiter().GetResult()),
    "interface-publish" => () => benchmarks.TimeWarpGeneratedInterfacePublish().GetAwaiter().GetResult(),
    "scoped-publish" => () => benchmarks.TimeWarpGeneratedScopedPublish().GetAwaiter().GetResult(),
    "state-pipeline" => () => benchmarks.TimeWarpGeneratedStatePipeline().GetAwaiter().GetResult(),
    "architecture-send" => () => Keep(benchmarks.TimeWarpGeneratedArchitectureSend().GetAwaiter().GetResult()),
    _ => null
  };

  // NoInlining keeps the store visible. A generic static field holds T without boxing a struct.
  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void Keep<T>(T value)
  {
    Consumed<T>.Value = value;
  }

  private static class Consumed<T>
  {
    public static T? Value;
  }
}
#endif
