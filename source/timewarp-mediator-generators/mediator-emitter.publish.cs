#region Purpose
// Emits Publish and per-request dispatch. The handler chain is mediator-emitter.chain.cs.
#endregion

#region Design
// Publish delivers to every bound notification the value is assignable to, most-derived first.
// A synchronous throw during handler resolution or invocation faults the returned ValueTask.
// One bound notification forwards the handler ValueTask. Several bound notifications observe
// completed handlers inline and resume after an incomplete handler only if it succeeds.
// Notification handlers join HandlerCache only when that dispatcher already has one for requests.
// A cached slot calls GetRequiredService once, so a transient registration is one instance per
// scope, and a type that handles a request and a notification has one slot.
// Publisher_{Scope} has no requests. A Mediator whose requests all have behaviors has no cache.
// Both resolve notification handlers on each publish.
// Chain steps are emitted by mediator-emitter.chain.cs.
#endregion

namespace TimeWarp.Mediator.Generators;

internal static partial class MediatorEmitter
{
  private static void EmitPublish(
      StringBuilder builder,
      MemberNames names,
      List<EmissionNotification> notifications,
      Dictionary<TypeModel, string>? handlerProperties)
  {
    builder.AppendLine("    public global::System.Threading.Tasks.ValueTask Publish<TNotification>(TNotification notification, global::System.Threading.CancellationToken cancellationToken = default)");
    builder.AppendLine("        where TNotification : global::TimeWarp.Mediator.INotification");
    builder.AppendLine("    {");
    builder.AppendLine("        if (notification is null)");
    builder.AppendLine("        {");
    builder.AppendLine("            throw new global::System.ArgumentNullException(nameof(notification));");
    builder.AppendLine("        }");
    builder.AppendLine();
    if (notifications.Count == 0)
    {
      builder.AppendLine("        return default;");
    }
    else if (notifications.Count == 1)
    {
      EmitSingleNotificationPublish(builder, names, notifications[0]);
    }
    else
    {
      builder.AppendLine("        return PublishTyped(notification, cancellationToken);");
    }

    builder.AppendLine("    }");
    builder.AppendLine();
    builder.AppendLine("    public global::System.Threading.Tasks.ValueTask Publish(object notification, global::System.Threading.CancellationToken cancellationToken = default)");
    builder.AppendLine("    {");
    builder.AppendLine("        if (notification is null)");
    builder.AppendLine("        {");
    builder.AppendLine("            throw new global::System.ArgumentNullException(nameof(notification));");
    builder.AppendLine("        }");
    builder.AppendLine();
    if (notifications.Count == 0)
    {
      builder.AppendLine("        return default;");
      builder.AppendLine("    }");
      builder.AppendLine();
      return;
    }

    if (notifications.Count == 1)
    {
      EmitSingleNotificationPublish(builder, names, notifications[0]);
      builder.AppendLine("    }");
    }
    else
    {
      builder.AppendLine("        return PublishCore(notification, cancellationToken);");
      builder.AppendLine("    }");
      builder.AppendLine();
      EmitPublishCore(builder, names, notifications, typed: false);
    }

    if (notifications.Count > 1)
    {
      EmitPublishCore(builder, names, notifications, typed: true);
    }

    foreach (EmissionNotification notification in notifications)
    {
      EmitPublishOwn(builder, names, notification, handlerProperties);
    }
  }

  private static void EmitSingleNotificationPublish(StringBuilder builder, MemberNames names, EmissionNotification only)
  {
    builder.Append("        if (notification is ").Append(Fq(only.NotificationType)).AppendLine(" n0)");
    builder.AppendLine("        {");
    builder.AppendLine("            try");
    builder.AppendLine("            {");
    builder.Append("                return Publish_").Append(names.For(only.NotificationType)).AppendLine("(n0, cancellationToken);");
    builder.AppendLine("            }");
    builder.AppendLine("            catch (global::System.Exception exception)");
    builder.AppendLine("            {");
    builder.AppendLine("                return global::System.Threading.Tasks.ValueTask.FromException(exception);");
    builder.AppendLine("            }");
    builder.AppendLine("        }");
    builder.AppendLine();
    builder.AppendLine("        return default;");
  }

