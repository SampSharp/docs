---
title: Streaming
uid: streaming
description: "Create more objects, actors and other items than the game allows with the SampSharp streaming extension."
---

# Streaming

The streaming extension lets you create more objects, actors, pickups, 3D text labels, checkpoints and map icons than the game allows. Each player only gets what is near them. It also adds areas with enter and leave events. It is written in C# and does not use the streamer plugin.

The source is at [SampSharp/streaming](https://github.com/SampSharp/streaming).

> [!IMPORTANT]
> The extension is a prerelease and requires SampSharp 1.0.0.

## Packages

Add the packages for the types you use. Each of them brings in the base package, `SampSharp.OpenMp.Extensions.Streaming`.

| Package | Enable with | Create with |
|---|---|---|
| `SampSharp.OpenMp.Extensions.Streaming.Objects` | <xref:SampSharp.Entities.Extensions.Streaming.DynamicObjectExtensions.UseDynamicObjects*> | <xref:SampSharp.Entities.Extensions.Streaming.IDynamicObjectService> |
| `SampSharp.OpenMp.Extensions.Streaming.Actors` | <xref:SampSharp.Entities.Extensions.Streaming.DynamicActorExtensions.UseDynamicActors*> | <xref:SampSharp.Entities.Extensions.Streaming.IDynamicActorService> |
| `SampSharp.OpenMp.Extensions.Streaming.Areas` | <xref:SampSharp.Entities.Extensions.Streaming.DynamicAreaExtensions.UseDynamicAreas*> | <xref:SampSharp.Entities.Extensions.Streaming.IDynamicAreaService> |
| `SampSharp.OpenMp.Extensions.Streaming.Pickups` | <xref:SampSharp.Entities.Extensions.Streaming.DynamicPickupExtensions.UseDynamicPickups*> | <xref:SampSharp.Entities.Extensions.Streaming.IDynamicPickupService> |
| `SampSharp.OpenMp.Extensions.Streaming.TextLabels` | <xref:SampSharp.Entities.Extensions.Streaming.DynamicTextLabelExtensions.UseDynamicTextLabels*> | <xref:SampSharp.Entities.Extensions.Streaming.IDynamicTextLabelService> |
| `SampSharp.OpenMp.Extensions.Streaming.Checkpoints` | <xref:SampSharp.Entities.Extensions.Streaming.DynamicCheckpointExtensions.UseDynamicCheckpoints*> | <xref:SampSharp.Entities.Extensions.Streaming.IDynamicCheckpointService> |
| `SampSharp.OpenMp.Extensions.Streaming.MapIcons` | <xref:SampSharp.Entities.Extensions.Streaming.DynamicMapIconExtensions.UseDynamicMapIcons*> | <xref:SampSharp.Entities.Extensions.Streaming.IDynamicMapIconService> |

## Installation

Add a package to your game mode project, for example for objects:

```bash
dotnet add package SampSharp.OpenMp.Extensions.Streaming.Objects --prerelease
```

Enable each type in your `Startup` class:

```csharp
using SampSharp.Entities.Extensions.Streaming;

public void Initialize(IStartupContext context)
{
    context.UseEntities()
        .UseDynamicObjects();
}
```

All types of the extension are in the `SampSharp.Entities.Extensions.Streaming` namespace.

## Your First Streamed Object

Inject the service of a type into an event handler or [system](xref:systems) and create items with it:

```csharp
[Event]
public void OnGameModeInit(IDynamicObjectService objects)
{
    var gate = objects.CreateObject(
        modelId: 980,
        position: new Vector3(0, 0, 4),
        rotation: Vector3.Zero);

    gate.Move(new Vector3(0, 0, -2), speed: 3);
}
```

The object is streamed in for every player who comes within 600 units, the default [stream distance](xref:streaming-configuration#defaults) of objects, and streamed out when they leave. Pass `streamDistance` to change it for one object.

Every streamed item is a component on its own entity. You can add your own components to it, give it a parent and destroy it with `Destroy()`, see <xref:entities-components>.

> [!NOTE]
> Items which you create with <xref:SampSharp.Entities.SAMP.IWorldService> are not streamed. They count towards the same limits of the game as streamed items.

## In This Section

- <xref:streaming-items>: objects, actors, pickups, text labels, checkpoints and map icons
- <xref:streaming-areas>: areas with enter and leave events
- <xref:streaming-visibility>: who gets an item, and attaching items
- <xref:streaming-events>: every event of the extension
- <xref:streaming-configuration>: how items are chosen, options and limits
