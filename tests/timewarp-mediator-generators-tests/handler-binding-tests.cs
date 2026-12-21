#region Purpose
// Discovery binds every handler interface on a class and skips interfaces a concrete base handler already binds.
#endregion

public class HandlerBindingTests
{
  [Fact]
  public async Task MultiInterfaceHandler_HandlesEveryNotification()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    IPublisher publisher = serviceScope.ServiceProvider.GetRequiredService<IPublisher>();
    BindingLog.Events.Clear();

    await publisher.Publish(new OrderPlaced());
    await publisher.Publish(new OrderShipped());

    BindingLog.Events.ShouldBe(new[] { "order:placed", "order:shipped" });
  }

  [Fact]
  public async Task MultiInterfaceHandler_HandlesEveryRequest()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();
    BindingLog.Events.Clear();

    (await sender.Send(new GetOrderCount())).ShouldBe(3);
    (await sender.Send(new GetOrderLabel())).ShouldBe("order");
    await sender.Send(new ArchiveOrder());

    BindingLog.Events.ShouldBe(new[] { "order:archived" });
  }

  [Fact]
  public void MultiInterfaceHandler_RegistersTheConcreteHandlerOnly()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();

    serviceScope.ServiceProvider.GetRequiredService<OrderHandler>().ShouldBeOfType<OrderHandler>();
    serviceScope.ServiceProvider.GetService<INotificationHandler<OrderPlaced>>().ShouldBeNull();
    serviceScope.ServiceProvider.GetService<INotificationHandler<OrderShipped>>().ShouldBeNull();
    serviceScope.ServiceProvider.GetService<IRequestHandler<GetOrderCount, int>>().ShouldBeNull();
    serviceScope.ServiceProvider.GetService<IRequestHandler<GetOrderLabel, string>>().ShouldBeNull();
    serviceScope.ServiceProvider.GetService<IRequestHandler<ArchiveOrder>>().ShouldBeNull();
  }

  [Fact]
  public async Task DerivedHandler_DoesNotRebindInheritedInterfaces()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    IMediator mediator = serviceScope.ServiceProvider.GetRequiredService<IMediator>();
    BindingLog.Events.Clear();

    await mediator.Publish(new InvoiceRaised());
    await mediator.Publish(new InvoicePaid());
    decimal total = await mediator.Send(new GetInvoiceTotal());

    total.ShouldBe(42m);
    BindingLog.Events.ShouldBe(new[] { "invoice:raised:InvoiceHandler", "invoice:paid" });
    serviceScope.ServiceProvider.GetRequiredService<InvoiceHandler>().ShouldBeOfType<InvoiceHandler>();
    serviceScope.ServiceProvider.GetRequiredService<AuditedInvoiceHandler>().ShouldBeOfType<AuditedInvoiceHandler>();
    serviceScope.ServiceProvider.GetService<INotificationHandler<InvoiceRaised>>().ShouldBeNull();
    serviceScope.ServiceProvider.GetService<INotificationHandler<InvoicePaid>>().ShouldBeNull();
  }

  [Fact]
  public async Task AbstractGenericBase_DerivedHandlerBinds()
  {
    using ServiceProvider serviceProvider = CreateProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    IPublisher publisher = serviceScope.ServiceProvider.GetRequiredService<IPublisher>();
    BindingLog.Events.Clear();

    await publisher.Publish(new RefundIssued());

    BindingLog.Events.ShouldBe(new[] { "refund:RefundIssuedHandler" });
  }

  [Fact]
  public async Task ScopedHandler_StaysInsideTheScope()
  {
    ServiceCollection serviceCollection = new();
    serviceCollection.AddGeneratedMediator();
    await using ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
    using IServiceScope firstServiceScope = serviceProvider.CreateScope();
    using IServiceScope secondServiceScope = serviceProvider.CreateScope();
    ISender firstSender = firstServiceScope.ServiceProvider.GetRequiredService<ISender>();
    ISender secondSender = secondServiceScope.ServiceProvider.GetRequiredService<ISender>();

    Guid firstToken = await firstSender.Send(new ScopedToken());
    Guid firstAgain = await firstSender.Send(new ScopedToken());
    Guid secondToken = await secondSender.Send(new ScopedToken());

    firstAgain.ShouldBe(firstToken);
    secondToken.ShouldNotBe(firstToken);
    firstServiceScope.ServiceProvider.GetRequiredService<ScopedTokenHandler>().Token.ShouldBe(firstToken);
  }

  [Fact]
  public void Manifest_ListsEachBinding()
  {
    const string bindings = "TimeWarp.Mediator.Generators.Tests.Bindings.";
    ManifestDocument manifestDocument = ManifestDocument.Parse(MediatorManifest.Json);
    manifestDocument.Request(bindings + "GetOrderCount").Handler.ShouldBe(bindings + "OrderHandler");
    manifestDocument.Request(bindings + "GetOrderLabel").Handler.ShouldBe(bindings + "OrderHandler");
    manifestDocument.Request(bindings + "ArchiveOrder").Handler.ShouldBe(bindings + "OrderHandler");
    manifestDocument.Notification(bindings + "OrderShipped").Handlers.ShouldBe(new[] { bindings + "OrderHandler" });
    manifestDocument.Notification(bindings + "InvoicePaid").Handlers.ShouldBe(new[] { bindings + "AuditedInvoiceHandler" });
    manifestDocument.Requests.Select(manifestRequest => manifestRequest.Handler).ShouldNotContain(bindings + "AuditedInvoiceHandler");
  }

  private static ServiceProvider CreateProvider()
  {
    ServiceCollection serviceCollection = new();
    serviceCollection.AddGeneratedMediator();
    return serviceCollection.BuildServiceProvider();
  }
}