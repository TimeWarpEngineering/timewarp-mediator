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
// Warmup is two stretches of wall time with a short sleep between them. A fixed
// call count ends inside the tiered-compilation call-counting delay, and the timed
// loop then measures tier-0 code. The first stretch queues the tier-1 compile
// (PGO stays on), the sleep lets that compile install, and the second stretch runs
// the installed code. The project does not set TieredCompilation to false: that
// would also change the manual BenchmarkDotNet run. PromoteWarmup runs past the 100 ms
// call-counting delay so the tier-0 JIT of the hot path settles. TierInstallPause is when
// background tier-1 compilation installs. SteadyWarmup runs the installed tier-1 code
// before the timed loop. Keep stores into a generic static field so the call is not
// optimized away and a struct is not boxed; NoInlining keeps that store visible.
#endregion

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace MediatorBenchmarks;

internal static class MetricBenchmark
{
  private const int Iterations = 100_000;

  private static readonly TimeSpan PromoteWarmup = TimeSpan.FromMilliseconds(750);

  private static readonly TimeSpan TierInstallPause = TimeSpan.FromMilliseconds(200);

  private static readonly TimeSpan SteadyWarmup = TimeSpan.FromMilliseconds(250);

  internal static int Run(string name)
  {
    DispatchBenchmarks dispatchBenchmarks = new();
    dispatchBenchmarks.Setup();
    Action? invoke = Resolve(dispatchBenchmarks, name);
    if (invoke is null)
    {
      Console.Error.WriteLine($"Unknown comparison row '{name}'.");
      return 1;
    }

    Warmup(invoke, PromoteWarmup);
    Thread.Sleep(TierInstallPause);
    Warmup(invoke, SteadyWarmup);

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

  private static Action? Resolve(DispatchBenchmarks dispatchBenchmarks, string name) => name switch
  {
    "monomorphic-send" => () => Keep(dispatchBenchmarks.TimeWarpGeneratedMonomorphicSend().GetAwaiter().GetResult()),
    "interface-send" => () => Keep(dispatchBenchmarks.TimeWarpGeneratedInterfaceSend().GetAwaiter().GetResult()),
    "object-send" => () => Keep(dispatchBenchmarks.TimeWarpGeneratedObjectSend().GetAwaiter().GetResult()),
    "interface-send-unit" => () => dispatchBenchmarks.TimeWarpGeneratedInterfaceSendUnit().GetAwaiter().GetResult(),
    "monomorphic-send-unit" => () => Keep(dispatchBenchmarks.TimeWarpGeneratedMonomorphicSendUnit().GetAwaiter().GetResult()),
    "call-site-inlining" => () => Keep(dispatchBenchmarks.TimeWarpCallSiteInliningPrototype().GetAwaiter().GetResult()),
    "scoped-send" => () => Keep(dispatchBenchmarks.TimeWarpGeneratedScopedSend().GetAwaiter().GetResult()),
    "interface-publish" => () => dispatchBenchmarks.TimeWarpGeneratedInterfacePublish().GetAwaiter().GetResult(),
    "scoped-publish" => () => dispatchBenchmarks.TimeWarpGeneratedScopedPublish().GetAwaiter().GetResult(),
    "state-pipeline" => () => dispatchBenchmarks.TimeWarpGeneratedStatePipeline().GetAwaiter().GetResult(),
    "architecture-send" => () => Keep(dispatchBenchmarks.TimeWarpGeneratedArchitectureSend().GetAwaiter().GetResult()),
    _ => null
  };

  private static void Warmup(Action invoke, TimeSpan duration)
  {
    long ticks = (long)(duration.TotalSeconds * Stopwatch.Frequency);
    long started = Stopwatch.GetTimestamp();
    while (Stopwatch.GetTimestamp() - started < ticks)
    {
      invoke();
    }
  }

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
