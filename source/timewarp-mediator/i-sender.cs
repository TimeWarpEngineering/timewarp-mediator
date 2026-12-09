// Modified by Steven T. Cramer

#region Purpose
// Sends a request to its single handler.
#endregion

#region Design
// Send(object) is the type-erased path; its response is boxed. ISender<TScope> sends through the
// named pipeline its marker type names. Unscoped ISender is the default pipeline: handlers with no
// MediatorScopeAttribute.
#endregion

namespace TimeWarp.Mediator;

public interface ISender
{
  ValueTask<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);

  ValueTask Send<TRequest>(TRequest request, CancellationToken cancellationToken = default)
      where TRequest : IRequest;

  ValueTask<object?> Send(object request, CancellationToken cancellationToken = default);
}

public interface ISender<TScope> : ISender
{
}
