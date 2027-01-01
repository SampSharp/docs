---
title: Shared UI Views
uid: ui-shared-views
description: "Show one view with one model to many players, such as a scoreboard."
---

# Shared Views

<xref:SampSharp.Entities.Extensions.UI.IUiService.CreateShared*> makes a view with one model for a number of players, such as a scoreboard. Nobody sees it until they are added:

```csharp
var board = ui.CreateShared("scoreboard", new ScoreboardModel());

board.Add(player);
board.Remove(player);
board.Close();
```

The elements of a shared view are global text draws, which all players see the same. A server has 2048 of them. A change of the model is shown to all players of the view.

## Personal Elements

Some elements differ per player. Those are *personal*: each player gets their own player text draw.

- An element with `"personal": true` in a view file, or in code within `ui.Personal(...)`, is personal.
- An element which shows a component of the player, such as `{Score.Points}`, is personal by itself. `Score` is the name of the component. A player without it sees nothing there.

```csharp
private static readonly UiView<BoardModel> Board = UiView.Create<BoardModel>(view => view
    .Text(new UiRect(500, 100, 100, 10), x => x.Title)
    .Personal(p => p.Text(new UiRect(500, 112, 100, 10), "Your team")));
```

The game draws personal elements on top of the shared ones. An element which lies on top of a personal element must therefore be personal too.

You only need to mark an element personal yourself when it differs per player for another reason, such as the formatting of a number in the [culture](xref:ui-models#culture) of the player.

Buttons work as in other views: the handler receives the instance of the player who clicked, or the component of that player.
