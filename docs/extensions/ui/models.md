---
title: UI Models
uid: ui-models
description: "Data binding, view models, showing views by component and the culture of a player."
---

# Models

## Change Notification

A model needs no base class. In a partial class with `[UiModel]`, or `[UiObservable]` for a model which is not a view model, the package implements the partial properties which have a setter:

```csharp
[UiModel]
public partial class HudModel
{
    public partial float Health { get; set; }

    public bool LowHealth => Health < 30;
}
```

Without the generator, call `this.SetProperty(ref _field, value)` in a setter, or `this.NotifyChanged()` after changing something else. Models which implement `INotifyPropertyChanged` are followed too. For any other model, call `Refresh` on the instance.

Changes are collected and shown on the next server tick.

## View Models

`[UiModel]` marks a view model, which [view files](xref:ui-view-files) can bind to. The view models of the entry assembly are found automatically; add others with `AddUiModelsInAssembly`.

```csharp
ui.Show(player, new ShopModel());                  // the only view of ShopModel
ui.Show(player, "shops/weapons", new ShopModel()); // a view by its name
```

Mark a static method with `[UiSample]` to give the [editor](xref:ui-editor) example data. Its parameters are resolved from the services:

```csharp
[UiModel]
public sealed partial class ShopModel
{
    public partial int Bought { get; set; }

    [UiSample]
    public static ShopModel Sample() => new() { Bought = 2 };
}
```

## Models which Are Components

A view model can be a [component](xref:custom-components). Adding it to a player shows its view from the view store, and destroying it closes the view:

```csharp
[UiModel]
public sealed partial class PlayerStatus : Component
{
    public partial float Health { get; set; }
}

player.AddComponent<PlayerStatus>().Health = player.Health;
player.GetComponent<PlayerStatus>()?.Destroy();
```

- The component can be on an entity below the player, so a player can have several of the same view. Create the entity with the player as parent: `entityManager.AddComponent<PlayerStatus>(EntityId.NewEntityId(), player.Entity)`.
- When there are several views of the model, give the name: `[UiModel("hud/status")]`.
- With `AutoShow = false` the view is only shown by code.

## Culture

Views are formatted with `IUiService.Culture`, the invariant culture by default. A player can have their own:

```csharp
ui.Culture = CultureInfo.GetCultureInfo("en-GB");
ui.SetCulture(player, CultureInfo.GetCultureInfo("nl-NL")); // "1,5" for this player
ui.SetCulture(player, null);                               // follow the global culture again
```
