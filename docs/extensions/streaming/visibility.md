---
title: Visibility and Attachments
uid: streaming-visibility
description: "Choose which players get a streamed item, and attach items to players, vehicles and other items."
---

# Visibility and Attachments

The members on this page are on <xref:SampSharp.Entities.Extensions.Streaming.StreamedComponent>, the base of every streamed item, including areas. For an area they decide who triggers it.

## Choosing Players

A new item is visible to every player, including players who connect later. You only need the methods below to change that.

To show an item to one player only, hide it from everyone first:

```csharp
var obj = objects.CreateObject(19353, new Vector3(0, 0, 5), Vector3.Zero);
obj.HideForAll();     // Now nobody gets it.
obj.ShowFor(player);  // Only this player gets it.
```

To show an item to everyone except one player:

```csharp
var obj = objects.CreateObject(19353, new Vector3(0, 0, 5), Vector3.Zero);
obj.HideFor(player);
```

`ShowForAll()` makes the item visible to everyone again.

Changes apply on the next server tick. Players do not see an item in between when you hide it right after you create it.

## Virtual Worlds and Interiors

`VirtualWorld` and `Interior` limit an item to one virtual world or interior, -1 means every one. `SetVirtualWorlds` and `SetInteriors` allow several:

```csharp
obj.SetVirtualWorlds(1, 2);
obj.SetInteriors(0, 3);
```

Actors can only be in one virtual world.

## Filters

A `Filter` adds a condition of your own:

```csharp
obj.Filter = player => player.Score >= 10;
```

The filter is asked again on every update of a player. If you know when its outcome changes, turn polling off and call `RefreshFilter()`. This is cheaper, as players who stand still can be skipped.

```csharp
obj.IsFilterPolled = false;

// Later, when the score of a player changed:
obj.RefreshFilter();
```

Set `IsEnabled` to `false` to stop streaming an item altogether.

## Priority

When more items are in range than the [limit](xref:streaming-configuration#defaults) allows, items with a higher `Priority` are streamed in first, then the nearest.

## Attaching Items

`AttachTo` makes an item follow a player, a vehicle or another streamed item. `Detach()` leaves it where it is.

```csharp
obj.AttachTo(vehicle, new Vector3(0, 0, 1), new Vector3(0, 0, 90));
```

The client moves these smoothly:

- objects attached to a player, vehicle or dynamic object
- text labels attached to a player or vehicle

The server moves all other attached items once per update, and their offset is in world axes. Only objects take a rotation.

Changing `Position` detaches an item. An item stays where it is when its target is destroyed.
