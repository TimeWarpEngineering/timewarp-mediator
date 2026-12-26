#region Purpose
// Builds the emission graph and diagnostics from equatable host and referenced-assembly facts.
#endregion

#region Design
// Like MessageGraphBuilder, order member assemblies by name and request handlers by display
// name, then drop inherited handler interfaces before keeping one binding per request.
// Only the generator closes behaviors by constraint.
// Only IRequestHandler<T> uses void dispatch. An explicit IRequestHandler<T, Unit> returns
// ValueTask<Unit> and must be registered through the two-argument interface.
// Facts are ordered by assembly name, then discovery index, before byKey.
// An inaccessible notification match does not suppress TWM001 for a request of the same type.
// The host assembly name is ReferencedInput.HostAssemblyName, taken from the compilation.
// The analyzer keeps the symbol walk. This path exists so the generator model step does not take
// a Compilation. Display strings were copied from symbols at the syntax and metadata boundary,
// so the emitters still print the same text.
// A declared handler is added beside any real match. The same type (key or fully qualified name)
// is one handler. AddHandler does that dedupe: the request fact can be visited before the handler
// fact, and the match path would otherwise add the same type again. A different type is a second
// handler and TWM002. An unreadable name is TWM012 here and suppresses TWM001. A readable name
// that no symbol has yet is still emitted; the analyzer reports TWM012 after every generator has
// run, so this step does not.
// GeneratedRequestPatternAttribute expansions are added after every fact, with the same rules
// (candidate-graph.request-patterns.cs).
#endregion

namespace TimeWarp.Mediator.Generators;

