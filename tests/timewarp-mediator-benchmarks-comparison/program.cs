#region Purpose
// Benchmark entry point: one named row for `dev benchmark run`, the BenchmarkDotNet
// comparison when no row is named, or the AOT runner when BENCHMARK_AOT is set.
#endregion

#if BENCHMARK_AOT
Environment.ExitCode = MediatorBenchmarks.AotBenchmarkRunner.Run();
#else
if (args is ["--metric", string row])
{
  Environment.ExitCode = MediatorBenchmarks.MetricBenchmark.Run(row);
}
else
{
  BenchmarkSwitcher.FromAssembly(typeof(MediatorBenchmarks.DispatchBenchmarks).Assembly).Run(args);
}
#endif
