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
    Dictionary<string, string> expected = new(StringComparer.Ordinal);
    foreach (RepoLayout.Package package in RepoLayout.Packages)
    {
      string fileName = FileName(package, version);
      expected.Add(fileName, package.PackageId);
      if (package.IncludeSymbols)
      {
        expected.Add(Path.ChangeExtension(fileName, ".snupkg"), package.PackageId);
      }
    }

    string[] actual = Directory.Exists(directory)
      ? Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
        .Where(path => path.EndsWith(".nupkg", StringComparison.OrdinalIgnoreCase) ||
                       path.EndsWith(".snupkg", StringComparison.OrdinalIgnoreCase))
        .Select(path => Path.GetRelativePath(directory, path)).ToArray()
      : [];
    if (!expected.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(actual))
    {
      terminal.WriteErrorLine($"Found [{string.Join(", ", actual)}], expected [{string.Join(", ", expected.Keys)}].");
      return false;
    }

    foreach ((string fileName, string packageId) in expected)
    {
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
      if (metadataXElement?.Element(xNamespace + "id")?.Value != packageId ||
          metadataXElement?.Element(xNamespace + "version")?.Value != version)
      {
        terminal.WriteErrorLine($"Package identity in the nuspec does not match {fileName}.");
        return false;
      }
    }

    return true;
  }
}
