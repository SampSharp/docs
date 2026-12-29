---
title: Running a Server in Production
uid: legacy-production
---

# Running a Server in Production

When you want to run your game mode on a samp-server you'll need to publish your dotnet project and download/extract the .NET Runtime and SampSharp plugin into your server directory.

## Publishing your Game Mode

In order to compile and gather all required files for your game mode you can use the publish function of dotnet. In Visual Studio, open your project and select `Build -> Publish MyGameMode` and hit Publish. You can also publish your project with the dotnet CLI using `dotnet publish --configuration Release`.

## Installation

> [!IMPORTANT]
> Legacy SampSharp officially supports Windows only, see <xref:platform-support>.

- [SA-MP server package](https://sa-mp.mp/downloads/) (extract it anywhere you like)
- x86 version of the .NET Runtime
- The SampSharp plugin

### .NET Runtime

Download the 32-bit (x86) edition of the .NET 10 Runtime, which needs SampSharp 0.12 or newer. Make sure to download the .NET Runtime binaries, you do not need to download the installer! You can download it from [the .NET 10.0 download page](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

### Linux (unsupported)

Microsoft has never released a 32-bit (x86) .NET Runtime for Linux, so SampSharp does not officially support Linux. It may still work with a community build, such as this [.NET 6 runtime](https://deploy.timpotze.nl/packages/runtime_603_20220324.tar.gz). Your game mode must then target `net6.0`.

### Extracting the .NET Runtime

Extract the .NET Runtime binaries into a `runtime` folder in your samp-server directory. Create a `gamemode` folder in your server directory where you can store the binaries of your compiled game mode.

After adding your game mode binaries to the `gamemode` folder you should be able to run the samp-server.

### SampSharp plugin

Download the latest SampSharp package (`SampSharp-*.zip`) from the [SampSharp releases page on GitHub](https://github.com/ikkentim/SampSharp/releases/latest) and copy the contents of the folder to your SA-MP server directory. Update the `server.cfg` file to include the SampSharp plugin, you can do this by adding the line `plugins SampSharp` on Windows, or `plugins libSampSharp.so` on Linux.
