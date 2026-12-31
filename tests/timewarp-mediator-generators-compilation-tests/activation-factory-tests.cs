#region Purpose
// Exercise direct activation through stock DI, including constructors imported from a member assembly.
#endregion

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed class ActivationFactoryTests
{
  [Fact]
  public async Task MemberScope_UsesOnlyFactories_AndClosesBehaviorDependencies()
  {
    byte[] image = HostCompiler.CompileLibraryImage("FactoryMember", Member);
    HostCompilation host = HostCompiler.Compile("FactoryHost", Host, MetadataReference.CreateFromImage(image));
    host.Problems().ShouldBeEmpty();
    string registration = host.Compilation.SyntaxTrees.Single(tree =>
        tree.FilePath.EndsWith("MediatorServiceCollectionExtensions.g.cs", StringComparison.Ordinal)).ToString();
    registration.ShouldContain("static sp => new global::App.PlainHandler()");
    registration.ShouldContain("GetRequiredService<global::System.Collections.Generic.IEnumerable<global::Lib.Ping>>");
    registration.ShouldNotContain(">(services);");

    Assembly assembly = host.Load(image);
    ServiceCollection services = new();
    Type entry = assembly.GetType("App.Entry", true)!;
    entry.GetMethod("Register")!.Invoke(null, [services]);
    foreach (ServiceDescriptor descriptor in services)
    {
      descriptor.ImplementationFactory.ShouldNotBeNull();
      string name = descriptor.ServiceType.Name;
      bool transient = name is "Mediator" or "IMediator" or "ISender" or "IPublisher"
          or "ISender`1" or "IPublisher`1" or "Sender_Client" or "Publisher_Client";
      descriptor.Lifetime.ShouldBe(transient ? ServiceLifetime.Transient : ServiceLifetime.Scoped);
    }

    services.AddKeyedSingleton<string>("route", "keyed");
    services.AddSingleton(new List<string>());
    await using ServiceProvider provider = services.BuildServiceProvider();
    using IServiceScope scope = provider.CreateScope();
    IServiceProvider sp = scope.ServiceProvider;
    sp.GetRequiredService<IMediator>().ShouldNotBeSameAs(sp.GetRequiredService<IMediator>());
    sp.GetRequiredService<ISender>().ShouldNotBeNull();
    sp.GetRequiredService<IPublisher>().ShouldNotBeNull();
    Task<string> run = (Task<string>)entry.GetMethod("Run")!.Invoke(null, [sp])!;
    (await run).ShouldBe("keyed:7:none");
    sp.GetRequiredService<List<string>>().ShouldBe(new[] { "pipeline", "published" });
  }

  [Theory]
  [InlineData(false, "empty")]
  [InlineData(true, "registered")]
  public async Task Overloads_UseTheLongestResolvableConstructor(bool register, string expected)
  {
    Assembly assembly = HostCompiler.Compile("Overloads", Overloads).Load();
    using ServiceProvider provider = HostCompilation.Provider(assembly, services =>
    {
      if (register)
      {
        services.AddSingleton("registered");
      }
    });
    using IServiceScope scope = provider.CreateScope();
    IRequest<string> request = (IRequest<string>)Activator.CreateInstance(assembly.GetType("App.Query", true)!)!;
    (await scope.ServiceProvider.GetRequiredService<ISender>().Send(request)).ShouldBe(expected);
  }

  [Fact]
  public void ValidateOnBuild_DefersMissingFactoryDependencyUntilResolution()
  {
    Assembly assembly = HostCompiler.Compile("Validation", FactoryCases).Load();
    Type handler = assembly.GetType("App.RequiredHandler", true)!;
    ServiceCollection services = new();
    HostCompilation.AddGenerated(assembly, services);
    ServiceDescriptor descriptor = services.Single(service => service.ServiceType == handler);
    descriptor.ImplementationType.ShouldBeNull();
    descriptor.ImplementationFactory.ShouldNotBeNull();

    using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
    using IServiceScope scope = provider.CreateScope();
    Should.Throw<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService(handler))
        .Message.ShouldContain("System.String");
  }

  [Fact]
  public async Task DisjointOverloads_SelectOneServiceAndRejectAmbiguity()
  {
    Assembly assembly = HostCompiler.Compile("Disjoint", FactoryCases).Load();
    using ServiceProvider single = HostCompilation.Provider(assembly, services => services.AddSingleton("selected"));
    using IServiceScope singleScope = single.CreateScope();
    IRequest<string> request = (IRequest<string>)Activator.CreateInstance(assembly.GetType("App.Query", true)!)!;
    (await singleScope.ServiceProvider.GetRequiredService<ISender>().Send(request)).ShouldBe("selected");

    using ServiceProvider both = HostCompilation.Provider(assembly, services =>
    {
      services.AddSingleton("selected");
      services.AddSingleton(new List<string>());
    });
    using IServiceScope bothScope = both.CreateScope();
    Type handler = assembly.GetType("App.Handler", true)!;
    Should.Throw<InvalidOperationException>(() => bothScope.ServiceProvider.GetRequiredService(handler))
        .Message.ShouldContain("Ambiguous constructors");
  }

  private const string FactoryCases = """
      using System.Collections.Generic;
      using System.Threading;
      using System.Threading.Tasks;
      using TimeWarp.Mediator;
      namespace App;
      public sealed class Note : INotification { }
      public sealed class RequiredHandler(string value) : INotificationHandler<Note>
      {
          public ValueTask Handle(Note notification, CancellationToken cancellationToken)
          {
              System.ArgumentNullException.ThrowIfNull(value);
              return default;
          }
      }
      public sealed class Query : IRequest<string> { }
      public sealed class Handler : IRequestHandler<Query, string>
      {
          private readonly string result;
          public Handler(List<string> items) => result = "list";
          public Handler(string value) => result = value;
          public ValueTask<string> Handle(Query request, CancellationToken cancellationToken) => new(result);
      }
      """;

  private const string Overloads = """
      using TimeWarp.Mediator;
      namespace App;
      public sealed class Query : IRequest<string> { }
      public sealed class Handler : IRequestHandler<Query, string>
      {
          private readonly string result;
          public Handler() => result = "empty";
          public Handler(string value) => result = value;
          public System.Threading.Tasks.ValueTask<string> Handle(Query request, System.Threading.CancellationToken cancellationToken)
              => new(result);
      }
      """;

  private const string Member = """
      using System;
      using System.Collections.Generic;
      using System.Threading;
      using System.Threading.Tasks;
      using Microsoft.Extensions.DependencyInjection;
      using TimeWarp.Mediator;
      [assembly: MediatorAssembly]
      [assembly: MediatorBehavior(typeof(Lib.Pass<,>), Scope = typeof(Lib.Client))]
      namespace Lib;
      public sealed class Client { }
      [MediatorScope(typeof(Client))]
      public sealed class Ping : IRequest<string> { }
      [MediatorScope(typeof(Client))]
      public sealed class PingHandler : IRequestHandler<Ping, string>
      {
          private readonly string result;
          public PingHandler(IServiceProvider sp, List<string> log, IEnumerable<Ping> items, Client? client = null)
              => throw new Exception("wrong overload");
          [ActivatorUtilitiesConstructor]
          public PingHandler([FromKeyedServices("route")] string route, int count = 7, Client? client = null)
              => result = $"{route}:{count}:{(client is null ? "none" : "client")}";
          public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) => new(result);
      }
      public sealed class Pass<T, R>(IEnumerable<T> items, List<string> log) : IPipelineBehavior<T, R> where T : notnull
      {
          public ValueTask<R> Handle(T request, MessageHandlerDelegate<T, R> next, CancellationToken cancellationToken)
          {
              ArgumentNullException.ThrowIfNull(items);
              log.Add("pipeline");
              return next(request, cancellationToken);
          }
      }
      [MediatorScope(typeof(Client))]
      public sealed class Note : INotification { }
      [MediatorScope(typeof(Client))]
      public sealed class Listener(List<string> log) : INotificationHandler<Note>
      {
          public ValueTask Handle(Note notification, CancellationToken cancellationToken)
          {
              log.Add("published");
              return default;
          }
      }
      """;

  private const string Host = """
      using System;
      using System.Threading;
      using System.Threading.Tasks;
      using Microsoft.Extensions.DependencyInjection;
      using TimeWarp.Mediator;
      using TimeWarp.Mediator.Generated;
      using Lib;
      namespace App;
      public sealed class Plain : IRequest<int> { }
      public sealed class PlainHandler : IRequestHandler<Plain, int>
      {
          public ValueTask<int> Handle(Plain request, CancellationToken cancellationToken) => new(1);
      }
      public static class Entry
      {
          public static void Register(IServiceCollection services) => services.AddGeneratedMediator().AddGeneratedMediator<Client>();
          public static async Task<string> Run(IServiceProvider sp)
          {
              await sp.GetRequiredService<ISender>().Send(new Plain());
              string value = await sp.GetRequiredService<ISender<Client>>().Send(new Ping());
              await sp.GetRequiredService<IPublisher<Client>>().Publish(new Note());
              return value;
          }
      }
      """;
}
