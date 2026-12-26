#region Purpose
// Check the shared descriptors, including generator-only rules outside SupportedDiagnostics.
#endregion

namespace TimeWarp.Mediator.Analyzers.Tests;

public class DiagnosticDocumentationTests
{
  [Fact]
  public void EveryDescriptorHasADiagnosticTableRow()
  {
    Type descriptors = typeof(RequestHandlerAnalyzer).Assembly.GetType(
      "TimeWarp.Mediator.Analyzers.DiagnosticDescriptors", throwOnError: true)!;
    string[] ids = descriptors
      .GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)
      .Where(field => field.FieldType == typeof(DiagnosticDescriptor))
      .Select(field => ((DiagnosticDescriptor)field.GetValue(null)!).Id)
      .Distinct(StringComparer.Ordinal)
      .ToArray();

    ids.ShouldNotBeEmpty();
    string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "diagnostics.md"));
    foreach (string id in ids)
    {
      string row = $"| [{id}](#{id.ToLowerInvariant()}) |";
      lines.ShouldContain(line => line.StartsWith(row, StringComparison.Ordinal), $"Missing diagnostics.md table row for {id}");
    }
  }
}