  // Separate ifs, most-derived first. An unbound derived value matches every bound supertype.
  // Completed handlers are observed inline. Anything else continues in the async rest method so a
  // fault stays on the returned ValueTask and later handlers do not run.
  private static void EmitPublishCore(StringBuilder builder, MemberNames names, List<EmissionNotification> notifications, bool typed)
  {
    List<TypeModel> notificationTypes = new();
    foreach (EmissionNotification notification in notifications)
    {
      notificationTypes.Add(notification.NotificationType);
    }

    List<TypeModel> ordered = TypeOrder.MostDerivedFirst(notificationTypes);
    string rest = typed ? "PublishTypedRest" : "PublishCoreRest";
    if (typed)
    {
      builder.AppendLine("    private global::System.Threading.Tasks.ValueTask PublishTyped<TNotification>(TNotification notification, global::System.Threading.CancellationToken cancellationToken)");
      builder.AppendLine("        where TNotification : global::TimeWarp.Mediator.INotification");
    }
    else
    {
      builder.AppendLine("    private global::System.Threading.Tasks.ValueTask PublishCore(object notification, global::System.Threading.CancellationToken cancellationToken)");
    }

    builder.AppendLine("    {");
    EmitPublishFastTests(builder, names, ordered, rest);
    builder.AppendLine("        return default;");
    builder.AppendLine("    }");
    builder.AppendLine();
    EmitPublishRest(builder, names, ordered, typed, rest);
  }

  private static void EmitPublishFastTests(StringBuilder builder, MemberNames names, List<TypeModel> ordered, string rest)
  {
    int caseIndex = 0;
    foreach (TypeModel notificationType in ordered)
    {
      string local = "n" + caseIndex;
      builder.Append("        if (notification is ").Append(Fq(notificationType)).Append(' ').Append(local).AppendLine(")");
      builder.AppendLine("        {");
      builder.AppendLine("            global::System.Threading.Tasks.ValueTask pending;");
      builder.AppendLine("            try");
      builder.AppendLine("            {");
      builder.Append("                pending = Publish_").Append(names.For(notificationType));
      builder.Append('(').Append(local).AppendLine(", cancellationToken);");
      builder.AppendLine("            }");
      builder.AppendLine("            catch (global::System.Exception exception)");
      builder.AppendLine("            {");
      builder.AppendLine("                return global::System.Threading.Tasks.ValueTask.FromException(exception);");
      builder.AppendLine("            }");
      builder.AppendLine();
      builder.AppendLine("            if (!pending.IsCompletedSuccessfully)");
      builder.AppendLine("            {");
      builder.Append("                return ").Append(rest).Append("(pending, notification, cancellationToken, ").Append(caseIndex + 1).AppendLine(");");
      builder.AppendLine("            }");
      builder.AppendLine();
      builder.AppendLine("            pending.GetAwaiter().GetResult();");
      builder.AppendLine("        }");
      caseIndex++;
    }
  }

