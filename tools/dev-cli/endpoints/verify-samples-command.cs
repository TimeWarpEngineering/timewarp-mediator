#region Purpose
// Verify sample projects compile and run
#endregion
#region Design
// Workflow already builds the solution. Standalone verification builds all projects,
// including sample generators. Both paths publish and run every executable per framework.
// Each sample checks its own results and returns a nonzero exit code on failure.
#endregion

namespace DevCli.Commands;

[NuruRoute("verify-samples", Description = "Verify code samples compile and run")]
public sealed class VerifySamplesCommand : ICommand<Unit>
{
  [Option("no-build", Description = "Skip the initial build and still publish each executable")]
  public bool NoBuild { get; set; }

  public sealed class Handler : IRequestHandler<VerifySamplesCommand, Unit>
  {
    private static readonly TimeSpan SampleTimeout = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan AotPublishTimeout = TimeSpan.FromMinutes(10);

    private readonly ITerminal Terminal;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(VerifySamplesCommand command, CancellationToken ct)
    {
      if (!RepoLayout.TryFindRoot(Terminal, out string repoRoot))
      {
        return Unit.Value;
      }

      string samplesDirectory = Path.Combine(repoRoot, "samples");
      if (!Directory.Exists(samplesDirectory))
      {
        Terminal.WriteLine("No samples/ directory — nothing to verify.");
        return Unit.Value;
      }

      string[] projects = Directory
        .GetFiles(samplesDirectory, "*.csproj", SearchOption.AllDirectories)
        .Where(path =>
          !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
          && !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
        .OrderBy(path => path, StringComparer.Ordinal)
        .ToArray();

      if (projects.Length == 0)
      {
        Terminal.WriteLine("No sample projects found.");
        return Unit.Value;
      }

      if (!command.NoBuild && !await BuildAsync(repoRoot, projects, ct))
      {
        return Unit.Value;
      }

      string[] runnable = projects.Where(IsExecutable).ToArray();
      Terminal.WriteLine($"\nRunning {runnable.Length} executable sample(s)...");

      foreach (string project in runnable)
      {
        string[] frameworks = ReadTargetFrameworks(project);
        if (frameworks.Length == 0)
        {
          Terminal.WriteErrorLine($"No TargetFramework in {Path.GetRelativePath(repoRoot, project)}".Red());
          Environment.ExitCode = 1;
          return Unit.Value;
        }

        foreach (string framework in frameworks)
        {
          if (!await PublishAndRunAotAsync(repoRoot, project, framework, ct))
          {
            return Unit.Value;
          }
        }
      }

      Terminal.WriteLine("\nSamples verified successfully!".Green());
      return Unit.Value;
    }

    private async Task<bool> BuildAsync(string repoRoot, string[] projects, CancellationToken cancellationToken)
    {
      Terminal.WriteLine($"Building {projects.Length} sample project(s)...");

      foreach (string project in projects)
      {
        string relativePath = Path.GetRelativePath(repoRoot, project);
        Terminal.WriteLine($"\nBuilding {relativePath}...");
        int exitCode = await DotNet.Build()
          .WithProject(project)
          .WithConfiguration("Release")
          .WithNoValidation()
          .RunAsync(cancellationToken);

        if (exitCode != 0)
        {
          Terminal.WriteErrorLine($"Sample failed to build: {relativePath}".Red());
          Environment.ExitCode = exitCode;
          return false;
        }
      }

      return true;
    }

    private async Task<bool> PublishAndRunAotAsync(
      string repoRoot,
      string project,
      string framework,
      CancellationToken cancellationToken)
    {
      string relativePath = Path.GetRelativePath(repoRoot, project);
      string sampleName = Path.GetFileNameWithoutExtension(project);
      string outputDir = Path.Combine(repoRoot, "artifacts", "publish", sampleName, framework);
      Terminal.WriteLine($"Publishing {relativePath} ({framework}, NativeAOT)...");

      using CancellationTokenSource publishTimeoutCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      publishTimeoutCancellationTokenSource.CancelAfter(AotPublishTimeout);

      CommandOutput publishCommandOutput;
      try
      {
        publishCommandOutput = await DotNet.Publish()
          .WithProject(project)
          .WithConfiguration("Release")
          .WithFramework(framework)
          .WithOutput(outputDir)
          .WithNoValidation()
          .CaptureAsync(publishTimeoutCancellationTokenSource.Token);
      }
      catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
      {
        Terminal.WriteErrorLine($"NativeAOT publish timed out after {AotPublishTimeout.TotalSeconds:0}s: {relativePath}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      if (publishCommandOutput.ExitCode != 0)
      {
        Terminal.WriteErrorLine(publishCommandOutput.Combined);
        Terminal.WriteErrorLine($"NativeAOT publish failed: {relativePath}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      string binary = Path.Combine(outputDir, sampleName);
      if (OperatingSystem.IsWindows())
      {
        binary += ".exe";
      }

      if (!File.Exists(binary))
      {
        Terminal.WriteErrorLine($"NativeAOT publish did not produce {binary}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      Terminal.WriteLine($"Running {binary}...");
      using CancellationTokenSource runTimeoutCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      runTimeoutCancellationTokenSource.CancelAfter(SampleTimeout);

      CommandOutput runCommandOutput;
      try
      {
        runCommandOutput = await Shell.Builder(binary)
          .WithWorkingDirectory(outputDir)
          .WithNoValidation()
          .CaptureAsync(runTimeoutCancellationTokenSource.Token);
      }
      catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
      {
        Terminal.WriteErrorLine($"Sample timed out after {SampleTimeout.TotalSeconds:0}s: {relativePath}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      if (runCommandOutput.ExitCode != 0)
      {
        Terminal.WriteErrorLine(runCommandOutput.Combined);
        Terminal.WriteErrorLine($"Sample exited {runCommandOutput.ExitCode}: {relativePath}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      return true;
    }

    private static bool IsExecutable(string project)
    {
      return XDocument.Load(project)
        .Descendants("OutputType")
        .Any(xElement => string.Equals(xElement.Value.Trim(), "Exe", StringComparison.OrdinalIgnoreCase));
    }

    private static string[] ReadTargetFrameworks(string project)
    {
      XDocument projectXDocument = XDocument.Load(project);
      string? frameworks = projectXDocument.Descendants("TargetFrameworks")
        .Select(xElement => xElement.Value.Trim())
        .FirstOrDefault(value => value.Length > 0);
      if (!string.IsNullOrEmpty(frameworks))
      {
        return frameworks.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
      }

      string? framework = projectXDocument.Descendants("TargetFramework")
        .Select(xElement => xElement.Value.Trim())
        .FirstOrDefault(value => value.Length > 0);
      return string.IsNullOrEmpty(framework) ? [] : [framework];
    }
  }
}
