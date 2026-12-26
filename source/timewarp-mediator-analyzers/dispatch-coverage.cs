#region Purpose
// TWM014 checks concrete sends against the overloads emitted in this host.
#endregion

#region Design
// The final graph sees peer generator output that the mediator generator could not see.
// Conversely an editor can still show yesterday's dispatcher for today's handwritten request.
// Ordinary member requests belong to the generator's own checks (including TWM001 and TWM002).
// Wait for symbol actions to distinguish generated requests before reporting missing overloads.
#endregion

namespace TimeWarp.Mediator.Analyzers;

using System.Collections.Concurrent;

internal sealed class DispatchCoverage
{
  private readonly ConcurrentDictionary<INamedTypeSymbol, byte> Generated = new(SymbolEqualityComparer.Default);
  private readonly ConcurrentQueue<(INamedTypeSymbol Request, Location Location, bool Member)> Sends = new();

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
    if (!member || SymbolEqualityComparer.Default.Equals(request.ContainingAssembly, graph.Membership.CompilationAssembly))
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
      if (!handled.Contains(request) && (!member || Generated.ContainsKey(request.OriginalDefinition)))
      {
        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.MissingDispatch,
            location,
            request.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat)));
      }
    }
  }
}
