---
title: Players
uid: players
description: "The Player component: class selection and spawning, events, camera, sounds and state per player."
---

# Players

A connected player is represented by the <xref:SampSharp.Entities.SAMP.Player> component, which SampSharp attaches to the player's entity automatically when the client connects. You never create or destroy `Player` components yourself — the lifecycle is driven by the server.

## Accessing players

The most common way to obtain a `Player` is as a parameter on an [event handler](xref:events):

```csharp
[Event]
public void OnPlayerConnect(Player player)
{
    player.SendClientMessage($"Welcome, {player.Name}!");
}
```

To broadcast to every connected player, call <xref:SampSharp.Entities.SAMP.IWorldService.SendClientMessage*> rather than looping yourself:

```csharp
worldService.SendClientMessage(Color.Yellow, "Round starting in 30 seconds.");
```

When you need to act on a subset of players — for example, only players on a team — enumerate via the entity manager and filter:

```csharp
foreach (var player in entityManager.GetComponents<Player>())
{
    if (player.Team == redTeam)
        player.SendClientMessage(Color.Red, "Defend the flag!");
}
```

## NPCs and players

SampSharp has two NPC mechanisms, and only one of them produces a `Player`:

- **`IServerService.ConnectNpc(name, script)`** — the **deprecated** legacy SA-MP path. The NPC connects to the server like any client and is exposed as a `Player`; <xref:SampSharp.Entities.SAMP.Player.IsNpc> returns `true` on it.
- **`IWorldService.CreateNpc(name)`** — the recommended open.mp path. Returns a separate <xref:SampSharp.Entities.SAMP.Npc> component on its own entity. It is **not** a `Player`, and player events do not fire for it.

If you have legacy NPCs and want a handler to run only for human players, filter on `IsNpc`:

```csharp
[Event]
public void OnPlayerSpawn(Player player)
{
    if (player.IsNpc)
        return;

    player.GiveMoney(1000);
}
```

See <xref:npcs> for details on both NPC mechanisms.

## Class selection and spawning

When players join, they first see the class selection screen, where they browse through the classes of your gamemode. A class is a skin, a spawn position and up to three weapons, and optionally a team. The events run in this order:

1. `OnPlayerConnect`: the player joins the server.
2. `OnPlayerRequestClass`: runs each time the player looks at another class.
3. `OnPlayerRequestSpawn`: the player presses spawn. Return `false` to refuse.
4. `OnPlayerSpawn`: the player is in the world.

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

### Adding classes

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

### Showing the selected class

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

### Extra data on a class

`AddPlayerClass` returns the <xref:SampSharp.Entities.SAMP.Class> component of the new class. Attach your own [components](xref:entities-components) to it to keep information such as the name of a faction, and read it here:

```csharp
public class Faction : Component
{
    public string Name { get; set; } = "";
}

public class FactionSystem : ISystem
{
    [Event]
    public void OnGameModeInit(IServerService server)
    {
        var police = server.AddPlayerClass(modelId: 280, spawnPosition: new Vector3(1552, -1675, 16), angle: 90);
        police.AddComponent<Faction>().Name = "LSPD";
    }

    [Event]
    public void OnPlayerRequestClass(Player player, Class selected)
    {
        var faction = selected.GetComponent<Faction>();

        if (faction != null)
            player.GameText($"~y~{faction.Name}", TimeSpan.FromSeconds(2), GameTextStyle.Style3);
    }
}
```

To change the spawn data of a class later, call <xref:SampSharp.Entities.SAMP.Class.SetSpawnData*>.

### Refusing a spawn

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

### Without class selection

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

## Events

SampSharp surfaces a wide range of player events. A few of the most commonly used:

```csharp
public class PlayerEventSystem : ISystem
{
    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.SendClientMessage($"Hello, {player.Name}.");
    }

    [Event]
    public void OnPlayerDisconnect(Player player, DisconnectReason reason)
    {
        Console.WriteLine($"{player.Name} left ({reason}).");
    }

    [Event]
    public void OnPlayerSpawn(Player player)
    {
        player.GiveWeapon(Weapon.Colt45, 50);
    }

    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason)
    {
        if (killer != null)
            killer.Score++;
    }

    [Event]
    public bool OnPlayerText(Player player, string message)
    {
        // Return false to suppress the message; return true to let it propagate to chat.
        return !message.Contains("badword", StringComparison.OrdinalIgnoreCase);
    }
}
```

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerConnect(Player)` | `void` | A player connected. |
| `OnPlayerDisconnect(Player, DisconnectReason reason)` | `void` | A player disconnected. |
| `OnPlayerRequestClass(Player, Class)` | `bool` *(true)* | Player selected a class at class selection. |
| `OnPlayerRequestSpawn(Player)` | `bool` *(true)* | Player attempts to spawn. Return `false` to reject. |
| `OnPlayerSpawn(Player)` | `void` | Player spawned. |
| `OnPlayerDeath(Player, Player killer, Weapon reason)` | `void` | Player died. |
| `OnPlayerTakeDamage(Player, Player from, float amount, Weapon weapon, BodyPart part)` | `void` | Player took damage. |
| `OnPlayerText(Player, string message)` | `bool` *(true)* | Player sent chat. Return `false` to suppress the message. |
| `OnPlayerStateChange(Player, PlayerState newState, PlayerState oldState)` | `void` | Player state changed (on foot, driving, ...). |
| `OnPlayerKeyStateChange(Player, Keys newKeys, Keys oldKeys)` | `void` | Pressed keys changed. |

A handler declares all of these parameters in this order, see <xref:events>. The <xref:built-in-events> page lists every event.

## Manipulating players

The `Player` component exposes properties and methods covering most things you'd want to do to a player. A small sampler:

```csharp
// Identity and stats
player.SetName("NewName");
player.Score = 100;
player.GiveMoney(500);

