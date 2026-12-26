#region Purpose
// Send(object) / Publish(object) emission: most-derived case order, contravariant notification
// delivery, fixed local names, and collision-safe sanitized member names (013-008).
#endregion

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed class TypeSwitchTests
{
  [Fact]
  public void BaseRequestSortingBeforeDerived_Compiles()
  {
    HostCompilation host = HostCompiler.Compile("BaseBeforeDerived", HierarchySource);

    host.Errors().ShouldBeEmpty();
  }

  [Fact]
  public async Task DerivedRequest_DispatchesToItsOwnHandler()
  {
    IMediator mediator = LoadMediator("RequestHierarchy", HierarchySource, out Assembly assembly);

    object? derived = await mediator.Send(Activator.CreateInstance(assembly.GetType("Shapes.ZDerivedRequest", true)!)!);
    object? baseRequest = await mediator.Send(Activator.CreateInstance(assembly.GetType("Shapes.ABaseRequest", true)!)!);

    derived.ShouldBe("derived");
    baseRequest.ShouldBe("base");
  }

  [Fact]
  public async Task DerivedNotification_ReachesBaseAndInterfaceHandlers()
  {
    IMediator mediator = LoadMediator("NotificationHierarchy", HierarchySource, out Assembly assembly);

    object derived = Activator.CreateInstance(assembly.GetType("Shapes.ZDerivedNote", true)!)!;
    await mediator.Publish(derived);
    Seen(derived).ShouldBe(new[] { "derived", "base", "audit" });

    object baseNote = Activator.CreateInstance(assembly.GetType("Shapes.ABaseNote", true)!)!;
    await mediator.Publish(baseNote);
    Seen(baseNote).ShouldBe(new[] { "base" });
  }

  [Fact]
  public async Task UnboundDerivedNotification_ReachesEveryBoundSupertype()
  {
    IMediator mediator = LoadMediator("UnboundDerived", HierarchySource, out Assembly assembly);

    object note = Activator.CreateInstance(assembly.GetType("Shapes.UnboundNote", true)!)!;
    await mediator.Publish(note);

    Seen(note).ShouldBe(new[] { "base", "audit" });
  }

  [Fact]
  public void KeywordNamedMessages_Compile()
  {
    HostCompilation host = HostCompiler.Compile("KeywordNames", KeywordSource);

    host.Errors().ShouldBeEmpty();
  }

  [Fact]
  public void CollidingSanitizedNames_Compile()
  {
    HostCompilation host = HostCompiler.Compile("Colliding", CollidingSource);

    host.Errors().ShouldBeEmpty();
    INamedTypeSymbol mediator = host.GetType("TimeWarp.Mediator.Generated.Mediator");
    ISymbol[] dispatch = mediator.GetMembers()
        .Where(m => m.Name.StartsWith("Dispatch_global__A_B_C", StringComparison.Ordinal))
        .ToArray();
    dispatch.Length.ShouldBe(2);
    dispatch.All(m => m.DeclaredAccessibility == Accessibility.Private).ShouldBeTrue();
    dispatch.Select(m => m.Name).Distinct().Count().ShouldBe(2);
    foreach (ISymbol method in dispatch)
    {
      method.DeclaringSyntaxReferences.Single().GetSyntax().ToString().ShouldNotContain("ArgumentNullException");
    }
  }

  [Fact]
  public async Task CollidingSanitizedNames_DispatchToTheirOwnHandlers()
  {
    IMediator mediator = LoadMediator("CollidingRuntime", CollidingSource, out Assembly assembly);

    object? first = await mediator.Send(Activator.CreateInstance(assembly.GetType("A.B_C", true)!)!);
    object? second = await mediator.Send(Activator.CreateInstance(assembly.GetType("A_B.C", true)!)!);

    first.ShouldBe("A.B_C");
    second.ShouldBe("A_B.C");
  }

  private static string[] Seen(object notification)
  {
    object list = notification.GetType().GetField("Seen")!.GetValue(notification)!;
    return ((List<string>) list).ToArray();
  }

  private static IMediator LoadMediator(string assemblyName, string source, out Assembly assembly)
  {
    HostCompilation host = HostCompiler.Compile(assemblyName, source);
    host.Errors().ShouldBeEmpty();

    assembly = host.Load();
    return HostCompilation.CreateMediator(assembly);
  }

  // ABase* sorts before ZDerived*: alphabetical emission produced CS8120 and lost base delivery.
  private const string HierarchySource = @"
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorAssembly]

namespace Shapes
{
    public class ABaseRequest : IRequest<string>
    {
    }

    public sealed class ZDerivedRequest : ABaseRequest
    {
    }

