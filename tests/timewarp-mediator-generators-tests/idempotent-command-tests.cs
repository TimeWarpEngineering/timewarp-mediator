#region Purpose
// IIdempotentCommand (void + generic) is registered by AddGeneratedMediator and dispatched like ICommand.
#endregion

public class IdempotentCommandTests
{
  [Fact]
  public void Contracts_IdempotentCommandIsCommandAndIdempotent()
  {
    typeof(ICommand<string>).IsAssignableFrom(typeof(UpsertSetting)).ShouldBeTrue();
    typeof(IIdempotent).IsAssignableFrom(typeof(UpsertSetting)).ShouldBeTrue();
    typeof(ICommand).IsAssignableFrom(typeof(ResetSetting)).ShouldBeTrue();
    typeof(IIdempotent).IsAssignableFrom(typeof(ResetSetting)).ShouldBeTrue();
    typeof(IIdempotent).IsAssignableFrom(typeof(GetSetting)).ShouldBeTrue();
  }

  [Fact]
  public void AddGeneratedMediator_RegistersConcreteIdempotentHandlersOnly()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();

    serviceScope.ServiceProvider.GetRequiredService<UpsertSettingHandler>().ShouldBeOfType<UpsertSettingHandler>();
    serviceScope.ServiceProvider.GetRequiredService<ResetSettingHandler>().ShouldBeOfType<ResetSettingHandler>();
    serviceScope.ServiceProvider.GetService<IRequestHandler<UpsertSetting, string>>().ShouldBeNull();
    serviceScope.ServiceProvider.GetService<IRequestHandler<ResetSetting>>().ShouldBeNull();
  }

  [Fact]
  public async Task Send_GenericIdempotentCommand_ReachesHandler()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();

    string result = await sender.Send(new UpsertSetting { Key = "theme", Value = "dark" });

    result.ShouldBe("theme=dark");
  }

  [Fact]
  public async Task Send_VoidIdempotentCommand_ReachesHandler()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();
    ResetSettingHandler.Resets.Clear();

    await sender.Send(new ResetSetting { Key = "theme" });

    ResetSettingHandler.Resets.ShouldBe(new[] { "theme" });
  }

  [Fact]
  public async Task SendObject_IdempotentCommands_UseGeneratedSwitch()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();
    ResetSettingHandler.Resets.Clear();

    object? generic = await sender.Send((object) new UpsertSetting { Key = "a", Value = "b" });
    object? unit = await sender.Send((object) new ResetSetting { Key = "a" });

    generic.ShouldBe("a=b");
    unit.ShouldBe(Unit.Value);
    ResetSettingHandler.Resets.ShouldBe(new[] { "a" });
  }

  [Fact]
  public async Task Send_Query_StillReachesHandler()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();

    string result = await sender.Send(new GetSetting { Key = "theme" });

    result.ShouldBe("value-of-theme");
  }

  [Fact]
  public void Manifest_RecordsIdempotentCommands()
  {
    ManifestDocument manifestDocument = ManifestDocument.Parse(MediatorManifest.Json);
    ManifestRequest upsertManifestRequest = manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Idempotency.UpsertSetting");
    upsertManifestRequest.Response.ShouldBe("string");
    upsertManifestRequest.Kind.ShouldBe("IdempotentCommand");
    upsertManifestRequest.Handler.ShouldBe("TimeWarp.Mediator.Generators.Tests.Idempotency.UpsertSettingHandler");
    ManifestRequest resetManifestRequest = manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Idempotency.ResetSetting");
    resetManifestRequest.Response.ShouldBe("TimeWarp.Mediator.Unit");
    resetManifestRequest.Kind.ShouldBe("IdempotentCommand");
    resetManifestRequest.Handler.ShouldBe("TimeWarp.Mediator.Generators.Tests.Idempotency.ResetSettingHandler");
    manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Idempotency.GetSetting").Kind.ShouldBe("Query");
  }

  private static ServiceProvider CreateProvider()
  {
    ServiceCollection serviceCollection = new();
    serviceCollection.AddGeneratedMediator();
    return serviceCollection.BuildServiceProvider();
  }
}