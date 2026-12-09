#region Purpose
// Declares the handler type another generator emits, so this generator can dispatch to it.
#endregion

#region Design
// Roslyn generators cannot see each other's output. A handler emitted by TimeWarp.State is
// invisible while this generator runs, so an interface search never binds it. The request
// carries the handler's simple name instead. HandlerTypeName is relative to the request's
// containing type (or to its namespace when the request is top-level). Derived attributes are
// found by walking the attribute's base types. Generated code may name that handler because
// every generator's output compiles together.
// An attribute declared in another assembly passes the name as a constructor parameter named
// handlerTypeName. A default value is enough. A reference assembly does not keep the getter body,
// so a getter-only attribute in a ProjectReference is TWM012.
// Example: HandlerTypeName "Handler" on a request nested in CounterState names CounterState.Handler.
// In this compilation a getter that returns a string literal is enough. Across assemblies:
// public sealed class ReducerAttribute(string handlerTypeName = "Handler").
#endregion

namespace TimeWarp.Mediator;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public abstract class GeneratedHandlerAttribute : Attribute
{
  public abstract string HandlerTypeName { get; }
}
