---
title: Class Selection and Spawning
uid: classes
description: "Add player classes, control class selection and spawning, or skip it."
---

# Class Selection and Spawning

When players join, they first see the class selection screen, where they browse through the classes of your gamemode. A class is a skin, a spawn position and up to three weapons, and optionally a team. After choosing one, the player spawns.

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## Adding classes

Add them when the gamemode starts, with <xref:SampSharp.Entities.SAMP.IServerService.AddPlayerClass*>:

```csharp
[Event]
public void OnGameModeInit(IServerService server)
{
    server.AddPlayerClass(teamId: 1, modelId: 280, spawnPosition: new Vector3(1552, -1675, 16), angle: 90,
        weapon1: Weapon.Colt45, weapon1Ammo: 100);

    server.AddPlayerClass(teamId: 2, modelId: 105, spawnPosition: new Vector3(2495, -1687, 13), angle: 0,
        weapon1: Weapon.Bat, weapon1Ammo: 1);
}
```

## Showing the selected class

`OnPlayerRequestClass` runs each time a player looks at another class. Use it to put the player and the camera somewhere nice:

```csharp
[Event]
public void OnPlayerRequestClass(Player player, Class selected)
{
    player.Position = new Vector3(1958, 1343, 15);
    player.Angle = 270;
    player.CameraPosition = new Vector3(1963, 1343, 16);
    player.SetCameraLookAt(player.Position);
}
```

## Refusing a spawn

Return `false` from `OnPlayerRequestSpawn` to keep the player on the class selection screen:

```csharp
[Event]
public bool OnPlayerRequestSpawn(Player player)
{
    if (player.Team == 1 && !IsPolice(player))
    {
        player.SendClientMessage("Only police officers can use this class.");
        return false;
    }

    return true;
}

private static bool IsPolice(Player player)
{
    return player.Name.StartsWith("Officer_");
}
```

## Without class selection

You can also decide yourself where a player spawns, for example from their saved data. Set the spawn information and spawn them:

```csharp
[PlayerCommand]
public void Home(Player player)
{
    player.SetSpawnInfo(team: 0, skin: 60, position: new Vector3(2495, -1687, 13), rotation: 0);
    player.Spawn();
}
```

To send a player back to class selection, call `player.ForceClassSelection()`. It takes effect at their next spawn.
