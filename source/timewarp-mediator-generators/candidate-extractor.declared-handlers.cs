#region Purpose
// Reads GeneratedHandlerAttribute facts off a concrete request.
#endregion

#region Design
// The name is a constant relative to the request. A missing type is still a fact; the analyzer reports it after every generator has run.
#endregion

namespace TimeWarp.Mediator.Generators;

internal static partial class CandidateExtractor
{
  private static void ReadDeclaredHandlers(
      INamedTypeSymbol type,
      Compilation compilation,
      out EquatableArray<DeclaredHandlerFact> handlers,
      out EquatableArray<DeclaredHandlerFailure> failures)
  {
    List<DeclaredHandlerFact> found = new();
    List<DeclaredHandlerFailure> broken = new();
    INamedTypeSymbol? attributeType = compilation.GetTypeByMetadataName(HandlerTypeNameReader.MetadataName);
    if (attributeType is null || !ReadRequestShape(type, compilation, out TypeModel response, out bool isVoid))
    {
      handlers = EquatableArray<DeclaredHandlerFact>.Empty;
      failures = EquatableArray<DeclaredHandlerFailure>.Empty;
      return;
    }

    foreach (AttributeData attribute in type.GetAttributes())
    {
      if (!RequestSymbols.DerivesFrom(attribute.AttributeClass, attributeType))
      {
        continue;
      }

      LocationInfo? location = null;
      if (attribute.ApplicationSyntaxReference is not null)
      {
        location = LocationInfo.From(attribute.ApplicationSyntaxReference.GetSyntax().GetLocation());
      }

      if (!HandlerTypeNameReader.TryRead(attribute, out string relative, out HandlerNameFailure failure))
      {
        broken.Add(new DeclaredHandlerFailure(failure.Problem, failure.Detail, location));
        continue;
      }

      if (!HandlerTypeNameReader.TryResolve(compilation, type, relative, out INamedTypeSymbol? symbol, out string displayName))
      {
        broken.Add(new DeclaredHandlerFailure(DeclaredHandlerNameProblem.NotATypeName, relative, location));
        continue;
      }

      string assemblyName = type.ContainingAssembly?.Name ?? string.Empty;
      TypeModel handler = symbol is null
          ? TypeModels.Declare(displayName, assemblyName, location)
          : ActivationConstructor.Service(symbol, compilation);
      found.Add(new DeclaredHandlerFact(handler, response, isVoid));
    }

    handlers = new EquatableArray<DeclaredHandlerFact>(found.ToImmutableArray());
    failures = new EquatableArray<DeclaredHandlerFailure>(broken.ToImmutableArray());
  }

  private static bool ReadRequestShape(
      INamedTypeSymbol type,
      Compilation compilation,
      out TypeModel response,
      out bool isVoid)
  {
    bool isRequest = RequestSymbols.TryGetResponse(
        type,
        compilation.GetTypeByMetadataName(RequestSymbols.Request0),
        compilation.GetTypeByMetadataName(RequestSymbols.Request1),
        out ITypeSymbol? result);
    isVoid = isRequest && result is null;
    response = TypeModels.Create(result ?? compilation.GetTypeByMetadataName(UnitTypeName) ?? type, compilation);
    return isRequest;
  }
}
