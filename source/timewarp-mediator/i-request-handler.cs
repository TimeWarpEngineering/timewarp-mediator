// Modified by Steven T. Cramer

#region Purpose
// Handler contracts for void and response-returning requests.
#endregion

namespace TimeWarp.Mediator;

public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
  ValueTask<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}

public interface IRequestHandler<in TRequest>
    where TRequest : IRequest
{
  ValueTask Handle(TRequest request, CancellationToken cancellationToken);
}
