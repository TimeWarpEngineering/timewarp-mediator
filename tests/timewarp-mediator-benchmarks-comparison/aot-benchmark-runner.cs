#region Purpose
// Times the TimeWarp rows of DispatchBenchmarks in a PublishAot build.
#endregion

#region Design
// BenchmarkDotNet's NativeAotToolchain hosts BenchmarkDotNet, and that package is not
// in the PublishAot compilation. This runner calls the same benchmark methods through
// an Action, so the mean includes that delegate invoke. Each result is stored in a
// generic static field and is not boxed. Keep is NoInlining so that store stays visible
// to the caller. The table is not a `dev benchmark` verdict.
#endregion

#if BENCHMARK_AOT
namespace MediatorBenchmarks;

internal static class AotBenchmarkRunner
{
  private const int Warmup = 20_000;
  private const int Iterations = 200_000;

  public static int Run()
  {
    DispatchBenchmarks dispatchBenchmarks = new();
    dispatchBenchmarks.Setup();
    StringBuilder tableStringBuilder = new();
    tableStringBuilder.AppendLine("## MediatorBenchmarks.DispatchBenchmarks");
    tableStringBuilder.AppendLine();
    tableStringBuilder.AppendLine("PublishAot runner. Not BenchmarkDotNet. Not a dev benchmark verdict.");
    tableStringBuilder.AppendLine("Each iteration invokes the row through a delegate, so the mean includes that call.");
    tableStringBuilder.AppendLine("The result is stored in a generic static field and is not boxed.");
    tableStringBuilder.AppendLine($"Warmup {Warmup.ToString(CultureInfo.InvariantCulture)}, iterations {Iterations.ToString(CultureInfo.InvariantCulture)}.");
    tableStringBuilder.AppendLine();
    tableStringBuilder.AppendLine("| Method | Mean | Allocated |");
    tableStringBuilder.AppendLine("| --- | ---: | ---: |");

    Measure(tableStringBuilder, "TimeWarpGeneratedMonomorphicSend", () => Keep(dispatchBenchmarks.TimeWarpGeneratedMonomorphicSend().GetAwaiter().GetResult()));
    Measure(tableStringBuilder, "TimeWarpGeneratedInterfaceSend", () => Keep(dispatchBenchmarks.TimeWarpGeneratedInterfaceSend().GetAwaiter().GetResult()));
    Measure(tableStringBuilder, "TimeWarpGeneratedObjectSend", () => Keep(dispatchBenchmarks.TimeWarpGeneratedObjectSend().GetAwaiter().GetResult()));
    Measure(tableStringBuilder, "TimeWarpGeneratedInterfaceSendUnit", () => dispatchBenchmarks.TimeWarpGeneratedInterfaceSendUnit().GetAwaiter().GetResult());
    Measure(tableStringBuilder, "TimeWarpGeneratedMonomorphicSendUnit", () => Keep(dispatchBenchmarks.TimeWarpGeneratedMonomorphicSendUnit().GetAwaiter().GetResult()));
    Measure(tableStringBuilder, "TimeWarpCallSiteInliningPrototype", () => Keep(dispatchBenchmarks.TimeWarpCallSiteInliningPrototype().GetAwaiter().GetResult()));
    Measure(tableStringBuilder, "TimeWarpGeneratedScopedSend", () => Keep(dispatchBenchmarks.TimeWarpGeneratedScopedSend().GetAwaiter().GetResult()));
    Measure(tableStringBuilder, "TimeWarpGeneratedInterfacePublish", () => dispatchBenchmarks.TimeWarpGeneratedInterfacePublish().GetAwaiter().GetResult());
    Measure(tableStringBuilder, "TimeWarpGeneratedScopedPublish", () => dispatchBenchmarks.TimeWarpGeneratedScopedPublish().GetAwaiter().GetResult());
    Measure(tableStringBuilder, "TimeWarpGeneratedStatePipeline", () => dispatchBenchmarks.TimeWarpGeneratedStatePipeline().GetAwaiter().GetResult());
    Measure(tableStringBuilder, "TimeWarpGeneratedArchitectureSend", () => Keep(dispatchBenchmarks.TimeWarpGeneratedArchitectureSend().GetAwaiter().GetResult()));

    Console.Write(tableStringBuilder);
    return 0;
  }

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void Keep<T>(T value)
  {
    Consumed<T>.Value = value;
  }

  private static void Measure(StringBuilder tableStringBuilder, string name, Action invoke)
  {
    for (int index = 0; index < Warmup; index++)
    {
      invoke();
    }

    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
    long started = Stopwatch.GetTimestamp();
    for (int index = 0; index < Iterations; index++)
    {
      invoke();
    }

    long elapsed = Stopwatch.GetTimestamp() - started;
    long allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
    double mean = elapsed * (1_000_000_000d / Stopwatch.Frequency) / Iterations;
    long bytes = allocated / Iterations;
    tableStringBuilder.Append("| ");
    tableStringBuilder.Append(name);
    tableStringBuilder.Append(" | ");
    tableStringBuilder.Append(mean.ToString("0.000", CultureInfo.InvariantCulture));
    tableStringBuilder.Append(" ns | ");
    tableStringBuilder.Append(bytes.ToString(CultureInfo.InvariantCulture));
    tableStringBuilder.AppendLine(" B |");
  }

  private static class Consumed<T>
  {
    public static T? Value;
  }
}
#endif
