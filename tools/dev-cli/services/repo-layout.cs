#region Purpose
// Shared paths and packable project list for the TimeWarp.Mediator dev CLI
#endregion
#region Design
// Every clean/build/test names timewarp-mediator.slnx explicitly.
// Packable product projects live under source/ with kebab path basenames;
// PackageId/AssemblyName stay PascalCase (TimeWarp.Mediator*).
// The package smoke project sits outside the slnx because it restores the
// packed nupkgs from artifacts/packages, so it can only build after pack.
// Two nupkgs: TimeWarp.Mediator (lib/net11.0, plus the
// TWM001–TWM004 analyzer) and TimeWarp.Mediator.Generators.
// The analyzer project is not packed on its own.
// Every nupkg carries the Apache-2.0 notice for the MediatR-derived code and the Unlicense text.
// LibTargetFrameworks is the exact lib/ folder set TimeWarp.Mediator may ship; a stray or missing
// folder changes what consumers resolve.
// SampleExpectedOutput is stdout a sample must print besides exiting 0; other samples need only exit 0.
// ReadVersion reads the single <Version> from source/Directory.Build.props.
#endregion

namespace DevCli;

internal static class RepoLayout
{
  internal const string SolutionFileName = "timewarp-mediator.slnx";

  internal static readonly string[] PackableProjects =
  [
    "source/timewarp-mediator/timewarp-mediator.csproj",
    "source/timewarp-mediator-generators/timewarp-mediator-generators.csproj"
  ];

  private static readonly string[] LicenseEntries = ["notice", "unlicense"];

  internal static readonly (string PackageId, string[] RequiredEntries)[] PackageLayout =
  [
    ("TimeWarp.Mediator",
    [
      "lib/net11.0/TimeWarp.Mediator.dll",
      "analyzers/dotnet/cs/TimeWarp.Mediator.Analyzers.dll",
      .. LicenseEntries
    ]),
    ("TimeWarp.Mediator.Generators",
    [
      "analyzers/dotnet/cs/TimeWarp.Mediator.Generators.dll",
      "buildTransitive/TimeWarp.Mediator.Generators.props",
      .. LicenseEntries
    ])
  ];

  internal const string LibTargetFramework = "net11.0";

  internal static readonly string[] LibTargetFrameworks = [LibTargetFramework];

  internal static readonly string[] LibPackageIds = ["TimeWarp.Mediator"];

  internal const string PackageSmokeProject =
    "tests/timewarp-mediator-package-smoke/timewarp-mediator-package-smoke.csproj";

  internal static readonly Dictionary<string, string> SampleExpectedOutput = new(StringComparer.Ordinal)
  {
    ["timewarp-mediator-examples-aot"] = "aot-pong",
    ["timewarp-mediator-examples-named-pipelines"] = "server:hello"
  };

  internal static string? ReadVersion(string repoRoot)
  {
    string propsPath = Path.Combine(repoRoot, "source", "Directory.Build.props");
    if (!File.Exists(propsPath))
    {
      return null;
    }

    return XDocument.Load(propsPath)
      .Descendants("Version")
      .Select(xElement => xElement.Value.Trim())
      .FirstOrDefault(value => value.Length > 0);
  }

  internal static bool TryFindRoot(ITerminal terminal, out string repoRoot)
  {
    string? root = Git.FindRoot();
    if (root is null)
    {
      terminal.WriteErrorLine("Error: could not find repository root.");
      Environment.ExitCode = 1;
      repoRoot = string.Empty;
      return false;
    }

    repoRoot = root;
    return true;
  }

  internal static string SolutionPath(string repoRoot) =>
    Path.Combine(repoRoot, SolutionFileName);
}
