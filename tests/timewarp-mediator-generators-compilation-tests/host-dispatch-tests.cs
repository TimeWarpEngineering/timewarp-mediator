#region Purpose
// Host dispatch without behaviors, including handlers that only the container constructs.
#endregion

#region Design
// The generators test assembly weaves open behaviors onto every request, so the no-behavior
// path is compiled here. HandlerCache is scoped and reused by the dispatcher instance. Each
// handler slot is filled on the first send of that request, so a transient registration is
// resolved once per cache and an unresolvable handler does not block the others. Synchronous
// throws stay synchronous; 021-007 records that. Constructor parameters use generated factories. Required members
// without SetsRequiredMembers retain container activation.
#endregion

using Microsoft.Extensions.DependencyInjection;

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed class HostDispatchTests
{
  [Fact]
  public void NoBehaviorDispatch_DoesNotCacheOnTheThread()
  {
    HostCompilation host = HostCompiler.Compile("NoBehaviorShape", TokenSource);
    host.Problems().ShouldBeEmpty();
    string generated = string.Join(
        "\n",
        host.Compilation.SyntaxTrees
            .Where(tree => tree.FilePath.Contains("Mediator.g.cs", StringComparison.Ordinal))
            .Select(tree => tree.GetText().ToString()));

    generated.ShouldNotContain("Dispatch_");
    generated.ShouldNotContain("ThreadStatic");
    generated.ShouldNotContain("CachedHandler_");
    generated.ShouldContain("class HandlerCache");
    generated.ShouldContain("??= global::Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<");
    int cacheClass = generated.IndexOf("sealed class HandlerCache", StringComparison.Ordinal);
    int constructor = generated.IndexOf("public HandlerCache", cacheClass, StringComparison.Ordinal);
    int scopeAssignment = generated.IndexOf("Scope = scope;", constructor, StringComparison.Ordinal);
    generated[constructor..scopeAssignment].ShouldNotContain("GetRequiredService");
  }

  [Fact]
  public async Task ScopedHandler_StaysInsideTheScope_AndDisposedScopeThrows()
  {
    Assembly assembly = HostCompiler.Compile("ScopedLifetime", TokenSource).Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly);
    using IServiceScope first = provider.CreateScope();
    using IServiceScope second = provider.CreateScope();
    ISender firstSender = HostCompilation.Sender(first, assembly);
    ISender secondSender = HostCompilation.Sender(second, assembly);
    IRequest<string> request = Request(assembly);

    string firstToken = await firstSender.Send(request);
    string firstAgain = await firstSender.Send(request);
    string secondToken = await secondSender.Send(request);
    first.Dispose();

    firstAgain.ShouldBe(firstToken);
    secondToken.ShouldNotBe(firstToken);
    Should.Throw<ObjectDisposedException>(() => firstSender.Send(request));
    (await secondSender.Send(request)).ShouldBe(secondToken);
  }

  [Fact]
  public async Task TransientHandler_IsResolvedOncePerCache()
  {
    Assembly assembly = HostCompiler.Compile("TransientHandler", CountingSource).Load();
    Type handler = assembly.GetType("App.CountingHandler", true)!;
    ServiceCollection services = new();
    HostCompilation.AddGenerated(assembly, services);
    services.AddTransient(handler);
    await using ServiceProvider provider = services.BuildServiceProvider();
    using IServiceScope scope = provider.CreateScope();
    ISender sender = HostCompilation.Sender(scope, assembly);
    IRequest<int> request = (IRequest<int>) Activator.CreateInstance(assembly.GetType("App.CountPing", true)!)!;

    int first = await sender.Send(request);
    int second = await sender.Send(request);

    first.ShouldBe(1);
    second.ShouldBe(1);
    handler.GetField("Count")!.GetValue(null).ShouldBe(1);
  }

  [Fact]
  public async Task UnresolvableHandler_DoesNotBlockTheOtherRequest()
  {
    Assembly assembly = HostCompiler.Compile("LazyHandlers", TwoHandlerSource).Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly);
    using IServiceScope scope = provider.CreateScope();
    ISender sender = HostCompilation.Sender(scope, assembly);
    Type goodHandler = assembly.GetType("App.GoodHandler", true)!;
    Type badHandler = assembly.GetType("App.BadHandler", true)!;
    IRequest<string> good = (IRequest<string>)Activator.CreateInstance(assembly.GetType("App.GoodPing", true)!)!;
    IRequest<int> bad = (IRequest<int>)Activator.CreateInstance(assembly.GetType("App.BadPing", true)!)!;

    string result = await sender.Send(good);

    result.ShouldBe("ok");
    goodHandler.GetField("Count")!.GetValue(null).ShouldBe(1);
    badHandler.GetField("Count")!.GetValue(null).ShouldBe(0);
    Should.Throw<InvalidOperationException>(() => sender.Send(bad));
    badHandler.GetField("Count")!.GetValue(null).ShouldBe(0);
    (await sender.Send(good)).ShouldBe("ok");
    goodHandler.GetField("Count")!.GetValue(null).ShouldBe(1);
  }

  [Fact]
  public void SynchronousHandlerThrow_EscapesSend()
  {
    Assembly assembly = HostCompiler.Compile("SyncThrow", SyncThrowSource).Load();
    using ServiceProvider provider = HostCompilation.Provider(assembly);
    using IServiceScope scope = provider.CreateScope();
    ISender sender = HostCompilation.Sender(scope, assembly);
    IRequest<string> request = (IRequest<string>) Activator.CreateInstance(assembly.GetType("App.Boom", true)!)!;

    Should.Throw<InvalidOperationException>(() => sender.Send(request));
  }

  [Fact]
  public void HandlerWithConstructorParameters_IsFineUnderHost()
  {
    HostCompilation host = HostCompiler.Compile("HostCtor", ConstructorSource);

    host.Problems().ShouldBeEmpty();
  }

  [Fact]
  public void HandlerWithRequiredMember_IsFineUnderHost()
  {
    HostCompilation host = HostCompiler.Compile("HostRequired", RequiredMemberSource);

    host.Problems().ShouldBeEmpty();
  }

  private static IRequest<string> Request(Assembly assembly)
  {
    return (IRequest<string>) Activator.CreateInstance(assembly.GetType("App.TokenPing", true)!)!;
  }

  private const string TokenSource = @"
