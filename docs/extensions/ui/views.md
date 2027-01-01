---
title: UI Views
uid: ui-views
description: "The elements of a view, clicking, components and lists."
---

# Views

Build a view with <xref:SampSharp.Entities.Extensions.UI.UiView> once, and show it to as many players as you like, each with their own model. The examples assume the extension is [installed and enabled](xref:ui).

## Elements

| Method | Shows |
|---|---|
| `Panel` | A filled rectangle |
| `Text` | A line of text; hidden while it is empty |
| `ProgressBar` | A bar filled for a fraction between 0 and 1 |
| `Button` | A clickable rectangle with a caption |
| `CompactButton` | A button of one text draw instead of two, with a less exact size and clickable area |
| `Sprite` | A sprite of the game, such as `LD_BEAT:chit` |
| `PreviewModel` | A 3D preview of an object, skin or vehicle |

Each takes a <xref:SampSharp.Entities.Extensions.UI.UiRect>: the x, y, width and height on a screen of 640 x 448. Most take a `visible` delegate.

A value is either a constant or a binding to the model. A lambda is a binding; `ui.Bind` binds values for which the method has no lambda overload, such as the rectangle:

```csharp
UiView.Create<HudModel>(ui => ui
    .Panel(
        ui.Bind(m => new UiRect(10, 10, m.Health, 8)),
        Color.Blue,
        visible: m => m.Health > 0));
```

Style texts and captions with <xref:SampSharp.Entities.Extensions.UI.UiTextStyle>, such as the font, alignment, outline or a box behind the text (`BoxColor`). The box follows the letter height, not the height of the rectangle. Progress bars take a <xref:SampSharp.Entities.Extensions.UI.UiProgressBarStyle> for the fill direction and border.

## Clicking

A player can only click while they are selecting text draws:

```csharp
private static readonly UiView<ShopModel> Shop = UiView.Create<ShopModel>(ui => ui
    .Button(new UiRect(260, 200, 120, 18), "Close", x =>
    {
        x.Player.CancelSelectTextDraw();
        x.Close();
    }, Color.Red));

ui.Show(player, Shop, new ShopModel());
player.SelectTextDraw(Color.Yellow);
```

The handler receives the <xref:SampSharp.Entities.Extensions.UI.UiInstance`1> with the player and the model. `Panel`, `Sprite` and `PreviewModel` become clickable when you pass `click`. Pass `enabled` to turn a click off while a condition is false.

## Components and Lists

A view can contain other views. A component has its own model and coordinates relative to its own origin. `Repeat` shows one for each item of a list:

```csharp
private static readonly UiView<Item> Row = UiView.Create<Item>(ui => ui
    .Button(new UiRect(0, 0, 100, 14), ui.Bind(x => x.Name), x => x.Model.Select(), Color.Blue));

private static readonly UiView<Shop> Shop = UiView.Create<Shop>(ui => ui
    .Repeat(8, Row, x => x.Page, i => new Vector2(20, 100 + i * 16)));
```

- `Include` shows one component.
- `Repeat` has a fixed number of slots. Unused slots are hidden and use no text draws.
- `Slot` shows content which is chosen while the view is shown, with <xref:SampSharp.Entities.Extensions.UI.UiContent>.
- A click in a component receives the instance of the model of the component.

Changes of the model of a component are shown like those of the view. Replace a list, or call `Refresh`, after changing its items.

## Closing

`Close` removes a view. The `Closed` event tells when it is gone, also when that is because the player left:

```csharp
var shop = ui.Show(player, Shop, new ShopModel());
shop.Closed += (_, _) => player.CancelSelectTextDraw();
```

The text draws of a view belong to an [entity](xref:entities-components) below the player, so destroying the player removes them.
