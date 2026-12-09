#region Purpose
// Reasoned opt-out from TWA0023 (type-stem identifier) for a public name this package keeps.
#endregion

#region Design
// TimeWarp.SourceGenerators matches TWA0023's opt-out attribute by simple name, so this internal
// copy works without a package reference to TimeWarp.Architecture.Attributes. The analyzer honors
// it only when the reason is non-empty. It marks names consumers already bind to: Unit.Value,
// MediatorBehaviorAttribute.Scope, and the next parameter of IPipelineBehavior.Handle.
#endregion

namespace TimeWarp.Mediator;

[AttributeUsage(
  AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Parameter,
  AllowMultiple = false,
  Inherited = false)]
internal sealed class TypeStemIdentifierAttribute : Attribute
{
  public TypeStemIdentifierAttribute(string reason)
  {
    Reason = reason;
  }

  public string Reason { get; }
}