namespace App
{
    public sealed class TokenPing : TimeWarp.Mediator.IRequest<string>
    {
    }

    public sealed class TokenHandler : TimeWarp.Mediator.IRequestHandler<TokenPing, string>
    {
        public string Token { get; } = System.Guid.NewGuid().ToString();

        public System.Threading.Tasks.ValueTask<string> Handle(TokenPing request, System.Threading.CancellationToken cancellationToken)
            => System.Threading.Tasks.ValueTask.FromResult(Token);
    }
}
";

  private const string CountingSource = @"
namespace App
{
    public sealed class CountPing : TimeWarp.Mediator.IRequest<int>
    {
    }

    public sealed class CountingHandler : TimeWarp.Mediator.IRequestHandler<CountPing, int>
    {
        public static int Count;

        public CountingHandler()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public System.Threading.Tasks.ValueTask<int> Handle(CountPing request, System.Threading.CancellationToken cancellationToken)
            => System.Threading.Tasks.ValueTask.FromResult(Count);
    }
}
";

  private const string TwoHandlerSource = @"
namespace App
{
    public sealed class GoodPing : TimeWarp.Mediator.IRequest<string>
    {
    }

    public sealed class GoodHandler : TimeWarp.Mediator.IRequestHandler<GoodPing, string>
    {
        public static int Count;

        public GoodHandler()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public System.Threading.Tasks.ValueTask<string> Handle(GoodPing request, System.Threading.CancellationToken cancellationToken)
            => System.Threading.Tasks.ValueTask.FromResult(""ok"");
    }

    public sealed class MissingDep
    {
    }

    public sealed class BadPing : TimeWarp.Mediator.IRequest<int>
    {
    }

    public sealed class BadHandler : TimeWarp.Mediator.IRequestHandler<BadPing, int>
    {
        public static int Count;

        public BadHandler(MissingDep missing)
        {
            _ = missing;
            System.Threading.Interlocked.Increment(ref Count);
        }

        public System.Threading.Tasks.ValueTask<int> Handle(BadPing request, System.Threading.CancellationToken cancellationToken)
            => System.Threading.Tasks.ValueTask.FromResult(Count);
    }
}
";

  private const string SyncThrowSource = @"
namespace App
{
    public sealed class Boom : TimeWarp.Mediator.IRequest<string>
    {
    }

    public sealed class BoomHandler : TimeWarp.Mediator.IRequestHandler<Boom, string>
    {
        public System.Threading.Tasks.ValueTask<string> Handle(Boom request, System.Threading.CancellationToken cancellationToken)
            => throw new System.InvalidOperationException(""sync"");
    }
}
";

  private const string ConstructorSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Ctors
{
    public sealed class Clock
    {
    }

    public sealed class Dependent : IRequest<string>
    {
    }

    public sealed class DependentHandler : IRequestHandler<Dependent, string>
    {
        private readonly Clock Clock;

        public DependentHandler(Clock clock)
        {
            Clock = clock;
        }

        public ValueTask<string> Handle(Dependent request, CancellationToken cancellationToken) => ValueTask.FromResult(Clock.ToString()!);
    }

    public sealed class Hidden : IRequest<string>
    {
    }

    public sealed class PrivateCtorHandler : IRequestHandler<Hidden, string>
    {
        private PrivateCtorHandler()
        {
        }

        public ValueTask<string> Handle(Hidden request, CancellationToken cancellationToken) => ValueTask.FromResult(""hidden"");
    }

    public sealed class Optional : IRequest<string>
    {
    }

    public sealed class OptionalCtorHandler : IRequestHandler<Optional, string>
    {
        public OptionalCtorHandler(int retries = 3)
        {
        }

        public ValueTask<string> Handle(Optional request, CancellationToken cancellationToken) => ValueTask.FromResult(""optional"");
    }

    public sealed class Note : INotification
    {
    }

    public sealed class DependentNoteHandler : INotificationHandler<Note>
    {
        public DependentNoteHandler(Clock clock)
        {
        }

        public ValueTask Handle(Note notification, CancellationToken cancellationToken) => default;
    }
}
";

  private const string RequiredMemberSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Required
{
    public sealed class Ping : IRequest<string>
    {
    }

    public sealed class RequiredMemberHandler : IRequestHandler<Ping, string>
    {
        public required string Name { get; init; }

        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(Name);
    }

    public class RequiredBase
    {
        public required string Name { get; init; }
    }

    public sealed class DerivedPing : IRequest<string>
    {
    }

    public sealed class DerivedRequiredHandler : RequiredBase, IRequestHandler<DerivedPing, string>
    {
        public ValueTask<string> Handle(DerivedPing request, CancellationToken cancellationToken) => ValueTask.FromResult(Name);
    }
}
";
}
