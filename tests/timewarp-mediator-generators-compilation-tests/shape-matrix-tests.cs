#region Purpose
// Table-driven host shapes: each compiles under the generator with no warnings or errors and binds
// the handlers the manifest lists (013-012, G-23).
#endregion

#region Design
// One row per source shape; the row names the request/notification bindings it must produce, so a
// shape that compiles but silently drops a handler still fails. There is one emission.
#endregion

extern alias analyzer;

using Analyzer = analyzer::TimeWarp.Mediator.Analyzers;

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed class ShapeMatrixTests
{
  [Theory]
  [MemberData(nameof(Shapes))]
  public void AnalyzerAndGeneratorAgreeOnBindings(string shape)
  {
    CompareGraphs(ShapeSources[shape].Source).ShouldBeEmpty();
  }

  [Fact]
  public void AnalyzerAndGeneratorAgreeOnMissingDuplicateAndMismatchedHandlers()
  {
    const string source = """
        using System.Threading;
        using System.Threading.Tasks;
        using TimeWarp.Mediator;

        namespace Shapes;
        public sealed class Missing : IRequest<int> { }
        public sealed class Duplicate : IRequest<int> { }
        public sealed class Second : IRequestHandler<Duplicate, int>
        {
          public ValueTask<int> Handle(Duplicate request, CancellationToken cancellationToken) => default;
        }
        public sealed class First : IRequestHandler<Duplicate, int>
        {
          public ValueTask<int> Handle(Duplicate request, CancellationToken cancellationToken) => default;
        }

        public sealed class Client { }
        public sealed class Server { }
        [MediatorScope(typeof(Client))]
        public sealed class Changed : INotification { }
        [MediatorScope(typeof(Server))]
        public sealed class Listener : INotificationHandler<Changed>
        {
          public ValueTask Handle(Changed notification, CancellationToken cancellationToken) => default;
        }
        """;

    CompareGraphs(source).ShouldBe(new[] { "TWM001", "TWM002", "TWM003" });
  }

  // In a generator host the analyzer defers TWM001–003 to the generator. Run its
  // symbol walk directly on the same input so neither side sees the other's output.
  private static string[] CompareGraphs(string source)
  {
    CSharpCompilation input = CSharpCompilation.Create(
        "GraphComparison",
        new[] { CSharpSyntaxTree.ParseText(source, HostCompiler.ParseOptions) },
        HostCompiler.GetBaseReferences(),
        HostCompiler.CompilationOptions);
    input.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ShouldBeEmpty();

    Analyzer.MembershipOptions options = Analyzer.MembershipOptions.Read(
        HostCompiler.CreateOptionsProvider(HostCompiler.DefaultNamespace).GlobalOptions);
    Analyzer.Membership.TryCreate(input, options, options.IsGeneratorHost, default, out Analyzer.Membership membership)
        .ShouldBeTrue();
    Analyzer.MessageGraph graph = Analyzer.MessageGraphBuilder.Build(input, membership, default);

    HostCompiler.CreateDriver().RunGeneratorsAndUpdateCompilation(
        input, out Microsoft.CodeAnalysis.Compilation output, out ImmutableArray<Diagnostic> diagnostics);
    ManifestDocument manifest = new HostCompilation(output, diagnostics).Manifest();

    manifest.Membership.Order(StringComparer.Ordinal)
        .ShouldBe(graph.Membership.MemberAssemblies.Select(a => a.Name).Order(StringComparer.Ordinal));
    manifest.Requests.Select(r => (r.Request, r.Scope))
        .ShouldBe(graph.Requests.Select(r => (r.RequestType.ToDisplayString(), r.ScopeType?.ToDisplayString()))
            .OrderBy(binding => binding.Item1, StringComparer.Ordinal));
    manifest.Notifications.Select(n => (n.Notification, n.Scope))
        .ShouldBe(graph.NotificationScopes.Select(n => (n.NotificationType.ToDisplayString(), n.ScopeType?.ToDisplayString()))
            .OrderBy(binding => binding.Item1, StringComparer.Ordinal)
            .ThenBy(binding => binding.Item2, StringComparer.Ordinal));

    static string Describe(Diagnostic diagnostic) =>
        $"{diagnostic.Id} {diagnostic.Location.GetLineSpan()} {diagnostic.GetMessage()}";

    diagnostics.Select(Describe).Order(StringComparer.Ordinal)
        .ShouldBe(graph.Diagnostics.Select(Describe).Order(StringComparer.Ordinal));
    return diagnostics.Select(d => d.Id).Order(StringComparer.Ordinal).ToArray();
  }

  public static IEnumerable<object[]> Shapes()
  {
    foreach (string shape in ShapeSources.Keys)
    {
      yield return new object[] { shape };
    }
  }

  [Theory]
  [MemberData(nameof(Shapes))]
  public void Shape_CompilesCleanAndBindsEveryHandler(string shape)
  {
    ShapeSource row = ShapeSources[shape];

    HostCompilation host = HostCompiler.Compile("Shape" + shape, row.Source);

    Diagnostic[] problems = host.Diagnostics.Where(d => d.Severity >= DiagnosticSeverity.Warning).ToArray();
    problems.ShouldBeEmpty(string.Join(Environment.NewLine, problems.Select(d => d.ToString())));
    ManifestDocument manifest = host.Manifest();
    manifest.Requests.Select(r => r.Request + " => " + r.Handler).OrderBy(b => b, StringComparer.Ordinal)
        .ShouldBe(row.Requests.OrderBy(b => b, StringComparer.Ordinal));
    manifest.Notifications.Select(n => n.Notification + " => " + string.Join(", ", n.Handlers))
        .OrderBy(b => b, StringComparer.Ordinal)
        .ShouldBe(row.Notifications.OrderBy(b => b, StringComparer.Ordinal));
  }

  private static readonly Dictionary<string, ShapeSource> ShapeSources = new()
  {
    ["Nested"] = new ShapeSource(
          @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Shapes
{
    public static class Outer
    {
        public sealed class Ping : IRequest<string>
        {
        }

        public static class Inner
        {
            public sealed class PingHandler : IRequestHandler<Outer.Ping, string>
            {
                public ValueTask<string> Handle(Outer.Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(""pong"");
            }
        }
    }
}
",
          new[] { "Shapes.Outer.Ping => Shapes.Outer.Inner.PingHandler" }),

    ["Internal"] = new ShapeSource(
          @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Shapes
{
    internal sealed class Ping : IRequest<string>
    {
    }

    internal sealed class PingHandler : IRequestHandler<Ping, string>
    {
        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(""pong"");
    }

    internal sealed class Note : INotification
    {
    }

    internal sealed class NoteHandler : INotificationHandler<Note>
    {
        public ValueTask Handle(Note notification, CancellationToken cancellationToken) => default;
    }
}
",
          new[] { "Shapes.Ping => Shapes.PingHandler" },
          new[] { "Shapes.Note => Shapes.NoteHandler" }),

    ["KeywordNamed"] = new ShapeSource(
          @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace @event.@class
{
    public sealed class @object : IRequest<string>
    {
    }

    public sealed class @string : IRequestHandler<@object, string>
    {
        public ValueTask<string> Handle(@object request, CancellationToken cancellationToken) => ValueTask.FromResult(""keyword"");
    }

    public sealed class @int : INotification
    {
    }

    public sealed class @namespace : INotificationHandler<@int>
    {
        public ValueTask Handle(@int notification, CancellationToken cancellationToken) => default;
    }
}
",
          // The manifest keeps the @ escapes, so a name read back from it is valid C#.
          new[] { "@event.@class.@object => @event.@class.@string" },
          new[] { "@event.@class.@int => @event.@class.@namespace" }),

    ["ClosedGeneric"] = new ShapeSource(
          @"
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Shapes
{
    public sealed class Box<T> : IRequest<List<T>>
    {
    }

    public sealed class IntBoxHandler : IRequestHandler<Box<int>, List<int>>
    {
        public ValueTask<List<int>> Handle(Box<int> request, CancellationToken cancellationToken) => ValueTask.FromResult(new List<int>());
    }

    public sealed class StringBoxHandler : IRequestHandler<Box<string>, List<string>>
    {
        public ValueTask<List<string>> Handle(Box<string> request, CancellationToken cancellationToken) => ValueTask.FromResult(new List<string>());
    }
}
",
          new[] { "Shapes.Box<int> => Shapes.IntBoxHandler", "Shapes.Box<string> => Shapes.StringBoxHandler" }),

    ["MultiInterfaceHandler"] = new ShapeSource(
          @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Shapes
{
    public sealed class GetName : IRequest<string>
    {
    }

    public sealed class GetCount : IRequest<int>
    {
    }

    public sealed class Archive : IRequest
    {
    }

    public sealed class Archived : INotification
    {
    }

    public sealed class EverythingHandler :
        IRequestHandler<GetName, string>,
        IRequestHandler<GetCount, int>,
        IRequestHandler<Archive>,
        INotificationHandler<Archived>
    {
        public ValueTask<string> Handle(GetName request, CancellationToken cancellationToken) => ValueTask.FromResult(""name"");

        public ValueTask<int> Handle(GetCount request, CancellationToken cancellationToken) => ValueTask.FromResult(1);

        public ValueTask Handle(Archive request, CancellationToken cancellationToken) => default;

        public ValueTask Handle(Archived notification, CancellationToken cancellationToken) => default;
    }
}
",
          new[]
          {
                "Shapes.Archive => Shapes.EverythingHandler",
                "Shapes.GetCount => Shapes.EverythingHandler",
                "Shapes.GetName => Shapes.EverythingHandler",
          },
          new[] { "Shapes.Archived => Shapes.EverythingHandler" }),

    ["DerivedHandler"] = new ShapeSource(
          @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Shapes
{
    public sealed class Ping : IRequest<string>
    {
    }

    public abstract class PingHandlerBase : IRequestHandler<Ping, string>
    {
        public abstract ValueTask<string> Handle(Ping request, CancellationToken cancellationToken);
    }

    public sealed class PingHandler : PingHandlerBase
    {
        public override ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(""derived"");
    }
}
",
          new[] { "Shapes.Ping => Shapes.PingHandler" }),

    ["NotificationFanOut"] = new ShapeSource(
          @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Shapes
{
    public class Changed : INotification
    {
    }

    public sealed class Renamed : Changed
    {
    }

    public sealed class AuditHandler : INotificationHandler<Changed>
    {
        public ValueTask Handle(Changed notification, CancellationToken cancellationToken) => default;
    }

    public sealed class CacheHandler : INotificationHandler<Changed>
    {
        public ValueTask Handle(Changed notification, CancellationToken cancellationToken) => default;
    }

    public sealed class RenamedHandler : INotificationHandler<Renamed>
    {
        public ValueTask Handle(Renamed notification, CancellationToken cancellationToken) => default;
    }
}
",
          Array.Empty<string>(),
          new[] { "Shapes.Changed => Shapes.AuditHandler, Shapes.CacheHandler", "Shapes.Renamed => Shapes.RenamedHandler" }),

    ["ScopedPipeline"] = new ShapeSource(
          @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Shapes
{
    public sealed class ClientPipeline
    {
    }

    [MediatorScope(typeof(ClientPipeline))]
    public sealed class Ping : IRequest<string>
    {
    }

    [MediatorScope(typeof(ClientPipeline))]
    public sealed class PingHandler : IRequestHandler<Ping, string>
    {
        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(""client"");
    }

    public sealed class Pong : IRequest<string>
    {
    }

    public sealed class PongHandler : IRequestHandler<Pong, string>
    {
        public ValueTask<string> Handle(Pong request, CancellationToken cancellationToken) => ValueTask.FromResult(""default"");
    }
}
",
          new[] { "Shapes.Ping => Shapes.PingHandler", "Shapes.Pong => Shapes.PongHandler" }),

    ["StructRequest"] = new ShapeSource(
          @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Shapes
{
    public readonly struct Ping : IRequest<int>
    {
    }

    public sealed class PingHandler : IRequestHandler<Ping, int>
    {
        public ValueTask<int> Handle(Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(7);
    }
}
",
          new[] { "Shapes.Ping => Shapes.PingHandler" }),

    ["Empty"] = new ShapeSource(
          "namespace Shapes { public sealed class Program { } }",
          Array.Empty<string>()),
  };

  private sealed class ShapeSource
  {
    public ShapeSource(string source, string[] requests, string[]? notifications = null)
    {
      Source = source;
      Requests = requests;
      Notifications = notifications ?? Array.Empty<string>();
    }

    public string Source { get; }

    public string[] Requests { get; }

    public string[] Notifications { get; }
  }
}