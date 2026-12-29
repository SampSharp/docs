---
title: Admin Commands
uid: example-admin
description: "Tutorial: commands with a permission check and an admin panel."
---

# Admin Commands

This tutorial adds commands which only admins may use, and a panel to act on a player. An admin is a player who logged in with `/rcon login <password>`, which needs RCON to be [configured](xref:development-server#configuration).

## 1. Permissions

Mark admin commands with `[RequiresPermission]`:

```csharp
namespace AdminExample;

public class AdminSystem : ISystem
{
    [PlayerCommand]
    [RequiresPermission("admin")]
    public void Announce(Player player, IWorldService world, string message)
    {
        world.SendClientMessage(Color.Yellow, $"Announcement: {message}");
    }
}
```

The attribute does nothing on its own. A permission checker decides who may use a command:

```csharp
namespace AdminExample;

public class AdminPermissionChecker : IPermissionChecker
{
    public bool? HasPermission(Player player, CommandDefinition command)
    {
        // This checker has no opinion about commands without the tag
        if (!command.Tags.Any(tag => tag.Key == "permission" && tag.Value == "admin"))
            return null;

        return player.IsAdmin;
    }
}
```

Register it in `Startup.cs`:

```csharp
public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    services.AddSingleton<IPermissionChecker, AdminPermissionChecker>();
}
```

A command is allowed when no checker objects to it, so commands without the tag are for everyone. You can register [more than one checker](xref:commands#multiple-permission-checkers).

## 2. A panel

`/panel` followed by a player name or ID shows a list of actions. Add this command to `AdminSystem`:

```csharp
[PlayerCommand]
[RequiresPermission("admin")]
public async Task Panel(Player player, Player target, IDialogService dialogs)
{
    var actions = new ListDialog($"Player: {target.Name}", button1: "Select", button2: "Cancel");
    actions.Add("Heal", tag: "heal");
    actions.Add("Freeze", tag: "freeze");
    actions.Add("Kick", tag: "kick");

    var response = await dialogs.ShowAsync(player, actions);

    // Both players may have left while the dialog was open
    if (response.Response != DialogResponse.LeftButton || response.Item == null || !player || !target)
        return;

    switch (response.Item.Tag)
    {
        case "heal":
            target.Health = 100;
            break;
        case "freeze":
            target.ToggleControllable(false);
            break;
        case "kick":
            target.Kick();
            break;
    }
}
```

## Ideas to continue

- Add admin levels: put a component on the player with their level, and check it in the permission checker.
- Ask for a reason with an [input dialog](xref:dialogs-menus) before you kick.
