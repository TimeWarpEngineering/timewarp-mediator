#region Purpose
// CQRS query marker used by TimeWarp.Architecture nested query types.
#endregion

#region Design
// Marker only. Handlers implement IRequestHandler. IIdempotent is data for tooling, not a dispatch rule.
// A query is read-only and idempotent by definition. Neither is enforced, and dispatch is
// identical to IRequest<TResponse>.
#endregion

namespace TimeWarp.Mediator;

public interface IQuery<out TResponse> : IRequest<TResponse>, IIdempotent
{
}
