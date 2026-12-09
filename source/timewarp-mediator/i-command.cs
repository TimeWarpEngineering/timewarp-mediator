#region Purpose
// CQRS command markers used by TimeWarp.Architecture nested command types.
#endregion

#region Design
// Markers only. Handlers implement IRequestHandler. Dispatch does not branch on ICommand.
#endregion

namespace TimeWarp.Mediator;

public interface ICommand : IRequest
{
}

public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