    public sealed class ABaseRequestHandler : IRequestHandler<ABaseRequest, string>
    {
        public ValueTask<string> Handle(ABaseRequest request, CancellationToken cancellationToken) => ValueTask.FromResult(""base"");
    }

    public sealed class ZDerivedRequestHandler : IRequestHandler<ZDerivedRequest, string>
    {
        public ValueTask<string> Handle(ZDerivedRequest request, CancellationToken cancellationToken) => ValueTask.FromResult(""derived"");
    }

    public interface IAuditNote : INotification
    {
        List<string> Log { get; }
    }

    public class ABaseNote : INotification
    {
        public List<string> Seen = new List<string>();
    }

    public sealed class ZDerivedNote : ABaseNote, IAuditNote
    {
        public List<string> Log => Seen;
    }

    public sealed class UnboundNote : ABaseNote, IAuditNote
    {
        public List<string> Log => Seen;
    }

    public sealed class BaseNoteHandler : INotificationHandler<ABaseNote>
    {
        public ValueTask Handle(ABaseNote notification, CancellationToken cancellationToken)
        {
            notification.Seen.Add(""base"");
            return default;
        }
    }

    public sealed class DerivedNoteHandler : INotificationHandler<ZDerivedNote>
    {
        public ValueTask Handle(ZDerivedNote notification, CancellationToken cancellationToken)
        {
            notification.Seen.Add(""derived"");
            return default;
        }
    }

    public sealed class AuditNoteHandler : INotificationHandler<IAuditNote>
    {
        public ValueTask Handle(IAuditNote notification, CancellationToken cancellationToken)
        {
            notification.Log.Add(""audit"");
            return default;
        }
    }
}
";

  // Lower-casing these names produced `request`, `notification`, `object`, `lock`, `params`, `base`.
  private const string KeywordSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorAssembly]

namespace Keywords
{
    public sealed class Request : IRequest<string> { }
    public sealed class Object : IRequest<string> { }
    public sealed class Lock : IRequest<string> { }
    public sealed class Params : IRequest<string> { }
    public sealed class Base : IRequest<string> { }
    public sealed class Notification : INotification { }
    public sealed class Event : INotification { }

    public sealed class RequestHandler : IRequestHandler<Request, string>
    {
        public ValueTask<string> Handle(Request request, CancellationToken cancellationToken) => ValueTask.FromResult(""r"");
    }

    public sealed class ObjectHandler : IRequestHandler<Object, string>
    {
        public ValueTask<string> Handle(Object request, CancellationToken cancellationToken) => ValueTask.FromResult(""o"");
    }

    public sealed class LockHandler : IRequestHandler<Lock, string>
    {
        public ValueTask<string> Handle(Lock request, CancellationToken cancellationToken) => ValueTask.FromResult(""l"");
    }

    public sealed class ParamsHandler : IRequestHandler<Params, string>
    {
        public ValueTask<string> Handle(Params request, CancellationToken cancellationToken) => ValueTask.FromResult(""p"");
    }

    public sealed class BaseHandler : IRequestHandler<Base, string>
    {
        public ValueTask<string> Handle(Base request, CancellationToken cancellationToken) => ValueTask.FromResult(""b"");
    }

    public sealed class NotificationHandler : INotificationHandler<Notification>
    {
        public ValueTask Handle(Notification notification, CancellationToken cancellationToken) => default;
    }

    public sealed class EventHandler : INotificationHandler<Event>
    {
        public ValueTask Handle(Event notification, CancellationToken cancellationToken) => default;
    }
}
";

  // A.B_C and A_B.C both sanitize to global__A_B_C (requests, notifications, and handlers).
  private const string CollidingSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorAssembly]
[assembly: MediatorBehavior(typeof(A.Forward<,>))]

namespace A
{
    public sealed class Forward<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        public ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
            => next(request, cancellationToken);
    }

    public sealed class B_C : IRequest<string> { }
    public sealed class B_CNote : INotification { }

    public sealed class B_CHandler : IRequestHandler<B_C, string>
    {
        public ValueTask<string> Handle(B_C request, CancellationToken cancellationToken) => ValueTask.FromResult(""A.B_C"");
    }

    public sealed class B_CNoteHandler : INotificationHandler<B_CNote>
    {
        public ValueTask Handle(B_CNote notification, CancellationToken cancellationToken) => default;
    }
}

namespace A_B
{
    public sealed class C : IRequest<string> { }
    public sealed class CNote : INotification { }

    public sealed class CHandler : IRequestHandler<C, string>
    {
        public ValueTask<string> Handle(C request, CancellationToken cancellationToken) => ValueTask.FromResult(""A_B.C"");
    }

    public sealed class CNoteHandler : INotificationHandler<CNote>
    {
        public ValueTask Handle(CNote notification, CancellationToken cancellationToken) => default;
    }
}
";
}