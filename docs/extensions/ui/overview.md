---
title: User Interfaces
uid: ui
description: "Build data bound text draw interfaces with the SampSharp UI extension, and edit them in game."
---

# User Interfaces

The UI extension builds user interfaces from player text draws without managing the text draws yourself. A *view* describes the layout, a *model* holds the values. When you change the model, the extension updates only the text draws which changed.

With the [in-game editor](xref:ui-editor) you design views while you look at them in the game.

The source is at [SampSharp/ui](https://github.com/SampSharp/ui).

> [!IMPORTANT]
> The extension is a prerelease and a proof of concept. It requires SampSharp 1.0.0, and it can still change.

## Packages

| Package | Contents |
|---|---|
| `SampSharp.OpenMp.Extensions.UI` | Views, data binding and view files |
| `SampSharp.OpenMp.Extensions.UI.Editor` | The in-game editor, for development servers |

## Installation

```bash
dotnet add package SampSharp.OpenMp.Extensions.UI --prerelease
```

Enable it in your `Startup` class:

```csharp
using SampSharp.Entities.Extensions.UI;
using SampSharp.OpenMp.Core;

public void Initialize(IStartupContext context)
{
    context.UseEntities()
        .UsePlayerUi();
}
```

## Your First View

A model is a class with the values of the view. With `[UiModel]` on a partial class, the package implements the partial properties so that setting one shows the change:

```csharp
[UiModel]
public partial class HudModel
{
    public partial float Health { get; set; } = 100;
}
```

A view places elements on the virtual screen of 640 x 448:

```csharp
private static readonly UiView<HudModel> Hud = UiView.Create<HudModel>(ui => ui
    .Panel(new UiRect(500, 100, 120, 40), new Color(0, 0, 0, 160))
    .Text(new UiRect(505, 104, 110, 10), (Func<HudModel, string>)(m => $"Health: {m.Health:0}"))
    .ProgressBar(new UiRect(505, 120, 110, 8), m => m.Health / 100, Color.Red));
```

Show it to a player with <xref:SampSharp.Entities.Extensions.UI.IUiService>:

```csharp
var hud = ui.Show(player, Hud, new HudModel());

hud.Model.Health = 50; // shown on the next server tick
hud.Close();
```

You can also keep the layout in a [view file](xref:ui-view-files), which the editor can change.

## Limits

A player can have at most 256 player text draws, shared by all their views. A visible panel, text, sprite or model preview uses one, a button two and a progress bar up to three. Hidden elements use none. A text with a box uses one more, unless the next element has a box too. When a player has none left, showing or refreshing a view throws an `InvalidOperationException`.

## In This Section

- <xref:ui-views>: elements, components, lists and closing
- <xref:ui-models>: binding, view models, components of players and culture
- <xref:ui-shared-views>: one view for many players
- <xref:ui-view-files>: the `*.ui.json` format and the view store
- <xref:ui-editor>: design views in game
- <xref:ui-editor-elements>: properties, colors, sprites and models in the editor
- <xref:ui-editor-components>: reusable parts and lists in the editor
