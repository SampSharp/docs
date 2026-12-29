---
title: Using the open.mp API
uid: openmp-api
description: "Use the open.mp API below SampSharp.Entities for what Entities does not offer."
---

# Using the open.mp API

SampSharp has two layers:

- **SampSharp.Entities**, which the rest of this documentation describes: components, events and services.
- **SampSharp.OpenMp.Core**, the bindings to the [open.mp SDK](https://github.com/openmultiplayer/open.mp-sdk) below it. Its types, in the `SampSharp.OpenMp.Core.Api` namespace, follow the C++ interfaces: `IPlayer`, `IVehicle`, `IVehiclesComponent`, and so on.

SampSharp.Entities does not offer everything open.mp can do. For the rest, you can use the layer below from the same gamemode.

> [!WARNING]
> The types of this layer are thin wrappers around pointers to objects of the server. Do not keep one after the object is gone, for example after a player disconnected: using it can crash the server. And only use them on the [main thread](xref:async#threads).

## From a component to the open.mp object

Components such as <xref:SampSharp.Entities.SAMP.Player> and <xref:SampSharp.Entities.SAMP.Vehicle> convert to their open.mp counterpart:

```csharp
using SampSharp.OpenMp.Core.Api;

public class SerialSystem : ISystem
{
    [PlayerCommand]
    public void Version(Player player)
    {
        IPlayer native = player;

        player.SendClientMessage($"You play with client {native.GetClientVersionName()}.");
    }
}
```

The other way round, <xref:SampSharp.Entities.SAMP.IOmpEntityProvider> gives the component of an open.mp object.

## The server and its components

Inject <xref:SampSharp.Entities.SampSharpEnvironment> to reach the core of the server and its components:

```csharp
using SampSharp.OpenMp.Core.Api;

public class PoolSystem(SampSharpEnvironment environment) : ISystem
{
    [Event]
    public void OnGameModeInit()
    {
        var version = environment.Core.GetVersion();
        var vehicles = environment.Components.QueryComponent<IVehiclesComponent>();

        Console.WriteLine($"open.mp {version}, {vehicles.AsPool().Count().ToInt32()} vehicles");
    }
}
```

## open.mp event handlers

open.mp raises events through event handler interfaces. SampSharp.Entities turns most of them into [events](xref:events). To handle one yourself, implement the interface and register it with the dispatcher:

```csharp
using SampSharp.OpenMp.Core.Api;

public class ConnectionSystem : ISystem, IPlayerConnectEventHandler, IDisposable
{
    private readonly IEventDispatcher<IPlayerConnectEventHandler> _dispatcher;

    public ConnectionSystem(SampSharpEnvironment environment)
    {
        _dispatcher = environment.Core.GetPlayers().GetPlayerConnectDispatcher();
        _dispatcher.AddEventHandler(this);
    }

    public void OnIncomingConnection(IPlayer player, string ipAddress, ushort port)
    {
        Console.WriteLine($"Connection from {ipAddress}:{port}");
    }

    public void OnPlayerConnect(IPlayer player)
    {
    }

    public void OnPlayerDisconnect(IPlayer player, PeerDisconnectReason reason)
    {
    }

    public void OnPlayerClientInit(IPlayer player)
    {
    }

    public void Dispose()
    {
        _dispatcher.RemoveEventHandler(this);
    }
}
```

## A gamemode without SampSharp.Entities

You can also write a gamemode on this layer only. Implement <xref:SampSharp.OpenMp.Core.IStartup> instead of `IEcsStartup`:

```csharp
using SampSharp.OpenMp.Core;
using SampSharp.OpenMp.Core.Api;

public class CoreStartup : IStartup, IPlayerSpawnEventHandler
{
    public void Initialize(IStartupContext context)
    {
        context.UseOpenMpLogger();
        context.Core.GetPlayers().GetPlayerSpawnDispatcher().AddEventHandler(this);
    }

    public bool OnPlayerRequestSpawn(IPlayer player) => true;

    public void OnPlayerSpawn(IPlayer player)
    {
        Console.WriteLine($"{player.GetName()} spawned");
    }
}
```

A project has one startup class: either this or an `IEcsStartup`.
