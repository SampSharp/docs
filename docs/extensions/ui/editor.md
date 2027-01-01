---
title: UI Editor
uid: ui-editor
description: "Design view files in game: set up the editor, browse views and move elements with your keys."
---

# UI Editor

The editor changes [view files](xref:ui-view-files) while you look at them in the game.

> [!CAUTION]
> The editor writes files on the server. Only let players use it who may change your game mode.

## Setup

```bash
dotnet add package SampSharp.OpenMp.Extensions.UI.Editor --prerelease
```

```csharp
using SampSharp.Entities.Extensions.UI;
using SampSharp.Entities.Extensions.UI.Editor;
using SampSharp.OpenMp.Core;

public void Initialize(IStartupContext context)
{
    context.UseEntities()
        .UsePlayerUi()
        .UsePlayerUiEditor();
}

public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    services.AddUiViewFiles(directoryOfTheViews);
}
```

Use the directory of the **source** files, not the copy in the build output. Otherwise your changes are lost at the next build. During development you can find it from the source file of your startup class:

```csharp
private static string SourceDirectory([CallerFilePath] string source = "")
{
    return Path.Combine(Path.GetDirectoryName(source)!, "views");
}
```

The editor only works in the `Development` [environment](xref:configuration#environments). To use it elsewhere, set <xref:SampSharp.Entities.Extensions.UI.Editor.UiEditorOptions.AllowOutsideDevelopment>:

```csharp
.UsePlayerUiEditor(options => options.AllowOutsideDevelopment = true)
```

## Opening the Editor

The editor has no command of its own. Add one, and decide who may use it:

```csharp
[PlayerCommand("uiedit")]
public void Edit(Player player, IUiEditorService editor)
{
    if (!player.IsAdmin)
    {
        return;
    }

    editor.Browse(player);
}
```

| Method | Does |
|---|---|
| `Browse(player)` | Shows the folders and views of the view store |
| `Open(player, "shops/weapons")` | Opens one view of the store |
| `Open(player, path, model)` | Opens a file by its path, which is created when you save; the model provides the sample values |
| `Close(player)` | Closes the editor without saving |

`Open` throws a <xref:SampSharp.Entities.Extensions.UI.UiDocumentException> when the view is invalid or does not match its model. Opening the editor while it is open replaces the session, and its unsaved changes are lost.

### Sample Data

The editor shows your view with sample data, and prints that data in the chat when it opens. It comes from the `[UiSample]` method of the [view model](xref:ui-models#view-models). Without one, the editor shows placeholders: the name of the property for an empty text, a white rectangle for an unknown color or sprite, three items for an empty list, and every element, also those which `visible` would hide.

## Browsing Views

`Browse` shows a dialog with the folders and views. Choose `New view` to create one: pick its model, then type a name such as `main` or `shops/main`. A name is relative to the folder you are in; start with `/` for the root and use `..` to go up. A folder exists as long as it has views.

Choosing a view offers:

- `Edit`: open it in the editor. Closing the editor returns you to the browser.
- `Move/rename`
- `Delete`

A view which is only in a read-only store, such as an embedded resource, opens as read-only. When you change a view which is both in a read-only and a writable store, the writable copy is written; deleting that copy brings the original back.

Component files show as `component`. `Used by` lists the views which use one; you cannot move or delete a component which is in use.

## The Screen

The selected element has a yellow outline. The toolbar is at the top or bottom of the screen, away from the selected element:

| Button | Does |
|---|---|
| `<` `>` | Select the previous or next element |
| `Edit` | Change the properties of the element, see <xref:ui-editor-elements> |
| `Adjust` | Move or resize the element with buttons |
| `Add` | Add an element or component |
| `Copy` | Duplicate the element, 10 to the right and down |
| `Delete` | Remove the element |
| `Undo` `Redo` | Step through the changes of the session |
| `Save` | Write the file, after a confirmation. Green while there are changes |
| `Close` / `Back` | Close the editor, or leave the component you are editing |

The toolbar also shows the selected element and its number, the name of the view, `(changed)`, `(read-only)` and the position and size of the selection.

You can also click an element to select it. When elements overlap or are tiny, use `<` and `>`.

## Moving and Resizing

There are two ways.

### With Buttons

`Adjust` opens a panel with four directions. The button in the middle switches between `Move`, `Size` and, for a text or button, `Letters`. `Step` switches between 1, 10 and 0.1. `Keys` switches to your keyboard, and `Done` returns.

### With the Keyboard

Press `Esc` in the editor, or `Keys` in the panel. You are frozen, the outline turns red and your movement keys change the element. Hold a key to repeat.

| Keys | Effect |
|---|---|
| Movement | Move |
| Walk + movement | Resize |
| Jump + movement | Change the letter size of a text or button |
| Sprint | Steps of 10 |
| Crouch | Steps of 0.1 |
| Enter vehicle | Return to the cursor |

The bar shows the keys as you have bound them, and highlights the ones you hold. Press `F7` to hide the chat when it is in the way.

Adjusting a position or size which is [bound to the model](xref:ui-view-files#bindings) asks for confirmation, as it replaces the binding with a number.

## Saving

`Save` overwrites the view file, and the component files which you changed. The dialog lists them, as a change of a component file affects every view which uses it. Comments in the file are not preserved.

`Close` asks before it discards unsaved changes.

> [!TIP]
> The editor uses player text draws too, and shares the limit of 256 with the view you edit. It refuses to add elements when the view gets too large.