  private static void EmitPublishRest(StringBuilder builder, MemberNames names, List<TypeModel> ordered, bool typed, string rest)
  {
    builder.Append("    private async global::System.Threading.Tasks.ValueTask ").Append(rest);
    if (typed)
    {
      builder.Append("<TNotification>");
    }

    builder.Append("(global::System.Threading.Tasks.ValueTask pending, ");
    if (typed)
    {
      builder.AppendLine("TNotification notification, global::System.Threading.CancellationToken cancellationToken, int start)");
      builder.AppendLine("        where TNotification : global::TimeWarp.Mediator.INotification");
    }
    else
    {
      builder.AppendLine("object notification, global::System.Threading.CancellationToken cancellationToken, int start)");
    }

    builder.AppendLine("    {");
    builder.AppendLine("        await pending.ConfigureAwait(false);");
    for (int caseIndex = 1; caseIndex < ordered.Count; caseIndex++)
    {
      TypeModel notificationType = ordered[caseIndex];
      string local = "n" + caseIndex;
      builder.Append("        if (start <= ").Append(caseIndex).AppendLine(")");
      builder.AppendLine("        {");
      builder.Append("            if (notification is ").Append(Fq(notificationType)).Append(' ').Append(local).AppendLine(")");
      builder.AppendLine("            {");
      builder.Append("                await Publish_").Append(names.For(notificationType));
      builder.Append('(').Append(local).AppendLine(", cancellationToken).ConfigureAwait(false);");
      builder.AppendLine("            }");
      builder.AppendLine("        }");
    }

    builder.AppendLine("    }");
    builder.AppendLine();
  }

  private static void EmitPublishOwn(
      StringBuilder builder,
      MemberNames names,
      EmissionNotification notification,
      Dictionary<TypeModel, string>? handlerProperties)
  {
    string typeName = Fq(notification.NotificationType);
    string method = "Publish_" + names.For(notification.NotificationType);
    bool single = notification.HandlerTypes.Length == 1;
    builder.Append("    private ");
    if (!single)
    {
      builder.Append("async ");
    }

    builder.Append("global::System.Threading.Tasks.ValueTask ").Append(method).Append('(');
    builder.Append(typeName).AppendLine(" notification, global::System.Threading.CancellationToken cancellationToken)");
    builder.AppendLine("    {");
    int index = 0;
    foreach (TypeModel handler in notification.HandlerTypes)
    {
      string handlerType = Fq(handler);
      string variable = "handler" + index;
      builder.Append("        ").Append(handlerType).Append(' ').Append(variable).Append(" = ");
      if (handlerProperties is not null)
      {
        builder.Append("LiveCache().").Append(handlerProperties[handler]).AppendLine(";");
      }
      else
      {
        builder.Append("global::Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<");
        builder.Append(handlerType).AppendLine(">(ServiceProvider);");
      }

      if (single)
      {
        builder.Append("        return ").Append(variable).AppendLine(".Handle(notification, cancellationToken);");
      }
      else
      {
        builder.Append("        await ").Append(variable).AppendLine(".Handle(notification, cancellationToken).ConfigureAwait(false);");
      }

      index++;
    }

    builder.AppendLine("    }");
    builder.AppendLine();
  }

  private static void EmitDispatchMethods(StringBuilder builder, MemberNames names, List<EmissionRequest> requests)
  {
    foreach (EmissionRequest request in requests)
    {
      string requestType = Fq(request.RequestType);
      string responseType = Fq(request.ResponseType);
      string dispatch = "Dispatch_" + names.For(request.RequestType);
      bool chain = request.ClosedBehaviors.Length > 0;
      builder.Append("    public static global::System.Threading.Tasks.ValueTask<").Append(responseType).Append("> ").Append(dispatch).Append('(');
      builder.Append("global::System.IServiceProvider scope, ");
      builder.Append(requestType).AppendLine(" request, global::System.Threading.CancellationToken cancellationToken)");
      builder.AppendLine("    {");
      builder.AppendLine("        if (scope is null)");
      builder.AppendLine("        {");
      builder.AppendLine("            throw new global::System.ArgumentNullException(nameof(scope));");
      builder.AppendLine("        }");
      builder.AppendLine();

      EmitRequestNullGuard(builder, request.RequestType);
      if (chain)
      {
        builder.Append("        return global::Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<");
        builder.Append(ChainClassName(names, request)).AppendLine(">(scope).Invoke(request, cancellationToken);");
        builder.AppendLine("    }");
        builder.AppendLine();
        EmitChain(builder, names, request);
      }
      else
      {
        EmitHandlerResolve(builder, request.HandlerType, "handler", "scope");
        if (request.IsUnitResponse)
        {
          builder.AppendLine("        return AdaptUnit(handler.Handle(request, cancellationToken));");
        }
        else
        {
          builder.AppendLine("        return handler.Handle(request, cancellationToken);");
        }

        builder.AppendLine("    }");
        builder.AppendLine();
      }
    }
  }

