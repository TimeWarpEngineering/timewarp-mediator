#region Purpose
// Marker for TimeWarp.State ActionSet nested Action types (void IRequest).
#endregion

#region Design
// Nested Handler types derive from ActionHandler<TAction>.
#endregion

namespace TimeWarp.Mediator;

public interface IAction : IRequest
{
}