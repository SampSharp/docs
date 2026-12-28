---
title: SampSharp
_layout: landing
_disableContribution: true
_disableAffix: true
_disableBreadcrumb: true
---

<div class="ss-hero">
<div class="ss-hero-text">
<span class="ss-pill"><i class="bi bi-lightning-charge-fill"></i> For open.mp, powered by .NET 10</span>
<h1>Game modes in <span>C#</span>,<br>not Pawn</h1>
<p>SampSharp brings the .NET runtime, the NuGet ecosystem and an Entity-Component-System architecture to your open.mp server.</p>
<div class="ss-actions">
<a class="ss-button ss-button-primary" href="docs/getting-started/quick-start.md">Get started <i class="bi bi-arrow-right"></i></a>
<a class="ss-button" href="api/index.md">API reference</a>
</div>
</div>
<div class="ss-window">
<div class="ss-window-bar"><span></span><span></span><span></span><em>PlayerSystem.cs</em></div>

```csharp
public class PlayerSystem : ISystem
{
    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.SendClientMessage(
            $"Welcome {player.Name}!");
    }

    [Event]
    public void OnPlayerDisconnect(Player player,
        DisconnectReason reason)
    {
        Console.WriteLine(
            $"{player.Name} left ({reason}).");
    }
}
```

</div>
</div>

<h2 class="ss-title">Why SampSharp</h2>

<div class="ss-grid ss-features">
<div class="ss-card"><i class="bi bi-diagram-3"></i><strong>ECS architecture</strong><span>Systems, components and events, with dependency injection built in.</span></div>
<div class="ss-card"><i class="bi bi-box2"></i><strong>Batteries included</strong><span>Commands with argument parsing, awaitable dialogs and timers out of the box.</span></div>
<div class="ss-card"><i class="bi bi-globe"></i><strong>The whole open.mp world</strong><span>Players, vehicles, NPCs, objects, pickups and text draws as typed C# APIs.</span></div>
<div class="ss-card"><i class="bi bi-box-seam"></i><strong>NuGet ecosystem</strong><span>Use mature libraries for logging, databases, JSON and more.</span></div>
<div class="ss-card"><i class="bi bi-bug"></i><strong>Debug from your IDE</strong><span>Set breakpoints in your game mode and step through it while the server runs.</span></div>
<div class="ss-card"><i class="bi bi-pc-display"></i><strong>Windows and Linux</strong><span>Runs on 64-bit open.mp servers on both platforms.</span></div>
</div>

<h2 class="ss-title">Up and running in three steps</h2>

<ol class="ss-steps">
<li><strong>Set up the server</strong><span>Download an x64 open.mp server and add the SampSharp component. <a href="docs/getting-started/quick-start.md">How?</a></span></li>
<li><strong>Create your project</strong><span>Install the template once, then generate a game mode.</span><div class="ss-term"><code>dotnet new install SampSharp.Templates</code><code>dotnet new sampsharp -n MyFirstGameMode</code></div></li>
<li><strong>Press F5</strong><span>On first launch you point it at your server, after that you run and debug straight from your IDE.</span></li>
</ol>

<h2 class="ss-title">Keep exploring</h2>

<div class="ss-grid ss-links">
<a class="ss-card" href="docs/getting-started/quick-start.md"><i class="bi bi-rocket-takeoff"></i><strong>Quick start</strong><span>Install a server and run your first game mode.</span></a>
<a class="ss-card" href="docs/entity-component-system/overview.md"><i class="bi bi-puzzle"></i><strong>Core concepts</strong><span>Entities, components, systems and events.</span></a>
<a class="ss-card" href="https://github.com/SampSharp/samples"><i class="bi bi-github"></i><strong>Samples</strong><span>Example game modes to learn from.</span></a>
<a class="ss-card" href="https://discord.gg/gwcHpqp"><i class="bi bi-discord"></i><strong>Discord</strong><span>Ask questions and talk to other developers.</span></a>
</div>

<p class="ss-legacy">Looking for the SA-MP version? See the <a href="docs/legacy/index.md">legacy documentation</a>.</p>
