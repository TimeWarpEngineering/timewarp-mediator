#region Purpose
// Reads HandlerTypeName from a GeneratedHandlerAttribute and resolves it against the request.
#endregion

#region Design
// The value is a constant. An attribute declared in another assembly is read from a constructor
// parameter named handlerTypeName, including a default value, because AttributeData carries that
// argument for a reference assembly. A reference assembly's getter body is not the constant, so
// the body is not a contract and is not read. In this compilation a getter that returns a string
// literal is still read from syntax. Any other string constructor parameter is ignored.
// A failure becomes TWM012 rather than a crash or a silent TWM001.
// Dots in the relative name are nested type segments. Metadata names use '+' between those
// segments. Display names use dots, which is what FullyQualifiedFormat prints.
#endregion

namespace TimeWarp.Mediator.Analyzers;

internal enum DeclaredHandlerNameProblem
{
  Unreadable,
  NotATypeName,
}

internal readonly struct HandlerNameFailure
{
  internal HandlerNameFailure(DeclaredHandlerNameProblem problem, string detail)
  {
    Problem = problem;
    Detail = detail;
  }

  internal DeclaredHandlerNameProblem Problem { get; }

  internal string Detail { get; }

  internal static HandlerNameFailure Unreadable(INamedTypeSymbol? attributeClass)
  {
    string owner = attributeClass is null
        ? HandlerTypeNameReader.MetadataName
        : attributeClass.ToDisplayString();
    return new HandlerNameFailure(DeclaredHandlerNameProblem.Unreadable, owner);
  }
}

internal static class HandlerTypeNameReader
{
  internal const string MetadataName = "TimeWarp.Mediator.GeneratedHandlerAttribute";

  internal static bool TryRead(
      AttributeData attribute,
      out string name,
      out HandlerNameFailure failure)
  {
    name = string.Empty;
    INamedTypeSymbol? attributeClass = attribute.AttributeClass;
    failure = HandlerNameFailure.Unreadable(attributeClass);

    if (RequestSymbols.TryGetArgument(attribute, "handlerTypeName", out TypedConstant argument))
    {
      if (argument.Kind != TypedConstantKind.Primitive || argument.Value is not string { Length: > 0 } fromConstructor)
      {
        return false;
      }

      name = fromConstructor;
      return true;
    }

    IMethodSymbol? getter = FindGetter(attributeClass);
    if (getter is null)
    {
      return false;
    }

    string? literal = ReadSyntax(getter);
    if (literal is null || literal.Length == 0)
    {
      return false;
    }

    name = literal;
    return true;
  }

  internal static bool TryResolve(
      Compilation compilation,
      INamedTypeSymbol request,
      string relativeName,
      out INamedTypeSymbol? handler,
      out string displayName)
  {
    handler = null;
    displayName = string.Empty;
    if (string.IsNullOrWhiteSpace(relativeName)
        || relativeName.Contains('+')
        || relativeName.Contains(':')
        || relativeName.Contains(' '))
    {
      return false;
    }

    string[] segments = relativeName.Split('.');
    if (segments.Length == 0)
    {
      return false;
    }

    foreach (string segment in segments)
    {
      if (!SyntaxFacts.IsValidIdentifier(segment))
      {
        return false;
      }
    }

    StringBuilder metadata = new();
    StringBuilder display = new();
    if (request.ContainingNamespace is { IsGlobalNamespace: false } containerNamespace)
    {
      string namespaceName = containerNamespace.ToDisplayString();
      metadata.Append(namespaceName);
      display.Append(namespaceName);
    }

    bool nested = false;
    List<string> containers = new();
    for (INamedTypeSymbol? current = request.ContainingType; current is not null; current = current.ContainingType)
    {
      containers.Add(current.Name);
    }

    containers.Reverse();
    foreach (string container in containers)
    {
      AppendTypeName(metadata, display, container, ref nested);
    }

    foreach (string segment in segments)
    {
      AppendTypeName(metadata, display, segment, ref nested);
    }

    // A host generator can supply a library request's handler. Ignore unrelated references.
    string metadataName = metadata.ToString();
    handler = request.ContainingAssembly.GetTypeByMetadataName(metadataName)
        ?? compilation.Assembly.GetTypeByMetadataName(metadataName);
    displayName = display.ToString();
    return true;
  }

  private static void AppendTypeName(StringBuilder metadata, StringBuilder display, string typeName, ref bool nested)
  {
    if (metadata.Length > 0)
    {
      metadata.Append(nested ? '+' : '.');
      display.Append('.');
    }

    metadata.Append(typeName);
    display.Append(typeName);
    nested = true;
  }

  private static IMethodSymbol? FindGetter(INamedTypeSymbol? attributeClass)
  {
    for (INamedTypeSymbol? current = attributeClass; current is not null; current = current.BaseType)
    {
      foreach (ISymbol member in current.GetMembers("HandlerTypeName"))
      {
        if (member is IPropertySymbol property
            && property.GetMethod is IMethodSymbol getter
            && !getter.IsAbstract)
        {
          return getter;
        }
      }
    }

    return null;
  }

  private static string? ReadSyntax(IMethodSymbol getter)
  {
    foreach (SyntaxReference reference in getter.DeclaringSyntaxReferences)
    {
      string? literal = LiteralFrom(reference.GetSyntax());
      if (literal is not null)
      {
        return literal;
      }
    }

    return null;
  }

  private static string? LiteralFrom(SyntaxNode node)
  {
    ExpressionSyntax? expression = node switch
    {
      PropertyDeclarationSyntax { ExpressionBody: { } body } => body.Expression,
      AccessorDeclarationSyntax { ExpressionBody: { } body } => body.Expression,
      AccessorDeclarationSyntax { Body: { } block } => SingleReturn(block),
      _ => null,
    };

    if (expression is null && node.Parent is not null)
    {
      expression = node.Parent switch
      {
        PropertyDeclarationSyntax { ExpressionBody: { } body } => body.Expression,
        AccessorDeclarationSyntax { ExpressionBody: { } body } => body.Expression,
        _ => null,
      };
    }

    return StringLiteral(expression);
  }

  private static ExpressionSyntax? SingleReturn(BlockSyntax block)
  {
    ReturnStatementSyntax? found = null;
    foreach (StatementSyntax statement in block.Statements)
    {
      if (statement is not ReturnStatementSyntax returned || returned.Expression is null)
      {
        return null;
      }

      if (found is not null)
      {
        return null;
      }

      found = returned;
    }

    return found?.Expression;
  }

  private static string? StringLiteral(ExpressionSyntax? expression)
  {
    while (expression is ParenthesizedExpressionSyntax parenthesized)
    {
      expression = parenthesized.Expression;
    }

    return expression is LiteralExpressionSyntax { Token.Value: string text } ? text : null;
  }
}
