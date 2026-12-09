#region Purpose
// Base type for TimeWarp.State ActionSet nested Handler classes.
#endregion

#region Design
// Implements IRequestHandler<TAction> directly and returns ValueTask. There is no Task shim
// and no IRequestHandler: message kind lives on IAction.
#endregion

namespace TimeWarp.Mediator;

public abstract class ActionHandler<TAction> : IRequestHandler<TAction>
    where TAction : IAction
{
  public abstract ValueTask Handle(TAction request, CancellationToken cancellationToken);
}
