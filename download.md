---
title: Download
uid: download
_layout: landing
_disableAffix: true
_disableBreadcrumb: true
---

# Download

To run SampSharp on your own server you need two things: a **64-bit** open.mp server and the SampSharp component.

> [!TIP]
> Developing a gamemode? You don't need these downloads: a project created from the SampSharp template comes with both. See <xref:quick-start>.

<div class="ss-download-grid">
<div class="ss-download" data-download="openmp">
<h2 id="openmp-server">open.mp server (x64)</h2>
<p>A 64-bit build of the open.mp server. The builds on the official open.mp releases page are 32-bit (x86) and <strong>do not work</strong> with SampSharp.</p>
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

## Installing

The server also needs the 64-bit [.NET runtime](https://dotnet.microsoft.com/download/dotnet) your gamemode targets. Use the component of the same release as the `SampSharp.Sdk` package of your gamemode, see <xref:version-mismatch>. For the full steps, see [Using Your Own Server](xref:quick-start#using-your-own-server).

<script src="/assets/download.js" defer></script>