internal static partial class CandidateGraph
{
  internal static MediatorModel Create(HostInput host, ReferencedInput referenced, MembershipOptions options, CancellationToken cancellationToken)
  {
    if (referenced.MissingRuntime is string metadataName)
    {
      string hint = metadataName.StartsWith("TimeWarp.Mediator.", StringComparison.Ordinal)
          ? "Reference the TimeWarp.Mediator package"
          : "Reference Microsoft.Extensions.DependencyInjection.Abstractions";
      Diagnostic diagnostic = Diagnostic.Create(
          DiagnosticDescriptors.MediatorRuntimeMissing,
          Location.None,
          metadataName,
          hint);
      return new MediatorModel(
          EquatableArray<GeneratedSource>.Empty,
          new EquatableArray<DiagnosticInfo>(ImmutableArray.Create(DiagnosticInfo.From(diagnostic))));
    }

    List<TypeFact> facts = OrderFacts(host, referenced);
    Dictionary<string, TypeFact> byKey = new(StringComparer.Ordinal);
    List<TypeFact> unique = new();
    foreach (TypeFact fact in facts)
    {
      cancellationToken.ThrowIfCancellationRequested();
      if (!byKey.ContainsKey(fact.Type.Key))
      {
        byKey.Add(fact.Type.Key, fact);
        unique.Add(fact);
      }
    }

    HashSet<string> members = new(StringComparer.Ordinal);
    if (referenced.HostAssemblyName.Length > 0)
    {
      members.Add(referenced.HostAssemblyName);
    }

    foreach (string name in referenced.MemberAssemblyNames)
    {
      members.Add(name);
    }

    List<DiagnosticInfo> diagnostics = new();
    List<DiagnosticInfo> generatorDiagnostics = new();
    HashSet<string> reported = new(StringComparer.Ordinal);
    Dictionary<string, RequestEntry> requests = new(StringComparer.Ordinal);
    Dictionary<string, NotificationGroup> notifications = new(StringComparer.Ordinal);

    foreach (TypeFact fact in unique)
    {
      cancellationToken.ThrowIfCancellationRequested();
      if (!fact.Type.IsDiscoverable)
      {
        continue;
      }

      if (fact.IsConcreteRequest && members.Contains(fact.Type.AssemblyName))
      {
        GetRequest(requests, fact.Type);
      }

      HashSet<string> boundRequests = new(StringComparer.Ordinal);
      foreach (HandlerMatch match in fact.Matches)
      {
        if (BoundByBase(fact.Type, match, byKey, members))
        {
          continue;
        }

        TypeModel message = Prefer(match.Message, byKey);
        if (!match.IsNotification && !boundRequests.Add(message.Key))
        {
          continue;
        }

        if (!Allows(fact.Type, reported, generatorDiagnostics, referenced.HostAssemblyName)
            || !Allows(match.Message, reported, generatorDiagnostics, referenced.HostAssemblyName)
            || (match.Response is not null && !Allows(match.Response, reported, generatorDiagnostics, referenced.HostAssemblyName)))
        {
          if (!match.IsNotification)
          {
            GetRequest(requests, message).Dropped = true;
          }

          continue;
        }

        if (match.IsNotification)
        {
          if (!notifications.TryGetValue(message.Key, out NotificationGroup? group))
          {
            group = new NotificationGroup(message, ScopeOf(message, byKey) ?? match.MessageScope);
            notifications.Add(message.Key, group);
          }

          AddHandler(group.Handlers, fact.Type);
        }
        else if (match.Response is not null)
        {
          RequestEntry entry = GetRequest(requests, message);
          AddHandler(entry.Handlers, fact.Type);
          entry.Response = Prefer(match.Response, byKey);
          entry.Scope ??= match.MessageScope;
          entry.IsVoid |= match.IsVoid;
        }
      }

      if (fact.IsConcreteRequest
          && members.Contains(fact.Type.AssemblyName)
          && (fact.DeclaredHandlers.Length > 0 || fact.DeclaredHandlerFailures.Length > 0))
      {
        RequestEntry entry = requests[fact.Type.Key];
        entry.HasDeclaration = true;
        foreach (DeclaredHandlerFailure failure in fact.DeclaredHandlerFailures)
        {
          DiagnosticDescriptor descriptor = failure.Problem == DeclaredHandlerNameProblem.NotATypeName
              ? DiagnosticDescriptors.DeclaredHandlerNotATypeName
              : DiagnosticDescriptors.DeclaredHandlerNameUnreadable;
          diagnostics.Add(Info(
              descriptor,
              failure.Location,
              fact.Type.ErrorDisplay,
              failure.Detail));
        }

        foreach (DeclaredHandlerFact declared in fact.DeclaredHandlers)
        {
          if (!Allows(declared.Handler, reported, generatorDiagnostics, referenced.HostAssemblyName)
              || !Allows(declared.Response, reported, generatorDiagnostics, referenced.HostAssemblyName))
          {
            entry.Dropped = true;
            continue;
          }

          entry.AddDeclaredHandler(declared.Handler, declared.Response, declared.IsVoid);
        }
      }
    }

    AddDeclaredRequests(
        host.Patterns,
        byKey,
        referenced.HostAssemblyName,
        diagnostics,
        generatorDiagnostics,
        reported,
        requests);

    List<BehaviorFact> behaviors = new();
    behaviors.AddRange(host.Behaviors);
    behaviors.AddRange(referenced.Behaviors);
    behaviors.Sort(CompareBehaviors);
    List<OrderedBehavior> accepted = new();
    int sourceIndex = 0;
    foreach (BehaviorFact behavior in behaviors)
    {
      cancellationToken.ThrowIfCancellationRequested();
      if (!members.Contains(behavior.AssemblyName))
      {
        continue;
      }

      if (behavior.Pipelines.Length == 0)
      {
        generatorDiagnostics.Add(Info(
            DiagnosticDescriptors.InvalidBehaviorRegistration,
            behavior.Location,
            behavior.Definition.ErrorDisplay));
        continue;
      }

      if (!Allows(behavior.Definition, reported, generatorDiagnostics, referenced.HostAssemblyName))
      {
        continue;
      }

      accepted.Add(new OrderedBehavior(behavior, sourceIndex));
      sourceIndex++;
    }

    // Explicit Order is the weave order. Source index is only the tie-break, assigned in
    // assembly-name then GetAttributes order above.
    accepted.Sort(CompareOrdered);

    HashSet<int> woven = new();
    foreach (RequestEntry entry in requests.Values)
    {
      TypeModel requestType = entry.Request;
      List<TypeModel> handlerList = entry.Handlers;
      SortByDisplay(handlerList);
      if (!requestType.IsDiscoverable || requestType.Arity > 0)
      {
        continue;
      }

      if (!members.Contains(requestType.AssemblyName) || entry.Dropped)
      {
        continue;
      }

      int handlerCount = handlerList.Count;
      if (handlerCount == 0)
      {
        if (entry.HasDeclaration)
        {
          continue;
        }

        diagnostics.Add(Info(
            DiagnosticDescriptors.RequestHasNoHandler,
            requestType.Location,
            requestType.ErrorDisplay));
      }
      else if (handlerCount > 1)
      {
        string names = string.Join(", ", handlerList.Select(handler => handler.ErrorDisplay));
        diagnostics.Add(Info(
            DiagnosticDescriptors.DuplicateHandler,
            handlerList[1].Location,
            requestType.ErrorDisplay,
            names));
      }
    }

    List<EmissionRequest> requestBindings = new();
    foreach (RequestEntry entry in requests.Values.OrderBy(item => item.Request.Display, StringComparer.Ordinal))
    {
      if (entry.Handlers.Count != 1 || entry.Response is not TypeModel responseType)
      {
        continue;
      }

      TypeModel requestType = entry.Request;
      TypeModel handlerType = entry.Handlers[0];
      TypeModel? handlerScope = ScopeOf(handlerType, byKey);
      TypeModel? requestScope = ScopeOf(requestType, byKey) ?? entry.Scope;
      ReportScopeMismatch(handlerType, handlerScope, requestType, requestScope, diagnostics);
      TypeModel? scopeType = handlerScope ?? requestScope;
      if (!PipelineScopeAllowed(scopeType, reported, generatorDiagnostics, referenced.HostAssemblyName))
      {
        continue;
      }

      ImmutableArray<TypeModel> closed = CloseBehaviors(
          accepted,
          requestType,
          responseType,
          scopeType,
          woven);
      requestBindings.Add(new EmissionRequest(
          requestType,
          responseType,
          handlerType,
          entry.IsVoid,
          closed,
          scopeType));
    }

    foreach (OrderedBehavior behavior in accepted)
    {
      if (woven.Contains(behavior.SourceIndex))
      {
        continue;
      }

      string scopeName = behavior.Behavior.Scope?.ErrorDisplay ?? "unscoped";
      generatorDiagnostics.Add(Info(
          DiagnosticDescriptors.BehaviorAppliesToNoRequest,
          behavior.Behavior.Location,
          behavior.Behavior.Definition.ErrorDisplay,
          scopeName));
    }

    List<NotificationGroup> groups = new();
    foreach (NotificationGroup registered in notifications.Values)
    {
      TypeModel notification = registered.Notification;
      TypeModel? notificationScope = registered.Scope;
      SortByDisplay(registered.Handlers);
      foreach (TypeModel handler in registered.Handlers)
      {
        TypeModel? handlerScope = ScopeOf(handler, byKey);
        ReportScopeMismatch(handler, handlerScope, notification, notificationScope, diagnostics);
        TypeModel? scopeType = handlerScope ?? notificationScope;
        if (!PipelineScopeAllowed(scopeType, reported, generatorDiagnostics, referenced.HostAssemblyName))
        {
          continue;
        }

        NotificationGroup? bucket = null;
        foreach (NotificationGroup candidate in groups)
        {
          if (candidate.Notification.Key == notification.Key && TypeModels.Same(candidate.Scope, scopeType))
          {
            bucket = candidate;
            break;
          }
        }

        if (bucket is null)
        {
          bucket = new NotificationGroup(notification, scopeType);
          groups.Add(bucket);
        }

        bucket.Handlers.Add(handler);
      }
    }

    groups.Sort((left, right) =>
    {
      int name = string.CompareOrdinal(left.Notification.Display, right.Notification.Display);
      if (name != 0)
      {
        return name;
      }

      return string.CompareOrdinal(left.Scope?.Display ?? string.Empty, right.Scope?.Display ?? string.Empty);
    });

    List<EmissionNotification> notificationBindings = new();
    foreach (NotificationGroup group in groups)
    {
      notificationBindings.Add(new EmissionNotification(
          group.Notification,
          group.Handlers.ToImmutableArray(),
          group.Scope));
    }

    List<string> memberNames = new();
    memberNames.AddRange(members);
    memberNames.Sort(StringComparer.Ordinal);
    EmissionGraph graph = new(
        requestBindings.ToImmutableArray(),
        notificationBindings.ToImmutableArray(),
        options.GeneratedNamespace,
        memberNames.ToImmutableArray());

    cancellationToken.ThrowIfCancellationRequested();
    List<GeneratedSource> sources = new();
    MediatorEmitter.Emit(sources, graph);
    ManifestEmitter.Emit(sources, graph);
    diagnostics.AddRange(generatorDiagnostics);
    return new MediatorModel(
        new EquatableArray<GeneratedSource>(sources.ToImmutableArray()),
        new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutableArray()));
  }

}
