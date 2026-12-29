---
title: Resolving a Version Mismatch
uid: version-mismatch
description: "Fix the error that the SampSharp component and packages do not match."
---

# Resolving a Version Mismatch

SampSharp consists of two parts which have to fit together:

- The **SampSharp component** (`SampSharp.dll` or `SampSharp.so`) in the `components` directory of your open.mp server.
- The **SampSharp libraries** your gamemode is built with, which you reference through the `SampSharp.Sdk` NuGet package.

If they are not compatible, the server stops while loading your gamemode with this message:

```text
SampSharp version mismatch. The SampSharp open.mp component does not support SampSharp.OpenMp.Core v1.0.0.
```

To fix it, use the component and the `SampSharp.Sdk` package of the **same release**, including the same prerelease. The version number in the message does not include the prerelease, so check your package reference as described below.

## Find Your Versions

For the package, run this in your project directory:

```bash
dotnet list package
```

For the component, look at the server log. A prerelease component prints its version while loading:

```text
SampSharp - Version: 1.0.0 prerelease 2
```

If you are not sure which component the server has, replace it with the one of the release which matches your package.

## Update to Matching Versions

Pick a release from the [SampSharp releases page](https://github.com/ikkentim/SampSharp/releases), then update the side which is behind.

### The Package

```bash
dotnet add package SampSharp.Sdk --version <version>
```

Rebuild your gamemode afterwards. If you deploy it to a server, publish it again with `dotnet publish` and copy the output to the server.

### The Component

How to update it depends on where your server comes from:

- **The server which comes with your project** (in `bin/openmp`, see <xref:development-server>): the component is part of the package, so it follows your `SampSharp.Sdk` version. If you placed your own `SampSharp.dll` or `SampSharp.so` in the `openmp/components` folder of your project, delete it, then rebuild.
- **Your own server**: stop the server, then replace `SampSharp.dll` or `SampSharp.so` in its `components` directory with the one from the release.
- **The Docker image** (`ghcr.io/ikkentim/sampsharp`): use the tag of the same version as your `SampSharp.Sdk` package.

## open.mp Is Too Old

The component also checks the version of the server. If the server is older than the component needs, it logs the following and does not load your gamemode:

```text
SampSharp requires open.mp <minimum> or newer, but this server is running <version>.
```

Update your server with the x64 build from the [SampSharp open.mp x64 releases page](https://github.com/SampSharp/openmultiplayer-x64-builds/releases). The builds on the official open.mp releases page are 32-bit and need the 32-bit component, which only exists for Windows, see <xref:download>.
