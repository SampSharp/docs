using System.Text;
using System.Text.RegularExpressions;

namespace SampSharp.Docs.Llms;

/// <summary>
/// Publishes the API reference as Markdown next to its HTML pages. DocFX writes the Markdown in a second metadata run,
/// see docfx.json, and leaves some XML documentation markup in it which is cleaned up here.
/// </summary>
internal static partial class ApiReference
{
    public const string SourceFolder = "obj/api-markdown";

    public static string Convert(string markdown, Uri site, XrefMap xrefs)
    {
        var result = new StringBuilder();
        var inCode = false;

        foreach (var line in markdown.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n'))
        {
            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                inCode = !inCode;
            }

            result.Append(inCode ? line : ConvertLine(line, site, xrefs)).Append('\n');
        }

        return result.ToString();
    }

    private static string ConvertLine(string line, Uri site, XrefMap xrefs)
    {
        // Anchors are long and mean nothing in Markdown, so links go to the page of the type.
        line = Anchor().Replace(line, "");
        line = Fragment().Replace(line, ".md)");
        line = Code().Replace(line, "`$1`");
        line = Keyword().Replace(line, "`$1`");
        line = HtmlLink().Replace(line, "[$2]($1)");
        line = ListItem().Replace(line, "- ");
        line = ListTag().Replace(line, "");

        return Xref().Replace(line, match =>
        {
            var uid = Uri.UnescapeDataString(match.Groups[1].Value);
            if (xrefs.Find(uid) is not { } target)
            {
                // Types of .NET and other libraries are not in the cross reference map of this site.
                return $"`{uid}`";
            }

            var path = target.Href.Split('#')[0];
            if (path.StartsWith("api/", StringComparison.Ordinal))
            {
                path = Path.ChangeExtension(path, ".md");
            }

            return $"[`{target.Name}`]({new Uri(site, path).AbsoluteUri})";
        });
    }

    [GeneratedRegex("<a id=\"[^\"]*\"></a> ?")]
    private static partial Regex Anchor();

    // Only links to other pages of the reference, which are relative.
    [GeneratedRegex(@"(?<=\]\([^):]*)\.md\\?#[^)\s]*\)")]
    private static partial Regex Fragment();

    [GeneratedRegex(@"<(?:code|c)\b[^>]*>([^<]*)</(?:code|c)>")]
    private static partial Regex Code();

    // Keywords such as true and null link to the C# documentation, which is only noise here.
    [GeneratedRegex("<a href=\"https://learn\\.microsoft\\.com/dotnet/csharp/language-reference/[^\"]*\">([^<]*)</a>")]
    private static partial Regex Keyword();

    [GeneratedRegex("<a href=\"([^\"]*)\">([^<]*)</a>")]
    private static partial Regex HtmlLink();

    [GeneratedRegex("<li>")]
    private static partial Regex ListItem();

    [GeneratedRegex("</?(?:ul|ol)>|</li>")]
    private static partial Regex ListTag();

    [GeneratedRegex("<xref href=\"([^\"]+)\"[^>]*></xref>")]
    private static partial Regex Xref();
}
