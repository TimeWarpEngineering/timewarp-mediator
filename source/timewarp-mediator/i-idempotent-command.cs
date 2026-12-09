#region Purpose
// Idempotent command markers. Dispatch is identical to ICommand; idempotency is a contract only.
#endregion

#region Design
// Markers only. Handlers implement IRequestHandler. IIdempotent is data for tooling, not a dispatch rule.
// Safe to retry, declared only: no idempotency key, deduplication store, or retry logic.
#endregion

namespace TimeWarp.Mediator;

public interface IIdempotentCommand : ICommand, IIdempotent
{
}

public interface IIdempotentCommand<out TResponse> : ICommand<TResponse>, IIdempotent
{
}
