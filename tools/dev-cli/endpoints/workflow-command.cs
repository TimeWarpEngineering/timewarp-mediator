#region Purpose
// Mode-aware CI/CD pipeline for TimeWarp.Mediator
#endregion
#region Design
// PR/merge: classify -> clean -> build -> test -> verify-samples -> pack
//           (samples run from the build output; pack gates the nupkg layout and
//           runs the package smoke; artifacts upload).
// Classify is PullRequestBuildClassifier (TimeWarp.Nuru.DevCli): on a pull
// request that changes only declared non-build paths it prints its message and
// the run exits 0 without building. Every other event builds. Repo additions
// (assets/logo.png is packed) live in .tools/timewarp/dev-cli/dev.jsonc pullRequestBuild,
// not here.
// Release: validate the downloaded CI packages and run check-version.
// GitHub Actions handles download and push so this command never needs a key.
// Handler is internal: TimeWarp.Nuru.DevCli ships NuGetVersionService,
// IRepoConfigService, and IPackableProjectService as internal, and a public
// constructor cannot take them.
#endregion

namespace DevCli.Commands;

[NuruRoute("workflow", Description = "Execute full CI/CD pipeline (mode-aware)")]
public sealed class WorkflowCommand : ICommand<Unit>
{
  [Option("mode", "m", Description = "CI mode: pr, merge, or release (auto-detected from GITHUB_EVENT_NAME)")]
  public string? Mode { get; set; }

  internal sealed class Handler : IRequestHandler<WorkflowCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private readonly IRepoCleanService RepoCleanService;
    private readonly NuGetVersionService NuGetVersionService;
    private readonly IRepoConfigService RepoConfigService;
    private readonly IPackableProjectService PackableProjectService;
    private CancellationToken RequestCancellationToken;
    private string RepoRoot = null!;

    public Handler
    (
      ITerminal terminal,
      IRepoCleanService repoCleanService,
      NuGetVersionService nuGetVersionService,
      IRepoConfigService repoConfigService,
      IPackableProjectService packableProjectService
    )
    {
      Terminal = terminal;
      RepoCleanService = repoCleanService;
      NuGetVersionService = nuGetVersionService;
      RepoConfigService = repoConfigService;
      PackableProjectService = packableProjectService;
    }

    public async ValueTask<Unit> Handle(WorkflowCommand command, CancellationToken ct)
    {
      RequestCancellationToken = ct;

      if (!RepoLayout.TryFindRoot(Terminal, out RepoRoot))
      {
        return Unit.Value;
      }

      string? eventName = Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME");
      CiMode ciMode = CiModeDetector.DetermineMode(command.Mode, eventName);
      if (string.IsNullOrEmpty(command.Mode))
      {
        string displayEventName = eventName ?? "(not set)";
        Terminal.WriteLine($"Detected GITHUB_EVENT_NAME: {displayEventName} -> Mode: {ciMode}");
      }

      Terminal.WriteLine($"\nCI/CD Pipeline — Mode: {ciMode}\n".Cyan());

      if (ciMode == CiMode.Release)
      {
        await RunReleaseAsync();
      }
      else
      {
        await RunPrAsync();
      }

      return Unit.Value;
    }

    private async Task RunPrAsync()
    {
      Environment.ExitCode = 0;

      PullRequestBuildDecision pullRequestBuildDecision = await PullRequestBuildClassifier.DecideAsync(RepoRoot, RequestCancellationToken);
      Terminal.WriteLine(pullRequestBuildDecision.Message);
      if (!pullRequestBuildDecision.RequiresBuild)
      {
        return;
      }

      Terminal.WriteLine("Pipeline: clean -> build -> test -> verify-samples -> pack\n");

      if (!await RunStepAsync("Clean", new CleanCommand.Handler(Terminal, RepoCleanService).Handle(new CleanCommand(), RequestCancellationToken)))
      {
        return;
      }

      if (!await RunStepAsync("Build", new BuildCommand.Handler(Terminal).Handle(new BuildCommand(), RequestCancellationToken)))
      {
        return;
      }

      if (!await RunStepAsync("Test", new TestCommand.Handler(Terminal).Handle(new TestCommand { NoBuild = true }, RequestCancellationToken)))
      {
        return;
      }

      if (!await RunStepAsync("Verify Samples", new VerifySamplesCommand.Handler(Terminal).Handle(new VerifySamplesCommand { NoBuild = true }, RequestCancellationToken)))
      {
        return;
      }

      if (!await RunStepAsync("Pack", new PackCommand.Handler(Terminal).Handle(new PackCommand { NoBuild = true }, RequestCancellationToken)))
      {
        return;
      }

      Terminal.WriteLine("\nPipeline SUCCEEDED".Green());
    }

    private async Task RunReleaseAsync()
    {
      Terminal.WriteLine("Pipeline: verify CI packages -> check-version");
      Environment.ExitCode = 0;
      if (!PackageSetCheck.Validate(RepoRoot, Terminal, out _))
      {
        Environment.ExitCode = 1;
        return;
      }

      CheckVersionCommand.Handler checkVersionHandler = new(
        Terminal,
        NuGetVersionService,
        RepoConfigService,
        PackableProjectService);
      if (!await RunStepAsync("Check Version", checkVersionHandler.Handle(new CheckVersionCommand(), RequestCancellationToken)))
      {
        return;
      }

      Terminal.WriteLine("Release checks passed.".Green());
    }

    private async Task<bool> RunStepAsync(string stepName, ValueTask<Unit> step)
    {
      await step;

      if (Environment.ExitCode != 0)
      {
        Terminal.WriteErrorLine($"\nPipeline FAILED — {stepName} failed".Red());
        return false;
      }

      return true;
    }
  }
}
