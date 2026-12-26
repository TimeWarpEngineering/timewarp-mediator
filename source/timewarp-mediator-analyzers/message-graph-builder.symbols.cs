#region Purpose
// Symbol matching, diagnostic locations and accessibility checks for the analyzer.
#endregion

#region Design
// An analyzer cannot report diagnostics in another project's source. Only use symbol
// and attribute locations whose syntax trees belong to this compilation.
#endregion

namespace TimeWarp.Mediator.Analyzers;

public static partial class MessageGraphBuilder
{
  private static bool Implements(INamedTypeSymbol type, INamedTypeSymbol? interfaceType)
  {
    if (interfaceType is null)
    {
      return false;
    }

    foreach (INamedTypeSymbol iface in type.AllInterfaces)
    {
      if (SymbolEqualityComparer.Default.Equals(iface, interfaceType))
      {
        return true;
      }
    }

    return false;
  }

  private static bool ImplementsGeneric(INamedTypeSymbol type, INamedTypeSymbol? unboundInterface)
  {
    if (unboundInterface is null)
    {
      return false;
    }

    INamedTypeSymbol definition = unboundInterface.OriginalDefinition;
    foreach (INamedTypeSymbol iface in type.AllInterfaces)
    {
      if (SymbolEqualityComparer.Default.Equals(iface.OriginalDefinition, definition))
      {
        return true;
      }
    }

    return false;
  }

  private static bool IsDiscoverableType(INamedTypeSymbol type)
  {
    if (type.IsStatic || type.TypeKind is TypeKind.Interface or TypeKind.Delegate or TypeKind.Enum)
    {
      return false;
    }

    return !IsEffectivelyPrivate(type);
  }

  private static bool IsEffectivelyPrivate(INamedTypeSymbol type)
  {
    for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
    {
      if (current.DeclaredAccessibility is Accessibility.Private
          or Accessibility.Protected
          or Accessibility.ProtectedAndInternal)
      {
        return true;
      }
    }

    return false;
  }

  private static Location GetSourceLocation(Compilation compilation, ISymbol symbol)
  {
    foreach (Location location in symbol.Locations)
    {
      if (location.IsInSource && compilation.ContainsSyntaxTree(location.SourceTree!))
      {
        return location;
      }
    }

    return Location.None;
  }

  private static Location GetAttributeLocation(Compilation compilation, AttributeData attribute)
  {
    SyntaxReference? reference = attribute.ApplicationSyntaxReference;
    return reference is not null && compilation.ContainsSyntaxTree(reference.SyntaxTree)
        ? reference.GetSyntax().GetLocation()
        : Location.None;
  }

  private readonly struct RequestHandlerMatch
  {
    public RequestHandlerMatch(INamedTypeSymbol requestType, ITypeSymbol? responseType)
    {
      RequestType = requestType;
      ResponseType = responseType;
    }

    public INamedTypeSymbol RequestType { get; }

    public ITypeSymbol? ResponseType { get; }
  }

  private sealed class AccessGuard
  {
    private readonly Compilation Compilation;

    public AccessGuard(Compilation compilation)
    {
      Compilation = compilation;
    }

    public bool Allows(ITypeSymbol type)
    {
      if (type is IArrayTypeSymbol array)
      {
        return Allows(array.ElementType);
      }

      if (type is INamedTypeSymbol named)
      {
        foreach (ITypeSymbol argument in named.TypeArguments)
        {
          if (!Allows(argument))
          {
            return false;
          }
        }

        type = named.OriginalDefinition;
      }

      return type is ITypeParameterSymbol || Compilation.IsSymbolAccessibleWithin(type, Compilation.Assembly);
    }
  }
}
