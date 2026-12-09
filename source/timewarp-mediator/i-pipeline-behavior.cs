// Modified by Steven T. Cramer

#region Purpose
// Pipeline behavior contract and the continuation delegate it calls.
#endregion

#region Design
// MessageHandlerDelegate carries the request, so a behavior calls next(request, cancellationToken)
// without closing over the message. The innermost next is the handler.
// The next parameter keeps its MediatR name: implementations name it next, and CA1725 asks them to
// match the interface.
#endregion

namespace TimeWarp.Mediator;

public delegate ValueTask<TResponse> MessageHandlerDelegate<TRequest, TResponse>(
    TRequest request,
    CancellationToken cancellationToken);

public interface IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
  ValueTask<TResponse> Handle(
      TRequest request,
      [TypeStemIdentifier("MediatR parameter name; implementations name it next and CA1725 matches them to the interface")]
      MessageHandlerDelegate<TRequest, TResponse> next,
      CancellationToken cancellationToken);
}
