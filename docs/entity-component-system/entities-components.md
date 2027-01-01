---
title: Entities and Components
uid: entities-components
description: "Create entities and components, build hierarchies, destroy them and check whether they are still alive."
---

# Entities and Components

In SampSharp, an **entity** is a unique object in the game world, such as a player, vehicle, or object. **Components** are data containers that are attached to entities to define their properties or state. Components should not contain logic or behavior; instead, logic is implemented in systems that operate on entities with specific components. An entity only exists in the ECS world when it has at least one component attached.

Entities and components are the building blocks of the ECS architecture:
- Entities are identified by an `EntityId` (<xref:SampSharp.Entities.EntityId>)
- Components are subclasses of <xref:SampSharp.Entities.Component>
- Systems operate on entities by handling events; the dispatcher resolves the relevant components from the involved entities and passes them to the handler

## Creating Entities

Entities are created implicitly when you add the first component to a new `EntityId`. You can generate a new entity identifier using:


```csharp
var entityId = EntityId.NewEntityId();
```

To add a component and thus create the entity, use the <xref:SampSharp.Entities.IEntityManager> interface. For example, with a custom component:

```csharp
var myComponent = entityManager.AddComponent<MyFirstComponent>(entityId);
```

- The entity is created when the first component is added.
- You can add more components to the same entity using the same `entityId`.

> [!NOTE]
> Built-in components such as <xref:SampSharp.Entities.SAMP.Player>, <xref:SampSharp.Entities.SAMP.Pickup>, and <xref:SampSharp.Entities.SAMP.Vehicle> are managed by SampSharp and should not be manually added to an entity.

## Creating Custom Components

To create a custom component, simply inherit from <xref:SampSharp.Entities.Component>:

```csharp
public class BankAccount : Component
{
    public decimal Balance { get; set; }
    
    public void Deposit(decimal amount)
    {
        Balance += amount;
    }
    
    public void Withdraw(decimal amount)
    {
        if (amount <= Balance)
            Balance -= amount;
    }
}
```

You can then add your custom component to an entity:

```csharp
var accountComponent = player.AddComponent<BankAccount>();
accountComponent.Deposit(100);
```

## Entity Hierarchy and Nesting


Entities can be organized in a parent-child hierarchy. When you add a component to an entity, you can specify a parent entity:

```csharp
var childId = EntityId.NewEntityId();
entityManager.AddComponent<BankAccount>(childId, parentId);
```

- Destroying a parent entity will recursively destroy all its children and their components.

### Example: round-scoped entities

A common use case for entity hierarchies is **lifetime grouping**: tie a set of transient entities to a single parent, then destroy the parent to clean them all up at once. All `IWorldService.Create*` methods accept an optional `parent` parameter for exactly this.

For example, a deathmatch round that spawns weapon pickups and a control zone can parent everything to a `Round` entity. Destroying that entity at the end of the round removes the pickups and gang zone in one call:

```mermaid
graph TD
    R(Round Entity) --> RC[Round]
    R --> P1(Pickup Entity)
    P1 --> P1C[Pickup]
    R --> P2(Pickup Entity)
    P2 --> P2C[Pickup]
    R --> GZ(GangZone Entity)
    GZ --> GZC[GangZone]
```

## Destroying Entities and Components

Destroying an entity removes all its components and recursively destroys all child entities.
You can destroy an entity using:

```csharp
entityManager.Destroy(entityId);
```

Or from a component:

```csharp
component.DestroyEntity();
```

You can also destroy a single component:

```csharp
component.Destroy();
```

## Finding Components

<xref:SampSharp.Entities.IEntityManager.GetComponents*> returns the components of a type as an array. To go through them without copying them into an array, for example in a timer which runs often, use <xref:SampSharp.Entities.IEntityManager.EnumerateComponents*>:

```csharp
foreach (var player in entityManager.EnumerateComponents<Player>())
{
    player.GiveMoney(1);
}
```

The result is a live view. You can add and destroy components while you go through it: those which are destroyed before they are reached are skipped, and those which are added are not included.

## Component Lifecycle Events

A component can react to its own lifetime by overriding `OnInitializeComponent` and `OnDestroyComponent`. To react to it from a system, which can also use services, handle these [events](xref:events):

| Event | When it is raised |
|---|---|
| `OnComponentAdded` | A component was added to an entity, after its `OnInitializeComponent` |
| `OnComponentDestroying` | A component is about to be destroyed, before its `OnDestroyComponent`, so it can still be used |

The type of the first parameter selects which components the handler receives: those of that type or a type derived from it. Declare it as <xref:SampSharp.Entities.Component> to receive every component. The events are also raised for built-in components, such as <xref:SampSharp.Entities.SAMP.Player> and <xref:SampSharp.Entities.SAMP.Vehicle>.

This example shows a text draw to a player for as long as they have a `HudComponent`:

