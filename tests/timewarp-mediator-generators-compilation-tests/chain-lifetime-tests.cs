#region Purpose
// Lifetime of services resolved by a generated behavior chain.
#endregion

#region Design
// The chain is scoped. A reference-type step resolves on first use, then reuses that instance
// only when a second resolve returns the same object. A transient re-registration keeps
// resolving. Constructing the chain, or skipping a step, does not construct that service.
// These tests are xunit, not a Jaribu runfile. CI runs them with the compilation suite.
#endregion

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed class ChainLifetimeTests
{
  [Fact]
  public void ChainConstructor_DoesNotResolve_AndTheReuseDelegateIsSeparate()
  {
    HostCompilation host = HostCompiler.Compile("ChainShape", PassSource);
    host.Problems().ShouldBeEmpty();
    string generated = string.Join(
        "\n",
        host.Compilation.SyntaxTrees
            .Where(tree => tree.FilePath.Contains("Mediator.g.cs", StringComparison.Ordinal))
            .Select(tree => tree.GetText().ToString()));

    int constructor = generated.IndexOf("public Chain_", StringComparison.Ordinal);
    int invoke = generated.IndexOf("Invoke(", constructor, StringComparison.Ordinal);
    constructor.ShouldBeGreaterThanOrEqualTo(0);
    string constructorBody = generated[constructor..invoke];
    constructorBody.ShouldNotContain("GetRequiredService");
    constructorBody.ShouldNotContain("Step0Cached");
    generated.ShouldContain("Step0Cached");
    generated.ShouldContain("GetRequiredService<");
    generated.ShouldContain("private struct ChainStep<T>");
    generated.ShouldContain("Service0.Resolve(Scope, out bool reuse)");
    generated.ShouldContain("Service1.Resolve(Scope, out bool reuse)");
    generated.Split("ReferenceEquals", StringSplitOptions.None).Length.ShouldBe(2);
  }

  [Fact]
  public async Task ScopedServices_AreConstructedOnFirstSend_AndReusedInTheScope()
  {
    HostCompilation host = HostCompiler.Compile("ScopedChain", PassSource);
    host.Problems().ShouldBeEmpty();
    Assembly assembly = host.Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly);
    using IServiceScope first = provider.CreateScope();
    using IServiceScope second = provider.CreateScope();
    ResolveChain(first, assembly);

    CountOf(assembly, "App.PassBehavior").ShouldBe(0);
    CountOf(assembly, "App.TokenHandler").ShouldBe(0);

    string firstToken = await Send(first, assembly);
    string firstAgain = await Send(first, assembly);
    string secondToken = await Send(second, assembly);

    firstAgain.ShouldBe(firstToken);
    secondToken.ShouldNotBe(firstToken);
    CountOf(assembly, "App.PassBehavior").ShouldBe(2);
    CountOf(assembly, "App.TokenHandler").ShouldBe(2);
  }

  [Fact]
  public async Task ShortCircuit_DoesNotConstructLaterSteps()
  {
    HostCompilation host = HostCompiler.Compile("ShortCircuit", ShortCircuitSource);
    host.Problems().ShouldBeEmpty();
    Assembly assembly = host.Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly);
    using IServiceScope scope = provider.CreateScope();
    ResolveChain(scope, assembly);
    ISender sender = HostCompilation.Sender(scope, assembly);
    IRequest<string> request = Request(assembly);

    string result = await sender.Send(request);
    string again = await sender.Send(request);

    result.ShouldBe("stopped");
    again.ShouldBe("stopped");
    CountOf(assembly, "App.OuterBehavior").ShouldBe(1);
    CountOf(assembly, "App.InnerBehavior").ShouldBe(0);
    CountOf(assembly, "App.TokenHandler").ShouldBe(0);
  }

  [Fact]
  public async Task TransientReregistration_ResolvesEveryCall()
  {
    HostCompilation host = HostCompiler.Compile("TransientChain", PassSource);
    host.Problems().ShouldBeEmpty();
    Assembly assembly = host.Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly, services =>
    {
      services.AddTransient(assembly.GetType("App.PassBehavior", true)!);
      services.AddTransient(assembly.GetType("App.TokenHandler", true)!);
    });
    using IServiceScope scope = provider.CreateScope();
    ISender sender = HostCompilation.Sender(scope, assembly);
    IRequest<string> request = Request(assembly);

    string first = await sender.Send(request);
    string second = await sender.Send(request);
    string third = await sender.Send(request);

    first.ShouldNotBe(second);
    second.ShouldNotBe(third);
    CountOf(assembly, "App.PassBehavior").ShouldBe(3);
    CountOf(assembly, "App.TokenHandler").ShouldBe(3);
  }

  [Fact]
  public async Task TransientHandler_CalledTwiceInOneSend_ConstructsTwice()
  {
    HostCompilation host = HostCompiler.Compile("TwiceChain", TwiceSource);
    host.Problems().ShouldBeEmpty();
    Assembly assembly = host.Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly, services =>
    {
      services.AddTransient(assembly.GetType("App.TokenHandler", true)!);
    });
    using IServiceScope scope = provider.CreateScope();
    ISender sender = HostCompilation.Sender(scope, assembly);

    string result = await sender.Send(Request(assembly));

    string[] tokens = result.Split('|');
    tokens.Length.ShouldBe(2);
    tokens[0].ShouldNotBe(tokens[1]);
    CountOf(assembly, "App.TokenHandler").ShouldBe(2);
    CountOf(assembly, "App.TwiceBehavior").ShouldBe(1);
  }

  [Fact]
  public async Task SingletonReregistration_IsSharedAcrossScopes()
  {
    HostCompilation host = HostCompiler.Compile("SingletonChain", PassSource);
    host.Problems().ShouldBeEmpty();
    Assembly assembly = host.Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly, services =>
    {
      services.AddSingleton(assembly.GetType("App.PassBehavior", true)!);
      services.AddSingleton(assembly.GetType("App.TokenHandler", true)!);
    });
    using IServiceScope first = provider.CreateScope();
    using IServiceScope second = provider.CreateScope();

    string firstToken = await Send(first, assembly);
    string secondToken = await Send(second, assembly);

    secondToken.ShouldBe(firstToken);
    CountOf(assembly, "App.PassBehavior").ShouldBe(1);
    CountOf(assembly, "App.TokenHandler").ShouldBe(1);
  }

  [Fact]
  public async Task DisposedScope_ThrowsOnTheNextSend()
  {
    HostCompilation host = HostCompiler.Compile("DisposedChain", PassSource);
    host.Problems().ShouldBeEmpty();
    Assembly assembly = host.Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly);
    IServiceScope scope = provider.CreateScope();
    ISender sender = HostCompilation.Sender(scope, assembly);
    IRequest<string> request = Request(assembly);
    await sender.Send(request);
    await sender.Send(request);
    scope.Dispose();

    Should.Throw<ObjectDisposedException>(() => sender.Send(request));
  }

  [Fact]
  public async Task VoidRequest_ReusesTheHandlerAfterTheSecondSend()
  {
    HostCompilation host = HostCompiler.Compile("VoidChain", VoidSource);
    host.Problems().ShouldBeEmpty();
    Assembly assembly = host.Load();
    await using ServiceProvider provider = HostCompilation.Provider(assembly);
    using IServiceScope scope = provider.CreateScope();
    ISender sender = HostCompilation.Sender(scope, assembly);
    object request = Activator.CreateInstance(assembly.GetType("App.Nop", true)!)!;

    await sender.Send(request);
    await sender.Send(request);

    CountOf(assembly, "App.NopBehavior").ShouldBe(1);
    CountOf(assembly, "App.NopHandler").ShouldBe(1);
  }

  private static void ResolveChain(IServiceScope scope, Assembly assembly)
  {
    Type chain = assembly.GetTypes().Single(type => type.Name.StartsWith("Chain_", StringComparison.Ordinal));
    scope.ServiceProvider.GetRequiredService(chain);
  }

  private static IRequest<string> Request(Assembly assembly)
  {
    return (IRequest<string>)Activator.CreateInstance(assembly.GetType("App.Ping", true)!)!;
  }

  private static async Task<string> Send(IServiceScope scope, Assembly assembly)
  {
    return await HostCompilation.Sender(scope, assembly).Send(Request(assembly));
  }

  private static int CountOf(Assembly assembly, string typeName)
  {
    return (int)assembly.GetType(typeName, true)!.GetField("Count")!.GetValue(null)!;
  }

  private const string PassSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorBehavior(typeof(App.PassBehavior))]

