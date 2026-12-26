#region Purpose
// Benchmark entry point: one named row for `dev benchmark run`, the BenchmarkDotNet
// comparison when no row is named.
#endregion

if (args is ["--metric", string row])
{
  Environment.ExitCode = MediatorBenchmarks.MetricBenchmark.Run(row);
}
else
{
  BenchmarkSwitcher.FromAssembly(typeof(MediatorBenchmarks.DispatchBenchmarks).Assembly).Run(args);
}
