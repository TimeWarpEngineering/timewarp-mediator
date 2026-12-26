#region Purpose
// Bind requests and collect pipeline scopes and diagnostics for the analyzer.
#endregion

#region Design
// Sort handlers by display name for deterministic duplicate diagnostics.
// Skip inherited bindings already discovered on a concrete base handler.
// Exclude inaccessible types from dispatch checks because generated code cannot name them.
// A declared handler covers its request even when another generator has yet to emit it.
// The analyzer reports missing names in hosts and skips unreadable names already reported
// by the generator. Both cases use TWM012.
#endregion

namespace TimeWarp.Mediator.Analyzers;

public static partial class MessageGraphBuilder
{
  private const string RequestHandler1 = "TimeWarp.Mediator.IRequestHandler`1";
  private const string RequestHandler2 = "TimeWarp.Mediator.IRequestHandler`2";
  private const string NotificationHandler1 = "TimeWarp.Mediator.INotificationHandler`1";
  private const string Request1 = "TimeWarp.Mediator.IRequest`1";
  private const string Request0 = "TimeWarp.Mediator.IRequest";
  private const string UnitTypeName = "TimeWarp.Mediator.Unit";

  internal static bool HasGeneratedHandlerAttribute(
      Compilation compilation,
      Membership membership,
      CancellationToken cancellationToken)
  {
    INamedTypeSymbol? attribute = compilation.GetTypeByMetadataName(HandlerTypeNameReader.MetadataName);
    if (attribute is null)
    {
      return false;
    }

    foreach (IAssemblySymbol assembly in membership.MemberAssemblies)
    {
      cancellationToken.ThrowIfCancellationRequested();
      foreach (INamedTypeSymbol type in Membership.EnumerateTypes(assembly.GlobalNamespace))
      {
        foreach (AttributeData data in type.GetAttributes())
        {
          if (HandlerTypeNameReader.IsGeneratedHandler(data.AttributeClass, attribute))
          {
            return true;
          }
        }
      }
    }

    return false;
  }

