using System.Collections.Immutable;
using System.Composition;
using System.Text;
using Docfx.Common;
using Docfx.Plugins;

namespace SampSharp.Docs.Llms;

/// <summary>
/// Publishes the documentation in a form which is easy to read for language models: a Markdown file next to every
/// guide and API page, an index in llms.txt and all guides in llms-full.txt. It also removes the legacy pages from the
/// sitemap.
/// </summary>
[Export(nameof(LlmsPostProcessor), typeof(IPostProcessor))]
public class LlmsPostProcessor : IPostProcessor
{
    private const string Introduction =
        """
        # SampSharp

        > SampSharp is a C# framework for writing game modes for open.mp servers on .NET, built on an Entity-Component-System architecture.

        - SampSharp v1.x is for open.mp and is the current version. These documents are about v1.x.
        - SampSharp v0.x is for SA-MP and is legacy. Its API is different: do not use the legacy documentation for v1.x.
        """;

    public ImmutableDictionary<string, object> PrepareMetadata(ImmutableDictionary<string, object> metadata) => metadata;

    public Manifest Process(Manifest manifest, string outputFolder, CancellationToken cancellationToken)
    {
        var baseUrl = manifest.Sitemap?.BaseUrl;
        if (string.IsNullOrEmpty(baseUrl))
        {
            Logger.LogWarning("llms: build.sitemap.baseUrl is not set in docfx.json, so no files were generated.");
            return manifest;
        }

        var site = new Uri(baseUrl.TrimEnd('/') + "/");

        var pages = manifest.Files
            .Where(file => file.Type == "Conceptual" && IsGuide(file.SourceRelativePath))
            .Select(file => Page.Read(manifest.SourceBasePath, file))
            .ToDictionary(page => page.HtmlPath, StringComparer.Ordinal);

        var xrefs = XrefMap.Read(outputFolder);
        var namespaces = WriteApiReference(manifest, outputFolder, site, xrefs, cancellationToken);
        var apiPages = namespaces.Count > 0;
        var markdownPages = pages.Keys.Concat(namespaces.SelectMany(n => n.Value)).ToHashSet(StringComparer.Ordinal);

        var converter = new MarkdownConverter(site, xrefs, markdownPages);
        var sections = TableOfContents.Sections(outputFolder, pages);

        var index = new StringBuilder(Introduction).Append('\n');
        var full = new StringBuilder(Introduction).Append('\n');

        foreach (var (title, sectionPages) in sections)
        {
            index.Append($"\n## {title}\n\n");

            foreach (var page in sectionPages)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var url = new Uri(site, page.MarkdownPath).AbsoluteUri;
                var markdown = converter.Convert(page);

                Write(outputFolder, page.MarkdownPath, markdown);

                if (page.Description is null)
                {
                    Logger.LogWarning($"llms: {page.SourcePath} has no description in its front matter.", file: page.SourcePath);
                    index.Append($"- [{page.Title}]({url})\n");
                }
                else
                {
                    index.Append($"- [{page.Title}]({url}): {page.Description}\n");
                }

                full.Append($"\n---\n\nSource: {url}\n\n{markdown}");
            }
        }

        if (apiPages)
        {
            index.Append("\n## API reference\n\n");

            foreach (var name in namespaces.Keys)
            {
                var url = new Uri(site, $"api/{name}.md").AbsoluteUri;
                index.Append($"- [{name}]({url}): the types in this namespace, one page per type.\n");
            }
        }

        index.Append(
            $"""

            ## Optional

            - [All guides in one file]({new Uri(site, "llms-full.txt")}): the guides above, concatenated.
            - [Legacy documentation]({new Uri(site, "docs/legacy/index.html")}): SampSharp v0.x for SA-MP only.

            """.ReplaceLineEndings("\n"));

        Write(outputFolder, "llms.txt", index.ToString().ReplaceLineEndings("\n"));
        Write(outputFolder, "llms-full.txt", full.ToString().ReplaceLineEndings("\n"));

        RemoveLegacyFromSitemap(manifest);

        return manifest;
    }

    // Returns the HTML paths of the published API pages, per namespace.
    private static SortedDictionary<string, List<string>> WriteApiReference(
        Manifest manifest, string outputFolder, Uri site, XrefMap xrefs, CancellationToken cancellationToken)
    {
        var namespaces = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
        var source = Path.Combine(manifest.SourceBasePath, ApiReference.SourceFolder);

        // Only the types which have an HTML page, so files which an earlier build left behind are ignored.
        foreach (var file in manifest.Files.Where(f => f.Type == "ManagedReference"))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var htmlPath = file.Output[".html"].RelativePath.Replace('\\', '/');
            var sourcePath = Path.Combine(source, Path.GetFileNameWithoutExtension(htmlPath) + ".md");
            if (!File.Exists(sourcePath))
            {
                Logger.LogWarning($"llms: there is no Markdown for {htmlPath} in {ApiReference.SourceFolder}.");
                continue;
            }

            var markdown = ApiReference.Convert(File.ReadAllText(sourcePath), site, xrefs);
            Write(outputFolder, Path.ChangeExtension(htmlPath, ".md"), markdown);

            var name = Path.GetFileNameWithoutExtension(htmlPath);
            if (markdown.StartsWith("# Namespace ", StringComparison.Ordinal))
            {
                GetOrAdd(name).Add(htmlPath);
            }
            else
            {
                var line = markdown.Split('\n').FirstOrDefault(l => l.StartsWith("Namespace: [", StringComparison.Ordinal));
                GetOrAdd(line?.Split('[', ']')[1] ?? name).Add(htmlPath);
            }
        }

        return namespaces;

        List<string> GetOrAdd(string name) => namespaces.TryGetValue(name, out var list) ? list : namespaces[name] = [];
    }

    // The home page is HTML only, and api/index.md is an introduction to the generated reference.
    private static bool IsGuide(string sourcePath) =>
        sourcePath != "index.md" &&
        !sourcePath.StartsWith("api/", StringComparison.Ordinal) &&
        !IsLegacy(sourcePath);

    private static bool IsLegacy(string? sourcePath) =>
        sourcePath?.StartsWith("docs/legacy/", StringComparison.Ordinal) == true;

    private static void Write(string outputFolder, string relativePath, string content)
    {
        var path = Path.Combine(outputFolder, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    // Legacy pages are marked noindex, so they do not belong in the sitemap either. DocFX adds its SitemapGenerator
    // after this post processor, and that only lists files which have HTML output.
    private static void RemoveLegacyFromSitemap(Manifest manifest)
    {
        foreach (var file in manifest.Files.Where(f => IsLegacy(f.SourceRelativePath)))
        {
            file.Output.Remove(".html");
        }
    }
}
