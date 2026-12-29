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

## Network packets and RPCs

open.mp lets you read, change, block and send the packets and RPCs which the server exchanges with its players. Their data is a <xref:SampSharp.OpenMp.Core.Api.NetworkBitStream>.

SampSharp does not define the IDs and layouts of the packets and RPCs. They are part of the network protocol, which you can look up in the [netcode of the open.mp server](https://github.com/openmultiplayer/open.mp/tree/master/Shared/NetCode).

> [!WARNING]
> The data which a client sends is not validated. Check the result of every read and every value you read. A bit stream which is passed to a handler is only valid until the handler returns, so do not keep it.

### Receiving

Implement <xref:SampSharp.OpenMp.Core.Api.ISingleNetworkInEventHandler> and register it for one RPC or packet ID on a network. Return `false` to stop the server from handling what was received.

This system reads the RPC with which a client sends a chat message:

```csharp
using SampSharp.OpenMp.Core.Api;

public class ChatRpcSystem : ISystem, ISingleNetworkInEventHandler, IDisposable
{
    private const int ChatRpc = 101;

    private readonly IIndexedEventDispatcher<ISingleNetworkInEventHandler> _dispatcher;

    public ChatRpcSystem(SampSharpEnvironment environment)
    {
        // The network of the SA-MP clients.
        var network = environment.Core.GetNetworks().First(x => x.GetNetworkType() == ENetworkType.RakNetLegacy);

        _dispatcher = network.GetPerRPCInEventDispatcher();
        _dispatcher.AddEventHandler(this, ChatRpc);
    }

    public bool OnReceive(IPlayer peer, NetworkBitStream bs)
    {
        if (!bs.ReadString8(out var message))
        {
            return false;
        }

        Console.WriteLine($"{peer.GetName()} sent {message}");
        return true;
    }

    public void Dispose()
    {
        _dispatcher.RemoveEventHandler(this, ChatRpc);
    }
}
```

For packets, use `GetPerPacketInEventDispatcher()`. To see what the server sends, implement <xref:SampSharp.OpenMp.Core.Api.ISingleNetworkOutEventHandler> and use `GetPerRPCOutEventDispatcher()` or `GetPerPacketOutEventDispatcher()`. To handle all IDs with one handler, use <xref:SampSharp.OpenMp.Core.Api.INetworkInEventHandler> with `GetInEventDispatcher()`, or <xref:SampSharp.OpenMp.Core.Api.INetworkOutEventHandler> with `GetOutEventDispatcher()`.

### Sending

Create a bit stream, write the data in the order the protocol expects and send it to a player. This sends the RPC which shows a message in the chat:

```csharp
using SampSharp.OpenMp.Core.Api;

public class RawMessageSystem : ISystem
{
    private const int ClientMessageRpc = 93;
    private const int SyncRpcChannel = 2; // OrderingChannel_SyncRPC of the open.mp SDK

    [PlayerCommand]
    public void Raw(Player player)
    {
        using var data = NetworkBitStream.Create();
        data.Stream.Write(0xFFFF00FFu);          // color (RGBA)
        data.Stream.WriteString32("Hello!");     // message

        IPlayer native = player;
        native.SendRPC(ClientMessageRpc, data.Stream, SyncRpcChannel);
    }
}
```

A packet has its ID in the data: write it as a `byte` first and send it with `SendPacket`. <xref:SampSharp.OpenMp.Core.Api.NetworkBitStream> also has readers and writers for the compressed types of the protocol.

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
