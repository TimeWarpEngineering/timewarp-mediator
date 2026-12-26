#region Purpose
// Handler-list identity, scope, and accessibility for the emission graph.
#endregion

#region Design
// The same type, by key or fully qualified name, is one handler. A request fact can be visited before its handler fact.
#endregion

namespace TimeWarp.Mediator.Generators;

internal static partial class CandidateGraph
{
  private sealed class RequestEntry
  {
    public RequestEntry(TypeModel request)
    {
      Request = request;
    }

    public TypeModel Request { get; }
    public List<TypeModel> Handlers { get; } = new();
    public TypeModel? Response { get; set; }
    public TypeModel? Scope { get; set; }
    public bool IsVoid { get; set; }
    public bool HasDeclaration { get; set; }
    public bool Dropped { get; set; }

    public void AddDeclaredHandler(TypeModel handler, TypeModel response, bool isVoid)
    {
      AddHandler(Handlers, handler);
      if (Response is null)
      {
        Response = response;
        IsVoid = isVoid;
      }
    }
  }

  private static RequestEntry GetRequest(Dictionary<string, RequestEntry> requests, TypeModel request)
  {
    if (!requests.TryGetValue(request.Key, out RequestEntry? entry))
    {
      entry = new RequestEntry(request);
      requests.Add(request.Key, entry);
    }

    return entry;
  }

  private static TypeModel Prefer(TypeModel model, Dictionary<string, TypeFact> facts)
  {
    return facts.TryGetValue(model.Key, out TypeFact? fact) ? fact.Type : model;
  }

  private static void AddHandler(List<TypeModel> list, TypeModel handler)
  {
    foreach (TypeModel existing in list)
    {
      if (existing.Key == handler.Key || existing.FullyQualified == handler.FullyQualified)
      {
        return;
      }
    }

    list.Add(handler);
  }

  private static bool BoundByBase(
      TypeModel handler,
      HandlerMatch match,
      Dictionary<string, TypeFact> facts,
      HashSet<string> members)
  {
    foreach (string baseKey in handler.BaseKeys)
    {
      if (!facts.TryGetValue(baseKey, out TypeFact? baseFact))
      {
        continue;
      }

      TypeModel baseType = baseFact.Type;
      if (!baseType.IsClassOrStruct
          || baseType.IsAbstract
          || baseType.Arity != 0
          || !baseType.IsDiscoverable
          || !members.Contains(baseType.AssemblyName))
      {
        continue;
      }

      foreach (HandlerMatch baseMatch in baseFact.Matches)
      {
        string baseResponse = baseMatch.Response is null ? string.Empty : baseMatch.Response.Key;
        string matchResponse = match.Response is null ? string.Empty : match.Response.Key;
        if (baseMatch.IsNotification == match.IsNotification
            && baseMatch.IsVoid == match.IsVoid
            && baseMatch.Message.Key == match.Message.Key
            && baseResponse == matchResponse)
        {
          return true;
        }
      }
    }

    return false;
  }

  private static TypeModel? ScopeOf(TypeModel type, Dictionary<string, TypeFact> facts)
  {
    return facts.TryGetValue(type.Key, out TypeFact? fact) ? fact.Scope : null;
  }

  private static void ReportScopeMismatch(
      TypeModel handlerType,
      TypeModel? handlerScope,
      TypeModel messageType,
      TypeModel? messageScope,
      List<DiagnosticInfo> diagnostics)
  {
    if (handlerScope is null || messageScope is null || handlerScope.Key == messageScope.Key)
    {
      return;
    }

    diagnostics.Add(Info(
        DiagnosticDescriptors.ScopeMismatch,
        handlerType.Location,
        handlerType.ErrorDisplay,
        handlerScope.ErrorDisplay,
        messageType.ErrorDisplay,
        messageScope.ErrorDisplay));
  }

  private static bool PipelineScopeAllowed(
      TypeModel? scopeType,
      HashSet<string> reported,
      List<DiagnosticInfo> generatorDiagnostics,
      string hostAssemblyName)
  {
    return scopeType is null || Allows(scopeType, reported, generatorDiagnostics, hostAssemblyName);
  }

  private static bool Allows(
      TypeModel type,
      HashSet<string> reported,
      List<DiagnosticInfo> generatorDiagnostics,
      string hostAssemblyName)
  {
    TypeModel? inaccessible = type.InaccessiblePart ?? (type.Accessible ? null : type);
    if (inaccessible is null)
    {
      return true;
    }

    if (reported.Add(inaccessible.Key))
    {
      generatorDiagnostics.Add(Info(
          DiagnosticDescriptors.InaccessibleMemberType,
          inaccessible.Location,
          inaccessible.ErrorDisplay,
          inaccessible.AssemblyName,
          hostAssemblyName));
    }

    return false;
  }
}
