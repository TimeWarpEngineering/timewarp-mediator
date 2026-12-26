#region Purpose
// Emits the woven handler chain for a request that closed at least one behavior.
#endregion

#region Design
// Two scopes can send the same request concurrently. A skipped step never constructs its service.
// A chain exists only for a request that closed at least one behavior. A reference-type step
// resolves on first use and reuses that instance only after a later resolve returns the same
// object. A value-type step calls GetRequiredService on every call.
#endregion

namespace TimeWarp.Mediator.Generators;

internal static partial class MediatorEmitter
{
  private static string ChainClassName(MemberNames names, EmissionRequest request)
  {
    return "Chain_" + names.For(request.RequestType);
  }

  private static void EmitChainStepType(StringBuilder builder)
  {
    builder.AppendLine("""
          private struct ChainStep<T> where T : notnull
          {
              internal T? Cached;

              internal static T Resolve(global::System.IServiceProvider scope)
              {
                  return global::Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<T>(scope);
              }

              internal T Resolve(global::System.IServiceProvider scope, out bool reuse)
              {
                  T resolved = Resolve(scope);
                  T? previous = Cached;
                  if (previous is null)
                  {
                      Cached = resolved;
                  }

                  reuse = global::System.Object.ReferenceEquals(previous, resolved);
                  return resolved;
              }
          }
      """);
    builder.AppendLine();
  }

  private static void EmitChain(StringBuilder builder, MemberNames names, EmissionRequest request)
  {
    string requestType = Fq(request.RequestType);
    string responseType = Fq(request.ResponseType);
    string chain = ChainClassName(names, request);
    string delegateType = "global::TimeWarp.Mediator.MessageHandlerDelegate<" + requestType + ", " + responseType + ">";
    int steps = request.ClosedBehaviors.Length + 1;
    builder.Append("    internal sealed class ").AppendLine(chain);
    builder.AppendLine("    {");
    builder.AppendLine("        private readonly global::System.IServiceProvider Scope;");
    for (int step = 0; step < steps; step++)
    {
      TypeModel service = ChainService(request, step);
      if (service.IsReferenceType)
      {
        builder.Append("        private volatile ").Append(delegateType).Append(" Next").Append(step).AppendLine(";");
        builder.Append("        private ChainStep<").Append(Fq(service)).Append("> Service").Append(step).AppendLine(";");
      }
      else
      {
        builder.Append("        private readonly ").Append(delegateType).Append(" Next").Append(step).AppendLine(";");
      }
    }

    builder.AppendLine();
    builder.Append("        public ").Append(chain).AppendLine("(global::System.IServiceProvider scope)");
    builder.AppendLine("        {");
    builder.AppendLine("            if (scope is null)");
    builder.AppendLine("            {");
    builder.AppendLine("                throw new global::System.ArgumentNullException(nameof(scope));");
    builder.AppendLine("            }");
    builder.AppendLine();
    builder.AppendLine("            Scope = scope;");
    for (int step = 0; step < steps; step++)
    {
      builder.Append("            Next").Append(step).Append(" = Step").Append(step).AppendLine(";");
    }

    builder.AppendLine("        }");
    builder.AppendLine();
    builder.Append("        internal global::System.Threading.Tasks.ValueTask<").Append(responseType).Append("> Invoke(");
    builder.Append(requestType).AppendLine(" request, global::System.Threading.CancellationToken cancellationToken)");
    builder.AppendLine("        {");
    builder.AppendLine("            return Next0(request, cancellationToken);");
    builder.AppendLine("        }");
    builder.AppendLine();
    for (int step = 0; step < steps; step++)
    {
      EmitChainStep(builder, request, requestType, responseType, step);
    }

    builder.AppendLine("    }");
    builder.AppendLine();
  }

  private static TypeModel ChainService(EmissionRequest request, int step)
  {
    bool terminal = step == request.ClosedBehaviors.Length;
    return terminal ? request.HandlerType : request.ClosedBehaviors[step];
  }

  private static void EmitChainStep(
      StringBuilder builder,
      EmissionRequest request,
      string requestType,
      string responseType,
      int step)
  {
    bool terminal = step == request.ClosedBehaviors.Length;
    TypeModel service = ChainService(request, step);
    string serviceType = Fq(service);
    builder.Append("        private global::System.Threading.Tasks.ValueTask<").Append(responseType).Append("> Step").Append(step).Append('(');
    builder.Append(requestType).AppendLine(" request, global::System.Threading.CancellationToken cancellationToken)");
    builder.AppendLine("        {");
    if (!service.IsReferenceType)
    {
      string variable = terminal ? "handler" : "behavior";
      builder.Append("            ").Append(serviceType).Append(' ').Append(variable).Append(" = ");
      builder.Append("ChainStep<").Append(serviceType).AppendLine(">.Resolve(Scope);");
      EmitHandleReturn(builder, request, step, terminal, variable);
      builder.AppendLine("        }");
      builder.AppendLine();
      return;
    }

    builder.Append("            ").Append(serviceType).Append(" resolved = Service").Append(step).AppendLine(".Resolve(Scope, out bool reuse);");
    builder.AppendLine("            if (reuse)");
    builder.AppendLine("            {");
    builder.Append("                Next").Append(step).Append(" = Step").Append(step).AppendLine("Cached;");
    builder.AppendLine("            }");
    builder.AppendLine();
    EmitHandleReturn(builder, request, step, terminal, "resolved");
    builder.AppendLine("        }");
    builder.AppendLine();
    builder.Append("        private global::System.Threading.Tasks.ValueTask<").Append(responseType).Append("> Step").Append(step).Append("Cached(");
    builder.Append(requestType).AppendLine(" request, global::System.Threading.CancellationToken cancellationToken)");
    builder.AppendLine("        {");
    EmitHandleReturn(builder, request, step, terminal, "Service" + step + ".Cached!");
    builder.AppendLine("        }");
    builder.AppendLine();
  }

  private static void EmitHandleReturn(
      StringBuilder builder,
      EmissionRequest request,
      int step,
      bool terminal,
      string receiver)
  {
    if (terminal && request.IsUnitResponse)
    {
      builder.Append("            return AdaptUnit(").Append(receiver).AppendLine(".Handle(request, cancellationToken));");
      return;
    }

    if (terminal)
    {
      builder.Append("            return ").Append(receiver).AppendLine(".Handle(request, cancellationToken);");
      return;
    }

    builder.Append("            return ").Append(receiver).Append(".Handle(request, Next").Append(step + 1).AppendLine(", cancellationToken);");
  }
}
