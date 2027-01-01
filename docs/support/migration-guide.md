---
title: Migrating from SA-MP to open.mp
uid: migration-guide
description: "Move a SampSharp v0.x gamemode for SA-MP to v1.x for open.mp."
---

# Migrating from SA-MP to open.mp

This guide explains how to move a game mode from SampSharp v0.x (SA-MP, <xref:legacy-docs>) to SampSharp v1.x (open.mp).

How much work this is depends on the framework your game mode uses:

- **SampSharp.Entities**: most of your code carries over. The startup code changes, and a number of APIs have changed. See [Changes for SampSharp.Entities users](#changes-for-sampsharpentities-users).
- **SampSharp.GameMode** (`BaseMode`, `BasePlayer`, controllers): there is no easy migration path. SampSharp v1.x only has the Entity-Component-System framework, so your game mode has to be rewritten. See [Coming from SampSharp.GameMode](#coming-from-sampsharpgamemode).

## What changes

| | v0.x | v1.x |
|---|---|---|
| Server | SA-MP, 32-bit | open.mp 1.6.7 or newer, **64-bit** |
| .NET runtime | 32-bit .NET, usually in the `runtime` folder of the server | 64-bit .NET 10, installed on the machine |
| SampSharp on the server | `SampSharp` plugin | `SampSharp` component in `components/` |
| NuGet packages | `SampSharp.Entities` or `SampSharp.GameMode` | `SampSharp.Sdk` |
| Server configuration | `server.cfg` | `config.json` |
| Entry point | `Main` with `GameModeBuilder` | A class implementing <xref:SampSharp.Entities.IEcsStartup> |

See <xref:platform-support> for the full support matrix.

## Migrating your project

The easiest route is to [create a new project from the template](xref:quick-start) and move your code into it. The new project downloads an open.mp server with the SampSharp component for you, and `dotnet run` or F5 starts it.

To convert your existing project instead:

1. Set the target framework to `net10.0`. Keep `<OutputType>Exe</OutputType>`.

   ```xml
   <Project Sdk="Microsoft.NET.Sdk">

       <PropertyGroup>
           <OutputType>Exe</OutputType>
           <TargetFramework>net10.0</TargetFramework>
       </PropertyGroup>

   </Project>
   ```

2. Remove the `SampSharp.*` 0.x package references and add `SampSharp.Sdk`. While v1.x is in prerelease, include `--prerelease`:

   ```bash
   dotnet add package SampSharp.Sdk --prerelease
   ```

3. Delete your `Main` method. The entry point is generated from your startup class.
4. Remove the launch profile which starts `samp-server.exe` and any output path pointing into your SA-MP server folder. To run your game mode on a server you manage yourself, see <xref:quick-start>.

## Server configuration

open.mp is configured in `config.json` instead of `server.cfg`. The `plugins SampSharp` and `gamemode0 empty 1` lines have no equivalent: the SampSharp component is loaded from the `components` folder, and no Pawn game mode is needed to start your .NET game mode.

Tell SampSharp where your game mode is in the `sampsharp` section:

```json
{
    "name": "My server",
    "max_players": 50,
    "sampsharp": {
        "directory": "gamemode",
        "assembly": "MyGameMode"
    }
}
```

`directory` defaults to `gamemode` and `assembly` to `GameMode`. Put the output of `dotnet publish` in that directory. For all other settings, see the [open.mp documentation](https://open.mp/docs). You can read the values from your game mode, see <xref:configuration>.

## Startup

A v0.x Entities game mode started like this:

```csharp
internal static class Program
{
    private static void Main()
    {
        new GameModeBuilder()
            .UseEcs<Startup>()
            .Run();
    }
}

public class Startup : IStartup
{
    public void Configure(IServiceCollection services)
    {
        services.AddSystemsInAssembly();
    }

    public void Configure(IEcsBuilder builder)
    {
        builder.EnableSampEvents()
            .EnablePlayerCommands()
            .EnableRconCommands();
    }
}
```

In v1.x:

```csharp
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SampSharp.OpenMp.Core;

public class Startup : IEcsStartup
{
    public void Initialize(IStartupContext context)
    {
        context.UseEntities()
            .UseCommands();
    }

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // services.Configure(IServiceCollection) moves here
    }

    public void Configure(IEcsBuilder builder)
    {
    }
}
```

| v0.x | v1.x |
|---|---|
| `IStartup.Configure(IServiceCollection)` | `IEcsStartup.ConfigureServices(IServiceCollection, IConfiguration)` |
| `IStartup.Configure(IEcsBuilder)` | `IEcsStartup.Configure(IEcsBuilder)` |
| `services.AddSystemsInAssembly()` | Not needed: systems in the entry assembly are registered automatically. Systems in other assemblies still need to be registered. |
| `EnableSampEvents()`, `EnablePlayerEvents()`, etc. | Not needed: all events are enabled. |
| `EnableEvent<T>("OnMyCallback")` | Removed. |
| `EnablePlayerCommands()` | `context.UseEntities().UsePlayerCommands()` |
| `EnableRconCommands()` | `context.UseEntities().UseConsoleCommands()` |
| `UseMiddleware(...)`, `EnableEventScope(...)` | Unchanged. |
| `GameModeBuilder.RedirectConsoleOutput()` | `context.UseOpenMpLogger()`, or use `ILogger<T>` (see <xref:logging>). |
| `GameModeBuilder.UseEncodingCodePage(...)` | `StringViewMarshaller.Encoding`, see <xref:text-encoding>. The default is UTF-8. |

See <xref:startup> for everything the host builder can do.

## Changes for SampSharp.Entities users

Namespaces are the same (`SampSharp.Entities`, `SampSharp.Entities.SAMP`, `SampSharp.Entities.SAMP.Commands`), and `ISystem`, `[Event]`, `[Timer]` and <xref:SampSharp.Entities.Component> work as before. These are the differences to look out for.

### Vectors and quaternions

The custom `Vector2`, `Vector3`, `Vector4`, `Quaternion` and `Matrix` types are replaced by those in `System.Numerics`. Add `using System.Numerics;`. The direction constants such as `Vector3.Up` moved to `GtaVector`, `Length` is now a method (`Length()`) and the `XY` property is removed.

### Entities and components

- <xref:SampSharp.Entities.EntityId> is an opaque identifier. It no longer has `Type` or `Handle`, and no longer converts to `int`. Use the `Id` property of the component for the open.mp ID.
- `SampEntities` (`GetPlayerId(...)`, etc.) is gone. Use <xref:SampSharp.Entities.SAMP.IOmpEntityProvider>, for example `GetPlayer(int id)` or `GetVehicle(int id)`.
- `IEntityManager.Create(entity, parent)` is gone. Use `EntityId.NewEntityId()` and pass the parent to `AddComponent<T>(entity, parent)`.
- APIs take and return components instead of `EntityId`: for example `player.PutInVehicle(vehicle)` takes a `Vehicle`, and `player.TargetPlayer` returns a `Player?`.
- Lookups such as `GetComponent<T>()` are annotated as nullable.
- `NativeComponent`, `NativePlayer` and the other native component classes are removed.

### Services and component members

| v0.x | v1.x |
|---|---|
| `player.Variables`, `IServerService.Variables` | Removed. Store state in your own component or service. |
| `player.Name = "..."` | `player.SetName("...")` |
| `player.Rotation` (`Vector3`) | `Rotation` is a `Quaternion`. Use `RotationEuler` or `Angle`. |
| `player.NetworkStats`, `player.PacketLossPercent` | `player.GetNetworkStats()` (`Packetloss`) |
| `player.Version` | `player.ClientVersionName` |
| `player.ConnectedTime` (`int`) | `TimeSpan` |
| `player.GetVehicle()` extension | `player.Vehicle` |
| `actor.FacingAngle` | `actor.Angle` |
| `vehicle.SetParameters(...)`, `GetParameters(...)` | `vehicle.Parameters` (<xref:SampSharp.Entities.SAMP.VehicleParameters>) |
| `vehicle.SetDoorsParameters(...)`, `SetWindowsParameters(...)` | Properties such as `IsDriverDoorOpen` and `IsDriverWindowClosed`, or `vehicle.Parameters` |
| `globalObject.Move(...)` returns `int` | returns `TimeSpan` |
| `textLabel.AttachedEntity = ...`, `AttachOffset` | `textLabel.Attach(player or vehicle, offset)` |
| `pickup.SpawnType` (`int`) | `PickupType` |
| `gangZone.Flash(player)` | `gangZone.Flash(player, color)` |
| `IWorldService.AddStaticPickup(...)` | `IWorldService.CreateStaticPickup(...)` |
| `IServerService.AddPlayerClass(...)` returns `int` | returns a `Class` component |
| `IServerService.SetTeamCount`, `IServerService.NetworkStats` | Removed. |
| `SampLimits`, `VehicleColor` | Removed. |

### Events

> [!IMPORTANT]
> Event handlers are matched by name. A handler for an event which no longer exists compiles fine but is never called, so check your handlers against the <xref:built-in-events>.

| v0.x | v1.x |
|---|---|
| `OnRconCommand(string command)` | `OnConsoleText(string command, string args, ConsoleCommandSender sender)` |
| `OnRconLoginAttempt(string ip, string password, bool success)` | `OnRconLoginAttempt(Player player, string password, bool success)` |
| `OnPlayerRequestClass(Player player, int classId)` | `OnPlayerRequestClass(Player player, Class playerClass)` |
| `OnPlayerWeaponShot` | `OnPlayerShotMissed`, `OnPlayerShotPlayer`, `OnPlayerShotVehicle`, `OnPlayerShotObject`, `OnPlayerShotPlayerObject` |
| `OnPlayerEditObject` | `OnObjectEdited`, `OnPlayerObjectEdited` |
| `OnPlayerEditAttachedObject` | `OnPlayerAttachedObjectEdited` |
| `OnPlayerSelectObject` | `OnObjectSelected`, `OnPlayerObjectSelected` |
| `OnPlayerCancelTextDraw` | `OnPlayerCancelTextDrawSelection`, `OnPlayerCancelPlayerTextDrawSelection` |
| `OnVehiclePaintjob` | `OnVehiclePaintJob` (capital `J`) |
| `OnUnoccupiedVehicleUpdate(vehicle, player, seat, position, velocity)` | `OnUnoccupiedVehicleUpdate(vehicle, player, position, velocity, seat)` |

The arguments of several of the replacement events differ too. See <xref:built-in-events> for their signatures and <xref:events> for how parameters are filled. `IEventService` is obsolete; inject <xref:SampSharp.Entities.IEventDispatcher> to raise your own events.

### Commands

- `[RconCommand]` is now `[ConsoleCommand]` and `IRconCommandService` is now <xref:SampSharp.Entities.SAMP.Commands.IConsoleCommandService>.
- Command methods can return `void`, `bool`, `Task` or `Task<bool>`. Methods returning `int` are rejected with a warning in the log.
- A `Vehicle` parameter is no longer parsed from the command text; it is treated as a service. Take an `int` and look the vehicle up with `IOmpEntityProvider.GetVehicle`, or write a parser.
- Command names are now case-insensitive by default.
- Custom parsers implementing <xref:SampSharp.Entities.SAMP.Commands.ICommandParameterParser> receive a `ref StringSpan` instead of a `ref string`.

See <xref:commands> for new features such as aliases, command groups and permissions.

### Dialogs, menus and timers

- `IDialogService.Show` and `ShowAsync` take a <xref:SampSharp.Entities.SAMP.Player> instead of an `EntityId`.
- The `Show` overload which returned a `Task` is removed. Use `ShowAsync`.
- The dialog classes and responses are otherwise the same. See <xref:dialogs-menus>.
- `[Timer]` and <xref:SampSharp.Entities.ITimerService> work as before, with a new `Delay` method for one-off timers. See <xref:timers>.

### Custom natives

`INativeProxy<T>`, `[NativeMethod]` and native components are removed. SampSharp v1.x calls open.mp's component API directly and has no way to call Pawn natives. Most functionality which required a custom native is available on the components and services.

## SA-MP plugins and filterscripts

- **Plugins**: SA-MP plugins are 32-bit libraries, which cannot be loaded into the 64-bit server which SampSharp v1.x requires. Replace them with a .NET library (for example, a database driver from NuGet) or with code in your game mode. If a plugin has an open.mp component successor, you need a 64-bit build of it, and SampSharp has no ready-made C# API for third-party components.
- **Filterscripts and Pawn scripts**: your game mode cannot call their natives or public functions, and their calls do not reach your game mode. Rewrite the functionality as systems in C#.

Check these dependencies before you start porting: they can decide whether your game mode can move at all.

## Coming from SampSharp.GameMode

Instead of subclassing the game mode, player and vehicle classes, you write _systems_ which handle events and add _components_ to entities to store your data. Read <xref:ecs-overview> first.

| SampSharp.GameMode | SampSharp v1.x |
|---|---|
| `BaseMode` overrides such as `OnPlayerConnected` | `[Event]` methods in an `ISystem` (see <xref:events>) |
| Controllers | Systems (see <xref:systems>) |
| `BasePlayer` | <xref:SampSharp.Entities.SAMP.Player> component |
| Fields on your `Player : BasePlayer` subclass | Your own component added to the player (see <xref:entities-components>) |
| `BaseVehicle.Create(...)` | `IWorldService.CreateVehicle(...)` (see <xref:vehicles>) |
| `[Command]` | `[PlayerCommand]` (see <xref:commands>) |
| `dialog.Show(player)` and the `Response` event | `await dialogService.ShowAsync(player, dialog)` |
| `new Timer(interval, true)` | `[Timer(interval)]` or `ITimerService` |
| Static access such as `BaseMode.Instance` | Dependency injection |

### Player state and commands

Before:

```csharp
public class GameMode : BaseMode
{
    protected override void OnPlayerConnected(BasePlayer player, EventArgs e)
    {
        base.OnPlayerConnected(player, e);
        player.SendClientMessage($"Welcome, {player.Name}!");
    }
}

public class Player : BasePlayer
{
    public int Kills { get; set; }

    [Command("kills")]
    private void KillsCommand()
    {
        SendClientMessage($"Kills: {Kills}");
    }
}
```

After:

```csharp
public class PlayerStats : Component
{
    public int Kills { get; set; }
}

public class StatsSystem : ISystem
{
    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.AddComponent<PlayerStats>();
        player.SendClientMessage($"Welcome, {player.Name}!");
    }

    [Event]
    public void OnPlayerDeath(Player player, Player? killer, Weapon reason)
    {
        var stats = killer?.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.Kills++;
        }
    }

    [PlayerCommand("kills")]
    public void KillsCommand(Player player)
    {
        var stats = player.GetComponent<PlayerStats>();
        player.SendClientMessage($"Kills: {stats?.Kills ?? 0}");
    }
}
```

The component is destroyed together with the player entity, so you do not need to clean it up on disconnect.

### Dialogs and vehicles

Before:

```csharp
var dialog = new MessageDialog("Vehicle", "Spawn an Infernus?", "Yes", "No");
dialog.Response += (sender, e) =>
{
    if (e.DialogButton == DialogButton.Left)
    {
        BaseVehicle.Create(VehicleModelType.Infernus, player.Position, player.Angle, 1, 1);
    }
};
dialog.Show(player);
```

After:

```csharp
public class VehicleSystem : ISystem
{
    [PlayerCommand("infernus")]
    public async Task InfernusCommand(Player player, IDialogService dialogService, IWorldService worldService)
    {
        var dialog = new MessageDialog("Vehicle", "Spawn an Infernus?", "Yes", "No");
        var response = await dialogService.ShowAsync(player, dialog);

        if (response.Response == DialogResponse.LeftButton)
        {
            worldService.CreateVehicle(VehicleModelType.Infernus, player.Position, player.Angle, 1, 1);
        }
    }
}
```

`player` is the parameter of the command. The services are provided by [dependency injection](xref:systems#dependency-injection).

## Next steps

- <xref:ecs-overview>
- <xref:startup>
- <xref:built-in-events>
- The [SampSharp samples repository](https://github.com/sampsharp/samples)
