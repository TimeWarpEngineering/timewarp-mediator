#region Purpose
// Pack the TimeWarp.Mediator NuGet packages and assert analyzer payload
#endregion
#region Design
// Maps Build.ps1 pack + Assert-NupkgContains. Output is artifacts/packages
// (repository.props), not the former Artifacts/. PackAsync deletes that folder
// first so FindNupkg / push only see this run's nupkgs. Layout gate uses
// NupkgLayoutCheck so a hollow Generators nupkg, or any nupkg missing
// notice/unlicense, fails the command
// the same way the PowerShell zip asserts did. NupkgReadmeCheck then requires
// the package's own readme.md with only absolute links. TimeWarp.Mediator
// must ship exactly the lib/ folders in RepoLayout.LibTargetFrameworks
// (net11.0 only; a lib/net10.0 folder fails). The artifacts directory must
// contain exactly the two PackageLayout nupkgs. Last, the package smoke project
// restores TimeWarp.Mediator + Generators from artifacts/packages into a
// throwaway packages folder (the version is not bumped per build, so the global
// cache could hold a stale nupkg of the same version), then builds and runs on
// each of those frameworks as an outside consumer would. Each run must print
// package-pong.
// PackageIdFromFileName: TimeWarp.Mediator.Generators.14.0.0.nupkg -> TimeWarp.Mediator.Generators;
// the version starts at the first ".<digit>" segment.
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

      if (!FindRepoRoot())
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
      return true;
    }

    private async Task<bool> PackAsync()
    {
      string outputDir = Path.Combine(RepoRoot, "artifacts", "packages");
      if (Directory.Exists(outputDir))
      {
        Directory.Delete(outputDir, true);
      }

      Directory.CreateDirectory(outputDir);

      foreach (string relativeProject in RepoLayout.PackableProjects)
      {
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
      if (!AssertExactNupkgSet(outputDir))
      {
        return false;
      }

      foreach ((string packageId, string[] requiredEntries) in RepoLayout.PackageLayout)
      {
        string? nupkgPath = FindNupkg(outputDir, packageId);
        if (nupkgPath is null)
        {
          Terminal.WriteErrorLine($"No nupkg for {packageId} under {outputDir}".Red());
          Environment.ExitCode = 1;
          return false;
        }

        IReadOnlyList<string> missing = NupkgLayoutCheck.FindMissing(nupkgPath, requiredEntries);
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

        if (RepoLayout.LibPackageIds.Contains(packageId, StringComparer.Ordinal))
        {
          string[] libFolders = FindLibTargetFrameworks(nupkgPath);
          if (!libFolders.SequenceEqual(RepoLayout.LibTargetFrameworks, StringComparer.Ordinal))
          {
            Terminal.WriteErrorLine(
              $"{Path.GetFileName(nupkgPath)} lib/ folders are [{string.Join(", ", libFolders)}], expected [{string.Join(", ", RepoLayout.LibTargetFrameworks)}]".Red());
            Environment.ExitCode = 1;
            return false;
          }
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
        .Where(parts => parts.Length > 2 && parts[0] == "lib")
        .Select(parts => parts[1])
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
      foreach (string framework in RepoLayout.LibTargetFrameworks)
      {
        Terminal.WriteLine($"Package smoke ({framework})...");
        CommandOutput smokeCommandOutput = await DotNet.Run()
          .WithProject(Path.Combine(RepoRoot, RepoLayout.PackageSmokeProject))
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
      }

      return true;
    }

    private bool AssertExactNupkgSet(string outputDir)
    {
      string[] expected = RepoLayout.PackageLayout
        .Select(layout => layout.PackageId)
        .OrderBy(id => id, StringComparer.Ordinal)
        .ToArray();
      string[] actual = Directory.Exists(outputDir)
        ? Directory.GetFiles(outputDir, "*.nupkg")
          .Where(path => !path.EndsWith(".symbols.nupkg", StringComparison.OrdinalIgnoreCase))
          .Select(path => PackageIdFromFileName(Path.GetFileName(path)))
          .OrderBy(id => id, StringComparer.Ordinal)
          .ToArray()
        : [];

      if (!expected.SequenceEqual(actual, StringComparer.Ordinal))
      {
        Terminal.WriteErrorLine(
          $"artifacts/packages nupkgs are [{string.Join(", ", actual)}], expected [{string.Join(", ", expected)}]".Red());
        Environment.ExitCode = 1;
        return false;
      }

      return true;
    }

    private static string PackageIdFromFileName(string fileName)
    {
      string name = fileName.EndsWith(".nupkg", StringComparison.OrdinalIgnoreCase)
        ? fileName[..^".nupkg".Length]
        : fileName;
      for (int i = 0; i < name.Length - 1; i++)
      {
        if (name[i] == '.' && char.IsDigit(name[i + 1]))
        {
          return name[..i];
        }
      }

      return name;
    }

    private static string? FindNupkg(string outputDir, string packageId)
    {
      if (!Directory.Exists(outputDir))
      {
        return null;
      }

      Regex namePatternRegex = new(
        $"^{Regex.Escape(packageId)}\\.[0-9].*\\.nupkg$",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

      return Directory.GetFiles(outputDir, "*.nupkg")
        .Where(path =>
          !path.EndsWith(".symbols.nupkg", StringComparison.OrdinalIgnoreCase)
          && namePatternRegex.IsMatch(Path.GetFileName(path)))
        .OrderBy(path => path, StringComparer.Ordinal)
        .FirstOrDefault();
    }
  }
}
