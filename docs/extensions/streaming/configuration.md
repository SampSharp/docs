---
title: Streaming Configuration
uid: streaming-configuration
description: "How the streamer chooses what a player gets, and the options and limits you can set."
---

# Streaming Configuration

## How Streaming Works

- Every player is updated once per `UpdateInterval`, spread over the server ticks. New items and changes of visibility are applied on the next server tick.
- A player who stands still is skipped while nothing changes near them, and updated anyway every `IdleUpdateInterval`.
- An item is in range within its stream distance, in a matching virtual world and interior. Once streamed in, it stays until the player is `StreamOutMargin` further away.
- When more is in range than the limit of a type, a higher `Priority` wins, then the shortest distance.
- NPCs get nothing. Spectating players stream around their camera; areas are tested at the player position.

After a teleport, update a player immediately with <xref:SampSharp.Entities.Extensions.Streaming.IStreamingService>. Actors and pickups, which exist once for all players, follow at the next update interval.

```csharp
player.Position = new Vector3(100, 200, 10);
streaming.Update(player);
```

## General Options

Configure <xref:SampSharp.Entities.Extensions.Streaming.StreamingOptions> in `ConfigureServices`:

```csharp
public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    services.Configure<StreamingOptions>(options =>
    {
        options.UpdateInterval = TimeSpan.FromMilliseconds(100);
    });
}
```

| Option | Default | Description |
|---|---|---|
| `UpdateInterval` | 200 ms | Interval in which every player is updated once. |
| `IdleUpdateInterval` | 2 s | Interval for a player for whom nothing changes. Zero updates every player every time. |
| `StreamOutMargin` | 10 | Extra distance before a streamed item is removed. |
| `LookAhead` | 500 ms | How far ahead the position of a moving player is predicted, so fast players get items earlier. Zero turns this off. |
| `MaxStreamInsPerUpdate` | 100 | Most items of one type created in one update of a player. The rest follows in the next updates. |
| `WorldHalfSize` | 6000 | Half the width of the indexed part of the world. Items outside it work, but less efficiently. |
| `QuadtreeDepth` | 10 | Maximum depth of the spatial index. |

## Defaults

Pass a delegate to the enable method to set the options of a type:

```csharp
context.UseEntities()
    .UseDynamicObjects(options => options.MaxStreamedPerPlayer = 700)
    .UseDynamicMapIcons(options =>
    {
        options.FirstIconId = 10;
        options.IconCount = 90;
    });
```

| Type | Limit | Default limit | Default stream distance |
|---|---|---|---|
| Objects | `MaxStreamedPerPlayer` | 800 per player | `DefaultStreamDistance`: 600 |
| Actors | `MaxStreamed` | 500 in total | `DefaultStreamDistance`: 200 |
| Pickups | `MaxStreamed` | 2000 in total | `DefaultStreamDistance`: 200 |
| 3D text labels | `MaxStreamedPerPlayer` | 500 per player | The draw distance |
| Checkpoints | Not configurable | 1 of each kind per player | `DefaultStreamDistance`: 250 |
| Map icons | `IconCount`, from `FirstIconId` | 100 per player, from 0 | `DefaultStreamDistance`: 750 |

For objects, 3D text labels and map icons, `SetMaxStreamed(player, max)` on their service overrides the limit for one player until they disconnect.

The limits of the game include the items you create without the streamer. When the object or actor pool of the server is full, nothing more is streamed in until there is room.
