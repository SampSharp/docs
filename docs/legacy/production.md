---
title: Running a Server in Production
uid: legacy-production
---

# Running a Server in Production

To run your game mode on a server, you publish your project and add the SampSharp plugin and the .NET Runtime to the server folder.

> [!IMPORTANT]
> Legacy SampSharp officially supports Windows only, see <xref:linux-x86>.

## What You Need

- The [SA-MP server package](https://sa-mp.mp/downloads/), extracted anywhere
- The SampSharp plugin
- The x86 (32-bit) .NET Runtime
- Your published game mode

## Install the SampSharp Plugin

1. Download `SampSharp-*.zip` from the [SampSharp releases page](https://github.com/ikkentim/SampSharp/releases/latest) and copy its contents to your server folder.
2. Add the line `plugins SampSharp` to `server.cfg`.

## Install the .NET Runtime

Download the **x86 binaries** of the .NET 10 Runtime from the [.NET 10 download page](https://dotnet.microsoft.com/download/dotnet/10.0); you do not need the installer. .NET 10 needs SampSharp 0.12 or newer. Extract them to a folder named `runtime` in your server folder.

## Publish Your Game Mode

In Visual Studio, select **Build** > **Publish**, or run:

```powershell
dotnet publish --configuration Release
```

Copy the published files to a folder named `gamemode` in your server folder, and start the server.
