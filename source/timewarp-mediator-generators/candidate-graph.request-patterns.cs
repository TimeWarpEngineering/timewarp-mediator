#region Purpose
// Adds GeneratedRequestPatternAttribute expansions to the request graph.
#endregion

#region Design
// A declared request binds like a request whose GeneratedHandlerAttribute names its handler: the
// declared handler is added beside any visible one (same type is one handler, a different type is
// TWM002), the declaration suppresses TWM001, and the same Allows checks report TWM007. The scope
// is the declaration's, unless a visible fact already gave the request one. Every binding then
// goes through the same behavior closing and emission as a discovered request.
#endregion

namespace TimeWarp.Mediator.Generators;

internal static partial class CandidateGraph
{
  private static void AddDeclaredRequests(
      EquatableArray<RequestPatternFact> patterns,
      Dictionary<string, TypeFact> byKey,
      string hostAssemblyName,
      List<DiagnosticInfo> diagnostics,
      List<DiagnosticInfo> generatorDiagnostics,
      HashSet<string> reported,
      Dictionary<string, RequestEntry> requests)
  {
    foreach (RequestPatternFact pattern in patterns)
    {
      diagnostics.AddRange(pattern.Failures);
      foreach (DeclaredRequestFact declared in pattern.Requests)
      {
        TypeModel request = Prefer(declared.Request, byKey);
        RequestEntry entry = GetRequest(requests, request);
        entry.HasDeclaration = true;
        entry.Scope ??= declared.Scope;

        if (!Allows(request, reported, generatorDiagnostics, hostAssemblyName)
            || !Allows(declared.Handler, reported, generatorDiagnostics, hostAssemblyName)
            || !Allows(declared.Response, reported, generatorDiagnostics, hostAssemblyName))
        {
          entry.Dropped = true;
          continue;
        }

        entry.AddDeclaredHandler(declared.Handler, declared.Response, declared.IsVoid);
      }
    }
  }
}
