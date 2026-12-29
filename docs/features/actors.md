---
title: Actors
uid: actors
description: "Create actors: characters which stand in the world, with animations and damage."
---

# Actors

An actor is a character which stands in the world and does nothing on its own, such as a shop clerk, a quest giver or a bystander. Unlike an [NPC](xref:npcs), an actor cannot walk, drive or shoot. Actors are represented by the <xref:SampSharp.Entities.SAMP.Actor> component.

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## Creating an actor

Use <xref:SampSharp.Entities.SAMP.IWorldService.CreateActor*> with a skin, a position and the direction the actor faces in degrees:

```csharp
[Event]
public void OnGameModeInit(IWorldService world)
{
    var clerk = world.CreateActor(
        modelId: 179,
        position: new Vector3(2000, -1500, 13.5f),
        rotation: 90);

    clerk.IsInvulnerable = true;
}
```

## Animations

An actor can play an animation. The library and name of all animations are listed on the [open.mp website](https://open.mp/docs/scripting/resources/animations).

```csharp
using System.Numerics;

public class BartenderSystem : ISystem
{
    [Event]
    public void OnGameModeInit(IWorldService world)
    {
        var bartender = world.CreateActor(171, new Vector3(2005, -1500, 13.5f), 0);

        bartender.ApplyAnimation("BAR", "Barserve_loop", 4.1f,
            loop: true, lockX: false, lockY: false, freeze: false, time: TimeSpan.Zero);
    }
}
```

Call `ClearAnimations()` to stop it.

> [!NOTE]
> A player only sees an animation when the actor is streamed in for that player. Apply it again in `OnActorStreamIn` if players have to see it when they arrive later.

## Damage

An actor which is not invulnerable raises an event when a player hurts it. open.mp does not lower its health for you:

```csharp
public class ActorDamageSystem : ISystem
{
    [Event]
    public void OnPlayerGiveDamageActor(Player player, Actor actor, float amount, Weapon weapon, BodyPart part)
    {
        actor.Health -= amount;

        player.SendClientMessage($"You did {amount} damage.");
    }
}
```

An actor has no death state. When its health reaches zero it keeps standing, and there is no event or death message. To let it fall or disappear, play an animation or destroy the actor yourself.

Setting `IsInvulnerable` stops `OnPlayerGiveDamageActor` from firing. A player only notices the change when the actor streams in again, so set it when you create the actor.

## Events

| Signature | Returns | Description |
|---|---|---|
| `OnActorStreamIn(Actor, Player forPlayer)` | `void` | Actor streamed in. |
| `OnActorStreamOut(Actor, Player forPlayer)` | `void` | Actor streamed out. |
| `OnPlayerGiveDamageActor(Player, Actor, float amount, Weapon weapon, BodyPart part)` | `void` | Player damaged an actor. |

A handler declares all of these parameters in this order, see <xref:events>. The <xref:built-in-events> page lists every event.

## Removing an actor

Call `Destroy()` on the component.

See <xref:SampSharp.Entities.SAMP.Actor> for the full API.
