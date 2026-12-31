---
title: Built-in Events Reference
uid: built-in-events
description: "Every event SampSharp dispatches, with the parameters and return value of its handler."
---

# Built-in Events Reference

This page lists every event SampSharp dispatches, organized by category. For an explanation of how to handle events, return value semantics, multiple handlers, custom events, and middleware, see <xref:events>.

## How to read the tables

- **Signature** — the parameters your handler must declare, **all of them and in this order**. If the number of event parameters does not match, the handler is not called and an "argument count mismatch" error is logged. You may additionally declare services anywhere in the list; those are resolved through dependency injection. See <xref:events> for parameter resolution rules.
- **Returns** — the return type. `bool` events show the *default* in parentheses (e.g. `bool` *(true)*), which is the result when no handler returns a value. See <xref:events> for the full return-value semantics, including how multiple handlers compose.

> [!NOTE]
> Some parameter types are not covered by the global `using`s of `SampSharp.Sdk`. For `ObjectEditResponse`, `ObjectAttachmentSlotData`, `PlayerBulletData` and `PlayerWeaponState` add `using SampSharp.OpenMp.Core.Api;`. For `TimePoint` add `using SampSharp.OpenMp.Core.Std.Chrono;`.

## Server & Initialization

| Signature | Returns | Description |
|---|---|---|
| `OnGameModeInit()` | `void` | The gamemode has started. |
| `OnGameModeExit()` | `void` | The gamemode is shutting down. |

## Components

| Signature | Returns | Description |
|---|---|---|
| `OnComponentAdded(Component)` | `void` | A component was added to an entity and initialized. |
| `OnComponentDestroying(Component)` | `void` | A component is about to be destroyed. |

