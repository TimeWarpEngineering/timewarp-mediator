#region Purpose
// Marker-type pipeline membership for ISender<TScope> / IPublisher<TScope> named pipelines.
#endregion

#region Design
// TScope is a marker type, not a string. Applied to a handler, request, containing type, or
// assembly (assembly is the default for types that do not set their own). Type-level wins.
// The marker type names the pipeline. Graph membership is [assembly: MediatorAssembly].
// The generated ISender<TScope> / IPublisher<TScope> dispatch tables include only members of that
// scope.
#endregion

namespace TimeWarp.Mediator;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public sealed class MediatorScopeAttribute : Attribute
{
  public MediatorScopeAttribute(Type scopeType)
  {
    ScopeType = scopeType ?? throw new ArgumentNullException(nameof(scopeType));
  }

  public Type ScopeType { get; }
}