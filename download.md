---
title: Download
uid: download
_layout: landing
_disableAffix: true
_disableBreadcrumb: true
---

# Download

To run SampSharp on your own server you need two things: an open.mp server (64-bit is recommended) and the SampSharp component.

> [!TIP]
> Developing a gamemode? You don't need these downloads: a project created from the SampSharp template comes with both. See <xref:quick-start>.

<div class="ss-download-grid">
<div class="ss-download" data-download="openmp">
<h2 id="openmp-server">open.mp server (x64)</h2>
<p>A 64-bit build of the <a href="https://open.mp">open.mp</a> server. The builds on the official open.mp releases page are 32-bit (x86): on Linux they <strong>do not work</strong> with SampSharp (<a href="#why-is-sampsharp-not-available-for-32-bit-linux">why?</a>), on Windows see <a href="#32-bit-windows">32-bit Windows</a>.</p>
<p class="ss-download-version" data-version hidden></p>
<div class="ss-actions" data-buttons hidden>
<a class="ss-button ss-button-primary" data-platform="windows"><i class="bi bi-windows"></i> Windows</a>
<a class="ss-button ss-button-primary" data-platform="linux"><i class="bi bi-tux"></i> Linux</a>
</div>
<p class="ss-download-note" data-note hidden></p>
<p><a href="https://github.com/SampSharp/openmultiplayer-x64-builds/releases">All x64 server releases</a></p>
</div>
<div class="ss-download" data-download="sampsharp">
<h2 id="sampsharp-component">SampSharp component</h2>
<p>Extract the archive and copy <code>SampSharp.dll</code> (Windows) or <code>SampSharp.so</code> (Linux) to the <code>components</code> directory of your server.</p>
<p class="ss-download-version" data-version hidden></p>
<div class="ss-actions" data-buttons hidden>
<a class="ss-button ss-button-primary" data-platform="windows"><i class="bi bi-windows"></i> Windows</a>
<a class="ss-button ss-button-primary" data-platform="linux"><i class="bi bi-tux"></i> Linux</a>
</div>
<p class="ss-download-note" data-note hidden></p>
<p><a href="https://github.com/ikkentim/SampSharp/releases">All SampSharp releases</a></p>
</div>
</div>

## 32-bit Windows

SampSharp also runs on the 32-bit (x86) open.mp server on Windows. Use these instead of the downloads above:

- The server from the [official open.mp releases page](https://github.com/openmultiplayer/open.mp/releases) (`win-x86`).
- `SampSharp.dll` from the `windows-x86` archive on the [SampSharp releases page](https://github.com/ikkentim/SampSharp/releases).
- The x86 [.NET runtime](https://dotnet.microsoft.com/download/dotnet).

The steps below are otherwise the same. 64-bit remains the recommended platform.

## Why is SampSharp not available for 32-bit Linux?

SampSharp runs on .NET, and there is no dependable .NET runtime for 32-bit (x86) Linux. Microsoft has never officially supported it, the community builds are less stable with .NET 10 and later, and from .NET 12 it is removed altogether. Use a 64-bit server on Linux. See [Platform & Version Support](xref:platform-support#32-bit-linux) for details.

## Installing

1. Extract the open.mp server to a folder of your choice.
2. Copy `SampSharp.dll` (Windows) or `SampSharp.so` (Linux) into the server's `components` folder.
3. Install the 64-bit [.NET runtime](https://dotnet.microsoft.com/download/dotnet) on the machine which runs the server. Pick the version your gamemode targets, which is .NET 10 for a new project.
4. Publish your gamemode with `dotnet publish` and copy the output to the server's `gamemode` folder.
5. In the server's `config.json`, set `sampsharp.assembly` to the name of your project.

> [!IMPORTANT]
> The component and your gamemode must match. Use the component from the same release as the `SampSharp.Sdk` package your gamemode references. If they differ, see <xref:version-mismatch>.

To run your gamemode on this server from your IDE while developing, see [Using Your Own Server](xref:quick-start#using-your-own-server).

<script src="/assets/download.js" defer></script>