// World state
player.Position = new Vector3(0, 0, 5);
player.SetPositionFindZ(new Vector3(1000, -1500, 0)); // snap to nearest ground
player.Interior = 1;
player.VirtualWorld = 42;

// Health and combat
player.Health = 100f;
player.Armour = 50f;
player.GiveWeapon(Weapon.Deagle, 100);
player.SetArmedWeapon(Weapon.Deagle);
player.ResetWeapons();

// Vehicle interaction
player.PutInVehicle(vehicle, seatId: 0);
player.RemoveFromVehicle();

// UI and feedback
player.SendClientMessage(Color.Lime, "You picked up $500.");
player.GameText("~r~WASTED", TimeSpan.FromSeconds(3), GameTextStyle.Style2);
player.PlaySound(1057);

// Animation
player.ApplyAnimation(
    animationLibrary: "DANCING",
    animationName: "dnce_M_b",
    fDelta: 4.1f,
    loop: true, lockX: false, lockY: false, freeze: false,
    time: TimeSpan.Zero);
player.ClearAnimations();

// Moderation
player.Kick();
player.Ban("Cheating");
```

See <xref:SampSharp.Entities.SAMP.Player> for the full API.

## Camera and spectating

### A fixed camera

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

### A moving camera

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

### Spectating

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

## Sounds and music

### Game sounds

`PlaySound` plays one of the sounds of the game for one player. See the [list of sound IDs](https://open.mp/docs/scripting/resources/sound-ids).

```csharp
[Event]
public void OnPlayerEnterCheckpoint(Player player)
{
    player.PlaySound(1057);
}
```

Pass a position as the second argument to play the sound from that place in the world.

### Audio streams

`PlayAudioStream` plays an MP3 or OGG file, or a radio stream, from a URL. The player's game downloads it, so the URL has to be reachable for them.

```csharp
[PlayerCommand]
public void Radio(Player player)
{
    player.PlayAudioStream("https://example.com/radio.mp3");
}

[PlayerCommand]
public void RadioOff(Player player)
{
    player.StopAudioStream();
}
```

To make the music come from a place, pass a position and the distance over which it can be heard:

```csharp
player.PlayAudioStream("https://example.com/club.mp3", new Vector3(2000, -1500, 13), distance: 30);
```

Audio streams are per player. To let everyone hear the music of a club, start it for each player who comes near, and stop it when they leave.

## Custom per-player state

A player's entity is just an entity, so you can attach your own [components](xref:entities-components) to it — accounts, stats, login state, anything specific to your gamemode. They are destroyed automatically when the player disconnects, along with the `Player` component itself.

```csharp
public class Account : Component
{
    public int UserId { get; set; }
    public int Level { get; set; }
    public bool IsLoggedIn { get; set; }
}

public class AccountSystem : ISystem
{
    [Event]
    public void OnPlayerConnect(Player player)
    {
        var account = player.AddComponent<Account>();
        account.Level = 1;
    }

    [Event]
    public void OnPlayerSpawn(Player player)
    {
        var account = player.GetComponent<Account>();
        if (account is { IsLoggedIn: false })
            player.SendClientMessage(Color.Red, "Please /login first.");
    }
}
```

A handler can also declare one of your components *in place of* `Player`. The event dispatcher resolves it from the player's entity and skips the handler when the component is missing:

```csharp
[Event]
public void OnPlayerText(Account account, string message)
{
    // Runs only for players that have an Account component attached.
    var player = account.GetComponent<Player>();
    account.Level++;
}
```

## Player lifetime

A `Player` component is destroyed shortly after the player disconnects. If you hold the reference across an `await`, a timer callback, or any other boundary where the player may have left in the meantime, guard the access with `if (player)` before using it. See [Component liveness](xref:entities-components#component-liveness) for the full explanation.
