#region Purpose
// Emit direct calls to closed constructors. Probe registration availability without constructing losing overloads.
#endregion

namespace TimeWarp.Mediator.Generators;

internal static partial class MediatorEmitter
{
  private const string Di = "global::Microsoft.Extensions.DependencyInjection.";
  private const string Register = "        " + Di + "ServiceCollectionServiceExtensions.Add";
  private const string Required = Di + "ServiceProviderServiceExtensions.GetRequiredService";

  private static void EmitDispatcherFactory(StringBuilder builder, string lifetime, string type)
  {
    builder.Append(Register).Append(lifetime).Append("<global::").Append(type)
        .Append(">(services, static sp => new global::").Append(type).AppendLine("(sp));");
  }

  private static void EmitServiceFactory(StringBuilder builder, TypeModel service)
  {
    builder.Append(Register).Append("Scoped<").Append(Fq(service)).Append(">(services");
    EquatableArray<ActivationConstructor> choices = service.Constructors;
    if (choices.Length == 0)
    {
      // A peer generator can supply the handler later. Keep DI activation for unknown or unsupported shapes.
      builder.AppendLine(");");
      return;
    }

    builder.Append(", static sp => ");
    if (choices.Length == 1)
    {
      builder.Append(Construct(service, choices[0])).AppendLine(");");
      return;
    }

    builder.AppendLine();
    builder.AppendLine("        {");
    builder.AppendLine("            int selected = -1;");
    for (int i = 0; i < choices.Length; i++)
    {
      ActivationConstructor choice = choices[i];
      string[] probes = choice.Parameters.Where(p => p.Fallback is null)
          .Select(p => Probe(Close(service, p.Type), p.Key)).ToArray();
      builder.Append("            if (").Append(probes.Length == 0 ? "true" : string.Join(" && ", probes)).AppendLine(")");
      builder.AppendLine("            {");
      // DI rejects a second satisfiable constructor if it introduces a new parameter type.
      List<int> conflicts = new();
      for (int j = 0; j < i; j++)
      {
        if (choice.Parameters.Any(p => !choices[j].Parameters.Any(q => Close(service, q.Type) == Close(service, p.Type))))
        {
          conflicts.Add(j);
        }
      }

      if (conflicts.Count != 0)
      {
        builder.Append("                if (selected is ").Append(string.Join(" or ", conflicts)).AppendLine(")");
        builder.AppendLine("                {");
        builder.Append("                    throw new global::System.InvalidOperationException(\"Ambiguous constructors for ").Append(Fq(service)).AppendLine(".\");");
        builder.AppendLine("                }");
      }

      builder.Append("                if (selected < 0) selected = ").Append(i).AppendLine(";");
      builder.AppendLine("            }");
    }

    builder.AppendLine("            return selected switch");
    builder.AppendLine("            {");
    for (int i = 0; i < choices.Length; i++)
    {
      builder.Append("                ").Append(i).Append(" => ").Append(Construct(service, choices[i])).AppendLine(",");
    }

    builder.Append("                _ => throw new global::System.InvalidOperationException(\"No resolvable constructor for ").Append(Fq(service)).AppendLine(".\")");
    builder.AppendLine("            };");
    builder.AppendLine("        });");
  }

  private static string Probe(string type, string? key) =>
      key is null
          ? $"{Required}<{Di}IServiceProviderIsService>(sp).IsService(typeof({type}))"
          : $"{Required}<{Di}IServiceProviderIsKeyedService>(sp).IsKeyedService(typeof({type}), {key})";

  private static string Close(TypeModel service, string template)
  {
    for (int i = 0; i < service.TypeArguments.Length; i++)
    {
      template = template.Replace("{" + i + "}", Fq(service.TypeArguments[i]), StringComparison.Ordinal);
    }

    return template;
  }

  private static string Construct(TypeModel service, ActivationConstructor constructor)
  {
    IEnumerable<string> arguments = constructor.Parameters.Select(parameter =>
    {
      string type = Close(service, parameter.Type);
      if (parameter.Fallback is null)
      {
        return parameter.Key is null
            ? $"{Required}<{type}>(sp)"
            : $"{Di}ServiceProviderKeyedServiceExtensions.GetRequiredKeyedService<{type}>(sp, {parameter.Key})";
      }

      string lookup = parameter.Key is null
          ? $"sp.GetService(typeof({type}))"
          : $"(({Di}IKeyedServiceProvider)sp).GetKeyedService(typeof({type}), {parameter.Key})";
      return $"({type})({lookup} ?? ({type}){parameter.Fallback})!";
    });
    return $"new {Fq(service)}({string.Join(", ", arguments)})";
  }
}
