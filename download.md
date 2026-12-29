---
title: Download
uid: download
_layout: landing
_disableAffix: true
_disableBreadcrumb: true
description: "Download the 64-bit or 32-bit open.mp server and SampSharp component, and install them on your own server."
---

# Download

To run SampSharp on your own server, download these two and follow the [installation steps](#installing).

> [!TIP]
> Developing a gamemode? You don't need these downloads: a project created from the SampSharp template comes with both. See <xref:quick-start>.

<div class="ss-download-grid">
<div class="ss-download" data-download="openmp">
<h2 id="openmp-server">open.mp server (64-bit)</h2>
<p>The game server, <a href="https://open.mp">open.mp</a>, built for 64-bit. Download it here rather than from the open.mp website, which only offers 32-bit builds.</p>
<p class="ss-download-version" data-version hidden></p>
<div class="ss-actions" data-buttons hidden>
<a class="ss-button ss-button-primary" data-platform="windows"><i class="bi bi-windows"></i> Windows</a>
<a class="ss-button ss-button-primary" data-platform="linux"><i class="bi bi-tux"></i> Linux</a>
</div>
<p class="ss-download-note" data-note hidden></p>
<p><a href="https://github.com/SampSharp/openmultiplayer-x64-builds/releases">All 64-bit server releases</a></p>
</div>
<div class="ss-download" data-download="sampsharp">
<h2 id="sampsharp-component">SampSharp component</h2>
<p>The plugin for open.mp which runs your C# gamemode.</p>
<p class="ss-download-version" data-version hidden></p>
<div class="ss-actions" data-buttons hidden>
<a class="ss-button ss-button-primary" data-platform="windows"><i class="bi bi-windows"></i> Windows</a>
<a class="ss-button ss-button-primary" data-platform="linux"><i class="bi bi-tux"></i> Linux</a>
</div>
<p class="ss-download-note" data-note hidden></p>
<p><a href="https://github.com/ikkentim/SampSharp/releases">All SampSharp releases</a></p>
</div>
</div>

## Installing

1. Extract the server to a folder of your choice.
2. Extract the SampSharp component and copy `SampSharp.dll` (Windows) or `SampSharp.so` (Linux) into the server's `components` folder.
3. Install the 64-bit [.NET runtime](https://dotnet.microsoft.com/download/dotnet) on the machine which runs the server. Pick the version your gamemode targets, which is .NET 10 for a new project.
4. Publish your gamemode with `dotnet publish` and copy the output to the server's `gamemode` folder.
5. In the server's `config.json`, set `sampsharp.assembly` to the name of your project.

> [!IMPORTANT]
> The component and your gamemode must match. Use the component from the same release as the `SampSharp.Sdk` package your gamemode references. If they differ, see <xref:version-mismatch>.

To run your gamemode on this server from your IDE while developing, see [Using Your Own Server](xref:development-server#using-your-own-server). To run it in a Docker container, see <xref:deployment#with-docker>.

## 32-bit Windows

Most users should use 64-bit. If you need a 32-bit server on Windows, for example for a component which only exists in 32-bit, download these instead:

| What | Where |
|------|-------|
| open.mp server | The `win-x86` download on the [open.mp releases page](https://github.com/openmultiplayer/open.mp/releases) |
| SampSharp component | The `windows-x86` download on the [SampSharp releases page](https://github.com/ikkentim/SampSharp/releases) |
| .NET runtime | The **x86** version from the [.NET download page](https://dotnet.microsoft.com/download/dotnet) |

Then follow the [installation steps](#installing).

## Why is SampSharp not available for 32-bit Linux?

SampSharp needs .NET, and Microsoft does not offer .NET for 32-bit Linux. Versions made by the community exist, but they are unstable with .NET 10 and later, and .NET 12 removes 32-bit Linux completely.

On Linux, use the 64-bit server above. [Read more about platform support](xref:platform-support#32-bit-linux).

<script src="/assets/download.js" defer></script>
