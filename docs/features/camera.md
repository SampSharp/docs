---
title: Camera and Spectating
uid: camera
description: "Set a fixed or moving camera and let players spectate."
---

# Camera and Spectating

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## A fixed camera

Set `CameraPosition` to move the camera, and `SetCameraLookAt` to choose what it looks at. `PutCameraBehindPlayer()` gives the player the normal camera back.

```csharp
[PlayerCommand]
public void Overview(Player player)
{
    player.CameraPosition = player.Position + new Vector3(0, 0, 40);
    player.SetCameraLookAt(player.Position);
}

[PlayerCommand]
public void Back(Player player)
{
    player.PutCameraBehindPlayer();
}
```

## A moving camera

`InterpolateCameraPosition` and `InterpolateCameraLookAt` move the camera from one point to another over a period of time:

```csharp
[PlayerCommand]
public void Flyover(Player player)
{
    var time = TimeSpan.FromSeconds(8);

    player.InterpolateCameraPosition(new Vector3(1500, -1800, 80), new Vector3(1500, -1500, 80), time, CameraCut.Move);
    player.InterpolateCameraLookAt(new Vector3(1600, -1700, 20), new Vector3(1600, -1400, 20), time, CameraCut.Move);
}
```

## Spectating

A spectating player follows another player or a vehicle and is not in the world themselves. Turn spectating on first, then choose what to watch:

```csharp
[PlayerCommand]
public void Watch(Player player, Player target)
{
    player.ToggleSpectating(true);
    player.Interior = target.Interior;
    player.VirtualWorld = target.VirtualWorld;

    if (target.Vehicle != null)
        player.SpectateVehicle(target.Vehicle);
    else
        player.SpectatePlayer(target);
}

[PlayerCommand]
public void StopWatching(Player player)
{
    player.ToggleSpectating(false);
}
```

Turning spectating off spawns the player again.

The target can change while you watch: when they enter or leave a vehicle, or go to another interior or virtual world, call the methods again. `OnPlayerStateChange` and `OnPlayerInteriorChange` tell you when.

For the parameters of commands, such as `Player target`, see <xref:commands>.
