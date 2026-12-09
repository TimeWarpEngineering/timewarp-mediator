#region Purpose
// Verify each nupkg ships its own package readme with nuget.org-safe links
#endregion
#region Design
// nuget.org renders the packed readme.md but cannot resolve relative links, so
// every link must be absolute (http/https/mailto) or an in-page #anchor. The
// first heading must name the package, which catches a project that packs the
// repository readme (or a sibling's) instead of its own source/<project>/readme.md.
// LinkTargetRegex matches an inline link or image target ](target) up to whitespace or ')'.
#endregion

namespace DevCli;

internal static class NupkgReadmeCheck
{
  internal const string ReadmeEntry = "readme.md";

  private static readonly Regex LinkTargetRegex = new(
    @"\]\((?<target>[^)\s]+)",
    RegexOptions.CultureInvariant);

  private static readonly Regex AllowedTargetRegex = new(
    @"^(https?://|mailto:|#)",
    RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

  internal static IReadOnlyList<string> FindProblems(string nupkgPath, string packageId)
  {
    List<string> problems = [];
    using ZipArchive zipArchive = ZipFile.OpenRead(nupkgPath);
    ZipArchiveEntry? zipArchiveEntry = zipArchive.GetEntry(ReadmeEntry);
    if (zipArchiveEntry is null)
    {
      problems.Add($"no {ReadmeEntry}");
      return problems;
    }

    string text;
    using (StreamReader streamReader = new(zipArchiveEntry.Open()))
    {
      text = streamReader.ReadToEnd();
    }

    string? firstHeading = text
      .Split('\n')
      .Select(line => line.TrimEnd('\r'))
      .FirstOrDefault(line => line.StartsWith("# ", StringComparison.Ordinal));
    if (firstHeading != $"# {packageId}")
    {
      problems.Add($"{ReadmeEntry} first heading is '{firstHeading}', expected '# {packageId}'");
    }

    foreach (Match match in LinkTargetRegex.Matches(text))
    {
      string target = match.Groups["target"].Value;
      if (!AllowedTargetRegex.IsMatch(target))
      {
        problems.Add($"{ReadmeEntry} has a relative link '{target}' (nuget.org cannot resolve it)");
      }
    }

    return problems;
  }
}
