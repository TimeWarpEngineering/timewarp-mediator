#region Purpose
// Unsupported or invalid shapes are TWM007–TWM011 diagnostics, not compile errors inside .g.cs (013-010).
#endregion

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed class GeneratorDiagnosticsTests
{
  [Fact]
  public void InternalHandlerInMemberAssembly_IsTwm007_NotCs0122()
  {
    MetadataReference member = HostCompiler.CompileLibrary("InternalMember", InternalMemberSource);

    HostCompilation host = HostCompiler.Compile("InternalHost", HostSource, member);

    host.Diagnostics.ShouldNotContain(d => d.Id == "CS0122" || d.Id == "TWM001");
    Diagnostic error = host.Errors().ShouldHaveSingleItem();
    error.Id.ShouldBe("TWM007");
    error.Location.ShouldBe(Location.None);
    error.GetMessage().ShouldContain("Members.HiddenHandler");
    error.GetMessage().ShouldContain("InternalMember");
    error.GetMessage().ShouldContain("InternalsVisibleTo(\"InternalHost\")");
    host.Manifest().Handlers.ShouldNotContain("Members.HiddenHandler");
  }

  [Fact]
  public void InternalHandlerWithInternalsVisibleTo_IsBound()
  {
    MetadataReference member = HostCompiler.CompileLibrary(
        "VisibleMember",
        InternalMemberSource.Replace(
            "[assembly: MediatorAssembly]",
            "[assembly: MediatorAssembly]\n[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"VisibleHost\")]"));

    HostCompilation host = HostCompiler.Compile("VisibleHost", HostSource, member);

    host.Errors().ShouldBeEmpty();
    host.Manifest().Request("Members.Hidden").Handler.ShouldBe("Members.HiddenHandler");
  }

  [Fact]
  public void InternalScopeMarkerInMemberAssembly_IsTwm007_NotCs0122()
  {
    MetadataReference member = HostCompiler.CompileLibrary("ScopedMember", InternalScopeSource);

    HostCompilation host = HostCompiler.Compile("ScopeHost", "namespace App { public sealed class Program { } }", member);

    host.Diagnostics.ShouldNotContain(d => d.Id == "CS0122" || d.Id == "TWM001");
    Diagnostic error = host.Errors().ShouldHaveSingleItem();
    error.Id.ShouldBe("TWM007");
    error.GetMessage().ShouldContain("Members.HiddenPipeline");
    error.GetMessage().ShouldContain("InternalsVisibleTo(\"ScopeHost\")");
    ManifestDocument manifest = host.Manifest();
    manifest.Handlers.ShouldNotContain("Members.PayHandler");
    manifest.Handlers.ShouldNotContain("Members.PaidHandler");
  }

  [Fact]
  public void InternalScopeMarkerWithInternalsVisibleTo_IsBound()
  {
    MetadataReference member = HostCompiler.CompileLibrary(
        "VisibleScopeMember",
        InternalScopeSource.Replace(
            "[assembly: MediatorAssembly]",
            "[assembly: MediatorAssembly]\n[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"VisibleScopeHost\")]"));

    HostCompilation host = HostCompiler.Compile(
        "VisibleScopeHost",
        "namespace App { public sealed class Program { } }",
        member);

    host.Errors().ShouldBeEmpty();
    host.Diagnostics.ShouldNotContain(d => d.Id == "CS0122");
    ManifestDocument manifest = host.Manifest();
    ManifestRequest pay = manifest.Request("Members.Pay");
    pay.Handler.ShouldBe("Members.PayHandler");
    pay.Scope.ShouldBe("Members.HiddenPipeline");
    ManifestNotification paid = manifest.Notification("Members.Paid");
    paid.Handlers.ShouldBe(new[] { "Members.PaidHandler" });
    paid.Scope.ShouldBe("Members.HiddenPipeline");
  }

  [Theory]
  [InlineData(true)]
  [InlineData(false)]
  public void DisabledGenerator_EmitsNothing_AndReportsNoDiagnostics(bool includeRuntime)
  {
    CSharpCompilation compilation = CSharpCompilation.Create(
        "DisabledHost",
        syntaxTrees: new[] { CSharpSyntaxTree.ParseText("public class Program { }", HostCompiler.ParseOptions) },
        references: includeRuntime ? HostCompiler.GetBaseReferences() : HostCompiler.GetSystemReferences(),
        options: HostCompiler.CompilationOptions);
    GeneratorDriver driver = HostCompiler.CreateDriver().WithUpdatedAnalyzerConfigOptions(
        HostCompiler.CreateOptionsProvider(HostCompiler.DefaultNamespace, generator: "false"));

    GeneratorDriverRunResult result = driver.RunGenerators(compilation).GetRunResult();

    result.GeneratedTrees.ShouldBeEmpty();
    result.Diagnostics.ShouldBeEmpty();
  }

  [Fact]
  public void MissingContracts_ReportsOnlyTwm008_AndEmitsNothing()
  {
    HostCompilation host = HostCompiler.CompileWithReferences(
        "NoContracts",
        "namespace App { public sealed class Program { } }",
        HostCompiler.GetSystemReferences());

    Diagnostic diagnostic = host.Diagnostics.Where(d => d.Severity >= DiagnosticSeverity.Warning).ShouldHaveSingleItem();
    diagnostic.Id.ShouldBe("TWM008");
    diagnostic.GetMessage().ShouldContain("TimeWarp.Mediator.IMediator");
    host.Compilation.SyntaxTrees.Count().ShouldBe(1);
  }

  [Fact]
  public void HostWithoutDependencyInjection_ReportsOnlyTwm008()
  {
    HostCompilation host = HostCompiler.CompileWithReferences(
        "NoDiHost",
        HostSource,
        ContractsOnly());

    Diagnostic diagnostic = host.Diagnostics.Where(d => d.Severity >= DiagnosticSeverity.Warning).ShouldHaveSingleItem();
    diagnostic.Id.ShouldBe("TWM008");
    diagnostic.GetMessage().ShouldContain("Microsoft.Extensions.DependencyInjection.IServiceCollection");
    host.Compilation.SyntaxTrees.Count().ShouldBe(1);
  }

  [Fact]
  public void BehaviorThatIsNotAPipelineBehavior_IsTwm010AtTheAttribute()
  {
    HostCompilation host = HostCompiler.Compile("BadBehavior", BehaviorSource(NotABehavior));

    host.Errors().ShouldBeEmpty();
    Diagnostic warning = host.Diagnostics.Single(d => d.Id == "TWM010");
    warning.GetMessage().ShouldContain("Pipes.NotABehavior");
    HostCompilation.Span(warning).ShouldBe("MediatorBehavior(typeof(Pipes.NotABehavior))");
  }

  [Fact]
  public void BehaviorClosingOverNoRequest_IsTwm011()
  {
    HostCompilation host = HostCompiler.Compile("UnusedBehavior", BehaviorSource(ConstrainedBehavior));

    host.Errors().ShouldBeEmpty();
    Diagnostic warning = host.Diagnostics.Single(d => d.Id == "TWM011");
    warning.GetMessage().ShouldContain("Pipes.AuditedBehavior<TRequest, TResponse>");
    warning.GetMessage().ShouldContain("unscoped");
    HostCompilation.Span(warning).ShouldBe("MediatorBehavior(typeof(Pipes.AuditedBehavior<,>))");
  }

  [Fact]
  public void ScopedBehaviorForAnEmptyPipeline_IsTwm011()
  {
    HostCompilation host = HostCompiler.Compile("EmptyPipeline", BehaviorSource(EmptyPipelineBehavior));

    host.Errors().ShouldBeEmpty();
    Diagnostic warning = host.Diagnostics.Single(d => d.Id == "TWM011");
    warning.GetMessage().ShouldContain("Pipes.EmptyPipeline");
  }

  [Fact]
  public void BehaviorThatApplies_HasNoBehaviorDiagnostics()
  {
    HostCompilation host = HostCompiler.Compile("GoodBehavior", BehaviorSource(OpenBehavior));

    host.Diagnostics.ShouldNotContain(d => d.Severity >= DiagnosticSeverity.Warning);
  }

  private static IEnumerable<MetadataReference> ContractsOnly()
  {
    return HostCompiler.GetSystemReferences()
        .Append(MetadataReference.CreateFromFile(typeof(IMediator).Assembly.Location));
  }

  private const string HostSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace App
{
    public sealed class Ping : IRequest<string>
    {
    }

    public sealed class PingHandler : IRequestHandler<Ping, string>
    {
        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(""pong"");
    }
}
";

  private const string InternalMemberSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorAssembly]

