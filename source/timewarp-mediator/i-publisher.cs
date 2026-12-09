// Modified by Steven T. Cramer

#region Purpose
// Publishes a notification to every handler for its type.
#endregion

#region Design
// Publish(object) is the type-erased path. IPublisher<TScope> publishes through the named
// pipeline its marker type names. Unscoped IPublisher is the default pipeline: handlers with no
// MediatorScopeAttribute.
#endregion

namespace TimeWarp.Mediator;

public interface IPublisher
{
  ValueTask Publish(object notification, CancellationToken cancellationToken = default);

  ValueTask Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
      where TNotification : INotification;
}

public interface IPublisher<TScope> : IPublisher
{
}
