using System.Text.Json;

namespace SampSharp.Docs.Llms;

/// <summary>Orders the guides like the table of contents of the website.</summary>
internal static class TableOfContents
{
    public static List<(string Title, List<Page> Pages)> Sections(string outputFolder, IReadOnlyDictionary<string, Page> pages)
    {
        var sections = new List<(string Title, List<Page> Pages)>();
        var listed = new HashSet<string>(StringComparer.Ordinal);

        using var toc = JsonDocument.Parse(File.ReadAllText(Path.Combine(outputFolder, "docs", "toc.json")));
        Walk(toc.RootElement.GetProperty("items"));

        var others = pages.Values.Where(p => !listed.Contains(p.HtmlPath)).OrderBy(p => p.HtmlPath, StringComparer.Ordinal).ToList();
        if (others.Count > 0)
        {
            sections.Add(("Other", others));
        }

        sections.RemoveAll(s => s.Pages.Count == 0);
        return sections;

        void Walk(JsonElement items)
        {
            foreach (var item in items.EnumerateArray())
            {
                var hasChildren = item.TryGetProperty("items", out var children);

                if (item.TryGetProperty("href", out var href))
                {
                    // Links in the table of contents are relative to the docs folder.
                    var path = "docs/" + href.GetString();
                    if (pages.TryGetValue(path, out var page) && listed.Add(path))
                    {
                        if (sections.Count == 0)
                        {
                            sections.Add(("Guides", []));
                        }

                        sections[^1].Pages.Add(page);
                    }
                }
                else
                {
                    // An entry without a link is a heading, with or without its own entries below it.
                    sections.Add((item.GetProperty("name").GetString()!, []));
                }

                if (hasChildren)
                {
                    Walk(children);
                }
            }
        }
    }
}
