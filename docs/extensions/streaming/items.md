---
title: Streamed Items
uid: streaming-items
description: "Create dynamic objects, actors, pickups, 3D text labels, checkpoints and map icons."
---

# Streamed Items

Each type has a service which creates it. The examples on this page assume the type is [installed and enabled](xref:streaming).

All create methods accept these optional arguments:

| Argument | Description |
|---|---|
| `streamDistance` | Distance from which the item is streamed in. Each type has its own [default](xref:streaming-configuration#defaults). |
| `virtualWorld` | Virtual world of the item, -1 for every one. Actors default to 0, all other types to -1. |
| `interior` | Interior of the item, -1 for every one (default). |
| `parent` | Parent entity. The item is destroyed along with it. |

The components have properties such as `Position`, which you can change at any time. Players who have the item get the change.

## Objects

```csharp
[Event]
public void OnGameModeInit(IDynamicObjectService objects)
{
    var sign = objects.CreateObject(19353, new Vector3(0, 0, 5), Vector3.Zero);

    sign.SetMaterialText(0, "Welcome", ObjectMaterialSize.X256X128, "Arial", 40, true,
        Color.White, Color.Black, ObjectMaterialTextAlign.Center);

    sign.Move(new Vector3(0, 0, 10), speed: 2, rotation: new Vector3(0, 0, 90));
}
```

A <xref:SampSharp.Entities.Extensions.Streaming.DynamicObject> can be moved with `Move` and `Stop`, textured with `SetMaterial` and `SetMaterialText`, and have its camera collision turned off with `HasCameraCollision`. These apply every time the object is streamed in.

<xref:SampSharp.Entities.Extensions.Streaming.IDynamicObjectService> also lets a player edit an object or attach their camera to it with `Edit` and `AttachCamera`. The object stays streamed in meanwhile. The result of editing is not applied by itself, see <xref:streaming-events>.

## Actors

```csharp
[Event]
public void OnGameModeInit(IDynamicActorService actors)
{
    var guard = actors.CreateActor(skin: 71, position: new Vector3(0, 0, 3), angle: 90);
    guard.ApplyAnimation("DEALER", "DEALER_IDLE", 4.1f, loop: true, lockX: false, lockY: false,
        freeze: false, time: TimeSpan.Zero);
}
```

A <xref:SampSharp.Entities.Extensions.Streaming.DynamicActor> is shared by all players and exists while at least one player is near it. It is invulnerable unless you set `IsInvulnerable` to `false`, and is in one virtual world.

> [!NOTE]
> open.mp shows actors to players at its own pace, set by `network.stream_rate` (1 second by default), and only within its own stream radius. A player who may not see an actor does not get it, but open.mp still counts it as streamed in for them: `Actor.IsStreamedIn` is `true` and it counts towards the limit of actors per player.

## Pickups

```csharp
[Event]
public void OnGameModeInit(IDynamicPickupService pickups)
{
    pickups.CreatePickup(model: 1240, PickupType.ShowTillPickedUp, new Vector3(0, 0, 3));
}
```

A <xref:SampSharp.Entities.Extensions.Streaming.DynamicPickup> exists once for all players. It is hidden from players who may not see it, and open.mp only shows it within its own stream radius.

## 3D Text Labels

```csharp
[Event]
public void OnGameModeInit(IDynamicTextLabelService labels)
{
    labels.CreateTextLabel("Police station", Color.White, new Vector3(0, 0, 5), drawDistance: 30);
}
```

The stream distance of a <xref:SampSharp.Entities.Extensions.Streaming.DynamicTextLabel> is its draw distance unless you give one.

## Checkpoints

```csharp
[Event]
public void OnGameModeInit(IDynamicCheckpointService checkpoints)
{
    checkpoints.CreateCheckpoint(new Vector3(10, 0, 3), size: 3);

    checkpoints.CreateRaceCheckpoint(CheckpointType.Normal, position: new Vector3(20, 0, 3),
        nextPosition: new Vector3(40, 0, 3), size: 5);
}
```

A player has one <xref:SampSharp.Entities.Extensions.Streaming.DynamicCheckpoint> and one <xref:SampSharp.Entities.Extensions.Streaming.DynamicRaceCheckpoint> at a time: the one with the highest priority, then the nearest.

> [!WARNING]
> The streamer uses these two checkpoints of a player to show yours. While you use dynamic checkpoints, do not call <xref:SampSharp.Entities.SAMP.Player.SetCheckpoint*>, <xref:SampSharp.Entities.SAMP.Player.SetRaceCheckpoint*>, <xref:SampSharp.Entities.SAMP.Player.DisableCheckpoint*> or <xref:SampSharp.Entities.SAMP.Player.DisableRaceCheckpoint*> yourself: you and the streamer would overwrite or remove each other's checkpoints. Create every checkpoint with `IDynamicCheckpointService` instead.

## Map Icons

```csharp
[Event]
public void OnGameModeInit(IDynamicMapIconService icons)
{
    icons.CreateMapIcon(new Vector3(0, 0, 3), default, Color.Red, MapIconType.Global);
}
```

The game shows at most 100 map icons to a player, numbered 0 to 99. By default, the streamer uses all of these numbers for your <xref:SampSharp.Entities.Extensions.Streaming.DynamicMapIcon> items. If you also set icons yourself with <xref:SampSharp.Entities.SAMP.Player.SetMapIcon*>, keep some numbers free for them with the [map icon options](xref:streaming-configuration#defaults). With this setup, the streamer uses 10 to 99 and you can use 0 to 9:

```csharp
context.UseEntities()
    .UseDynamicMapIcons(options =>
    {
        options.FirstIconId = 10;
        options.IconCount = 90;
    });
```
