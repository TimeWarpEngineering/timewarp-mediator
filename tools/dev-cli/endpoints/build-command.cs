#region Purpose
// Build the TimeWarp.Mediator solution in Release
#endregion
#region Design
// Names timewarp-mediator.slnx explicitly so the build never depends on which
// project or solution files sit at the root (MSB1011). Maps Build.ps1's
// `dotnet build $Solution -c Release`.
#endregion

namespace DevCli.Commands;

[NuruRoute("build", Description = "Build all projects in the repository")]
public sealed class BuildCommand : ICommand<Unit>
{
  [Option("clean", "c", Description = "Clean before building")]
  public bool Clean { get; set; }

  [Option("quiet", "q", Description = "Hide build output unless the command fails")]
  public bool Quiet { get; set; }

  public sealed class Handler : IRequestHandler<BuildCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private BuildCommand CurrentBuildCommand = null!;
    private CancellationToken RequestCancellationToken;
    private string RepoRoot = null!;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(BuildCommand command, CancellationToken ct)
    {
      CurrentBuildCommand = command;
      RequestCancellationToken = ct;

      if (!FindRepoRoot())
      {
        return Unit.Value;
      }

      if (!await CleanAsync())
      {
        return Unit.Value;
      }

      if (!await BuildAsync())
      {
        return Unit.Value;
      }

      Terminal.WriteLine("\nBuild completed successfully!".Green());
      return Unit.Value;
    }

    private bool FindRepoRoot()
    {
      string? root = Git.FindRoot();
      if (root is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
        return false;
      }

      RepoRoot = root;
      Terminal.WriteLine($"Building repository at {RepoRoot}...");
      return true;
    }

    private async Task<bool> CleanAsync()
    {
      if (!CurrentBuildCommand.Clean)
      {
        return true;
      }

      string solutionFile = RepoLayout.SolutionPath(RepoRoot);
      Terminal.WriteLine($"\nCleaning {solutionFile}...");
      CommandResult cleanCommandResult = DotNet.Clean()
        .WithProject(solutionFile)
        .WithNoValidation()
        .Build();

      return await ExecuteAsync(cleanCommandResult, "Clean failed!");
    }

    private async Task<bool> BuildAsync()
    {
      string solutionFile = RepoLayout.SolutionPath(RepoRoot);
      Terminal.WriteLine($"\nBuilding {solutionFile}...");
      CommandResult buildCommandResult = DotNet.Build()
        .WithProject(solutionFile)
        .WithConfiguration("Release")
        .WithNoValidation()
        .Build();

      return await ExecuteAsync(buildCommandResult, "Build failed!");
    }

    private async Task<bool> ExecuteAsync(CommandResult commandResult, string failureMessage)
    {
      if (CurrentBuildCommand.Quiet)
      {
        CommandOutput commandOutput = await commandResult.CaptureAsync(RequestCancellationToken);
        if (!commandOutput.Success)
        {
          Terminal.WriteErrorLine(commandOutput.Combined);
          Terminal.WriteErrorLine(failureMessage.Red());
          Environment.ExitCode = 1;
          return false;
        }

        return true;
      }

      int exitCode = await commandResult.RunAsync(RequestCancellationToken);
      if (exitCode != 0)
      {
        Terminal.WriteErrorLine(failureMessage.Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }
  }
}
