#region Purpose
// One in-process sample of a TimeWarp comparison row, for `dev benchmark run`.
#endregion

#region Design
// The shared runner builds this project and starts it once per sample with
// `--metric <name>`. Setup of the comparison host (TimeWarp, martinothamar, MediatR)
// stays outside the timed loop. The line `ns=` is nanoseconds per call. Lower is better.
// The runner owns the base-versus-head verdict. Compare only runs of the same harness.
// An unknown row exits 1. Without --metric the host runs BenchmarkDotNet.
// Warmup exercises dispatch while tiered compilation promotes hot methods. The pause
// gives background compilation time to install new code before the second warmup.
// The counted loop in Measure can still start unoptimized. Five million calls spread
// that startup cost over the batch. Reject pairs more than 20% apart to catch a
// large cold start or interruption, then report the mean of the two equal batches.
// Keep stores results without boxing structs. NoInlining keeps the store visible.
#endregion

namespace MediatorBenchmarks;

internal static class MetricBenchmark
{
  private const int Iterations = 5_000_000;
  private const double MaxBatchRatio = 1.20;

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

    double first = Measure(invoke);
    double second = Measure(invoke);
    if (Math.Max(first, second) > MaxBatchRatio * Math.Min(first, second))
    {
      Console.Error.WriteLine($"Unstable comparison row '{name}': {first:F3} and {second:F3} ns per call exceed the allowed ratio of {MaxBatchRatio:F2}.");
      return 1;
    }

    double nanoseconds = (first + second) / 2;
    Console.WriteLine("ns=" + nanoseconds.ToString("G17", CultureInfo.InvariantCulture));
    return 0;
  }

  private static double Measure(Action invoke)
  {
    long started = Stopwatch.GetTimestamp();
    for (int index = 0; index < Iterations; index++)
    {
      invoke();
    }

    long elapsed = Stopwatch.GetTimestamp() - started;
    return elapsed * (1_000_000_000d / Stopwatch.Frequency) / Iterations;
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
