---
title: SampSharp
_disableContribution: true
_disableAffix: true
_disableBreadcrumb: true
---

<div class="ss-hero">
  <img src="assets/sampsharp.png" alt="">
  <h1>SampSharp</h1>
  <p>Write open.mp game modes in C# instead of Pawn, with the .NET runtime, the NuGet ecosystem and an Entity-Component-System architecture.</p>
  <div class="ss-actions">
    <a class="ss-button ss-button-primary" href="docs/getting-started/quick-start.md">Get started</a>
    <a class="ss-button" href="api/index.md">API reference</a>
    <a class="ss-button" href="https://github.com/ikkentim/SampSharp">GitHub</a>
  </div>
</div>

## A first system

```csharp
public class PlayerSystem : ISystem
{
    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.SendClientMessage($"Welcome {player.Name}! Your player ID is {player.Id}.");
        Console.WriteLine($"{player.Name} connected to the server.");
    }

    [Event]
    public void OnPlayerDisconnect(Player player, DisconnectReason reason)
    {
        Console.WriteLine($"{player.Name} disconnected from the server ({reason}).");
    }
}
```

## Why SampSharp

<div class="ss-grid">
  <div class="ss-card"><strong>ECS architecture</strong><span>Keep game logic in systems and state in components, with a clear separation of concerns.</span></div>
  <div class="ss-card"><strong>Modern C#</strong><span>Type-safe, expressive code with the latest language features and LINQ.</span></div>
  <div class="ss-card"><strong>Fast</strong><span>Your game mode runs on the .NET runtime with JIT compilation.</span></div>
  <div class="ss-card"><strong>NuGet ecosystem</strong><span>Use mature libraries for logging, databases, JSON and more.</span></div>
  <div class="ss-card"><strong>Windows and Linux</strong><span>Runs on 64-bit open.mp servers on both platforms.</span></div>
  <div class="ss-card"><strong>Great tooling</strong><span>IntelliSense, debugging and refactoring in Visual Studio and VS Code.</span></div>
</div>

## Next steps

<div class="ss-grid ss-grid-2">
  <a class="ss-card" href="docs/getting-started/quick-start.md"><strong>Quick start</strong><span>Install a server and run your first game mode.</span></a>
  <a class="ss-card" href="docs/entity-component-system/overview.md"><strong>Core concepts</strong><span>Entities, components, systems and events.</span></a>
  <a class="ss-card" href="https://github.com/SampSharp/samples"><strong>Samples</strong><span>Example game modes to learn from.</span></a>
  <a class="ss-card" href="https://discord.gg/gwcHpqp"><strong>Discord</strong><span>Ask questions and talk to other developers.</span></a>
</div>

Looking for the SA-MP version? See the [legacy documentation](docs/legacy/index.md).
