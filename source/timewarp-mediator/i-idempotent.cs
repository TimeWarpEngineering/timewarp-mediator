#region Purpose
// Idempotency marker shared by IQuery and IIdempotentCommand. Types only; no key enforcement or dedup store.
#endregion

#region Design
// Safe to retry means repeating the request has no side effects beyond the first successful run.
// TimeWarp.Mediator does not enforce it, and dispatch is identical to a non-idempotent request.
#endregion

namespace TimeWarp.Mediator;

public interface IIdempotent
{
}