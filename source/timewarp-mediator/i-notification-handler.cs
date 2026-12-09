// Modified by Steven T. Cramer

#region Purpose
// Handler contract for a notification type.
#endregion

namespace TimeWarp.Mediator;

public interface INotificationHandler<in TNotification>
    where TNotification : INotification
{
  ValueTask Handle(TNotification notification, CancellationToken cancellationToken);
}
