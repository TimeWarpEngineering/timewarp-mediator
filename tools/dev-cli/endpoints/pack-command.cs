#region Purpose
// Pack the TimeWarp.Mediator NuGet packages and assert analyzer payload
#endregion
#region Design
// PackAsync clears artifacts/packages before packing so the checks only see
// this run's nupkgs. The layout gate uses
// NupkgLayoutCheck so a hollow Generators nupkg, or any nupkg missing
// notice/unlicense, fails the command
// the same way the PowerShell zip asserts did. NupkgReadmeCheck then requires
// the package's own readme.md with only absolute links.
// Each package must ship exactly its declared lib/ folders (none for
// Generators). The artifacts directory must contain exactly the declared
// nupkgs. Last, the package smoke project
// restores TimeWarp.Mediator + Generators from artifacts/packages into a
// throwaway packages folder (the version is not bumped per build, so the global
// cache could hold a stale nupkg of the same version), then builds and runs on
// each of those frameworks as an outside consumer would. Each run must print
// package-pong. The wrong-pipeline build must then fail with TWM004.
#endregion

namespace DevCli.Commands;

[NuruRoute("pack", Description = "Pack NuGet packages and assert analyzer payload")]
public sealed class PackCommand : ICommand<Unit>
{
  [Option("no-build", Description = "Do not build before packing")]
  public bool NoBuild { get; set; }

  public sealed class Handler : IRequestHandler<PackCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private PackCommand CurrentPackCommand = null!;
    private CancellationToken RequestCancellationToken;
    private string RepoRoot = null!;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(PackCommand command, CancellationToken ct)
    {
      CurrentPackCommand = command;
      RequestCancellationToken = ct;

      if (!RepoLayout.TryFindRoot(Terminal, out RepoRoot))
      {
        return Unit.Value;
      }

      if (!await PackAsync())
      {
        return Unit.Value;
      }

      if (!AssertPackageLayout())
      {
        return Unit.Value;
      }

      if (!await RunPackageSmokeAsync())
      {
        return Unit.Value;
      }

      Terminal.WriteLine("\nPack completed successfully!".Green());
      return Unit.Value;
    }

    private async Task<bool> PackAsync()
    {
      string outputDir = Path.Combine(RepoRoot, "artifacts", "packages");
      if (Directory.Exists(outputDir))
      {
        Directory.Delete(outputDir, true);
      }

      Directory.CreateDirectory(outputDir);

      foreach (RepoLayout.Package package in RepoLayout.Packages)
      {
        string relativeProject = package.Project;
        Terminal.WriteLine($"\nPacking {relativeProject}...");
        DotNetPackBuilder dotNetPackBuilder = DotNet.Pack(Path.Combine(RepoRoot, relativeProject))
          .WithConfiguration("Release")
          .WithOutput(outputDir)
          .WithNoValidation();

        if (CurrentPackCommand.NoBuild)
        {
          dotNetPackBuilder = dotNetPackBuilder.WithNoBuild();
        }

        int exitCode = await dotNetPackBuilder.RunAsync(RequestCancellationToken);
        if (exitCode != 0)
        {
          Terminal.WriteErrorLine($"Pack failed for {relativeProject}!".Red());
          Environment.ExitCode = exitCode;
          return false;
        }
      }

      return true;
    }

    private bool AssertPackageLayout()
    {
      string outputDir = Path.Combine(RepoRoot, "artifacts", "packages");
      if (!PackageSetCheck.Validate(RepoRoot, Terminal, out string version))
      {
        Environment.ExitCode = 1;
        return false;
      }

      foreach (RepoLayout.Package package in RepoLayout.Packages)
      {
        string packageId = package.PackageId;
        string nupkgPath = Path.Combine(outputDir, PackageSetCheck.FileName(package, version));

        IReadOnlyList<string> missing = NupkgLayoutCheck.FindMissing(nupkgPath, package.RequiredEntries);
        if (missing.Count > 0)
        {
          Terminal.WriteErrorLine($"{Path.GetFileName(nupkgPath)} is missing: {string.Join(", ", missing)}".Red());
          Environment.ExitCode = 1;
          return false;
        }

        IReadOnlyList<string> readmeProblems = NupkgReadmeCheck.FindProblems(nupkgPath, packageId);
        if (readmeProblems.Count > 0)
        {
          Terminal.WriteErrorLine($"{Path.GetFileName(nupkgPath)}: {string.Join("; ", readmeProblems)}".Red());
          Environment.ExitCode = 1;
          return false;
        }

        string[] libFolders = FindLibTargetFrameworks(nupkgPath);
        if (!libFolders.SequenceEqual(package.LibTargetFrameworks, StringComparer.Ordinal))
        {
          Terminal.WriteErrorLine(
            $"{Path.GetFileName(nupkgPath)} lib/ folders are [{string.Join(", ", libFolders)}], expected [{string.Join(", ", package.LibTargetFrameworks)}]".Red());
          Environment.ExitCode = 1;
          return false;
        }

        Terminal.WriteLine($"Package layout verified: {Path.GetFileName(nupkgPath)}");
      }

      return true;
    }