namespace App
{
    public sealed class Ping : IRequest<string>
    {
    }

    public sealed class TokenHandler : IRequestHandler<Ping, string>
    {
        public static int Count;
        public string Token { get; } = System.Guid.NewGuid().ToString();

        public TokenHandler()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken)
            => ValueTask.FromResult(Token);
    }

    public sealed class PassBehavior : IPipelineBehavior<Ping, string>
    {
        public static int Count;

        public PassBehavior()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public ValueTask<string> Handle(
            Ping request,
            MessageHandlerDelegate<Ping, string> next,
            CancellationToken cancellationToken)
        {
            return next(request, cancellationToken);
        }
    }
}
";

  private const string ShortCircuitSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorBehavior(typeof(App.OuterBehavior))]
[assembly: MediatorBehavior(typeof(App.InnerBehavior))]

namespace App
{
    public sealed class Ping : IRequest<string>
    {
    }

    public sealed class TokenHandler : IRequestHandler<Ping, string>
    {
        public static int Count;

        public TokenHandler()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken)
            => ValueTask.FromResult(""handler"");
    }

    public sealed class OuterBehavior : IPipelineBehavior<Ping, string>
    {
        public static int Count;

        public OuterBehavior()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public ValueTask<string> Handle(
            Ping request,
            MessageHandlerDelegate<Ping, string> next,
            CancellationToken cancellationToken)
        {
            return ValueTask.FromResult(""stopped"");
        }
    }

    public sealed class InnerBehavior : IPipelineBehavior<Ping, string>
    {
        public static int Count;

        public InnerBehavior()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public ValueTask<string> Handle(
            Ping request,
            MessageHandlerDelegate<Ping, string> next,
            CancellationToken cancellationToken)
        {
            return next(request, cancellationToken);
        }
    }
}
";

  private const string TwiceSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorBehavior(typeof(App.TwiceBehavior))]

