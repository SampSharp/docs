# SampSharp Documentation

This repository contains the source files for the SampSharp documentation. The site is built with [DocFX](https://dotnet.github.io/docfx/), a powerful documentation generator designed for .NET projects.

> **For Documentation Contributors Only**
> 
> This guide is intended for people contributing to the SampSharp documentation. If you're looking for SampSharp documentation, visit [sampsharp.net](https://sampsharp.net).

## Quick Start

### Prerequisites

- .NET 10 SDK or later

### Running Locally

1. Install DocFX, in the version listed in `dotnet-tools.json`:

   ```bash
   dotnet tool restore
   ```

2. Fetch the sources of SampSharp and its extensions (used to generate the API reference):

   ```bash
   git submodule update --init
   ```

3. Build the SampSharp libraries and the extensions (use `build.cmd` on Windows):

   ```bash
   cd sampsharp-src && ./build.sh libraries && cd ..
   cd extensions-src/streaming && ./build.sh build && cd ../..
   cd extensions-src/ui && ./build.sh build && cd ../..
   ```

4. Build the DocFX plugin in `tools/`:

   ```bash
   dotnet build tools/SampSharp.Docs.Llms -c Release
   ```

5. Build and serve the site:

   ```bash
   dotnet docfx docfx.json --serve
   ```

   The site will be available at `http://localhost:8080/`

## Contributing

### Writing Documentation

All documentation is written in Markdown in the `docs/` folder. For Markdown syntax reference, see the [DocFX Markdown Documentation](https://dotnet.github.io/docfx/docs/markdown.html).

#### Adding a New Page

1. Create a new `.md` file in the appropriate folder under `docs/`:
   - `docs/entity-component-system/` - ECS concepts and architecture fundamentals
   - `docs/features/` - Feature-specific guides
   - `docs/extensions/` - Guides for the SampSharp extensions, one folder per extension
   - `docs/reference/` - Reference material
   - `docs/support/` - Support content (troubleshooting, migration guides)

2. Add a YAML frontmatter header to the file:
   ```yaml
   ---
   title: Your Page Title
   uid: unique-identifier
   description: One sentence which says what the page is about.
   ---
   ```

3. Add the file reference to the corresponding `toc.yml`:
   ```yaml
   - href: your-page.md
   ```

#### Documentation Structure

```
index.md                        # Home page
docs/
├── getting-started/
│   ├── quick-start.md
│   ├── sampsharp-sdk.md
│   └── development-server.md
├── entity-component-system/    # ECS pages (linked directly from docs/toc.yml)
│   ├── overview.md
│   └── ...
├── host-configuration/         # Startup, configuration and logging
│   ├── toc.yml
│   └── ...
├── features/                   # Feature pages (linked directly from docs/toc.yml)
│   └── ...
├── reference/
│   ├── toc.yml                 # Reference table of contents
│   └── ...
├── support/
│   ├── toc.yml                 # Support table of contents
│   └── ...
├── legacy/                     # Legacy/deprecated content
│   ├── toc.yml
│   └── ...
└── toc.yml                     # Main table of contents
```

### Documentation for Language Models

The plugin in `tools/SampSharp.Docs.Llms` publishes every guide and API page as Markdown next to its HTML page, lists the guides in `llms.txt` and concatenates them in `llms-full.txt`. The `description` of a page is used in `llms.txt`, and the build warns when it is missing. Legacy pages are left out. The Markdown of the API reference comes from the second entry under `metadata` in `docfx.json`; keep its sources the same as those of the first.

The DocFX version is pinned in `dotnet-tools.json`. When you change it, set the same version for the `Docfx.*` packages of the plugin.

### Markdown Tips

- **Internal links**: Use relative paths with `.md` extension: `[link text](systems.md)` or `[link text](../guides/systems.md)`
- **External links**: Use full URLs: `[link text](https://example.com)`
- **Cross-references**: Link to other documentation pages using `<xref:uid>` (where `uid` is the page's `uid` field from frontmatter): `<xref:systems>`
- **Note blocks**: Use `> [!NOTE]` syntax for important callouts
- **Tabs**: Use DocFX tab syntax for tabbed content (see [DocFX Markdown Documentation](https://dotnet.github.io/docfx/docs/markdown.html))
- **Code references**: Use `<xref:NameSpace.ClassName>` to create cross-references to API documentation

## Resources

- [DocFX Documentation](https://dotnet.github.io/docfx/)
- [DocFX Markdown Guide](https://dotnet.github.io/docfx/docs/markdown.html)
- [SampSharp Project](https://sampsharp.net/)
