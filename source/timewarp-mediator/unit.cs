// Modified by Steven T. Cramer

#region Purpose
// Void stand-in for a handler that returns no value.
#endregion

#region Design
// ValueTask is an expression-bodied getter with no backing field. A static
// auto-property would emit a field of type ValueTask<Unit> on Unit. ValueTask<T>
// stores a T, so that field is a recursive type. CoreCLR loads it. The Mono
// WebAssembly loader throws TypeLoadException. A completed ValueTask<T> is the
// value itself, so the getter does not allocate.
// Unit.ValueTask shadows System.Threading.Tasks.ValueTask under using static Unit.
// Call sites write Unit.ValueTask. A signature still binds to the framework type.
// Unit stands in for System.Void, which is not a valid generic argument. Prefer the qualified
// names Unit.Value and Unit.ValueTask. Value keeps its MediatR name: consumers call Unit.Value.
#endregion

namespace TimeWarp.Mediator;

public readonly struct Unit : IEquatable<Unit>
{
  private static readonly Unit SingleUnit = new();

  [TypeStemIdentifier("MediatR name every consumer calls as Unit.Value")]
  public static ref readonly Unit Value => ref SingleUnit;

  public static System.Threading.Tasks.ValueTask<Unit> ValueTask => new(SingleUnit);

  public override int GetHashCode() => 0;

  public bool Equals(Unit other) => true;

  public override bool Equals(object? obj) => obj is Unit;

  public static bool operator ==(Unit leftUnit, Unit rightUnit) => true;

  public static bool operator !=(Unit leftUnit, Unit rightUnit) => false;

  public override string ToString() => "()";
}
