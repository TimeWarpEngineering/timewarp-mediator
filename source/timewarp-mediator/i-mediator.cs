// Modified by Steven T. Cramer

#region Purpose
// Mediator contract: sending requests and publishing notifications.
#endregion

namespace TimeWarp.Mediator;

public interface IMediator : ISender, IPublisher
{
}