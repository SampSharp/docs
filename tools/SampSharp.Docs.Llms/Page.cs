using System.Text.RegularExpressions;
using Docfx.Plugins;
using YamlDotNet.Serialization;

namespace SampSharp.Docs.Llms;

/// <summary>A guide page, read from its Markdown source.</summary>
internal sealed partial record Page(string SourcePath, string HtmlPath, string Title, string? Description, string Body)
{
    public string MarkdownPath => Path.ChangeExtension(HtmlPath, ".md").Replace('\\', '/');

    public static Page Read(string sourceBasePath, ManifestItem file)
    {
        var text = File.ReadAllText(Path.Combine(sourceBasePath, file.SourceRelativePath)).ReplaceLineEndings("\n");

        var frontMatter = new Dictionary<string, object>();
        var match = FrontMatter().Match(text);
        if (match.Success)
        {
            frontMatter = new Deserializer().Deserialize<Dictionary<string, object>>(match.Groups[1].Value) ?? frontMatter;
            text = text[match.Length..];
        }

        var htmlPath = file.Output[".html"].RelativePath.Replace('\\', '/');
        var title = frontMatter.GetValueOrDefault("title")?.ToString() ?? Path.GetFileNameWithoutExtension(htmlPath);
        var description = frontMatter.GetValueOrDefault("description")?.ToString();

        return new Page(file.SourceRelativePath, htmlPath, title, description, text.Trim() + "\n");
    }

    [GeneratedRegex(@"\A---\n(.*?)\n---\n", RegexOptions.Singleline)]
    private static partial Regex FrontMatter();
}
