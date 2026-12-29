using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace SampSharp.Docs.Llms;

/// <summary>The cross references which DocFX exported for this site.</summary>
internal sealed class XrefMap
{
    private readonly Dictionary<string, Reference> _references;

    private XrefMap(Dictionary<string, Reference> references) => _references = references;

    public static XrefMap Read(string outputFolder)
    {
        using var reader = File.OpenText(Path.Combine(outputFolder, "xrefmap.yml"));

        var document = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build()
            .Deserialize<Document>(reader);

        return new XrefMap(document.References
            .Where(r => r.Uid is not null && r.Href is not null)
            .DistinctBy(r => r.Uid)
            .ToDictionary(r => r.Uid!, StringComparer.Ordinal));
    }

    public (string Name, string Href)? Find(string uid) =>
        _references.TryGetValue(uid, out var reference) ? (reference.Name ?? uid, reference.Href!) : null;

    private sealed class Document
    {
        public List<Reference> References { get; set; } = [];
    }

    private sealed class Reference
    {
        public string? Uid { get; set; }
        public string? Name { get; set; }
        public string? Href { get; set; }
    }
}
