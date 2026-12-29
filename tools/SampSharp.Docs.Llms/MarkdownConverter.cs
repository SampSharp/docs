using System.Text;
using System.Text.RegularExpressions;
using Docfx.Common;

namespace SampSharp.Docs.Llms;

/// <summary>Turns DocFX flavoured Markdown into Markdown which can be read on its own.</summary>
internal sealed partial class MarkdownConverter(Uri site, XrefMap xrefs, IReadOnlySet<string> markdownPages)
{
    public string Convert(Page page)
    {
        var result = new StringBuilder();
        var text = new StringBuilder();
        string? fence = null;
        var inTabs = false;

        // Code must be left alone, so only the text between fenced code blocks is converted.
        foreach (var line in page.Body.TrimEnd('\n').Split('\n'))
        {
            var trimmed = line.TrimStart();

            if (fence is not null)
            {
                result.Append(line).Append('\n');
                if (trimmed.StartsWith(fence, StringComparison.Ordinal) && trimmed.TrimEnd().All(c => c == fence[0]))
                {
                    fence = null;
                }

                continue;
            }

            if (Fence().Match(trimmed) is { Success: true } opening)
            {
                Flush();
                fence = opening.Value;
                result.Append(line).Append('\n');
                continue;
            }

            // A DocFX tab group is a series of "# [Title](#tab/id)" headings, closed by "---".
            if (Tab().Match(line) is { Success: true } tab)
            {
                inTabs = true;
                text.Append($"**{tab.Groups[1].Value}:**\n");
                continue;
            }

            if (inTabs && line.TrimEnd() == "---")
            {
                inTabs = false;
                continue;
            }

            text.Append(line).Append('\n');
        }

        Flush();
        return result.ToString();

        void Flush()
        {
            result.Append(ConvertText(text.ToString(), page));
            text.Clear();
        }
    }

    private string ConvertText(string text, Page page)
    {
        // Elements which only serve the website, such as the download buttons which a script fills in.
        text = WebsiteOnly().Replace(text, "");

        return Link().Replace(text, match =>
        {
            if (match.Groups["code"].Success)
            {
                return match.Value;
            }

            if (match.Groups["xref"].Success)
            {
                return Resolve(match.Groups["xref"].Value, page) is { } xref
                    ? $"[{(xref.IsGuide ? xref.Name : $"`{xref.Name}`")}]({xref.Url})"
                    : match.Value;
            }

            var target = match.Groups["target"].Value;

            if (target.StartsWith("xref:", StringComparison.Ordinal))
            {
                return Resolve(target[5..], page) is { } xref ? $"]({xref.Url})" : match.Value;
            }

            return $"]({Absolute(target, page)})";
        });
    }

    private (string Name, string Url, bool IsGuide)? Resolve(string reference, Page page)
    {
        var anchorStart = reference.IndexOfAny(['#', '?']);
        var uid = Uri.UnescapeDataString(anchorStart < 0 ? reference : reference[..anchorStart]);
        var anchor = anchorStart >= 0 && reference[anchorStart] == '#' ? reference[anchorStart..] : "";

        if (xrefs.Find(uid) is not { } target)
        {
            Logger.LogWarning($"llms: cannot resolve xref:{uid} in {page.SourcePath}.", file: page.SourcePath);
            return null;
        }

        var path = target.Href.Split('#')[0];
        var hasMarkdown = markdownPages.Contains(path);
        var isApi = path.StartsWith("api/", StringComparison.Ordinal);
        var href = target.Href;

        if (hasMarkdown)
        {
            // The Markdown of the API reference has no anchors, so a link to a member goes to the page of its type.
            href = Path.ChangeExtension(path, ".md") + (isApi ? "" : anchor);
        }
        else if (anchor.Length > 0)
        {
            href = path + anchor;
        }

        return (target.Name, new Uri(site, href).AbsoluteUri, hasMarkdown && !isApi);
    }

    // Makes links absolute, so they still work in llms-full.txt, and points links between guides at the Markdown.
    private string Absolute(string target, Page page)
    {
        if (Uri.TryCreate(target, UriKind.Absolute, out var absolute) && !absolute.IsFile)
        {
            return target;
        }

        var url = new Uri(new Uri(site, page.HtmlPath), target);
        var path = url.AbsolutePath.TrimStart('/');

        if (target.StartsWith('#'))
        {
            return new Uri(site, page.MarkdownPath + target).AbsoluteUri;
        }

        var htmlPath = Path.ChangeExtension(path, ".html");
        return path.EndsWith(".md", StringComparison.Ordinal)
            ? new Uri(site, (markdownPages.Contains(htmlPath) ? path : htmlPath) + url.Fragment).AbsoluteUri
            : url.AbsoluteUri;
    }

    [GeneratedRegex("^(`{3,}|~{3,})")]
    private static partial Regex Fence();

    [GeneratedRegex(@"^#+\s*\[([^\]]+)\]\(#tab/[^)]*\)\s*$")]
    private static partial Regex Tab();

    [GeneratedRegex(@"<script\b[^>]*>.*?</script>\n?|<(?<tag>\w+)\b[^>]*\shidden>.*?</\k<tag>>\n?|</?div\b[^>]*>\n?", RegexOptions.Singleline)]
    private static partial Regex WebsiteOnly();

    [GeneratedRegex(@"(?<code>(?<ticks>`+)[^\n]*?\k<ticks>)|<xref:(?<xref>[^>\s]+)>|\]\((?<target>[^)\s]+)\)")]
    private static partial Regex Link();
}
