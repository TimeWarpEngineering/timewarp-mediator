#region Purpose
// Verify sample projects compile and run
#endregion
#region Design
// Samples are also in timewarp-mediator.slnx, so `dev build` already compiles
// them; `dev workflow` passes --no-build and only runs them. Standalone, the
// command builds each samples/**/*.csproj first (every TargetFrameworks entry).
// Every Exe sample then runs once per framework with `dotnet run -f <tfm>
// --no-build` and must exit 0; RepoLayout.SampleExpectedOutput adds a stdout
// check for the generated-stack samples (aot, named-pipelines). The AOT sample
// is the exception: `dotnet run` does not exercise PublishAot, so this command
// publishes it per framework into its own output directory and runs that native
// binary. A sample that hangs fails after SampleTimeout. NativeAOT publish gets
// AotPublishTimeout.
#endregion

namespace DevCli.Commands;

[NuruRoute("verify-samples", Description = "Verify code samples compile and run")]
public sealed class VerifySamplesCommand : ICommand<Unit>
{
  [Option("no-build", Description = "Run the samples without building them first")]
  public bool NoBuild { get; set; }

  public sealed class Handler : IRequestHandler<VerifySamplesCommand, Unit>
  {
    private static readonly TimeSpan SampleTimeout = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan AotPublishTimeout = TimeSpan.FromMinutes(10);
    private const string AotSampleName = "timewarp-mediator-examples-aot";

    private readonly ITerminal Terminal;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(VerifySamplesCommand command, CancellationToken ct)
    {
      string? repoRoot = Git.FindRoot();
      if (repoRoot is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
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
        string sampleName = Path.GetFileNameWithoutExtension(project);
        string[] frameworks = ReadTargetFrameworks(project);
        if (frameworks.Length == 0)
        {
          Terminal.WriteErrorLine($"No TargetFramework in {Path.GetRelativePath(repoRoot, project)}".Red());
          Environment.ExitCode = 1;
          return Unit.Value;
        }

        foreach (string framework in frameworks)
        {
          bool ran = sampleName == AotSampleName
            ? await PublishAndRunAotAsync(repoRoot, project, framework, ct)
            : await RunAsync(repoRoot, project, framework, ct);
          if (!ran)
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
      string outputDir = Path.Combine(repoRoot, "artifacts", "publish", AotSampleName, framework);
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

      string binary = Path.Combine(outputDir, AotSampleName);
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

      return AcceptSampleOutput(runCommandOutput, AotSampleName, relativePath);
    }

    private async Task<bool> RunAsync(string repoRoot, string project, string framework, CancellationToken cancellationToken)
    {
      string relativePath = Path.GetRelativePath(repoRoot, project);
      string sampleName = Path.GetFileNameWithoutExtension(project);
      Terminal.WriteLine($"Running {relativePath} ({framework})...");

      using CancellationTokenSource timeoutCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      timeoutCancellationTokenSource.CancelAfter(SampleTimeout);

      CommandOutput runCommandOutput;
      try
      {
        runCommandOutput = await DotNet.Run()
          .WithProject(project)
          .WithConfiguration("Release")
          .WithFramework(framework)
          .WithNoBuild()
          .WithNoValidation()
          .CaptureAsync(timeoutCancellationTokenSource.Token);
      }
      catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
      {
        Terminal.WriteErrorLine($"Sample timed out after {SampleTimeout.TotalSeconds:0}s: {relativePath}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      return AcceptSampleOutput(runCommandOutput, sampleName, relativePath);
    }

    private bool AcceptSampleOutput(CommandOutput sampleCommandOutput, string sampleName, string relativePath)
    {
      if (sampleCommandOutput.ExitCode != 0)
      {
        Terminal.WriteErrorLine(sampleCommandOutput.Combined);
        Terminal.WriteErrorLine($"Sample exited {sampleCommandOutput.ExitCode}: {relativePath}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      if (RepoLayout.SampleExpectedOutput.TryGetValue(sampleName, out string? expected)
        && !sampleCommandOutput.Stdout.Contains(expected, StringComparison.Ordinal))
      {
        Terminal.WriteErrorLine(sampleCommandOutput.Combined);
        Terminal.WriteErrorLine($"Sample output is missing '{expected}': {relativePath}".Red());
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
