// Modified by Steven T. Cramer

#region Purpose
// Marker interfaces for void and response-returning requests.
#endregion

namespace TimeWarp.Mediator;

public interface IRequest { }

public interface IRequest<out TResponse> { }
