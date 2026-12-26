#region Purpose
// Multi-type publish resume: incomplete, throwing, faulted, and canceled handlers, and one shared cache slot.
#endregion

#region Design
// Existing order tests complete every handler synchronously, so they never enter PublishTypedRest
// or the fast-path catch. The resume host has three notification types. The slot count is read from
// HandlerCache because a scoped registration returns one instance either way.
#endregion

using System.Threading;

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed class PublishResumeTests
{
  [Fact]
  public async Task SynchronousThrow_FaultsBothPublishOverloads_InEveryHostShape()
  {
    await CheckHost("SingleHandler", "");
    await CheckHost("MultipleHandlers", """
        public sealed class SecondHandler : INotificationHandler<DerivedNote>
        {
            public ValueTask Handle(DerivedNote notification, CancellationToken cancellationToken) => default;
        }
        """);
    await CheckHost("MultipleNotifications", """
        public sealed class Other : INotification { }
        public sealed class OtherHandler : INotificationHandler<Other>
        {
            public ValueTask Handle(Other notification, CancellationToken cancellationToken) => default;
        }
        """);

    static async Task CheckHost(string name, string extra)
    {
      HostCompilation compiled = HostCompiler.Compile(name, ThrowSource + Environment.NewLine + extra);
      Problems(compiled).ShouldBeEmpty();
      Assembly assembly = Load(compiled, name);
      IMediator mediator = CreateMediator(assembly);
      object note = Note(assembly);
      Exception expected = Fault(assembly, "Thrown");

      await CheckFault(PublishTyped(mediator, note), expected);
      await CheckFault(PublishObject(mediator, note), expected);
    }

    static async Task CheckFault(ValueTask pending, Exception expected)
    {
      pending.IsFaulted.ShouldBeTrue();
      Exception surfaced = await Should.ThrowAsync<InvalidOperationException>(async () => await pending);
      surfaced.ShouldBeSameAs(expected);
    }
  }

  [Fact]
  public async Task IncompleteDerivedHandler_RunsLaterHandlersOnceInOrder()
  {
    (IMediator mediator, Assembly assembly) host = Host("IncompleteDerived");
    object note = Note(host.assembly);
    SetMode(host.assembly, "Incomplete");

    await AssertEntry(host.mediator, host.assembly, note, PublishTyped);
    Reset(host.assembly);
    await AssertEntry(host.mediator, host.assembly, note, PublishObject);

    static async Task AssertEntry(
        IMediator mediator,
        Assembly assembly,
        object notification,
        Func<IMediator, object, ValueTask> publish)
    {
      ValueTask pending = publish(mediator, notification);
      pending.IsCompleted.ShouldBeFalse();
      Events(assembly).ShouldBe(new[] { "derived" });

      Complete(assembly);
      await pending;

      Events(assembly).ShouldBe(new[] { "derived", "base", "audit" });
    }
  }

  [Fact]
  public async Task SynchronousThrow_FaultsTheReturnedTask_AndSkipsLaterHandlers()
  {
    (IMediator mediator, Assembly assembly) host = Host("SyncThrowPublish");
    object note = Note(host.assembly);
    SetMode(host.assembly, "SyncThrow");
    Exception fault = Fault(host.assembly, "Thrown");

    await AssertEntry(host.mediator, host.assembly, note, fault, PublishTyped);
    Reset(host.assembly);
    await AssertEntry(host.mediator, host.assembly, note, fault, PublishObject);

    static async Task AssertEntry(
        IMediator mediator,
        Assembly assembly,
        object notification,
        Exception expected,
        Func<IMediator, object, ValueTask> publish)
    {
      ValueTask pending = default;
      Should.NotThrow(() =>
      {
        pending = publish(mediator, notification);
      });
      pending.IsCompleted.ShouldBeTrue();
      pending.IsCompletedSuccessfully.ShouldBeFalse();

      Exception surfaced = await Should.ThrowAsync<InvalidOperationException>(async () => await pending);
      surfaced.ShouldBeSameAs(expected);
      Events(assembly).ShouldBe(new[] { "derived", "base" });
    }
  }

  [Fact]
  public async Task FaultedHandler_SurfacesTheSameException_AndSkipsLaterHandlers()
  {
    (IMediator mediator, Assembly assembly) host = Host("FaultedPublish");
    object note = Note(host.assembly);
    SetMode(host.assembly, "Fault");
    Exception fault = Fault(host.assembly, "Faulted");

    await AssertEntry(host.mediator, host.assembly, note, fault, PublishTyped);
    Reset(host.assembly);
    await AssertEntry(host.mediator, host.assembly, note, fault, PublishObject);

    static async Task AssertEntry(
        IMediator mediator,
        Assembly assembly,
        object notification,
        Exception expected,
        Func<IMediator, object, ValueTask> publish)
    {
      ValueTask pending = publish(mediator, notification);
      Exception surfaced = await Should.ThrowAsync<InvalidOperationException>(async () => await pending);
      surfaced.ShouldBeSameAs(expected);
      Events(assembly).ShouldBe(new[] { "derived", "base" });
    }
  }

  [Fact]
  public async Task CanceledHandler_SurfacesCancellation_AndSkipsLaterHandlers()
  {
    (IMediator mediator, Assembly assembly) host = Host("CanceledPublish");
    object note = Note(host.assembly);
    SetMode(host.assembly, "Cancel");
    CancellationToken token = Token(host.assembly);

    await AssertEntry(host.mediator, host.assembly, note, token, PublishTyped);
    Reset(host.assembly);
    await AssertEntry(host.mediator, host.assembly, note, token, PublishObject);

    static async Task AssertEntry(
        IMediator mediator,
        Assembly assembly,
        object notification,
        CancellationToken expected,
        Func<IMediator, object, ValueTask> publish)
    {
      ValueTask pending = publish(mediator, notification);
      OperationCanceledException surfaced = await Should.ThrowAsync<OperationCanceledException>(async () => await pending);
      surfaced.CancellationToken.ShouldBe(expected);
      Events(assembly).ShouldBe(new[] { "derived", "base" });
    }
  }

  [Fact]
  public async Task SharedRequestAndNotificationHandler_UsesOneCacheSlot()
  {
    HostCompilation compiled = HostCompiler.Compile("SharedSlot", SharedSource);
    Problems(compiled).ShouldBeEmpty();
    string generated = compiled.Compilation.SyntaxTrees
        .Single(tree => tree.FilePath.Contains("Mediator.g.cs", StringComparison.Ordinal))
        .GetText()
        .ToString();
    int cacheStart = generated.IndexOf("sealed class HandlerCache", StringComparison.Ordinal);
    cacheStart.ShouldBeGreaterThanOrEqualTo(0);
    string cache = generated[cacheStart..];
    Count(cache, "GetRequiredService<global::App.SharedHandler>").ShouldBe(1);
    cache.ShouldNotContain("SharedHandler2");

    Assembly assembly = Load(compiled, "SharedSlot");
    IMediator mediator = CreateMediator(assembly);
    object? response = await mediator.Send(Activator.CreateInstance(assembly.GetType("App.Ping", true)!)!);
    object note = Activator.CreateInstance(assembly.GetType("App.DerivedNote", true)!)!;

    response.ShouldBe("ok");
    await PublishTyped(mediator, note);
    Events(assembly, "App.Log").ShouldBe(new[] { "derived", "base" });
    Clear(assembly);
    await mediator.Publish(note);
    Events(assembly, "App.Log").ShouldBe(new[] { "derived", "base" });
    ((int)assembly.GetType("App.Log", true)!.GetField("Sends")!.GetValue(null)!).ShouldBe(1);
  }

  private static (IMediator Mediator, Assembly Assembly) Host(string assemblyName)
  {
    HostCompilation compiled = HostCompiler.Compile(assemblyName, ResumeSource);
    Problems(compiled).ShouldBeEmpty();
    Assembly assembly = Load(compiled, assemblyName);
    return (CreateMediator(assembly), assembly);
  }

  private static ValueTask PublishTyped(IMediator mediator, object notification)
  {
    MethodInfo open = typeof(IPublisher)
        .GetMethods(BindingFlags.Public | BindingFlags.Instance)
        .Single(method => method.Name == "Publish" && method.IsGenericMethodDefinition);
    MethodInfo closed = open.MakeGenericMethod(notification.GetType());
    try
    {
      return (ValueTask)closed.Invoke(mediator, new object[] { notification, CancellationToken.None })!;
    }
    catch (TargetInvocationException exception)
    {
      throw exception.InnerException ?? exception;
    }
  }

  private static ValueTask PublishObject(IMediator mediator, object notification)
  {
    return mediator.Publish(notification);
  }

  private static object Note(Assembly assembly)
  {
    return Activator.CreateInstance(assembly.GetType("Notes.DerivedNote", true)!)!;
  }

  private static void SetMode(Assembly assembly, string mode)
  {
    Type gate = assembly.GetType("Notes.Gate", true)!;
    int value = (int)gate.GetField(mode)!.GetRawConstantValue()!;
    gate.GetField("Mode")!.SetValue(null, value);
  }

  private static Exception Fault(Assembly assembly, string field)
  {
    return (Exception)assembly.GetType("Notes.Gate", true)!.GetField(field)!.GetValue(null)!;
  }

  private static CancellationToken Token(Assembly assembly)
  {
    object source = assembly.GetType("Notes.Gate", true)!.GetField("Canceled")!.GetValue(null)!;
    return (CancellationToken)source.GetType().GetProperty("Token")!.GetValue(source)!;
  }

  private static void Complete(Assembly assembly)
  {
    object hold = assembly.GetType("Notes.Gate", true)!.GetField("Hold")!.GetValue(null)!;
    hold.GetType().GetMethod("SetResult")!.Invoke(hold, new object[] { true });
  }

  private static void Reset(Assembly assembly)
  {
    assembly.GetType("Notes.Gate", true)!.GetMethod("Reset")!.Invoke(null, null);
  }

  private static string[] Events(Assembly assembly, string typeName = "Notes.Gate")
  {
    Type log = assembly.GetType(typeName, true)!;
    return ((List<string>)log.GetField("Events")!.GetValue(null)!).ToArray();
  }

  private static void Clear(Assembly assembly)
  {
    assembly.GetType("App.Log", true)!.GetField("Events")!.SetValue(null, new List<string>());
  }

  private static int Count(string text, string value)
  {
    int count = 0;
    int index = 0;
    while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
    {
      count++;
      index += value.Length;
    }

    return count;
  }

  private static Diagnostic[] Problems(HostCompilation host)
  {
    return host.Diagnostics.Where(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning).ToArray();
  }

  private static readonly List<object> Roots = new();

  private static IMediator CreateMediator(Assembly assembly)
  {
    ServiceCollection services = new();
    MethodInfo add = assembly
        .GetType("TimeWarp.Mediator.Generated.TimeWarpMediatorGeneratedServiceCollectionExtensions", true)!
        .GetMethods(BindingFlags.Public | BindingFlags.Static)
        .Single(method => method.Name == "AddGeneratedMediator" && !method.IsGenericMethod);
    add.Invoke(null, new object[] { services });
    ServiceProvider provider = services.BuildServiceProvider();
    IServiceScope scope = provider.CreateScope();
    Roots.Add(provider);
    Roots.Add(scope);
    Type mediatorType = assembly.GetType(HostCompiler.DefaultNamespace + ".Mediator", true)!;
    return (IMediator)scope.ServiceProvider.GetRequiredService(mediatorType);
  }

  private static Assembly Load(HostCompilation host, string assemblyName)
  {
    using MemoryStream stream = new();
    EmitResult result = host.Compilation.Emit(stream);
    result.Success.ShouldBeTrue(string.Join(Environment.NewLine, result.Diagnostics));
    stream.Position = 0;
    AssemblyLoadContext context = new(assemblyName, isCollectible: true);
    return context.LoadFromStream(stream);
  }

  private const string ThrowSource = """
using System;
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Notes;

public static class Gate
{
    public static readonly InvalidOperationException Thrown = new InvalidOperationException("sync");
}

public sealed class DerivedNote : INotification { }

public sealed class FirstHandler : INotificationHandler<DerivedNote>
{
    public ValueTask Handle(DerivedNote notification, CancellationToken cancellationToken) => throw Gate.Thrown;
}
""";

  // DerivedNote, BaseNote, and IAudited. Order is derived, then base, then audit.
  private const string ResumeSource = """
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Notes
{
    public static class Gate
    {
        public const int Incomplete = 1;
        public const int SyncThrow = 2;
        public const int Fault = 3;
        public const int Cancel = 4;
        public static int Mode;
        public static TaskCompletionSource<bool> Hold = NewHold();
        public static readonly InvalidOperationException Thrown = new InvalidOperationException("sync");
        public static readonly InvalidOperationException Faulted = new InvalidOperationException("fault");
        public static readonly CancellationTokenSource Canceled = CreateCanceled();
        public static readonly List<string> Events = new List<string>();

        public static void Reset()
        {
            Events.Clear();
            Hold = NewHold();
        }

        private static TaskCompletionSource<bool> NewHold()
        {
            return new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        private static CancellationTokenSource CreateCanceled()
        {
            CancellationTokenSource source = new CancellationTokenSource();
            source.Cancel();
            return source;
        }
    }

    public interface IAudited : INotification
    {
    }

    public class BaseNote : INotification
    {
    }

    public sealed class DerivedNote : BaseNote, IAudited
    {
    }

    public sealed class DerivedHandler : INotificationHandler<DerivedNote>
    {
        public ValueTask Handle(DerivedNote notification, CancellationToken cancellationToken)
        {
            Gate.Events.Add("derived");
            if (Gate.Mode == Gate.Incomplete)
            {
                return new ValueTask(Gate.Hold.Task);
            }

            return default;
        }
    }

    public sealed class BaseHandler : INotificationHandler<BaseNote>
    {
        public ValueTask Handle(BaseNote notification, CancellationToken cancellationToken)
        {
            Gate.Events.Add("base");
            if (Gate.Mode == Gate.SyncThrow)
            {
                throw Gate.Thrown;
            }

            if (Gate.Mode == Gate.Fault)
            {
                return ValueTask.FromException(Gate.Faulted);
            }

            if (Gate.Mode == Gate.Cancel)
            {
                return ValueTask.FromCanceled(Gate.Canceled.Token);
            }

            return default;
        }
    }

    public sealed class AuditHandler : INotificationHandler<IAudited>
    {
        public ValueTask Handle(IAudited notification, CancellationToken cancellationToken)
        {
            Gate.Events.Add("audit");
            return default;
        }
    }
}
""";

  private const string SharedSource = """
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace App
{
    public static class Log
    {
        public static int Sends;
        public static List<string> Events = new List<string>();
    }

    public sealed class Ping : IRequest<string>
    {
    }

    public class BaseNote : INotification
    {
    }

    public sealed class DerivedNote : BaseNote
    {
    }

    public sealed class SharedHandler : IRequestHandler<Ping, string>, INotificationHandler<BaseNote>
    {
        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken)
        {
            Log.Sends++;
            return new ValueTask<string>("ok");
        }

        public ValueTask Handle(BaseNote notification, CancellationToken cancellationToken)
        {
            Log.Events.Add("base");
            return default;
        }
    }

    public sealed class DerivedHandler : INotificationHandler<DerivedNote>
    {
        public ValueTask Handle(DerivedNote notification, CancellationToken cancellationToken)
        {
            Log.Events.Add("derived");
            return default;
        }
    }
}
""";
}
