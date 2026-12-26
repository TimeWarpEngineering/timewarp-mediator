#region Purpose
// Request bindings, notification scopes and diagnostics used by the analyzer.
#endregion

namespace TimeWarp.Mediator.Analyzers;

public sealed class MessageGraph
{
  public MessageGraph(
      ImmutableArray<RequestBinding> requests,
      ImmutableArray<NotificationBinding> notificationScopes,
      ImmutableArray<Diagnostic> diagnostics,
      Membership membership,
      ImmutableArray<Diagnostic> declaredHandlerDiagnostics)
  {
    Requests = requests;
    NotificationScopes = notificationScopes;
    Diagnostics = diagnostics;
    Membership = membership;
    DeclaredHandlerDiagnostics = declaredHandlerDiagnostics;
  }

  public ImmutableArray<RequestBinding> Requests { get; }

  public ImmutableArray<NotificationBinding> NotificationScopes { get; }

  /// <summary>
  /// TWM001–TWM003: reported by the generator in a generator host, by the analyzer everywhere else.
  /// </summary>
  public ImmutableArray<Diagnostic> Diagnostics { get; }

  public Membership Membership { get; }

  /// <summary>
  /// TWM012. Reported by the analyzer after every generator has run, including in a generator host.
  /// </summary>
  public ImmutableArray<Diagnostic> DeclaredHandlerDiagnostics { get; }
}

public sealed class RequestBinding
{
  public RequestBinding(
      INamedTypeSymbol requestType,
      INamedTypeSymbol? scopeType)
  {
    RequestType = requestType;
    ScopeType = scopeType;
  }

  public INamedTypeSymbol RequestType { get; }

  /// <summary>
  /// Pipeline marker type, or null for the unscoped default pipeline.
  /// </summary>
  public INamedTypeSymbol? ScopeType { get; }
}

public sealed class NotificationBinding
{
  public NotificationBinding(
      INamedTypeSymbol notificationType,
      INamedTypeSymbol? scopeType)
  {
    NotificationType = notificationType;
    ScopeType = scopeType;
  }

  public INamedTypeSymbol NotificationType { get; }

  /// <summary>
  /// Pipeline marker type, or null for the unscoped default pipeline.
  /// </summary>
  public INamedTypeSymbol? ScopeType { get; }
}
