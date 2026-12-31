#region Purpose
// Snapshot public constructor choices while source and referenced symbols are available.
#endregion

namespace TimeWarp.Mediator.Generators;

internal sealed record ActivationConstructor(EquatableArray<ActivationParameter> Parameters)
{
  private const string Di = "Microsoft.Extensions.DependencyInjection.";

  internal static TypeModel Service(INamedTypeSymbol type, Compilation compilation) =>
      TypeModels.Create(type, compilation) with { Constructors = Read(type, compilation) };

  internal static EquatableArray<ActivationConstructor> Read(INamedTypeSymbol type, Compilation compilation)
  {
    IMethodSymbol[] constructors = type.InstanceConstructors
        .Where(c => c.DeclaredAccessibility == Accessibility.Public)
        .OrderByDescending(c => c.Parameters.Length).ToArray();
    IMethodSymbol[] marked = constructors.Where(c => c.GetAttributes().Any(a =>
        a.AttributeClass?.ToDisplayString() == Di + "ActivatorUtilitiesConstructorAttribute")).ToArray();
    if (marked.Length > 1)
    {
      return default;
    }

    bool required = HasRequiredMembers(type);
    List<ActivationConstructor> choices = new();
    foreach (IMethodSymbol constructor in marked.Length == 1 ? marked : constructors)
    {
      if (required && !constructor.GetAttributes().Any(a =>
          a.AttributeClass?.ToDisplayString() == "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute"))
      {
        return default;
      }

      List<ActivationParameter> parameters = new();
      foreach (IParameterSymbol parameter in constructor.Parameters)
      {
        if (parameter.RefKind != RefKind.None || parameter.Type.IsRefLikeType
            || parameter.Type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer or TypeKind.Error
            || !CanName(parameter.Type, compilation))
        {
          return default;
        }

        AttributeData? keyed = parameter.GetAttributes().FirstOrDefault(a =>
            a.AttributeClass?.ToDisplayString() == Di + "FromKeyedServicesAttribute");
        string? key = null;
        if (keyed is not null)
        {
          if (keyed.ConstructorArguments.Length != 1)
          {
            return default;
          }

          TypedConstant argument = keyed.ConstructorArguments[0];
          key = argument.Value is ITypeSymbol symbol
              ? "typeof(" + symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) + ")"
              : Literal(argument.Value, argument.Type);
        }

        string? fallback = parameter.HasExplicitDefaultValue
            ? Literal(parameter.ExplicitDefaultValue, parameter.Type)
            : parameter.NullableAnnotation == NullableAnnotation.Annotated ? "default!" : null;
        parameters.Add(new ActivationParameter(TypeTemplate(parameter.Type), key, fallback));
      }

      choices.Add(new ActivationConstructor(new EquatableArray<ActivationParameter>(parameters.ToImmutableArray())));
    }

    return new(choices.ToImmutableArray());
  }

  private static bool CanName(ITypeSymbol type, Compilation compilation)
  {
    if (type is IArrayTypeSymbol array)
    {
      return CanName(array.ElementType, compilation);
    }

    if (type is not INamedTypeSymbol named)
    {
      return type is ITypeParameterSymbol;
    }

    MetadataReference? reference = compilation.GetMetadataReference(named.ContainingAssembly);
    return (reference is null || reference.Properties.Aliases.IsDefaultOrEmpty || reference.Properties.Aliases.Contains("global"))
        && compilation.IsSymbolAccessibleWithin(named, compilation.Assembly)
        && named.TypeArguments.All(argument => CanName(argument, compilation));
  }

  private static bool HasRequiredMembers(INamedTypeSymbol type)
  {
    for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
    {
      if (current.GetMembers().Any(member => member is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true }))
      {
        return true;
      }
    }

    return false;
  }

  // Replace only type-parameter symbols, including inside nested generic dependencies.
  private static string TypeTemplate(ITypeSymbol type)
  {
    StringBuilder template = new();
    foreach (SymbolDisplayPart part in type.ToDisplayParts(SymbolDisplayFormat.FullyQualifiedFormat))
    {
      template.Append(part.Symbol is ITypeParameterSymbol parameter ? "{" + parameter.Ordinal + "}" : part.ToString());
    }

    return template.ToString();
  }

  private static string Literal(object? value, ITypeSymbol? type)
  {
    if (value is null)
    {
      return "default!";
    }

    string literal = value switch
    {
      decimal number => number.ToString(System.Globalization.CultureInfo.InvariantCulture) + "M",
      float number when !float.IsFinite(number) => "float." + SpecialFloat(number),
      double number when !double.IsFinite(number) => "double." + SpecialFloat(number),
      _ => SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false) ?? "default!"
    };
    return type is null ? literal : "(" + TypeTemplate(type) + ")(" + literal + ")";
  }

  private static string SpecialFloat(double value) =>
      double.IsNaN(value) ? "NaN" : value > 0 ? "PositiveInfinity" : "NegativeInfinity";
}

internal sealed record ActivationParameter(string Type, string? Key, string? Fallback);
