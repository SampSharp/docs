---
title: The SampSharp.Sdk Package
uid: sampsharp-sdk
description: "What the SampSharp.Sdk package contains, how a gamemode runs without a Main method, and how versions work."
---

# The SampSharp.Sdk Package

`SampSharp.Sdk` is the only SampSharp package a gamemode has to reference. The [project template](xref:quick-start) adds it for you:

```xml
<Project Sdk="Microsoft.NET.Sdk">

    <PropertyGroup>
        <OutputType>Exe</OutputType>
        <TargetFramework>net10.0</TargetFramework>
        <ImplicitUsings>enable</ImplicitUsings>
        <Nullable>enable</Nullable>
    </PropertyGroup>

    <ItemGroup>
        <PackageReference Include="SampSharp.Sdk" Version="<version>" />
    </ItemGroup>

</Project>
```

## What It Contains

The package has no code of its own. It brings in these packages:

| Package | Contents |
|---|---|
| `SampSharp.OpenMp.Core` | The bindings to the open.mp API, and the startup of your gamemode |
| `SampSharp.OpenMp.Entities` | The [entity component system](xref:ecs-overview), events, services, dialogs and timers |
| `SampSharp.OpenMp.Entities.Commands` | [Player and console commands](xref:commands) |
| `SampSharp.SourceGenerator` | Generates the entry point of your gamemode and the native interop code |
| `SampSharp.Analyzer` and `SampSharp.CodeFixes` | Compiler warnings and errors with fixes, for code which binds to open.mp |
| `SampSharp.OpenMp.Runtime` | The [open.mp server with the SampSharp component](xref:development-server), to run your gamemode while developing |

It also adds global `using`s for `SampSharp.Entities`, `SampSharp.Entities.SAMP` and `SampSharp.Entities.SAMP.Commands`.

## How a Gamemode Runs

A gamemode is not a program you can start on its own. The SampSharp component in the open.mp server starts .NET and loads your assembly. You therefore do not write a `Main` method: the source generator creates the entry point for your <xref:SampSharp.Entities.IEcsStartup> class.

The project still needs `<OutputType>Exe</OutputType>`, because .NET only writes the `.runtimeconfig.json` file which the component needs for an application. It also enables the development server: with it, `dotnet run` and the run and debug buttons of Visual Studio and Rider start the open.mp server with your gamemode, not your own assembly. See <xref:development-server>.

A class library which you share between gamemodes can reference `SampSharp.Sdk` as well. It has no `OutputType`, so it gets no server.

## Versions

The package and the SampSharp component in your server have to be of the same release. The development server follows the version of your package. For other servers, see <xref:version-mismatch>.
