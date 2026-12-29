---
title: Checkpoints and Map Icons
uid: checkpoints
description: "Checkpoints, race checkpoints and map icons for a player."
---

# Checkpoints and Map Icons

Checkpoints and map icons tell a player where to go. Both belong to one player: each player has their own.

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## Checkpoints

A checkpoint is a red marker on the ground, which also shows on the radar. A player can have one at a time. Setting a new one replaces the old one.

```csharp
using System.Numerics;

public class DeliverySystem : ISystem
{
    private readonly Vector3 _destination = new(2000, -1500, 13);

    [PlayerCommand]
    public void Deliver(Player player)
    {
        player.SetCheckpoint(_destination, 3);
        player.SendClientMessage("Bring the package to the red marker.");
    }

    [Event]
    public void OnPlayerEnterCheckpoint(Player player)
    {
        player.DisableCheckpoint();
        player.GiveMoney(500);
    }
}
```

`player.InCheckpoint` tells whether the player is inside it now, and `OnPlayerLeaveCheckpoint` runs when they leave.

The event does not say which checkpoint was entered. If your gamemode uses checkpoints for several things, remember what you set each one for, for example with a [component](xref:entities-components) on the player.

## Race checkpoints

A race checkpoint can show an arrow to the next one, a finish flag, or a ring in the air. See <xref:SampSharp.Entities.SAMP.CheckpointType> for the types.

```csharp
using System.Numerics;

public class RaceSystem : ISystem
{
    private readonly Vector3[] _route =
    [
        new(2000, -1500, 13),
        new(2100, -1500, 13),
        new(2100, -1600, 13)
    ];

    [PlayerCommand]
    public void Race(Player player)
    {
        player.AddComponent<Racer>();
        ShowCheckpoint(player, 0);
    }

    [Event]
    public void OnPlayerEnterRaceCheckpoint(Player player)
    {
        var racer = player.GetComponent<Racer>();
        if (racer == null)
            return;

        racer.Next++;

        if (racer.Next < _route.Length)
        {
            ShowCheckpoint(player, racer.Next);
            return;
        }

        player.DisableRaceCheckpoint();
        player.DestroyComponents<Racer>();
        player.SendClientMessage("Finished!");
    }

    private void ShowCheckpoint(Player player, int index)
    {
        var isLast = index == _route.Length - 1;

        player.SetRaceCheckpoint(
            isLast ? CheckpointType.Finish : CheckpointType.Normal,
            _route[index],
            isLast ? _route[index] : _route[index + 1],
            size: 5);
    }
}

public class Racer : Component
{
    public int Next { get; set; }
}
```

## Events

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerEnterCheckpoint(Player)` | `void` | Player entered a checkpoint. |
| `OnPlayerLeaveCheckpoint(Player)` | `void` | Player left a checkpoint. |
| `OnPlayerEnterRaceCheckpoint(Player)` | `void` | Player entered a race checkpoint. |
| `OnPlayerLeaveRaceCheckpoint(Player)` | `void` | Player left a race checkpoint. |

A handler declares all of these parameters in this order, see <xref:events>. The <xref:built-in-events> page lists every event.

## Map icons

A map icon is a symbol on the radar and the map. A player can have 100 of them, numbered 0 to 99. You choose the number, and use it again to remove or replace the icon.

```csharp
[Event]
public void OnPlayerConnect(Player player)
{
    player.SetMapIcon(
        iconId: 0,
        position: new Vector3(1172, -1323, 15),
        type: MapIcon.Hospital,
        color: Color.White,
        style: MapIconType.Local);
}
```

`MapIconType.Local` shows the icon on the radar when the player is near, `Global` also when they are far away. Remove an icon with `player.RemoveMapIcon(0)`.

See <xref:SampSharp.Entities.SAMP.MapIcon> for all symbols. A few of them crash the game when the map legend is shown; the compiler warns you when you use one.
