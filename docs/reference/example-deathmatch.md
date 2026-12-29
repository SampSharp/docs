---
title: Team Deathmatch
uid: example-deathmatch
description: "Tutorial: a team deathmatch with rounds and a score."
---

# Team Deathmatch

Two teams fight, and the first to 20 kills wins the round. Create a project first, see <xref:quick-start>, and remove `MyFirstSystem.cs`.

```csharp
using System.Numerics;

namespace Deathmatch;

public class DeathmatchSystem : ISystem
{
    private const int KillsToWin = 20;
    private const int Police = 1;
    private const int Gang = 2;

    private readonly Dictionary<int, int> _score = new() { [Police] = 0, [Gang] = 0 };

    [Event]
    public void OnGameModeInit(IServerService server)
    {
        server.SetGameModeText("Team deathmatch");

        server.AddPlayerClass(teamId: Police, modelId: 280, spawnPosition: new Vector3(1552, -1675, 16), angle: 90,
            weapon1: Weapon.Deagle, weapon1Ammo: 100, weapon2: Weapon.Shotgun, weapon2Ammo: 40);

        server.AddPlayerClass(teamId: Gang, modelId: 105, spawnPosition: new Vector3(2495, -1687, 13), angle: 0,
            weapon1: Weapon.Deagle, weapon1Ammo: 100, weapon2: Weapon.AK47, weapon2Ammo: 120);
    }

    [Event]
    public void OnPlayerRequestClass(Player player, Class selected)
    {
        player.Position = new Vector3(1958, 1343, 15);
        player.Angle = 270;
        player.CameraPosition = new Vector3(1963, 1343, 16);
        player.SetCameraLookAt(player.Position);
    }

    [Event]
    public void OnPlayerSpawn(Player player)
    {
        player.Color = player.Team == Police ? Color.Blue : Color.Green;
    }

    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason, IWorldService world,
        IEntityManager entities)
    {
        // There is no killer after a fall, and killing your own team does not count
        if (!killer || killer.Team == player.Team)
            return;

        world.SendDeathMessage(killer, player, reason);
        killer.Score++;
        _score[killer.Team]++;

        world.SendClientMessage(Color.White, $"Police {_score[Police]} - {_score[Gang]} Gang");

        if (_score[killer.Team] < KillsToWin)
            return;

        var winner = killer.Team == Police ? "police" : "gang";
        world.GameText($"The {winner} wins!", TimeSpan.FromSeconds(5), GameTextStyle.Style3);

        NewRound(entities);
    }

    private void NewRound(IEntityManager entities)
    {
        _score[Police] = 0;
        _score[Gang] = 0;

        foreach (var player in entities.GetComponents<Player>())
        {
            player.Score = 0;

            if (player.IsAlive)
                player.Spawn();
        }
    }
}
```

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## Ideas to continue

- Show the score permanently with a [text draw](xref:text-draws).
- Show each team's base on the radar with a [gang zone](xref:gang-zones).
- Put [pickups](xref:pickups) with health and armour in the world.
