---
title: Quick Start
uid: quick-start
---

#  Quick Start

Welcome to SampSharp! This guide will help you create and run your first gamemode using SampSharp v1.x for open.mp.

## Prerequisites

Before you begin, you'll need:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet) or later
- A basic understanding of C# and object-oriented programming

You do not need to install an open.mp server: your project downloads one, together with the SampSharp component, as a NuGet package.

### Choose Your IDE

# [Visual Studio](#tab/visualstudio)

Install [Visual Studio](https://visualstudio.microsoft.com/) 2026 or later with the `.NET desktop development` workload:
1. Download and run the Visual Studio installer
2. Select the `.NET desktop development` workload during installation
3. Complete the installation

> [!NOTE]
> The `.NET desktop development` workload includes the .NET 10 SDK, so you don't need to install it separately.

# [Visual Studio Code](#tab/vscode)

Install [Visual Studio Code](https://code.visualstudio.com/) and the required extensions:
- [C#](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp)
- [C# DevKit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)

# [JetBrains Rider](#tab/rider)

Install [JetBrains Rider](https://www.jetbrains.com/rider/).

# [Command line](#tab/cli)

The .NET SDK is all you need. Use any editor you like.

---

## Creating Your First Project

Install the SampSharp template:
```bash
dotnet new install SampSharp.Templates
```

Create a new project:
```bash
dotnet new sampsharp -n MyFirstGameMode
cd MyFirstGameMode
```

The template creates:
- A configured `Startup.cs` class with the ECS framework initialized
- A sample `MyFirstSystem.cs` system with example events and commands
- A `.csproj` file with the necessary SampSharp NuGet package references
- `.vscode/launch.json` and `.vscode/tasks.json` for running from Visual Studio Code

**Startup.cs** implements `IEcsStartup` to configure the ECS framework, logging, and middleware.

**MyFirstSystem.cs** is an example system showing how to handle events, commands, and access services. For more details on systems, see the <xref:systems> page.

## Running Your Gamemode

# [Visual Studio](#tab/visualstudio)

1. Open the project in Visual Studio.
2. Press `F5` or go to **Debug** > **Start Debugging**.

# [Visual Studio Code](#tab/vscode)

1. Open the project folder in Visual Studio Code.
2. Press `F5`. The project is built and the server starts with the debugger attached.

# [JetBrains Rider](#tab/rider)

1. Open the project in Rider.
2. Select **Debug**. **Run** also starts the server, but breakpoints are not hit.

# [Command line](#tab/cli)

```bash
dotnet run
```

---

The server starts with your gamemode loaded. Connect to it with your open.mp client at `localhost:7777` and stop it with `Ctrl+C` or with your IDE's stop button.

> [!NOTE]
> On Linux, use `dotnet run`.

## The Development Server

When you build your project, the server is put in `bin/openmp`. It is not listed on the public server list and runs your gamemode in the `Development` [environment](xref:configuration).

Treat `bin/openmp` as disposable: everything the server writes there, such as bans and script files, is gone when you delete `bin`.

### Adding Configuration, Components and Script Files

Create a folder named `openmp` in your project. Its contents are copied over the server on every build, so it follows the layout of a server folder:

```text
MyFirstGameMode/
├── openmp/
│   ├── config.json
│   ├── components/
│   └── scriptfiles/
├── MyFirstGameMode.csproj
└── Startup.cs
```

Your own `config.json` replaces the default one. Include these values to keep the default behaviour:

```json
{
    "announce": false,
    "sampsharp": {
        "environment": "Development"
    }
}
```

### Using the 32-bit Server

On Windows your project can use the 32-bit (x86) server instead, for example because you depend on a component which only exists for 32-bit. Install the x86 [.NET 10 runtime](https://dotnet.microsoft.com/download/dotnet/10.0) and add this to your project file:

```xml
<PropertyGroup>
    <OpenMpPlatform>win-x86</OpenMpPlatform>
</PropertyGroup>
```

The next build puts the 32-bit server in `bin/openmp`.

> [!IMPORTANT]
> The C# debugger of Visual Studio Code cannot debug 32-bit processes, so `F5` does not work there with this server. `F5` in Visual Studio does. Otherwise use `dotnet run`, or debug on the default 64-bit server.

## Using Your Own Server

You can run your gamemode on a server you installed yourself, for example because it has components you do not want in your project.

1. Download the x64 server from the [download page](xref:download) and extract it anywhere (e.g., `C:\open.mp` or `~/open.mp`). For a 32-bit server on Windows, see the [download page](xref:download).
2. Download the SampSharp component from the [download page](xref:download) and place it (`SampSharp.dll` on Windows, `SampSharp.so` on Linux) in the server's `components` directory. Use the component of the same version as your `SampSharp.Sdk` package; older versions are on the [SampSharp releases page](https://github.com/ikkentim/SampSharp/releases).
3. Create a file named `MyFirstGameMode.csproj.user` next to your project file, with the path to your server:

   ```xml
   <Project>
       <PropertyGroup>
           <OpenMpServerDir>C:\open.mp</OpenMpServerDir>
       </PropertyGroup>
   </Project>
   ```

The server now runs where it is: nothing is copied to it, and you manage its `config.json` yourself. The `.user` file holds a path on your machine, so do not commit it.

> [!NOTE]
> Visual Studio Code does not read this setting. Change `program` and `cwd` in `.vscode/launch.json` to your server as well.

To run a gamemode on a server without your project, such as in production, install the component as in step 2, put the output of `dotnet publish` in the server's `gamemode` directory and set `sampsharp.assembly` in `config.json` to the name of your project.

## Upgrading an Existing Project

If you set up your project before the server came with it:

- Delete the `open.mp` profile from `Properties/launchSettings.json`, or the whole file if it has no other profiles. A launch profile takes precedence over the bundled server.
- For Visual Studio Code, replace `.vscode/launch.json` and add `.vscode/tasks.json` with those of a new project created from the template.

## Next Steps

- **Jump to a Specific Topic**: Skip ahead to <xref:commands>, <xref:vehicles>, or another feature page.
- **Check Out Examples**: Visit the [SampSharp samples repository](https://github.com/sampsharp/samples) for complete example gamemodes
- **Join the Community**: Have questions? Join us on [Discord](https://discord.gg/gwcHpqp) where you can get help and discuss development with other SampSharp developers
