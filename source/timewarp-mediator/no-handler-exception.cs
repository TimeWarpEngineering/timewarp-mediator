#region Purpose
// Runtime fallback when a typed or boxed Send receives a type the generated switch does not cover.
#endregion

#region Design
// TWM001 checks discovered requests. A typed send from a library or through an interface
// can still reach a dispatcher that does not cover the runtime request type.
#endregion

namespace TimeWarp.Mediator;

public sealed class NoHandlerException : InvalidOperationException
{
  public NoHandlerException(Type requestType)
      : this(requestType, null)
  {
  }

  public NoHandlerException(Type requestType, Type? pipelineType)
      : base(CreateMessage(requestType, pipelineType))
  {
    RequestType = requestType;
  }

  public Type RequestType { get; }

  private static string CreateMessage(Type requestType, Type? pipelineType)
  {
    if (requestType is null)
    {
      throw new ArgumentNullException(nameof(requestType));
    }

    return $"No handler registered for request type '{requestType}' in pipeline '{pipelineType?.ToString() ?? "unscoped"}'. "
        + "Check for a different pipeline, an assembly missing [assembly: MediatorAssembly], "
        + "or a generated request missing a GeneratedRequestPattern declaration.";
  }
}