  private static void EmitHandlerResolve(
      StringBuilder builder,
      TypeModel handler,
      string variable,
      string scopeExpression)
  {
    string handlerType = Fq(handler);
    builder.Append("        ").Append(handlerType).Append(' ').Append(variable).Append(" = ");
    builder.Append("global::Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<");
    builder.Append(handlerType).Append(">(").Append(scopeExpression).AppendLine(");");
  }

  private static void EmitUnitAdapters(StringBuilder builder)
  {
    builder.AppendLine();
    builder.AppendLine("    private static global::System.Threading.Tasks.ValueTask<global::TimeWarp.Mediator.Unit> AdaptUnit(global::System.Threading.Tasks.ValueTask pending)");
    builder.AppendLine("    {");
    builder.AppendLine("        if (pending.IsCompletedSuccessfully)");
    builder.AppendLine("        {");
    builder.AppendLine("            pending.GetAwaiter().GetResult();");
    builder.AppendLine("            return new global::System.Threading.Tasks.ValueTask<global::TimeWarp.Mediator.Unit>(global::TimeWarp.Mediator.Unit.Value);");
    builder.AppendLine("        }");
    builder.AppendLine();
    builder.AppendLine("        return AwaitUnit(pending);");
    builder.AppendLine("    }");
    builder.AppendLine();
    builder.AppendLine("    private static async global::System.Threading.Tasks.ValueTask<global::TimeWarp.Mediator.Unit> AwaitUnit(global::System.Threading.Tasks.ValueTask pending)");
    builder.AppendLine("    {");
    builder.AppendLine("        await pending.ConfigureAwait(false);");
    builder.AppendLine("        return global::TimeWarp.Mediator.Unit.Value;");
    builder.AppendLine("    }");
    builder.AppendLine();
    builder.AppendLine("    private static global::System.Threading.Tasks.ValueTask AsVoid<T>(global::System.Threading.Tasks.ValueTask<T> pending)");
    builder.AppendLine("    {");
    builder.AppendLine("        if (pending.IsCompletedSuccessfully)");
    builder.AppendLine("        {");
    builder.AppendLine("            pending.GetAwaiter().GetResult();");
    builder.AppendLine("            return default;");
    builder.AppendLine("        }");
    builder.AppendLine();
    builder.AppendLine("        return AwaitVoid(pending);");
    builder.AppendLine("    }");
    builder.AppendLine();
    builder.AppendLine("    private static async global::System.Threading.Tasks.ValueTask AwaitVoid<T>(global::System.Threading.Tasks.ValueTask<T> pending)");
    builder.AppendLine("    {");
    builder.AppendLine("        await pending.ConfigureAwait(false);");
    builder.AppendLine("    }");
  }

  private static bool HasUnitRequest(List<EmissionRequest> requests)
  {
    foreach (EmissionRequest request in requests)
    {
      if (request.IsUnitResponse)
      {
        return true;
      }
    }

    return false;
  }

  private static bool HasResponseRequest(List<EmissionRequest> requests)
  {
    foreach (EmissionRequest request in requests)
    {
      if (!request.IsUnitResponse)
      {
        return true;
      }
    }

    return false;
  }

  private static bool HasUnchainedRequest(List<EmissionRequest> requests)
  {
    foreach (EmissionRequest request in requests)
    {
      if (request.ClosedBehaviors.Length == 0)
      {
        return true;
      }
    }

    return false;
  }
}
