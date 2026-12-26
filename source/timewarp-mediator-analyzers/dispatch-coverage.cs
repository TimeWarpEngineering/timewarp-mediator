#region Purpose
// TWM014 checks concrete sends against the overloads emitted in this host.
#endregion

#region Design
// The final graph sees peer generator output that the mediator generator could not see.
// Conversely an editor can still show yesterday's dispatcher for today's handwritten request.
// A current pattern gives its request a Send arm on regeneration or its own diagnostic.
// A failed expansion cannot be tied to one generated request. Defer member sends until it
// is fixed. Unmarked assemblies remain outside the dispatcher regardless of host patterns.
// Wait for symbol actions to distinguish generated requests before reporting missing overloads.
#endregion

namespace TimeWarp.Mediator.Analyzers;

using System.Collections.Concurrent;

internal sealed class DispatchCoverage(IAssemblySymbol compilationAssembly)
{
  private readonly ConcurrentDictionary<INamedTypeSymbol, byte> Generated = new(SymbolEqualityComparer.Default);
  private readonly ConcurrentQueue<(INamedTypeSymbol Request, Location Location, bool Member)> Sends = new();

  // Populated by pattern analysis in the same compilation-end action as Check.
  internal HashSet<INamedTypeSymbol> PatternRequests { get; } = new(SymbolEqualityComparer.Default);
  internal bool HasPatternFailures { get; set; }

  internal void RecordGeneratedType(SymbolAnalysisContext context)
  {
    if (context.IsGeneratedCode)
    {
      Generated.TryAdd((INamedTypeSymbol)context.Symbol, 0);
    }
  }

  internal void RecordSend(MessageGraph graph, INamedTypeSymbol request, Location location)
  {
    bool member = graph.Membership.Includes(request);
    if (!member || SymbolEqualityComparer.Default.Equals(request.ContainingAssembly, compilationAssembly))
    {
      Sends.Enqueue((request, location, member));
    }
  }

  internal void Check(CompilationAnalysisContext context, string generatedNamespace)
  {
    if (Sends.IsEmpty || context.Compilation.Assembly.GetTypeByMetadataName(generatedNamespace + ".Mediator") is not INamedTypeSymbol mediator)
    {
      return;
    }

    HashSet<ITypeSymbol> handled = new(SymbolEqualityComparer.Default);
    foreach (INamedTypeSymbol dispatcher in mediator.ContainingNamespace.GetTypeMembers())
    {
      context.CancellationToken.ThrowIfCancellationRequested();
      if (!SymbolEqualityComparer.Default.Equals(dispatcher, mediator)
          && !dispatcher.Name.StartsWith("Sender_", StringComparison.Ordinal))
      {
        continue;
      }

      foreach (IMethodSymbol method in dispatcher.GetMembers("Send").OfType<IMethodSymbol>())
      {
        if (!method.IsGenericMethod && method.Parameters.Length > 0)
        {
          handled.Add(method.Parameters[0].Type);
        }
      }
    }

    foreach ((INamedTypeSymbol request, Location location, bool member) in Sends)
    {
      if (member && (HasPatternFailures || PatternRequests.Contains(request) || !Generated.ContainsKey(request.OriginalDefinition)))
      {
        continue;
      }

      if (!handled.Contains(request))
      {
        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.MissingDispatch,
            location,
            request.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat)));
      }
    }
  }
}
