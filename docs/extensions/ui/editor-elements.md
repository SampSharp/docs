---
title: Editing Elements
uid: ui-editor-elements
description: "Add elements in the UI editor and change their text, colors, sprites, models and clicks."
---

# Editing Elements

## Adding

`Add` offers a panel, text, progress bar, button, sprite and model preview, and the [components](xref:ui-editor-components) you can use. A new element appears near the middle of the screen with default values. A new progress bar binds to the first numeric property of the model, and a new button to its first click action.

## Properties

`Edit` shows a table of the properties of the element and their values. A grey value in brackets is what applies while nothing is set. Pick a property to change it:

- Choices such as the font, alignment or fill direction are a list. The first row removes the value.
- `visible when` and `enabled when` list the boolean properties of the model.
- `on click` lists the click actions of the model. A button without one cannot be clicked.
- Other values are typed in a dialog, which shows the format and the properties of the model which you can use. Leave it empty to remove the value.

Type a property between braces to bind a value, such as `{Health}` in a text or `{BarWidth}` as the width in `position and size`.

## Colors

A color opens a picker with a grid of swatches, including translucent ones, and the colors you used recently. A click shows a preview on the element.

- `Confirm` applies the color.
- `Custom` asks for a value such as `#RRGGBBAA`, or a binding.
- `None` removes an optional color.
- `Back` leaves the color as it was.

Recent colors are kept while the server runs.

## Sprites and Models

For `sprite name` or `model ID`, choose `Search` or `Custom value`. A search such as `LD_CARD` or `radar` for sprites, or `infernus`, `weapon`, `skin` or `41` for models, shows pages of previews. Click one to try it, and `Confirm` to use it. Leave the search empty to browse everything.

The model search knows vehicles, weapons and skins. Type the ID of an object with `Custom value`.

## Rotation and Zoom

For a model preview, pick `rotation (x y z)` or `zoom`. A panel turns the model around each axis and zooms it; a smaller zoom is closer. `Step` switches between 15, 45, 1 and 5 degrees, and `Custom` takes three angles. Nothing changes until you `Confirm`.

## Shared Views

The editor keeps `"personal": true` of an element, but has no option to set it. Set it in the file; see <xref:ui-shared-views>.