namespace App
{
    public sealed class Ping : IRequest<string>
    {
    }

    public sealed class TokenHandler : IRequestHandler<Ping, string>
    {
        public static int Count;
        public string Token { get; } = System.Guid.NewGuid().ToString();

        public TokenHandler()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken)
            => ValueTask.FromResult(Token);
    }

    public sealed class TwiceBehavior : IPipelineBehavior<Ping, string>
    {
        public static int Count;

        public TwiceBehavior()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public async ValueTask<string> Handle(
            Ping request,
            MessageHandlerDelegate<Ping, string> next,
            CancellationToken cancellationToken)
        {
            string first = await next(request, cancellationToken).ConfigureAwait(false);
            string second = await next(request, cancellationToken).ConfigureAwait(false);
            return first + ""|"" + second;
        }
    }
}
";

  private const string VoidSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorBehavior(typeof(App.NopBehavior))]

namespace App
{
    public sealed class Nop : IRequest
    {
    }

    public sealed class NopHandler : IRequestHandler<Nop>
    {
        public static int Count;

        public NopHandler()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public ValueTask Handle(Nop request, CancellationToken cancellationToken)
        {
            return default;
        }
    }

    public sealed class NopBehavior : IPipelineBehavior<Nop, Unit>
    {
        public static int Count;

        public NopBehavior()
        {
            System.Threading.Interlocked.Increment(ref Count);
        }

        public ValueTask<Unit> Handle(
            Nop request,
            MessageHandlerDelegate<Nop, Unit> next,
            CancellationToken cancellationToken)
        {
            return next(request, cancellationToken);
        }
    }
}
";
}
