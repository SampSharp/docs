---
title: Dialogs and Menus
uid: dialogs-menus
description: "Show dialogs and await the response, and use GTA menus."
---

# Dialogs and Menus

A dialog is a pop-up window with a message, a text field or a list of rows. For the menu boxes of GTA: San Andreas, which leave the world visible, see [Menus](#menus).

Dialogs are displayed using <xref:SampSharp.Entities.SAMP.IDialogService>. The service accepts typed dialog objects and returns strongly-typed response structs — you do not work with raw dialog IDs or string callbacks.

> [!NOTE]
> `Vector2` and `Vector3` are in the `System.Numerics` namespace: add `using System.Numerics;` at the top of your file.

## Dialogs

### Dialog types

SampSharp provides four dialog classes, each covering a different interaction style:

| Class | Description |
|---|---|
| `MessageDialog` | Body text with one or two buttons. |
| `InputDialog` | Text input field below a body message. Set `IsPassword = true` for masked input. |
| `ListDialog` | Scrollable list of selectable text rows. |
| `TablistDialog` | Rows split into columns. Pass column headers to label them. |

### Displaying a dialog

Inject `IDialogService` into any event handler or system method and call `Show` or `ShowAsync`.

**Callback style** — useful when you do not need to await a result:

```csharp
public class MySystem : ISystem
{
    [Event]
    public void OnPlayerConnect(Player player, IDialogService dialogs)
    {
        var dialog = new MessageDialog(
            caption: "Welcome",
            content: "Press OK to continue.",
            button1: "OK"
        );

        dialogs.Show(player, dialog, response =>
        {
            // response.Response is DialogResponse.LeftButton or RightButtonOrCancel
            player.SendClientMessage($"You clicked: {response.Response}");
        });
    }
}
```

**Async style** — awaitable, works naturally with `async` event handlers:

```csharp
[Event]
public async Task OnPlayerConnect(Player player, IDialogService dialogs)
{
    var dialog = new MessageDialog("Welcome", "Press OK to continue.", "OK");
    var response = await dialogs.ShowAsync(player, dialog);

    if (response.Response == DialogResponse.LeftButton)
    {
        player.SendClientMessage("You clicked OK.");
    }
}
```

> [!NOTE]
> If the player disconnects while a dialog is open, the response arrives with `DialogResponse.Disconnected`. Always guard against this in handlers that act on player state.

### The DialogResponse enum

Every dialog response carries a `DialogResponse` value describing how the player closed the dialog:

| Value | Meaning |
|---|---|
| `LeftButton` | Player clicked the primary (left) button. |
| `RightButtonOrCancel` | Player clicked the secondary button, or dismissed the dialog with Escape. |
| `Disconnected` | Player disconnected before responding. |

Each dialog class returns its own response struct with this value plus any fields relevant to that dialog type. Those structs are described in the per-type sections below.

### Message dialogs

A message dialog shows body text and up to two buttons. Pass `null` for `button2` to show only one button.

The response struct is minimal — only the `Response` value matters:

```csharp
public struct MessageDialogResponse
{
    public DialogResponse Response { get; }
}
```

```csharp
var dialog = new MessageDialog(
    caption: "Server Rules",
    content: "No cheating. No griefing.\n\nDo you agree?",
    button1: "I Agree",
    button2: "Decline"
);

dialogs.Show(player, dialog, response =>
{
    if (response.Response == DialogResponse.LeftButton)
    {
        player.SendClientMessage("Welcome aboard!");
    }
    else
    {
        player.Kick();
    }
});
```

### Input dialogs

An input dialog adds a text field below the body. Set `IsPassword = true` to mask the characters the player types.

The response struct adds the text the player typed:

```csharp
public struct InputDialogResponse
{
    public DialogResponse Response { get; }
    public string? InputText { get; }
}
```

`InputText` contains whatever the player typed when `Response == LeftButton`. It is `null` when the player disconnected.

```csharp
// Plain text input
var nameDialog = new InputDialog(
    caption: "Change Name",
    content: "Enter your new name:",
    button1: "OK",
    button2: "Cancel"
);

var response = await dialogs.ShowAsync(player, nameDialog);

if (response.Response == DialogResponse.LeftButton && !string.IsNullOrWhiteSpace(response.InputText))
{
    player.SetName(response.InputText);
    player.SendClientMessage($"Name changed to {player.Name}.");
}
```

```csharp
// Password input (characters are masked)
var pinDialog = new InputDialog
{
    Caption = "Enter PIN",
    Content = "Enter your security PIN:",
    Button1 = "Submit",
    Button2 = "Cancel",
    IsPassword = true
};
```

### Dialog IDs

Each dialog which you show gets its own ID, so an input field starts empty and a late response to an earlier dialog is ignored. A client remembers the text of an input field by the ID of the dialog. To keep what the player typed the previous time, give the dialog a fixed <xref:SampSharp.Entities.SAMP.InputDialog.DialogId>, from 0 to 32767:

```csharp
var dialog = new InputDialog
{
    DialogId = 100,
    Caption = "Search",
    Content = "Enter a player name:",
    Button1 = "Search"
};
```

The generated IDs start at 10000, so choose a fixed ID below that.

### List dialogs

A list dialog shows a scrollable list of rows. Each row can carry a `Tag` — an arbitrary object — that is returned in the response so you can associate data without index arithmetic.

The response struct surfaces the selected row:

```csharp
public struct ListDialogResponse
{
    public DialogResponse Response { get; }
    public int ItemIndex { get; }       // -1 if nothing was selected
    public ListDialogRow? Item { get; } // null if nothing was selected
}
```

`Item.Tag` carries the arbitrary object you attached to the row when building the dialog.

```csharp
var dialog = new ListDialog("Select a vehicle", button1: "Spawn", button2: "Cancel");

dialog.Add("Infernus",  tag: VehicleModelType.Infernus);
dialog.Add("Turismo",   tag: VehicleModelType.Turismo);
dialog.Add("Cheetah",   tag: VehicleModelType.Cheetah);

var response = await dialogs.ShowAsync(player, dialog);

if (response.Response == DialogResponse.LeftButton && response.Item != null)
{
    var model = (VehicleModelType)response.Item.Tag!;
    worldService.CreateVehicle(model, player.Position, player.Angle, -1, -1);
    player.SendClientMessage($"Spawned a {model}.");
}
```

You can also add plain text rows without a tag:

```csharp
dialog.Add("Row text");
```

Or construct a `ListDialogRow` manually for fine-grained control:

```csharp
dialog.Add(new ListDialogRow("Infernus") { Tag = VehicleModelType.Infernus });
```

### Tablist dialogs

A tablist dialog organises rows into columns. Pass a column count to get a plain tablist, or pass column header strings to enable column headers.

The response struct mirrors the list dialog response, but `Item.Columns` exposes the column values of the selected row:

```csharp
public struct TablistDialogResponse
{
    public DialogResponse Response { get; }
    public int ItemIndex { get; }
    public TablistDialogRow? Item { get; }
}
```

**Without headers (plain tablist):**

```csharp
var dialog = new TablistDialog("Online Players", "View", "Close", columnCount: 2);
dialog.Add("Johnny", "100");
dialog.Add("Sarah",  "250");
```

**With headers:**

```csharp
var dialog = new TablistDialog(
    caption: "Online Players",
    button1: "View",
    button2: "Close",
    columnHeader1: "Name",
    columnHeader2: "Score"
);

foreach (var onlinePlayer in onlinePlayers)
{
    dialog.Add(new TablistDialogRow(onlinePlayer.Name, onlinePlayer.Score.ToString())
    {
        Tag = onlinePlayer
    });
}

var response = await dialogs.ShowAsync(player, dialog);

if (response.Response == DialogResponse.LeftButton && response.Item != null)
{
    var selected = (Player)response.Item.Tag!;
    player.SendClientMessage($"You selected {selected.Name}.");
}
```

You can also add rows by passing column strings directly:

```csharp
dialog.Add("Johnny", "100");
```

> [!TIP]
> `TablistDialogRow.Tag` is the cleanest way to attach typed data to a row. This avoids recalculating the selected record by index when the response arrives.

### Chaining dialogs

Because `ShowAsync` returns a `Task`, you can chain multiple dialogs in a single async method to build simple multi-step flows:

```csharp
[Event]
public async Task OnPlayerConnect(Player player, IDialogService dialogs)
{
    var rules = new MessageDialog("Rules", "Do you accept the rules?", "Yes", "No");
    var rulesResponse = await dialogs.ShowAsync(player, rules);

    if (rulesResponse.Response != DialogResponse.LeftButton)
    {
        player.Kick();
        return;
    }

    var name = new InputDialog("Setup", "Enter your display name:", "OK");
    var nameResponse = await dialogs.ShowAsync(player, name);

    if (nameResponse.Response == DialogResponse.LeftButton &&
        !string.IsNullOrWhiteSpace(nameResponse.InputText))
    {
        player.SetName(nameResponse.InputText);
    }
}
```

> [!NOTE]
> Showing a new dialog to a player automatically dismisses any dialog already open for that player.

## Events

| Signature | Returns | Description |
|---|---|---|
| `OnDialogResponse(Player, int dialogId, DialogResponse response, int listItem, string inputText)` | `void` | Player responded to a dialog. |

`IDialogService` passes the response to your callback or task, so you usually do not need this event.

A handler declares all of these parameters in this order, see <xref:events>. The <xref:built-in-events> page lists every event.

## Menus

A menu is the box with one or two columns of options which the game shows in shops. The player moves through it with the arrow keys, chooses with the sprint key and leaves with the enter vehicle key.

For most purposes a [dialog](#dialogs) is easier: it can be longer, has an input box and returns the answer where you show it. Menus are useful when the player has to keep seeing the world, for example to preview skins or vehicles.

### Creating a menu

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

### Events

| Signature | Returns | Description |
|---|---|---|
| `OnPlayerSelectedMenuRow(Player, int row)` | `void` | Player selected a menu row. |
| `OnPlayerExitedMenu(Player)` | `void` | Player closed a menu. |

A handler declares all of these parameters in this order, see <xref:events>. The <xref:built-in-events> page lists every event.

### Disabling rows

`DisableRow(2)` greys out the third row, so it cannot be chosen, and `IsRowEnabled(2)` tells whether it still can. `Disable()` does this for the whole menu, see `IsEnabled`.

See <xref:SampSharp.Entities.SAMP.Menu> for the full API.
