---
title: Quick Start
uid: quick-start
description: "Install the project template, create a gamemode and run it in your IDE or with dotnet run."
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

The server which starts is part of the `SampSharp.Sdk` package, see <xref:sampsharp-sdk>. To change its configuration, add components, use hot reload or the 32-bit server, or run your gamemode on a server of your own, see <xref:development-server>. To put your gamemode on a server for players, see <xref:deployment>.

## Upgrading an Existing Project

If you set up your project before the server came with it:

- Delete the `open.mp` profile from `Properties/launchSettings.json`, or the whole file if it has no other profiles. A launch profile takes precedence over the bundled server.
- For Visual Studio Code, replace `.vscode/launch.json` and add `.vscode/tasks.json` with those of a new project created from the template.

## Next Steps

- **Jump to a Specific Topic**: Skip ahead to <xref:commands>, <xref:vehicles>, or another feature page.
- **Check Out Examples**: Visit the [SampSharp samples repository](https://github.com/sampsharp/samples) for complete example gamemodes
- **Join the Community**: Have questions? Join us on [Discord](https://discord.gg/gwcHpqp) where you can get help and discuss development with other SampSharp developers
