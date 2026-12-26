#region Purpose
// Check the same package identities at pack time and before promotion.
#endregion
#region Design
// NuGet publishes the identity in the manifest. A renamed file must not pass.
#endregion

namespace DevCli;

internal static class PackageSetCheck
{
  internal static string FileName(RepoLayout.Package package, string version) =>
    $"{package.PackageId}.{version}.nupkg";

  internal static bool Validate(string repoRoot, ITerminal terminal, out string version)
  {
    version = RepoLayout.ReadVersion(repoRoot) ?? string.Empty;
    if (version.Length == 0)
    {
      terminal.WriteErrorLine("Could not read <Version> from source/Directory.Build.props.");
      return false;
    }

    string directory = Path.Combine(repoRoot, "artifacts", "packages");
    string expectedVersion = version;
    string[] expected = RepoLayout.Packages.Select(package => FileName(package, expectedVersion)).ToArray();
    string[] actual = Directory.Exists(directory)
      ? Directory.GetFiles(directory, "*.nupkg", SearchOption.AllDirectories)
        .Select(path => Path.GetRelativePath(directory, path)).ToArray()
      : [];
    if (!expected.ToHashSet(StringComparer.Ordinal).SetEquals(actual))
    {
      terminal.WriteErrorLine($"Found [{string.Join(", ", actual)}], expected [{string.Join(", ", expected)}].");
      return false;
    }

    foreach (RepoLayout.Package package in RepoLayout.Packages)
    {
      string fileName = FileName(package, version);
      using ZipArchive zipArchive = ZipFile.OpenRead(Path.Combine(directory, fileName));
      ZipArchiveEntry[] manifests = zipArchive.Entries
        .Where(zipArchiveEntry => zipArchiveEntry.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase))
        .ToArray();
      if (manifests.Length != 1)
      {
        terminal.WriteErrorLine($"Expected one nuspec in {fileName}.");
        return false;
      }

      using Stream stream = manifests[0].Open();
      XElement rootXElement = XElement.Load(stream);
      XNamespace xNamespace = rootXElement.Name.Namespace;
      XElement? metadataXElement = rootXElement.Element(xNamespace + "metadata");
      if (metadataXElement?.Element(xNamespace + "id")?.Value != package.PackageId ||
          metadataXElement?.Element(xNamespace + "version")?.Value != version)
      {
        terminal.WriteErrorLine($"Package identity in the nuspec does not match {fileName}.");
        return false;
      }
    }

    return true;
  }
}
