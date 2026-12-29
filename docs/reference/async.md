---
title: Async and Threading
uid: async
description: "Use async and await, the main thread, and work on other threads."
---

# Async and Threading

open.mp runs your gamemode on one thread, the main thread. While your code runs, the server does nothing else: a database query which takes a second freezes the game for a second. Use `async` and `await` for such work.

## Async event handlers

An event handler and a command can return `Task`:

```csharp
public class AccountSystem(IAccountStore accounts) : ISystem
{
    [Event]
    public async Task OnPlayerConnect(Player player)
    {
        var money = await accounts.LoadMoneyAsync(player.Name);

        // The player may have left while we waited
        if (!player)
            return;

        player.GiveMoney(money);
    }
}

public interface IAccountStore
{
    Task<int> LoadMoneyAsync(string name);
}
```

The server does not wait for the task. After `await`, your code continues on the main thread, at a later server tick. Exceptions are reported to the [unhandled exception handler](xref:startup).

Two things to keep in mind:

- **Check that the things you use still exist.** A player can disconnect and a vehicle can be destroyed while you wait. See [Component liveness](xref:entities-components#component-liveness).
- **The server does not wait for your answer.** An event which returns `bool`, such as `OnPlayerText`, continues as if you did not answer when the handler is not done immediately.

## Threads

The SampSharp and open.mp APIs may only be used on the main thread. You are on another thread inside `Task.Run`, after `ConfigureAwait(false)`, and in callbacks of most libraries, such as a timer of .NET or a message queue.

To get back to the main thread, await <xref:SampSharp.OpenMp.Core.TaskHelper.SwitchToMainThread*>:

```csharp
using SampSharp.OpenMp.Core;

public class RankingSystem : ISystem
{
    [PlayerCommand]
    public async Task Ranking(Player player)
    {
        var text = await Task.Run(CalculateRanking).ConfigureAwait(false);

        // Back to the main thread before touching the game
        await TaskHelper.SwitchToMainThread();

        if (player)
            player.SendClientMessage(text);
    }

    private static string CalculateRanking() => "You are number one.";
}
```

`TaskHelper.IsMainThread()` tells whether you are on it.

For work which has to happen regularly, use a [timer](xref:timers). Timers run on the main thread.
