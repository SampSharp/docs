---
title: Your First Gamemode
uid: example-first-gamemode
description: "Tutorial: spawning, a vehicle command and a timer in a first gamemode."
---

# Your First Gamemode

In this tutorial you make a gamemode in which players spawn in Los Santos, can spawn a car, and get money for staying online. Create a project first, see <xref:quick-start>, and remove `MyFirstSystem.cs`. Each step adds to one new file, `GameSystem.cs`.

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## 1. A system

Code lives in [systems](xref:systems). Add a player class, so players can spawn, and greet them:

```csharp
using System.Numerics;

namespace MyFirstGameMode;

public class GameSystem : ISystem
{
    [Event]
    public void OnGameModeInit(IServerService server)
    {
        server.SetGameModeText("My first gamemode");
        server.AddPlayerClass(modelId: 60, spawnPosition: new Vector3(2495, -1687, 13), angle: 0);
    }

    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.SendClientMessage($"Welcome, {player.Name}! Type /car for a ride.");
    }
}
```

Run it, connect, and pick the class.

## 2. A command

Add this method to the class. It spawns a car next to the player:

```csharp
[PlayerCommand]
public void Car(Player player, IWorldService world)
{
    world.CreateVehicle(VehicleModelType.Infernus, player.Position + new Vector3(3, 0, 0), player.Angle, -1, -1);
}
```

Now a player who types `/car` often fills the server with cars. Remember which car belongs to whom with a [component](xref:entities-components), and remove the old one. Replace the method with:

```csharp
[PlayerCommand]
public void Car(Player player, IWorldService world)
{
    var owned = player.GetComponent<OwnedCar>() ?? player.AddComponent<OwnedCar>();

    // A destroyed component converts to false
    if (owned.Vehicle)
        owned.Vehicle!.Destroy();

    owned.Vehicle = world.CreateVehicle(VehicleModelType.Infernus, player.Position + new Vector3(3, 0, 0),
        player.Angle, -1, -1);
}
```

and add the component to the file, below the system:

```csharp
public class OwnedCar : Component
{
    public Vehicle? Vehicle { get; set; }
}
```

The car stays when its owner leaves. Remove it in another event:

```csharp
[Event]
public void OnPlayerDisconnect(Player player, DisconnectReason reason)
{
    var vehicle = player.GetComponent<OwnedCar>()?.Vehicle;

    if (vehicle)
        vehicle!.Destroy();
}
```

## 3. A timer

Give every player money each minute. A [timer](xref:timers) method can ask for services, such as the entity manager:

```csharp
[Timer(60_000)]
public void PayDay(IEntityManager entities)
{
    foreach (var player in entities.GetComponents<Player>())
    {
        player.GiveMoney(100);
        player.SendClientMessage("Payday: $100");
    }
}
```

## Next

The money is gone when the player leaves. To keep it, save it in a file or a database, see <xref:async>.
