---
title: Menus
uid: menus
description: "Create GTA menus with one or two columns and handle the selection."
---

# Menus

A menu is the box with one or two columns of options which the game shows in shops. The player moves through it with the arrow keys, chooses with the sprint key and leaves with the enter vehicle key.

For most purposes a [dialog](xref:dialogs-menus) is easier: it can be longer, has an input box and returns the answer where you show it. Menus are useful when the player has to keep seeing the world, for example to preview skins or vehicles.

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## Creating a menu

Create a menu once, with <xref:SampSharp.Entities.SAMP.IWorldService.CreateMenu*>. The position is in screen coordinates on a 640x480 screen, and the widths are those of the columns. A second width makes it a menu with two columns.

```csharp
using System.Numerics;

public class ShopSystem : ISystem
{
    private Menu _menu = null!;

    [Event]
    public void OnGameModeInit(IWorldService world)
    {
        _menu = world.CreateMenu("Shop", new Vector2(50, 180), col0Width: 120, col1Width: 80);
        _menu.Col0Header = "Item";
        _menu.Col1Header = "Price";
        _menu.AddItem("Health", "$500");
        _menu.AddItem("Armour", "$800");
    }

    [PlayerCommand]
    public void Shop(Player player)
    {
        player.ToggleControllable(false);
        _menu.Show(player);
    }

    [Event]
    public void OnPlayerSelectedMenuRow(Player player, int row)
    {
        if (player.Menu != _menu)
            return;

        if (row == 0)
            player.Health = 100;
        else if (row == 1)
            player.Armour = 100;

        Close(player);
    }

    [Event]
    public void OnPlayerExitedMenu(Player player)
    {
        Close(player);
    }

    private void Close(Player player)
    {
        _menu.Hide(player);
        player.ToggleControllable(true);
    }
}
```

A menu holds at most 12 rows, and the text of an item at most 31 characters. Rows are numbered from 0, in the order you added them. The events do not pass the menu, so compare `player.Menu` when you have more than one.

The player can still walk while a menu is open. Freeze them with `ToggleControllable(false)`, as above, if the arrow keys should only move through the menu.

A menu can be shown to several players at once, but a player sees only one menu at a time.

## Events

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerSelectedMenuRow(Player, int row)` | `void` | Player selected a menu row. |
| `OnPlayerExitedMenu(Player)` | `void` | Player closed a menu. |

A handler declares all of these parameters in this order, see <xref:events>. The <xref:built-in-events> page lists every event.

## Disabling rows

`DisableRow(2)` greys out the third row, so it cannot be chosen, and `IsRowEnabled(2)` tells whether it still can. `Disable()` does this for the whole menu, see `IsEnabled`.

See <xref:SampSharp.Entities.SAMP.Menu> for the full API.
