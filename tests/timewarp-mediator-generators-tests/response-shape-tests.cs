#region Purpose
// #68: IRequestHandler<T, Unit> dispatches as response-returning, IRequestHandler<T> stays void, and
// array / List<T> query handlers are discovered, dispatched, and wrapped by behaviors.
#endregion

using GeneratedMediator = TimeWarp.Mediator.Generated.Mediator;

public class ResponseShapeTests
{
  [Fact]
  public void AddGeneratedMediator_RegistersConcreteHandlersOnly()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();

    serviceScope.ServiceProvider.GetRequiredService<CreateWidgetHandler>().ShouldBeOfType<CreateWidgetHandler>();
    serviceScope.ServiceProvider.GetRequiredService<ArchiveWidgetHandler>().ShouldBeOfType<ArchiveWidgetHandler>();
    serviceScope.ServiceProvider.GetService<IRequestHandler<CreateWidget, Unit>>().ShouldBeNull();
    serviceScope.ServiceProvider.GetService<IRequestHandler<ArchiveWidget>>().ShouldBeNull();
  }

  [Fact]
  public async Task Send_ExplicitUnitCommand_ReturnsHandlerResponse()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    GeneratedMediator generatedMediator = serviceScope.ServiceProvider.GetRequiredService<GeneratedMediator>();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();
    CreateWidgetHandler.Created.Clear();

    ValueTask<Unit> monomorphic = generatedMediator.Send(new CreateWidget { Name = "a" });
    Unit directUnit = await monomorphic;
    Unit viaSenderUnit = await sender.Send(new CreateWidget { Name = "b" });
    object? boxed = await sender.Send((object) new CreateWidget { Name = "c" });

    directUnit.ShouldBe(Unit.Value);
    viaSenderUnit.ShouldBe(Unit.Value);
    boxed.ShouldBe(Unit.Value);
    CreateWidgetHandler.Created.ShouldBe(new[] { "a", "b", "c" });
  }

  [Fact]
  public async Task Send_VoidCommand_StaysVoid()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();
    ArchiveWidgetHandler.Archived.Clear();

    await sender.Send(new ArchiveWidget { Name = "old" });
    object? boxed = await sender.Send((object) new ArchiveWidget { Name = "older" });

    boxed.ShouldBe(Unit.Value);
    ArchiveWidgetHandler.Archived.ShouldBe(new[] { "old", "older" });
  }

  [Fact]
  public async Task Send_ArrayQuery_IsDiscoveredAndDispatches()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    GeneratedMediator generatedMediator = serviceScope.ServiceProvider.GetRequiredService<GeneratedMediator>();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();

    serviceScope.ServiceProvider.GetRequiredService<SearchWidgetsHandler>().ShouldBeOfType<SearchWidgetsHandler>();
    serviceScope.ServiceProvider.GetService<IRequestHandler<SearchWidgets, string[]>>().ShouldBeNull();

    string[] direct = await generatedMediator.Send(new SearchWidgets { Prefix = "w" });
    string[] viaSender = await sender.Send(new SearchWidgets { Prefix = "x" });
    object? boxed = await sender.Send((object) new SearchWidgets { Prefix = "y" });

    direct.ShouldBe(new[] { "w-1", "w-2" });
    viaSender.ShouldBe(new[] { "x-1", "x-2" });
    boxed.ShouldBe(new[] { "y-1", "y-2" });
  }

  [Fact]
  public async Task Send_ListQuery_IsDiscoveredAndDispatches()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();

    List<string> widgets = await sender.Send(new ListWidgets { Count = 2 });

    widgets.ShouldBe(new[] { "widget-1", "widget-2" });
  }

  [Fact]
  public async Task ArrayQuery_BehaviorsCloseOverArrayResponse()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();
    PipelineLog.Clear();

    await sender.Send(new SearchWidgets { Prefix = "p" });

    PipelineLog.Events.ShouldBe(new[]
    {
            "outer-before",
            "inner-before",
            "array-before",
            "handler",
            "array-after",
            "inner-after",
            "outer-after",
        });
    serviceScope.ServiceProvider.GetRequiredService<SearchWidgetsAuditBehavior>().ShouldBeOfType<SearchWidgetsAuditBehavior>();
    serviceScope.ServiceProvider.GetService<IPipelineBehavior<SearchWidgets, string[]>>().ShouldBeNull();
  }

  [Fact]
  public async Task ExplicitUnitCommand_UnitBehaviorsStillWrapHandler()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();
    PipelineLog.Clear();

    await sender.Send(new CreateWidget { Name = "wrapped" });

    PipelineLog.Events.ShouldBe(new[] { "outer-before", "inner-before", "handler", "inner-after", "outer-after" });
    ManifestDocument.Parse(MediatorManifest.Json)
        .Request("TimeWarp.Mediator.Generators.Tests.Responses.CreateWidget")
        .Behaviors.ShouldContain("TimeWarp.Mediator.Generators.Tests.State.UnitOnlyBehavior<TimeWarp.Mediator.Generators.Tests.Responses.CreateWidget>");
  }

  [Fact]
  public void Manifest_RecordsResponseShapes()
  {
    ManifestDocument manifestDocument = ManifestDocument.Parse(MediatorManifest.Json);
    ManifestRequest searchManifestRequest = manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Responses.SearchWidgets");
    searchManifestRequest.Response.ShouldBe("string[]");
    searchManifestRequest.Kind.ShouldBe("Query");
    searchManifestRequest.Behaviors.ShouldContain("TimeWarp.Mediator.Generators.Tests.Responses.SearchWidgetsAuditBehavior");
    ManifestRequest listManifestRequest = manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Responses.ListWidgets");
    listManifestRequest.Response.ShouldBe("System.Collections.Generic.List<string>");
    listManifestRequest.Kind.ShouldBe("Query");
    ManifestRequest createManifestRequest = manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Responses.CreateWidget");
    createManifestRequest.Response.ShouldBe("TimeWarp.Mediator.Unit");
    createManifestRequest.Kind.ShouldBe("Command");
    manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Responses.ArchiveWidget").Kind.ShouldBe("Command");
  }

  private static ServiceProvider CreateProvider()
  {
    ServiceCollection serviceCollection = new();
    serviceCollection.AddGeneratedMediator();
    return serviceCollection.BuildServiceProvider();
  }
}