#region Purpose
// Resolve pipeline markers for both analyzer and generator discovery.
#endregion

namespace TimeWarp.Mediator.Analyzers;

internal static class PipelineScope
{
  internal static INamedTypeSymbol? ResolveScope(INamedTypeSymbol type)
  {
    for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
    {
      INamedTypeSymbol? typeScope = GetScopeFromAttributes(current.GetAttributes());
      if (typeScope is not null)
      {
        return typeScope;
      }
    }

    return type.ContainingAssembly is null
        ? null
        : GetScopeFromAttributes(type.ContainingAssembly.GetAttributes());
  }

  internal static INamedTypeSymbol? GetScopeFromAttributes(System.Collections.Immutable.ImmutableArray<AttributeData> attributes)
  {
    foreach (AttributeData attribute in attributes)
    {
      if (attribute.AttributeClass?.ToDisplayString() != Membership.ScopeAttributeMetadataName)
      {
        continue;
      }

      if (attribute.ConstructorArguments.Length > 0
          && attribute.ConstructorArguments[0].Value is INamedTypeSymbol scopeType)
      {
        return scopeType;
      }
    }

    return null;
  }
}