```csharp
using System.Numerics;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;

public class HudComponent : Component
{
    public PlayerTextDraw? TextDraw { get; set; }
}

public class HudSystem : ISystem
{
    [Event]
    public void OnComponentAdded(HudComponent hud, Player player, IWorldService worldService)
    {
        hud.TextDraw = worldService.CreatePlayerTextDraw(player, new Vector2(20, 400), "Welcome");
        hud.TextDraw.Show();
    }

    [Event]
    public void OnComponentDestroying(HudComponent hud)
    {
        // The text draw may already be gone, for example when the player disconnects
        if (hud.TextDraw is { IsComponentAlive: true } textDraw)
        {
            textDraw.DestroyEntity();
        }
    }
}
```

Adding and destroying the component runs these handlers:

```csharp
var hud = player.AddComponent<HudComponent>(); // shows the text draw
hud.Destroy(); // removes it
```

The second parameter is optional and receives the entity the component is attached to. Declare it as an <xref:SampSharp.Entities.EntityId>, or as one of the components of that entity, such as `Player` in the example above. If the entity has no component of that type, the handler is not called. Any further parameters are [services](xref:events#dependency-injection-in-event-handlers).

Destroying a component from your game mode and a player disconnecting both raise `OnComponentDestroying`.

> [!IMPORTANT]
> `OnComponentDestroying` is not raised when open.mp destructs a native object itself, because the object cannot be used safely at that point. This happens when another server component releases the object, and for most objects when the server shuts down. `OnDestroyComponent` still runs, so do not rely on the event for work which must always happen.

When an entity is destroyed, its child entities are destroyed before its own components. A player text draw is a child of its player, which is why the example checks that it is still alive.

> [!NOTE]
> A component which destroys itself in `OnInitializeComponent` raises neither event. The events are raised by the entity manager of SampSharp; a custom <xref:SampSharp.Entities.IEntityManager> implementation does not raise them.

## Component Liveness

Once a component is destroyed — directly via `Destroy()`, indirectly via `DestroyEntity()`, or when its underlying game object goes away (for example, when a player disconnects) — the C# object remains in memory until the garbage collector reclaims it, but calling methods or accessing properties that touch the underlying native handle will throw `ObjectDisposedException`.

If your code holds onto a component across a boundary where it could have been destroyed in the meantime — typically across `await`, a timer callback, or a captured closure — check liveness before using it:

```csharp
[Event]
public async Task OnPlayerConnect(Player player)
{
    await SomeLongRunningWorkAsync();

    if (player)
        player.SendClientMessage("Welcome back to your seat.");
}
```

Every component is implicitly truthy when alive and falsy when destroyed or `null`, so `if (component)` is enough. The underlying flag is also exposed as `component.IsComponentAlive` if you need to read it explicitly. Inside `OnDestroyComponent` and `OnComponentDestroying` handlers, the related `IsDestroying` property is `true` — useful for distinguishing the destruction pass from normal operation.

## Working with Components from a Component

From any <xref:SampSharp.Entities.Component>, you can:
- Get another component on the same entity: `component.GetComponent<OtherComponent>()`
- Add a component to the same entity: `component.AddComponent<OtherComponent>()`
- Get components in children or parent entities: `component.GetComponentInChildren<T>()`, `component.GetComponentInParent<T>()`, etc.

See <xref:SampSharp.Entities.Component> for all available methods.

## Provided Components in SampSharp

Below is a list of the most important components provided by SampSharp:

| Component | Description |
|-----------|-------------|
| <xref:SampSharp.Entities.SAMP.Actor> | Represents an actor (non-movable NPC) in the world |
| <xref:SampSharp.Entities.SAMP.Class> | Represents a player class |
| <xref:SampSharp.Entities.SAMP.GangZone> | Represents a gang zone |
| <xref:SampSharp.Entities.SAMP.GlobalObject> | Represents an object |
| <xref:SampSharp.Entities.SAMP.Menu> | Represents a menu |
| <xref:SampSharp.Entities.SAMP.Npc> | Represents a non-player character |
| <xref:SampSharp.Entities.SAMP.Pickup> | Represents a pickup item |
| <xref:SampSharp.Entities.SAMP.Player> | Represents a player |
| <xref:SampSharp.Entities.SAMP.PlayerGangZone> | Player-specific gang zone |
| <xref:SampSharp.Entities.SAMP.PlayerObject> | Player-specific object |
| <xref:SampSharp.Entities.SAMP.PlayerPickup> | Player-specific pickup |
| <xref:SampSharp.Entities.SAMP.PlayerTextDraw> | Player-specific textdraw |
| <xref:SampSharp.Entities.SAMP.PlayerTextLabel> | Player-specific text label |
| <xref:SampSharp.Entities.SAMP.TextDraw> | Represents a textdraw |
| <xref:SampSharp.Entities.SAMP.TextLabel> | Represents a text label |
| <xref:SampSharp.Entities.SAMP.Vehicle> | Represents a vehicle |
