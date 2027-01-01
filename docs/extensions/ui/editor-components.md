---
title: Editing Components
uid: ui-editor-components
description: "Make reusable parts and lists in the UI editor, with parameters and component files."
---

# Editing Components

A [component](xref:ui-view-files#components) is a part of a view which can be used more than once: a button style, or a row of a list.

## Making a Component

1. Select the element and choose `Edit`, then `Make component`.
2. Type a name.
3. Choose where to keep it: in this view, or in a file of its own so that other views can use it too.
4. If the model has lists, choose whether to show it once or for each item of a list.
5. Confirm. It looks the same as before.

## Using a Component

`Add` lists the components of the view and the component files. For each item of a list, choose the list when asked; `number of items` and `items per row` set the grid. The white outline shows the first cell.

When a component needs a property which the model lacks, the editor makes it a parameter which is left empty, and tells you in the chat. Choose a value with `Edit`.

## Editing a Component

Select an element which shows it and choose `Edit`:

| Option | Does |
|---|---|
| `Edit component` | Open the component of this view; `Back` returns |
| `Edit shared component` | Open a component file. `Save` writes it together with the view |
| `Move component to file` | Make it available to other views |
| `Inline` | Replace this use by a copy of the elements. The component itself is kept |

While you edit a component, a sample item fills it, and positions are relative to the component.

`Add` offers `Remove unused components` when there are components which nothing shows.

## Parameters

A parameter is a value which differs per use, such as the caption of a button.

1. Open the component, select an element and choose `Edit`, then `Use parameter`.
2. Pick the property and name the parameter.

Back in the view, `Edit` on a use of the component lists the parameters as `$name`. Leave a value empty to use the default.

Text, caption, colors, sprite, model and click can be parameters.
