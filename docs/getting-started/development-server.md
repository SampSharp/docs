---
title: The Development Server
uid: development-server
description: "The open.mp server which runs your project: ports, extra files, hot reload, 32-bit and project properties."
---

# The Development Server

`SampSharp.Sdk` brings an open.mp server with the SampSharp component, so you can run and debug your gamemode without installing anything.

## How It Works

Every build copies the server to `bin/openmp`. Running the project then starts that server, with the build output of your project as the gamemode. It comes down to this, run from `bin/openmp`:

```powershell
.\omp-server.exe -c "sampsharp.directory=<your project>\bin\Debug\net10.0" -c "sampsharp.assembly=MyFirstGameMode"
```

`dotnet run`, Visual Studio and Rider use this command without further setup. Visual Studio Code uses `.vscode/launch.json` and `.vscode/tasks.json` from the template instead. That `launch.json` contains the output folder (`bin/Debug/net10.0`) and the assembly name, so update it if you change either.

The server only listens on `127.0.0.1` (port 7777), so [only your own computer can join](#letting-others-join). It is not listed on the public server list and runs your gamemode in the `Development` [environment](#environment).

Treat `bin/openmp` as disposable: everything the server writes there, such as bans, logs and script files, is gone when you delete `bin`.

## Letting Others Join

To join the server yourself, connect to `127.0.0.1:7777`. Because the server only listens on your own computer, Windows has no reason to ask you to allow it through the firewall.

To let others join, for example from another computer on your network, listen on all addresses:

```xml
<PropertyGroup>
    <OpenMpBind>0.0.0.0</OpenMpBind>
</PropertyGroup>
```

Windows may then ask you to allow the server through the firewall. You also need this when the server runs in a container or in WSL and you join from outside of it.

A `network.bind` in your own [`openmp/config.json`](#configuration) is used instead of the default. `OpenMpBind` takes precedence over both.

## Changing the Port

The server listens on port `7777`. Set `OpenMpPort` to use another port, for example to run two servers next to each other:

```xml
<PropertyGroup>
    <OpenMpPort>7778</OpenMpPort>
</PropertyGroup>
```

It takes precedence over `network.port` in your own [`openmp/config.json`](#configuration). Without `OpenMpPort`, the port of that file is used.

## Environment

The server runs your gamemode in the `Development` [environment](xref:configuration#environments). Set `OpenMpEnvironment` to use another one:

```xml
<PropertyGroup>
    <OpenMpEnvironment>Staging</OpenMpEnvironment>
</PropertyGroup>
```

A `sampsharp.environment` in your own [`openmp/config.json`](#configuration) is used instead of the default. `OpenMpEnvironment` takes precedence over both.

Visual Studio Code does not read this property. The `.vscode/launch.json` of the template passes `sampsharp.environment=Development` to the server, which takes precedence over `config.json`. Change it there to use another environment.

## Adding Your Own Files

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

### Configuration

Your own `openmp/config.json` replaces the default one. Include `announce` to keep the server off the public server list. Unless you set `network.bind` or `sampsharp.environment`, the server still only listens on `127.0.0.1` and your gamemode still runs in the `Development` environment:

```json
{
    "announce": false,
    "name": "My development server",
    "max_players": 50,
    "rcon": {
        "enable": true,
        "password": "a-password-of-your-own"
    }
}
```

You do not have to list every setting: open.mp uses its default for the ones you leave out. See the [open.mp server configuration](https://open.mp/docs/server/config.json) for all of them, and <xref:configuration#sampsharp-settings> for the settings of SampSharp. You do not need to set `sampsharp.directory` or `sampsharp.assembly` here: the project passes them to the server.

> [!TIP]
> Do not commit passwords. Keep `openmp/config.json` out of source control if it contains any.

### Components

To add an open.mp component, such as a streamer, put its `.dll` (Windows) or `.so` (Linux) file in `openmp/components`. You can also refer to a file elsewhere from your project file:

```xml
<ItemGroup>
    <OpenMpComponent Include="..\libs\MyComponent.dll" Condition="$([MSBuild]::IsOSPlatform('Windows'))" />
    <OpenMpComponent Include="..\libs\MyComponent.so" Condition="$([MSBuild]::IsOSPlatform('Linux'))" />
</ItemGroup>
```

A component has to be built for the architecture of the server, which is 64-bit unless you [use the 32-bit server](#using-the-32-bit-server).

> [!IMPORTANT]
> Do not copy components into `bin/openmp/components` by hand. A build removes every component there which does not come from the package, the `openmp` folder or an `OpenMpComponent` item.

### Script Files and Bans

Files in `openmp/scriptfiles` are copied to the server's `scriptfiles` folder.

open.mp keeps its bans in `bans.json` in the server folder, here `bin/openmp/bans.json`. It survives rebuilding, but not deleting `bin`.

> [!WARNING]
> A file in the `openmp` folder overwrites the file of the server on every build. If you put `bans.json`, or a script file which your gamemode writes to, in that folder, a build undoes the changes the server made to it. To keep such data, [use your own server](#using-your-own-server).

## Hot Reload

With `dotnet watch`, or `F5` in Visual Studio, you can change code while the server runs:

```powershell
dotnet watch
```

Changes inside methods apply immediately. SampSharp also reads events, timers and commands again, so you can add one, change the interval of a timer, or remove a `[Timer]` attribute without a restart.

A restart is needed for:

- A new `ISystem` class.
- Changes which .NET cannot apply to a running program, such as a changed method signature in some cases. `dotnet watch` and Visual Studio tell you when this happens.

Hot reload does not work with the debugger of Visual Studio Code. It has been tested with `dotnet watch` and Visual Studio on Windows, not with Rider or on Linux.

## Using the 32-bit Server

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

You can run your gamemode on a server you installed yourself, for example because you want to keep its bans and data.

1. Download the x64 server from the [download page](xref:download) and extract it anywhere (e.g., `C:\open.mp` or `~/open.mp`). The page also lists the downloads for a 32-bit server on Windows.
2. Download the SampSharp component from the [download page](xref:download) and place it (`SampSharp.dll` on Windows, `SampSharp.so` on Linux) in the server's `components` directory. Use the component of the same version as your `SampSharp.Sdk` package; older versions are on the [SampSharp releases page](https://github.com/ikkentim/SampSharp/releases).
3. Create a file named `MyFirstGameMode.csproj.user` next to your project file, with the path to your server:

   ```xml
   <Project>
       <PropertyGroup>
           <OpenMpServerDir>C:\open.mp</OpenMpServerDir>
       </PropertyGroup>
   </Project>
   ```

The server now runs where it is: nothing is copied to it, so the `openmp` folder and `OpenMpComponent` items are not used, and you manage its `config.json` and components yourself. It listens on the address of its own `config.json`, unless you set `OpenMpBind`. The same goes for the port and `OpenMpPort`, and for the environment and `OpenMpEnvironment`. The `.user` file holds a path on your machine, so do not commit it.

> [!NOTE]
> Visual Studio Code does not read this setting. Change `program` and `cwd` in `.vscode/launch.json` to your server as well.

To run a gamemode on a server without your project, such as in production, see <xref:deployment>.

## Project Properties

| Name | Kind | Meaning |
|---|---|---|
| `OpenMpPlatform` | Property | `win-x64` (default on Windows), `win-x86` or `linux-x64` (default on Linux) |
| `OpenMpServerDir` | Property | Folder of your own server, instead of the one from the package |
| `OpenMpBind` | Property | Address the server listens on, `127.0.0.1` by default. With your own server it is only passed when you set it |
| `OpenMpPort` | Property | Port the server listens on. Without it, the server uses its `config.json`, or `7777` |
| `OpenMpEnvironment` | Property | Environment of your gamemode, `Development` by default. With your own server it is only passed when you set it |
| `OpenMpOverlayDir` | Property | Folder which is copied over the server, `openmp\` in your project by default. End it with a slash |
| `OpenMpComponent` | Item | Extra component files to copy to the server |
