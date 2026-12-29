---
title: Sounds and Music
uid: audio
description: "Play game sounds and audio streams to players."
---

# Sounds and Music

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## Game sounds

`PlaySound` plays one of the sounds of the game for one player. See the [list of sound IDs](https://open.mp/docs/scripting/resources/sound-ids).

```csharp
[Event]
public void OnPlayerEnterCheckpoint(Player player)
{
    player.PlaySound(1057);
}
```

Pass a position as the second argument to play the sound from that place in the world.

## Audio streams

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
