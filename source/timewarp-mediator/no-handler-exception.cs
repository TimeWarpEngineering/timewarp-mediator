#region Purpose
// Runtime fallback when Send(object) receives a type the generated switch does not cover.
#endregion

#region Design
// A missing handler for a statically typed request is the compile-time TWM001 error, so only the
// boxing Send(object) path reaches this exception.
#endregion

namespace TimeWarp.Mediator;

public sealed class NoHandlerException : InvalidOperationException
{
  public NoHandlerException(Type requestType)
      : base(CreateMessage(requestType))
  {
    RequestType = requestType;
  }

  public Type RequestType { get; }

  private static string CreateMessage(Type requestType)
  {
    if (requestType is null)
    {
      throw new ArgumentNullException(nameof(requestType));
    }

    return $"No handler registered for request type '{requestType}'.";
  }
}