---
title: Streaming Events
uid: streaming-events
description: "The events of the streaming extension and their parameters."
---

# Streaming Events

Handle these [events](xref:events) with an `[Event]` method in a system, like the events of SampSharp.

| Signature | Returns | Description |
|---|---|---|
| `OnDynamicStreamIn(StreamedComponent, Player)` | `void` | An item was streamed in for a player. |
| `OnDynamicStreamOut(StreamedComponent, Player)` | `void` | An item was streamed out for a player. |
| `OnDynamicObjectMoved(DynamicObject)` | `void` | An object finished moving. |
| `OnPlayerEditDynamicObject(Player, DynamicObject, ObjectEditResponse response, Vector3 position, Vector3 rotation)` | `void` | A player edited an object. |
| `OnPlayerSelectDynamicObject(Player, DynamicObject, Vector3 position)` | `void` | A player selected an object. |
| `OnPlayerShootDynamicObject(Player, DynamicObject, PlayerBulletData bulletData)` | `bool` | A player shot an object. Return `false` to reject the hit. |
| `OnPlayerGiveDamageDynamicActor(Player, DynamicActor, float amount, uint weapon, BodyPart part)` | `void` | A player damaged an actor. |
| `OnPlayerPickUpDynamicPickup(Player, DynamicPickup)` | `void` | A player picked up a pickup. |
| `OnPlayerEnterDynamicCheckpoint(Player, DynamicCheckpoint)` | `void` | A player entered a checkpoint. |
| `OnPlayerLeaveDynamicCheckpoint(Player, DynamicCheckpoint)` | `void` | A player left a checkpoint. |
| `OnPlayerEnterDynamicRaceCheckpoint(Player, DynamicRaceCheckpoint)` | `void` | A player entered a race checkpoint. |
| `OnPlayerLeaveDynamicRaceCheckpoint(Player, DynamicRaceCheckpoint)` | `void` | A player left a race checkpoint. |
| `OnPlayerEnterDynamicArea(Player, DynamicArea)` | `void` | A player entered an [area](xref:streaming-areas). |
| `OnPlayerLeaveDynamicArea(Player, DynamicArea)` | `void` | A player left an area. |

`PlayerBulletData`, `ObjectEditResponse` and `BodyPart` are in the `SampSharp.OpenMp.Core.Api` namespace.

## Stream Events

`OnDynamicStreamIn` and `OnDynamicStreamOut` are raised for every type of item except areas. Ask for <xref:SampSharp.Entities.Extensions.Streaming.StreamedComponent> to receive all of them, or for one type to receive only that type:

```csharp
[Event]
public void OnDynamicStreamIn(DynamicActor actor, Player player)
{
    player.SendClientMessage($"An actor with skin {actor.Skin} is near you.");
}
```

Destroying an item or a player disconnecting raises neither event.

## Edited Objects

The result of editing an object is not applied by itself:

```csharp
[Event]
public void OnPlayerEditDynamicObject(Player player, DynamicObject dynamicObject, ObjectEditResponse response,
    Vector3 position, Vector3 rotation)
{
    if (response == ObjectEditResponse.Final)
    {
        dynamicObject.Position = position;
        dynamicObject.Rotation = rotation;
    }
}
```