The parameter can be any component type, and an optional second parameter receives the entity. `OnComponentDestroying` is not raised when open.mp destructs the native object itself. See [Component Lifecycle Events](xref:entities-components#component-lifecycle-events).

## Player Connection

| Signature | Returns | Description |
|---|---|---|
| `OnIncomingConnection(Player, string ipAddress, int port)` | `void` | A client is connecting. |
| `OnPlayerConnect(Player)` | `void` | A player connected. |
| `OnPlayerDisconnect(Player, DisconnectReason reason)` | `void` | A player disconnected. |
| `OnPlayerClientInit(Player)` | `void` | The player's client finished initializing. |

## Player Classes & Spawning

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerRequestClass(Player, Class)` | `bool` *(true)* | Player selected a class at class selection. |
| `OnPlayerRequestSpawn(Player)` | `bool` *(true)* | Player attempts to spawn. Return `false` to reject. |
| `OnPlayerSpawn(Player)` | `void` | Player spawned. |

## Player Streaming & Updates

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerStreamIn(Player, Player forPlayer)` | `void` | Player streamed in for another player. |
| `OnPlayerStreamOut(Player, Player forPlayer)` | `void` | Player streamed out for another player. |
| `OnPlayerUpdate(Player, TimePoint now)` | `bool` *(true)* | Per-player update tick. Return `false` to reject. |

## Player State Changes

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerStateChange(Player, PlayerState newState, PlayerState oldState)` | `void` | Player state changed (on foot, driving, ...). |
| `OnPlayerKeyStateChange(Player, Keys newKeys, Keys oldKeys)` | `void` | Pressed keys changed. |
| `OnPlayerInteriorChange(Player, int newInterior, int oldInterior)` | `void` | Player changed interior. |
| `OnPlayerScoreChange(Player, int score)` | `void` | Player score changed. |
| `OnPlayerNameChange(Player, string oldName)` | `void` | Player name changed. |
| `OnClientCheckResponse(Player, int actionType, int address, int results)` | `void` | Response to a client check. |

## Player Text & Commands

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerText(Player, string message)` | `bool` *(true)* | Player sent chat. Return `false` to suppress the message. |
| `OnPlayerCommandText(Player, string text)` | `bool` *(false)* | Player entered a command. Return `true` if you handled it. |

## Player Clicks

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerClickMap(Player, Vector3 position)` | `void` | Player clicked the map. |
| `OnPlayerClickPlayer(Player, Player clicked, PlayerClickSource source)` | `void` | Player clicked another player. |

## Checkpoints

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerEnterCheckpoint(Player)` | `void` | Player entered a checkpoint. |
| `OnPlayerLeaveCheckpoint(Player)` | `void` | Player left a checkpoint. |
| `OnPlayerEnterRaceCheckpoint(Player)` | `void` | Player entered a race checkpoint. |
| `OnPlayerLeaveRaceCheckpoint(Player)` | `void` | Player left a race checkpoint. |

## Pickups

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerPickUpPickup(Player, Pickup)` | `void` | Player picked up a global pickup. |
| `OnPlayerPickUpPlayerPickup(Player, PlayerPickup)` | `void` | Player picked up a player pickup. |

See <xref:pickups>.

## Gang Zones

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerEnterGangZone(Player, GangZone)` | `void` | Player entered a gang zone. |
| `OnPlayerLeaveGangZone(Player, GangZone)` | `void` | Player left a gang zone. |
| `OnPlayerClickGangZone(Player, GangZone)` | `void` | Player clicked a gang zone on the map. |
| `OnPlayerEnterPlayerGangZone(Player, PlayerGangZone)` | `void` | Player entered a player gang zone. |
| `OnPlayerLeavePlayerGangZone(Player, PlayerGangZone)` | `void` | Player left a player gang zone. |
| `OnPlayerClickPlayerGangZone(Player, PlayerGangZone)` | `void` | Player clicked a player gang zone on the map. |

Enter and leave events are opt-in, see <xref:gang-zones>.

## Dialogs

| Signature | Returns | Description |
|---|---|---|
| `OnDialogResponse(Player, int dialogId, DialogResponse response, int listItem, string inputText)` | `void` | Player responded to a dialog. |

> [!TIP]
> When using <xref:SampSharp.Entities.SAMP.IDialogService>, dialog responses are delivered through the service's callback or `ShowAsync` task — you do not need to handle `OnDialogResponse` directly. See <xref:dialogs-menus>.

## Health & Damage

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerDeath(Player, Player killer, Weapon reason)` | `void` | Player died. |
| `OnPlayerTakeDamage(Player, Player from, float amount, Weapon weapon, BodyPart part)` | `void` | Player took damage. |
| `OnPlayerGiveDamage(Player, Player to, float amount, Weapon weapon, BodyPart part)` | `void` | Player dealt damage. |

## Weapons & Shooting

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerShotMissed(Player, PlayerBulletData bullet)` | `bool` *(true)* | Player missed a shot. Return `false` to reject. |
| `OnPlayerShotPlayer(Player, Player target, PlayerBulletData bullet)` | `bool` *(true)* | Player shot another player. Return `false` to reject. |
| `OnPlayerShotVehicle(Player, Vehicle target, PlayerBulletData bullet)` | `bool` *(true)* | Player shot a vehicle. Return `false` to reject. |
| `OnPlayerShotObject(Player, GlobalObject target, PlayerBulletData bullet)` | `bool` *(true)* | Player shot an object. Return `false` to reject. |
| `OnPlayerShotPlayerObject(Player, PlayerObject target, PlayerBulletData bullet)` | `bool` *(true)* | Player shot a player object. Return `false` to reject. |

## Vehicles

| Signature | Returns | Description |
|---|---|---|
| `OnVehicleStreamIn(Vehicle, Player forPlayer)` | `void` | Vehicle streamed in. |
| `OnVehicleStreamOut(Vehicle, Player forPlayer)` | `void` | Vehicle streamed out. |
| `OnVehicleSpawn(Vehicle)` | `void` | Vehicle spawned. |
| `OnVehicleDeath(Vehicle, Player killer)` | `void` | Vehicle was destroyed. |
| `OnVehicleDamageStatusUpdate(Vehicle, Player)` | `void` | Vehicle damage status updated. |
| `OnPlayerEnterVehicle(Player, Vehicle, bool isPassenger)` | `void` | Player entered a vehicle. |
| `OnPlayerExitVehicle(Player, Vehicle)` | `void` | Player exited a vehicle. |
| `OnUnoccupiedVehicleUpdate(Vehicle, Player, Vector3 position, Vector3 velocity, int seat)` | `bool` *(true)* | Unoccupied vehicle update. Return `false` to reject. |
| `OnTrailerUpdate(Player, Vehicle trailer)` | `bool` *(true)* | Trailer update. Return `false` to reject. |
| `OnVehicleSirenStateChange(Player, Vehicle, int sirenState)` | `bool` *(true)* | Vehicle siren state changed. Return `false` to reject. |
| `OnVehiclePaintJob(Player, Vehicle, int paintJob)` | `bool` *(true)* | Player modified paint job. Return `false` to reject. |
| `OnVehicleMod(Player, Vehicle, int componentId)` | `bool` *(true)* | Player added a mod. Return `false` to reject. |
| `OnVehicleRespray(Player, Vehicle, int color1, int color2)` | `bool` *(true)* | Player resprayed a vehicle. Return `false` to reject. |
| `OnEnterExitModShop(Player, bool enter, int interiorId)` | `void` | Player entered or exited a mod shop. |

## Objects

| Signature | Returns | Description |
|---|---|---|
| `OnObjectMoved(GlobalObject)` | `void` | Object finished moving. |
| `OnPlayerObjectMoved(Player, PlayerObject)` | `void` | Player object finished moving. |
| `OnObjectSelected(Player, GlobalObject, int model, Vector3 position)` | `void` | Player selected an object. |
| `OnPlayerObjectSelected(Player, PlayerObject, int model, Vector3 position)` | `void` | Player selected one of their player objects. |
| `OnObjectEdited(Player, GlobalObject, ObjectEditResponse response, Vector3 offset, Vector3 rotation)` | `void` | Object was edited. |
| `OnPlayerObjectEdited(Player, PlayerObject, ObjectEditResponse response, Vector3 offset, Vector3 rotation)` | `void` | Player object was edited. |
| `OnPlayerAttachedObjectEdited(Player, int index, bool saved, ObjectAttachmentSlotData data)` | `void` | Attached object was edited. |

## Text Draws

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerClickTextDraw(Player, TextDraw)` | `void` | Player clicked a text draw. |
| `OnPlayerClickPlayerTextDraw(Player, PlayerTextDraw)` | `void` | Player clicked one of their player text draws. |
| `OnPlayerCancelTextDrawSelection(Player)` | `bool` *(true)* | Player cancelled text draw selection. |
| `OnPlayerCancelPlayerTextDrawSelection(Player)` | `bool` *(true)* | Player cancelled player text draw selection. |

## Menus

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerSelectedMenuRow(Player, int row)` | `void` | Player selected a menu row. |
| `OnPlayerExitedMenu(Player)` | `void` | Player closed a menu. |

## Actors

| Signature | Returns | Description |
|---|---|---|
| `OnActorStreamIn(Actor, Player forPlayer)` | `void` | Actor streamed in. |
| `OnActorStreamOut(Actor, Player forPlayer)` | `void` | Actor streamed out. |
| `OnPlayerGiveDamageActor(Player, Actor, float amount, Weapon weapon, BodyPart part)` | `void` | Player damaged an actor. |

## NPCs

| Signature | Returns | Description |
|---|---|---|
| `OnNPCCreate(Npc)` | `void` | NPC was created. |
| `OnNPCDestroy(Npc)` | `void` | NPC was destroyed. |
| `OnNPCSpawn(Npc)` | `void` | NPC spawned. |
| `OnNPCRespawn(Npc)` | `void` | NPC respawned. |
| `OnNPCFinishMove(Npc)` | `void` | NPC finished moving. |
| `OnNPCDeath(Npc, Player killer, Weapon reason)` | `void` | NPC died. |
| `OnNPCWeaponStateChange(Npc, PlayerWeaponState newState, PlayerWeaponState oldState)` | `void` | NPC weapon state changed. |
| `OnNPCTakeDamage(Npc, Player from, float amount, Weapon weapon, BodyPart part)` | `bool` *(true)* | NPC took damage. Return `false` to reject. |
| `OnNPCGiveDamage(Npc, Player to, float amount, Weapon weapon, BodyPart part)` | `bool` *(true)* | NPC dealt damage. Return `false` to reject. |
| `OnNPCShotMissed(Npc, PlayerBulletData bullet)` | `bool` *(true)* | NPC missed a shot. |
| `OnNPCShotPlayer(Npc, Player target, PlayerBulletData bullet)` | `bool` *(true)* | NPC shot a player. |
| `OnNPCShotNPC(Npc, Npc target, PlayerBulletData bullet)` | `bool` *(true)* | NPC shot another NPC. |
| `OnNPCShotVehicle(Npc, Vehicle target, PlayerBulletData bullet)` | `bool` *(true)* | NPC shot a vehicle. |
| `OnNPCShotObject(Npc, GlobalObject target, PlayerBulletData bullet)` | `bool` *(true)* | NPC shot an object. |
| `OnNPCShotPlayerObject(Npc, PlayerObject target, PlayerBulletData bullet)` | `bool` *(true)* | NPC shot a player object. |
| `OnNPCPlaybackStart(Npc, int recordId)` | `void` | NPC playback started. |
| `OnNPCPlaybackEnd(Npc, int recordId)` | `void` | NPC playback ended. |
| `OnNPCFinishNodePoint(Npc, int nodeId, int pointId)` | `void` | NPC reached a node point. |
| `OnNPCFinishNode(Npc, int nodeId)` | `void` | NPC finished a node. |
| `OnNPCChangeNode(Npc, int newNodeId, int oldNodeId)` | `bool` *(true)* | NPC is moving to another node. |
| `OnNPCFinishMovePathPoint(Npc, int pathId, int pointId)` | `void` | NPC reached a move path point. |
| `OnNPCFinishMovePath(Npc, int pathId)` | `void` | NPC finished a move path. |

## Custom Models & Downloads

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerRequestDownload(Player, int type, int checksum)` | `bool` *(true)* | Player requested a custom model download. Return `false` to reject. |
| `OnPlayerFinishedDownloading(Player)` | `void` | Player finished downloading custom models. |

## Console & Admin

| Signature | Returns | Description |
|---|---|---|
| `OnConsoleText(string command, string parameters, ConsoleCommandSender sender)` | `bool` *(false)* | A console command was entered. Return `true` if you handled it. |
| `OnConsoleCommandListRequest(ConsoleCommandCollection commands)` | `void` | Console command list was requested. |
| `OnRconLoginAttempt(Player, string password, bool success)` | `void` | RCON login attempt. |