namespace Members
{
    public sealed class Hidden : IRequest<int>
    {
    }

    internal sealed class HiddenHandler : IRequestHandler<Hidden, int>
    {
        public ValueTask<int> Handle(Hidden request, CancellationToken cancellationToken) => ValueTask.FromResult(1);
    }
}
";

  private const string InternalScopeSource = @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

[assembly: MediatorAssembly]
[assembly: MediatorScope(typeof(Members.HiddenPipeline))]

namespace Members
{
    internal sealed class HiddenPipeline
    {
    }

    public sealed class Pay : IRequest<int>
    {
    }

    public sealed class PayHandler : IRequestHandler<Pay, int>
    {
        public ValueTask<int> Handle(Pay request, CancellationToken cancellationToken) => ValueTask.FromResult(1);
    }

    public sealed class Paid : INotification
    {
    }

    public sealed class PaidHandler : INotificationHandler<Paid>
    {
        public ValueTask Handle(Paid notification, CancellationToken cancellationToken) => default;
    }
}
";

  private static string BehaviorSource(string registration) => @"
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

" + registration + @"

namespace Pipes
{
    public interface IAudited
    {
    }

    public sealed class EmptyPipeline
    {
    }

    public sealed class Ping : IRequest<string>
    {
    }

    public sealed class PingHandler : IRequestHandler<Ping, string>
    {
        public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(""pong"");
    }

    public sealed class NotABehavior
    {
    }

    public sealed class OpenBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        public ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken) => next(request, cancellationToken);
    }

    public sealed class AuditedBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IAudited
    {
        public ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken) => next(request, cancellationToken);
    }
}
";

  private const string NotABehavior = "[assembly: MediatorBehavior(typeof(Pipes.NotABehavior))]";
  private const string ConstrainedBehavior = "[assembly: MediatorBehavior(typeof(Pipes.AuditedBehavior<,>))]";
  private const string EmptyPipelineBehavior = "[assembly: MediatorBehavior(typeof(Pipes.OpenBehavior<,>), Scope = typeof(Pipes.EmptyPipeline))]";
  private const string OpenBehavior = "[assembly: MediatorBehavior(typeof(Pipes.OpenBehavior<,>))]";
}