  public static MessageGraph Build(
      Compilation compilation,
      Membership membership,
      CancellationToken cancellationToken,
      bool reportUnreadableDeclaredHandler = true)
  {
    INamedTypeSymbol? requestHandler1 = compilation.GetTypeByMetadataName(RequestHandler1);
    INamedTypeSymbol? requestHandler2 = compilation.GetTypeByMetadataName(RequestHandler2);
    INamedTypeSymbol? notificationHandler1 = compilation.GetTypeByMetadataName(NotificationHandler1);
    INamedTypeSymbol? request0 = compilation.GetTypeByMetadataName(Request0);
    INamedTypeSymbol? request1 = compilation.GetTypeByMetadataName(Request1);
    INamedTypeSymbol? unitType = compilation.GetTypeByMetadataName(UnitTypeName);
    INamedTypeSymbol? generatedHandlerAttribute = compilation.GetTypeByMetadataName(HandlerTypeNameReader.MetadataName);

    List<Diagnostic> diagnostics = new();
    List<Diagnostic> declaredDiagnostics = new();
    HashSet<INamedTypeSymbol> declaredCovered = new(SymbolEqualityComparer.Default);
    Dictionary<INamedTypeSymbol, List<string>> declaredNames = new(SymbolEqualityComparer.Default);
    AccessGuard access = new(compilation);
    HashSet<INamedTypeSymbol> droppedMessages = new(SymbolEqualityComparer.Default);
    Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>> handlersByRequest =
        new(SymbolEqualityComparer.Default);
    Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>> handlersByNotification =
        new(SymbolEqualityComparer.Default);
    HashSet<INamedTypeSymbol> requests = new(SymbolEqualityComparer.Default);

    foreach (IAssemblySymbol assembly in membership.MemberAssemblies.OrderBy(a => a.Name, System.StringComparer.Ordinal))
    {
      foreach (INamedTypeSymbol type in Membership.EnumerateTypes(assembly.GlobalNamespace))
      {
        cancellationToken.ThrowIfCancellationRequested();
        if (!IsDiscoverableType(type))
        {
          continue;
        }

        CollectRequest(compilation, type, request0, request1, requests);
        CollectDeclaredHandlers(
            compilation,
            type,
            request0,
            request1,
            requestHandler1,
            requestHandler2,
            generatedHandlerAttribute,
            membership,
            access,
            reportUnreadableDeclaredHandler,
            handlersByRequest,
            requests,
            droppedMessages,
            declaredDiagnostics,
            declaredCovered,
            declaredNames);

        foreach (RequestHandlerMatch match in GetRequestHandlers(type, requestHandler1, requestHandler2, unitType, membership))
        {
          if (!access.Allows(type) || !access.Allows(match.RequestType) || !access.Allows(match.ResponseType))
          {
            droppedMessages.Add(match.RequestType);
            continue;
          }

          if (!handlersByRequest.TryGetValue(match.RequestType, out List<INamedTypeSymbol>? list))
          {
            list = new List<INamedTypeSymbol>();
            handlersByRequest[match.RequestType] = list;
          }

          // A GeneratedHandlerAttribute may already have named this class.
          if (!ContainsSymbol(list, type))
          {
            list.Add(type);
          }
          requests.Add(match.RequestType);
        }

        foreach (INamedTypeSymbol notificationType in GetNotificationHandlers(type, notificationHandler1, membership))
        {
          if (!access.Allows(type) || !access.Allows(notificationType))
          {
            continue;
          }

          if (!handlersByNotification.TryGetValue(notificationType, out List<INamedTypeSymbol>? list))
          {
            list = new List<INamedTypeSymbol>();
            handlersByNotification[notificationType] = list;
          }

          list.Add(type);
        }
      }
    }

    foreach (List<INamedTypeSymbol> list in handlersByRequest.Values)
    {
      SortByDisplayName(list);
    }

    foreach (List<INamedTypeSymbol> list in handlersByNotification.Values)
    {
      SortByDisplayName(list);
    }

    foreach (INamedTypeSymbol requestType in requests)
    {
      if (!IsDiscoverableType(requestType) || requestType.Arity > 0)
      {
        continue;
      }

      if (!membership.Includes(requestType) || droppedMessages.Contains(requestType))
      {
        continue;
      }

      handlersByRequest.TryGetValue(requestType, out List<INamedTypeSymbol>? handlerList);
      int handlerCount = handlerList?.Count ?? 0;

      if (handlerCount == 0)
      {
        if (declaredCovered.Contains(requestType))
        {
          if (declaredNames.TryGetValue(requestType, out List<string>? names) && DistinctCount(names) > 1)
          {
            diagnostics.Add(DuplicateDeclared(compilation, requestType, names));
          }

          continue;
        }

        diagnostics.Add(
            Diagnostic.Create(
                DiagnosticDescriptors.RequestHasNoHandler,
                GetSourceLocation(compilation, requestType),
                requestType.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat)));
      }
      else if (handlerCount == 1
          && declaredNames.TryGetValue(requestType, out List<string>? declaredNameList)
          && DistinctCount(declaredNameList) > 1)
      {
        diagnostics.Add(DuplicateDeclared(compilation, requestType, declaredNameList));
      }
      else if (handlerCount > 1 && handlerList is not null)
      {
        string names = string.Join(
            ", ",
            handlerList.Select(h => h.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat)));
        diagnostics.Add(
            Diagnostic.Create(
                DiagnosticDescriptors.DuplicateHandler,
                GetSourceLocation(compilation, handlerList[1]),
                requestType.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat),
                names));
      }
    }

    ImmutableArray<RequestBinding>.Builder requestBindings = ImmutableArray.CreateBuilder<RequestBinding>();
    foreach (KeyValuePair<INamedTypeSymbol, List<INamedTypeSymbol>> pair in handlersByRequest.OrderBy(p => p.Key.ToDisplayString(), System.StringComparer.Ordinal))
    {
      if (pair.Value.Count != 1)
      {
        continue;
      }

      INamedTypeSymbol requestType = pair.Key;
      INamedTypeSymbol handlerType = pair.Value[0];

      INamedTypeSymbol? handlerScope = PipelineScope.ResolveScope(handlerType);
      INamedTypeSymbol? requestScope = PipelineScope.ResolveScope(requestType);
      ReportScopeMismatch(compilation, handlerType, handlerScope, requestType, requestScope, diagnostics);

      INamedTypeSymbol? scopeType = handlerScope ?? requestScope;
      if (!PipelineScopeAllowed(access, scopeType))
      {
        continue;
      }

      requestBindings.Add(new RequestBinding(requestType, scopeType));
    }

    ImmutableArray<NotificationBinding>.Builder notificationScopes = ImmutableArray.CreateBuilder<NotificationBinding>();
    foreach (KeyValuePair<INamedTypeSymbol, List<INamedTypeSymbol>> pair in handlersByNotification)
    {
      HashSet<INamedTypeSymbol?> scopes = new(SymbolEqualityComparer.Default);
      INamedTypeSymbol? notificationScope = PipelineScope.ResolveScope(pair.Key);
      foreach (INamedTypeSymbol handler in pair.Value)
      {
        INamedTypeSymbol? handlerScope = PipelineScope.ResolveScope(handler);
        ReportScopeMismatch(compilation, handler, handlerScope, pair.Key, notificationScope, diagnostics);
        INamedTypeSymbol? scopeType = handlerScope ?? notificationScope;
        if (!PipelineScopeAllowed(access, scopeType))
        {
          continue;
        }

        if (scopes.Add(scopeType))
        {
          notificationScopes.Add(new NotificationBinding(pair.Key, scopeType));
        }
      }
    }

    return new MessageGraph(
        requestBindings.ToImmutable(),
        notificationScopes.ToImmutable(),
        diagnostics.ToImmutableArray(),
        membership,
        declaredDiagnostics.ToImmutableArray());
  }
}
