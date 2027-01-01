---
title: Areas
uid: streaming-areas
description: "Detect players entering and leaving circles, spheres, boxes and polygons."
---

# Areas

An area is an invisible shape which raises an event when a player enters or leaves it. Areas come with the `SampSharp.OpenMp.Extensions.Streaming.Areas` package, enabled with `UseDynamicAreas()`.

## Creating Areas

<xref:SampSharp.Entities.Extensions.Streaming.IDynamicAreaService> creates these shapes:

| Method | Shape |
|---|---|
| `CreateCircle(center, radius)` | Circle, at any height |
| `CreateSphere(center, radius)` | Sphere |
| `CreateCylinder(center, radius, minZ, maxZ)` | Circle with a height range |
| `CreateRectangle(min, max)` | Rectangle, at any height |
| `CreateCuboid(min, max)` | Box |
| `CreatePolygon(points, minZ, maxZ)` | Polygon, optionally with a height range |

```csharp
public class BankSystem : ISystem
{
    [Event]
    public void OnGameModeInit(IDynamicAreaService areas)
    {
        areas.CreateSphere(new Vector3(0, 0, 3), radius: 10);
    }

    [Event]
    public void OnPlayerEnterDynamicArea(Player player, DynamicArea area)
    {
        player.SendClientMessage("You entered the bank.");
    }

    [Event]
    public void OnPlayerLeaveDynamicArea(Player player, DynamicArea area)
    {
        player.SendClientMessage("You left the bank.");
    }
}
```

Areas are checked on every update which a player sends, and at least every `UpdateInterval`. Destroying an area or a player disconnecting does not raise a leave event.

`IsPlayerInArea`, `GetAreas` and `GetPlayers` tell who is in which area. They answer from the last check.

Every <xref:SampSharp.Entities.Extensions.Streaming.DynamicArea> has a `Position` and can be [attached](xref:streaming-visibility#attaching-items) to a player, vehicle or item. `Contains(point)` takes this into account.

## Limiting Items to an Area

Set the <xref:SampSharp.Entities.Extensions.Streaming.StreamedComponent.Area> of an item to only stream it to players inside that area. Use this for the furniture of a building, which would otherwise be visible through its walls. One area can be used for many items.

```csharp
[Event]
public void OnGameModeInit(IDynamicAreaService areas, IDynamicObjectService objects)
{
    var house = areas.CreateCuboid(new Vector3(0, 0, 0), new Vector3(20, 15, 6));
    var table = objects.CreateObject(2180, new Vector3(5, 5, 1), Vector3.Zero);

    table.Area = house;
}
```

Only the shape of the area counts, not its virtual world, interior or visibility. Nobody gets the item after its area is destroyed.
