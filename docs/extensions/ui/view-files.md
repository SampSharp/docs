---
title: UI View Files
uid: ui-view-files
description: "The *.ui.json format: views as data, the view store and components."
---

# View Files

A view can be a `*.ui.json` file instead of code. The [editor](xref:ui-editor) changes these files.

```json
{
  "model": "MyGameMode.HudModel",
  "elements": [
    {"type":"panel","rect":[495,110,120,50],"color":"#000000A0"},
    {"type":"text","rect":[500,116,110,10],"text":"Health: {Health:0}"},
    {"type":"progressBar","rect":[500,130,110,8],"value":"{Health}","max":100,"fill":"#FF0000"},
    {"type":"button","rect":[500,142,52,14],"caption":"Heal","click":"Heal","background":"#006E00"}
  ]
}
```

`model` names the view model of the view. Names of properties are checked when the file is loaded.

## The View Store

Register where the views are:

```csharp
public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    services.AddUiViewFiles(directoryOfTheViews);
}
```

A view is named by its path without `.ui.json`, such as `shops/weapons`. Names consist of letters, digits, spaces, `_` and `-`, with `/` between the folders. Outside the `Development` environment views are cached.

Views can also be embedded in an assembly, so that there are no files to deploy. These can only be read:

```xml
<EmbeddedResource Include="Views/**/*.ui.json" LogicalName="%(RecursiveDir)%(Filename)%(Extension)" />
```

```csharp
services.AddUiViewResources(typeof(Startup).Assembly);
```

You can add several stores. A view is read from the first one which has it, so files which you add before the resources replace the embedded views. To keep views elsewhere, such as in a database, register your own <xref:SampSharp.Entities.Extensions.UI.IUiViewStore>.

Without a store, load a file with `UiView.Parse<HudModel>(File.ReadAllText(path))`.

## Element Types

| `type` | Required | Own properties |
|---|---|---|
| `panel` | `color` | |
| `text` | `text` | |
| `progressBar` | `value`, `fill` | `max` (100), `direction`, `border`, `borderColor`, `background` |
| `button` | `caption`, `click`, `background` | `compact` |
| `sprite` | `sprite` | |
| `previewModel` | `model` | `rotation`, `zoom`, `vehicleColors`, `background` |
| `include` | `component` | `source`, `parameters` |
| `repeat` | `component`, `source`, `count` | `columns`, `parameters` |

Every element has a `rect` of `[x, y, width, height]`. Each of the four is a number or a binding, such as `[10,20,"{BarWidth}",12]`.

Colors are `#RRGGBB` or `#RRGGBBAA`, of which the last two digits are the opacity.

Other properties:

- `visible`: a boolean property, such as `"{LowHealth}"`.
- `click`: the name of a property which holds what happens, see below.
- `enabled`: a boolean property which turns the click off while false.
- `personal`: an own element per player in a [shared view](xref:ui-shared-views).
- `color`: the color of the letters of a text or button, or the tint of a sprite or preview.

Texts and buttons also take `height` (letter height), `letterWidth`, `font`, `align`, `outline`, `outlineColor`, `shadow`, `proportional` and `box`.

## Bindings

Texts can contain properties of the model, with an optional format: `"Money: ${Money:N0}"`.

`click` names a property of type `Action`, `Action<UiInstance>`, or an action of a component of the player, such as `Action<Player>` or `Action<PlayerScore>`. The latter receives the component of the player who clicked; the click is ignored with a warning when the player has none. While the property is `null` the element cannot be clicked.

## Components

A view file can have `components`, which `include` and `repeat` elements show:

```json
{
  "elements": [
    {"type":"repeat","rect":[230,144,88,24],"component":"item","source":"{Items}","count":6,"columns":2}
  ],
  "components": {
    "item": {"elements": [
      {"type":"button","rect":[0,0,82,18],"background":"#1B5E20","caption":"{Name}","click":"Buy"}
    ]}
  }
}
```

- The elements of a component bind to the model in `source`, with coordinates relative to the position of `rect`.
- `include` shows one component. Without `source` it uses the model of the view.
- `repeat` shows one for each item of the list in `source`, at most `count`, in a grid `columns` wide. The width and height of `rect` are the size of a cell.

A component can have parameters with defaults. Its elements use them as `{$name}`, and each use gives the values which differ:

```json
{
  "elements": [
    {"type":"include","rect":[10,10,60,16],"component":"button","parameters":{"caption":"Cancel"}}
  ],
  "components": {
    "button": {
      "parameters": {"caption":"OK"},
      "elements": [ {"type":"button","rect":[0,0,60,16],"background":"#424242","caption":"{$caption}","click":"Close"} ]
    }
  }
}
```

### Components in Their Own File

A component which several views use can be a file of its own, without a `model`: only `parameters` and `elements`. `component` is then the name of the file, such as `shared/button`. Its bindings are checked against the model of each view which uses it. A component of the view takes precedence over a file with the same name. Such a file cannot have `components`, but can show other component files.
