#region Purpose
// Explicit compile-time pipeline membership and order (replaces GetServices().Reverse().Aggregate).
#endregion

#region Design
// Order is the primary sort key. Ties follow assembly name, then the attribute index
// in Assembly.GetAttributes(). Open generic behaviors are closed per request
// when constraints match (e.g. where TRequest : IAction). Optional Scope named argument
// assigns the behavior to ISender<TScope>; omitted Scope is the unscoped default pipeline.
// Lower Order values wrap the rest of the chain (run first). Scoped pipelines never run unscoped
// behaviors. Scope keeps its name: consumers write it as a named argument and the generator reads it.
#endregion

namespace TimeWarp.Mediator;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
public sealed class MediatorBehaviorAttribute : Attribute
{
  public MediatorBehaviorAttribute(Type behaviorType, int order = 0)
  {
    BehaviorType = behaviorType ?? throw new ArgumentNullException(nameof(behaviorType));
    Order = order;
  }

  public Type BehaviorType { get; }

  public int Order { get; }

  [TypeStemIdentifier("Named argument consumers write as Scope = typeof(Marker); the generator reads it by name")]
  public Type? Scope { get; set; }
}