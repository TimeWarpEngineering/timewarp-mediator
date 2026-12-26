#region Purpose
// Compare attribute and request symbols for declared handlers and request patterns.
#endregion

#region Design
// The interface's IRequest<T> argument is the response. IRequest alone is void.
#endregion

namespace TimeWarp.Mediator.Analyzers;

internal static class RequestSymbols
{
  internal const string Request0 = "TimeWarp.Mediator.IRequest";
  internal const string Request1 = "TimeWarp.Mediator.IRequest`1";

  internal static bool DerivesFrom(INamedTypeSymbol? attributeClass, INamedTypeSymbol baseType)
  {
    for (INamedTypeSymbol? current = attributeClass; current is not null; current = current.BaseType)
    {
      if (SymbolEqualityComparer.Default.Equals(current, baseType))
      {
        return true;
      }
    }

    return false;
  }

  internal static bool TryGetArgument(AttributeData attribute, string parameterName, out TypedConstant argument)
  {
    argument = default;
    if (attribute.AttributeConstructor is not IMethodSymbol constructor)
    {
      return false;
    }

    int count = Math.Min(constructor.Parameters.Length, attribute.ConstructorArguments.Length);
    for (int index = 0; index < count; index++)
    {
      if (string.Equals(constructor.Parameters[index].Name, parameterName, StringComparison.Ordinal))
      {
        argument = attribute.ConstructorArguments[index];
        return true;
      }
    }

    return false;
  }

  // Patterns can name IRequest itself. Prefer a typed response over a void binding.
  internal static bool TryGetResponse(
      INamedTypeSymbol type,
      INamedTypeSymbol? request0,
      INamedTypeSymbol? request1,
      out ITypeSymbol? response)
  {
    response = null;
    bool isVoid = false;
    ImmutableArray<INamedTypeSymbol> interfaces = type.AllInterfaces;
    if (type.TypeKind == TypeKind.Interface)
    {
      interfaces = interfaces.Insert(0, type);
    }

    foreach (INamedTypeSymbol iface in interfaces)
    {
      if (iface.TypeArguments.Length == 1 && SymbolEqualityComparer.Default.Equals(iface.OriginalDefinition, request1))
      {
        response = iface.TypeArguments[0];
        return true;
      }

      isVoid |= SymbolEqualityComparer.Default.Equals(iface, request0);
    }

    return isVoid;
  }

  internal static bool IsRequestHandler(
      INamedTypeSymbol handler,
      INamedTypeSymbol request,
      ITypeSymbol? response,
      INamedTypeSymbol? handler1,
      INamedTypeSymbol? handler2,
      out string expectedInterface)
  {
    string requestName = request.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat);
    expectedInterface = response is null
        ? "IRequestHandler<" + requestName + ">"
        : "IRequestHandler<" + requestName + ", " + response.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat) + ">";

    foreach (INamedTypeSymbol iface in handler.AllInterfaces)
    {
      if (response is not null
          && handler2 is not null
          && SymbolEqualityComparer.Default.Equals(iface.OriginalDefinition, handler2)
          && iface.TypeArguments.Length == 2
          && SymbolEqualityComparer.Default.Equals(iface.TypeArguments[0], request)
          && SymbolEqualityComparer.Default.Equals(iface.TypeArguments[1], response))
      {
        return true;
      }

      if (response is null
          && handler1 is not null
          && SymbolEqualityComparer.Default.Equals(iface.OriginalDefinition, handler1)
          && iface.TypeArguments.Length == 1
          && SymbolEqualityComparer.Default.Equals(iface.TypeArguments[0], request))
      {
        return true;
      }
    }

    return false;
  }
}