    private static string[] FindLibTargetFrameworks(string nupkgPath)
    {
      using ZipArchive zipArchive = ZipFile.OpenRead(nupkgPath);
      return zipArchive.Entries
        .Select(zipArchiveEntry => zipArchiveEntry.FullName.Split('/'))
        .Where(parts => parts.Length > 1 && parts[0] == "lib")
        .Select(parts => parts.Length > 2 ? parts[1] : ".")
        .Distinct(StringComparer.Ordinal)
        .OrderBy(folder => folder, StringComparer.Ordinal)
        .ToArray();
    }

    private async Task<bool> RunPackageSmokeAsync()
    {
      string? version = RepoLayout.ReadVersion(RepoRoot);
      if (version is null)
      {
        Terminal.WriteErrorLine("Could not read <Version> from source/Directory.Build.props.".Red());
        Environment.ExitCode = 1;
        return false;
      }

      string packagesPath = Path.Combine(RepoRoot, "artifacts", "package-smoke", "packages");
      if (Directory.Exists(packagesPath))
      {
        Directory.Delete(packagesPath, true);
      }

      Terminal.WriteLine($"\nRunning package smoke against {version} from artifacts/packages...");
      foreach (string framework in RepoLayout.Packages.SelectMany(package => package.LibTargetFrameworks).Distinct(StringComparer.Ordinal))
      {
        Terminal.WriteLine($"Package smoke ({framework})...");
        CommandOutput smokeCommandOutput = await DotNet.Run()
          .WithTarget(RunTarget.Project(Path.Combine(RepoRoot, RepoLayout.PackageSmokeProject)))
          .WithConfiguration("Release")
          .WithFramework(framework)
          .WithProperty("TimeWarpMediatorVersion", version)
          .WithProperty("RestorePackagesPath", packagesPath)
          .WithNoValidation()
          .CaptureAsync(RequestCancellationToken);

        if (smokeCommandOutput.ExitCode != 0 || !smokeCommandOutput.Stdout.Contains("package-pong", StringComparison.Ordinal))
        {
          Terminal.WriteErrorLine(smokeCommandOutput.Combined);
          Terminal.WriteErrorLine(
            $"Package smoke failed on {framework}: the packed nupkgs do not build or pong in a clean consumer.".Red());
          Environment.ExitCode = smokeCommandOutput.ExitCode == 0 ? 1 : smokeCommandOutput.ExitCode;
          return false;
        }

        Terminal.WriteLine(smokeCommandOutput.Stdout.Trim());

        CommandOutput wrongPipelineCommandOutput = await DotNet.Build()
          .WithProject(Path.Combine(RepoRoot, RepoLayout.PackageSmokeProject))
          .WithConfiguration("Release")
          .WithFramework(framework)
          .WithProperty("TimeWarpMediatorVersion", version)
          .WithProperty("RestorePackagesPath", packagesPath)
          .WithProperty("DefineConstants", "WRONG_PIPELINE")
          .WithNoValidation()
          .CaptureAsync(RequestCancellationToken);

        if (wrongPipelineCommandOutput.ExitCode == 0 || !wrongPipelineCommandOutput.Combined.Contains("error TWM004:", StringComparison.Ordinal))
        {
          Terminal.WriteErrorLine(wrongPipelineCommandOutput.Combined);
          Terminal.WriteErrorLine($"Package smoke failed on {framework}: expected a wrong-pipeline error TWM004.".Red());
          Environment.ExitCode = 1;
          return false;
        }

        Terminal.WriteLine("Packed analyzer rejected the wrong pipeline with TWM004.");
      }

      return true;
    }
  }
}
