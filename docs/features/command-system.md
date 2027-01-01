---
title: Command System
uid: commands
description: "Player and console commands with attributes: parameters, groups, aliases, permissions and custom parsers."
---

# Command System

The SampSharp command system provides a declarative way to handle player and console commands through attributes. Commands are discovered automatically from <xref:SampSharp.Entities.ISystem> implementations and can include complex features like overloading, aliasing, command groups, and permission checking.

## Setup

To enable the command system, call `UseCommands()` in your <xref:SampSharp.Entities.IEcsStartup>.Initialize() method:

```csharp
public class Startup : IEcsStartup
{
    public void Initialize(IStartupContext context)
    {
        context.UseEntities()
            .UseCommands();
    }

    // ConfigureServices and Configure omitted
}
```

## Player and Console Commands

**Player Commands** are invoked when a player types a message starting with `/` in the game chat:
- Always require a <xref:SampSharp.Entities.SAMP.Player> parameter as the first argument
- Automatically receive the player who executed the command
- Intended for in-game gameplay commands

**Console Commands** (also known as **RCON commands**) are executed from the server console:
- Execute without automatic player context (typically server-side)
- Optional <xref:SampSharp.Entities.SAMP.Commands.ConsoleCommandDispatchContext> parameter can provide player context if the command was executed by a player
- Do not have automatic permission checking
- Useful for server administration and debugging

## Registering Command Handlers

Command methods must be part of an <xref:SampSharp.Entities.ISystem> implementation. The command system automatically discovers and registers these methods:

```csharp
public class MyCommandsSystem(IEntityManager entityManager) : ISystem
{
    [PlayerCommand(Name = "hello")]
    public void HelloCommand(Player player)
    {
        player.SendClientMessage("Hello!");
    }

    [ConsoleCommand(Name = "server_status")]
    public void ServerStatus()
    {
        Console.WriteLine("Server is running.");
    }
}
```

## Command Naming

Command names come from the `Name` property of the attribute. If `Name` is not specified, the command system infers it from the method name:
- Method name is converted to lowercase
- If the method name ends with `"Command"`, that suffix is removed

**Examples:**
- Method `KillCommand()` → command name `kill`
- Method `ServerStatus()` → command name `serverstatus`
- Method `StatusCommand()` → command name `status`
- Method `Help()` → command name `help`

By default, command names are **case-insensitive**, so `/Kill`, `/KILL`, and `/kill` all invoke the same command. If you need exact case matching, configure case sensitivity in your startup:

```csharp
public class Startup : IEcsStartup
{
    public void Initialize(IStartupContext context)
    {
        context.UseEntities()
            .UsePlayerCommands(cfg => cfg.StringComparison = StringComparison.Ordinal)
            .UseConsoleCommands(cfg => cfg.StringComparison = StringComparison.Ordinal);
    }

    // ConfigureServices and Configure omitted
}
```

With `StringComparison.Ordinal`, `/kill` and `/Kill` are now treated as different commands.

## Player Commands

The `[PlayerCommand]` attribute marks a method as a player command:

```csharp
[PlayerCommand(Name = "kill")]
public void KillCommand(Player player)
{
    player.Health = 0;
}
```

**Capabilities:**
- Automatically detects the first parameter type to determine who can execute the command
- Supports <xref:SampSharp.Entities.SAMP.Player> or custom <xref:SampSharp.Entities.Component> types as the first parameter

**Parameter Resolution:**
The first parameter determines command execution context:
- If <xref:SampSharp.Entities.SAMP.Player>: the command can be executed by any player
- If custom <xref:SampSharp.Entities.Component> (like a `VIPPlayer` component): the command only works for players with that component
- Subsequent parameters are parsed from user input

**Example:**

```csharp
[PlayerCommand(Name = "spawn")]
public void SpawnCommand(Player player, VehicleModelType model, IWorldService worldService)
{
    player.SendClientMessage($"Spawned a {model}!");
    var vehicle = worldService.CreateVehicle(model, player.Position, player.Angle, -1, -1);
    player.PutInVehicle(vehicle);
}
```

## Console Commands

The `[ConsoleCommand]` attribute marks a method as a console command. There is no permission check. If you need to know who ran the command, declare a <xref:SampSharp.Entities.SAMP.Commands.ConsoleCommandDispatchContext> as the first parameter.

See [Registering command handlers](#registering-command-handlers) for an example.

## Parameters

### Parameter types

The command system automatically parses the following parameter types from user input:

- `int`, `float`, `double` - Numeric types
- `bool` - Boolean values (`true`/`false`)
- `string` - Text input (greedily consumes remaining input for the last parameter, or a single word for non-last parameters)
- `Player` or `EntityId` - Player matched by player ID or player name
- Enum types - Parsed by name (case-insensitive)

Any other parameter type not in this list is treated as a dependency injection parameter and resolved from the service collection.

### Optional Parameters

Commands support optional parameters to make command syntax more flexible. Optional parameters can have default values:

```csharp
[PlayerCommand(Name = "money")]
public void MoneyCommand(Player player, int? amount = null)
{
    if (amount.HasValue)
    {
        player.Money = amount.Value;
        player.SendClientMessage($"Money set to ${amount.Value}");
    }
    else
    {
        player.SendClientMessage($"Current money: ${player.Money}");
    }
}
```

Now `/money` displays the current money, while `/money 5000` sets it to 5000.

### Dependency Injection

Commands can receive dependencies from your service collection. Any registered service can be injected as a parameter. Dependency injection parameters can appear anywhere in the method signature, even before optional parameters:

```csharp
[PlayerCommand(Name = "money")]
public void MoneyCommand(Player player, IWorldService worldService, int? amount = null)
{
    if (amount.HasValue)
    {
        player.Money = amount.Value;
        player.SendClientMessage($"Money set to ${amount.Value}");
    }
    else
    {
        player.SendClientMessage($"Current money: ${player.Money}");
    }
}
```

The injected `IWorldService` is provided automatically, while `amount` remains optional from user input.

## Organizing Commands

### Command Groups

Command groups organize commands into hierarchies. Apply groups to the entire system class or to individual methods using `[CommandGroup]`:

```csharp
[CommandGroup("admin")]
public class AdminCommandsSystem : ISystem
{
    [PlayerCommand(Name = "kick")]
    public void KickCommand(Player player, Player target) { }

    [PlayerCommand(Name = "ban")]
    public void BanCommand(Player player, Player target) { }
}
```

This creates `/admin kick` and `/admin ban` commands. Groups can be stacked for deeper hierarchies by applying multiple `[CommandGroup]` attributes.

### Command Aliasing

Use `[Alias]` to provide shorthand names for commands. Multiple aliases are supported:

```csharp
[CommandGroup("economy")]
[PlayerCommand(Name = "money")]
[Alias("$", "cash")]
public void MoneyCommand(Player player)
{
    player.SendClientMessage($"Money: ${player.Money}");
}
```

Now `/economy money`, `/$`, and `/cash` all work. Note that aliases bypass the command group—they're global shortcuts regardless of the group hierarchy. Aliases work for both player and console commands.

### Command Overloading

Multiple command handlers can have the same name with different parameter signatures. This is useful for commands that support different use cases:

```csharp
[CommandGroup("teleport")]
[PlayerCommand(Name = "player")]
public void TeleportCommand(Player player, Player target)
{
    // /teleport player <target_name>
    player.Position = target.Position;
    player.SendClientMessage($"Teleported to {target.Name}");
}

[CommandGroup("teleport")]
[PlayerCommand(Name = "player")]
public void TeleportCommand(Player player, float x, float y, float z)
{
    // /teleport player <x> <y> <z>
    player.Position = new Vector3(x, y, z);
    player.SendClientMessage($"Teleported to ({x}, {y}, {z})");
}

[CommandGroup("teleport")]
[PlayerCommand(Name = "player")]
[Alias("tp")]
public void TeleportCommand(Player player, Player target, float x, float y, float z)
{
    // /teleport player <target_name> <x> <y> <z> OR /tp <target_name> <x> <y> <z>
    // Admin command to teleport another player
    target.Position = new Vector3(x, y, z);
    player.SendClientMessage($"Teleported {target.Name} to ({x}, {y}, {z})");
}
```

The command system automatically selects the correct overload based on parameter types and count:
- `/teleport player Johnny` calls the first overload (Player parameter)
- `/teleport player 100 200 50` calls the second overload (three float parameters)
- `/teleport player Johnny 100 200 50` or `/tp Johnny 100 200 50` calls the third overload (Player + three floats)

Command overloading works for both player and console commands.

## Access Control

### Player Component Checking

Instead of <xref:SampSharp.Entities.SAMP.Player> (or `EntityId`), a custom <xref:SampSharp.Entities.Component> can be used as the first parameter of a player command. In this case, the command is only available to players who have that component attached.

```csharp
public class CivilianComponent : Component { }

[PlayerCommand(Name = "civonly")]
public void CivOnlyCommand(CivilianComponent civilian)
{
    // Only players with the CivilianComponent can use this command
    civilian.GetComponent<Player>()!.SendClientMessage("You are a civilian!");
}
```

This allows for role-based or feature-based command access control using your own <xref:SampSharp.Entities.Component> types.

### Command Tags

Use `[CommandTag]` to attach custom metadata to commands as key-value pairs. Tags can be used for permission checking, categorization, or any other custom logic.

```csharp
[PlayerCommand(Name = "kick")]
[CommandTag("permission", "admin")]
[CommandTag("category", "moderation")]
public void KickCommand(Player player, Player target)
{
    target.Kick();
}
```

Multiple tags can be applied to the same command. Tags are typically used by custom <xref:SampSharp.Entities.SAMP.Commands.IPermissionChecker> implementations to enforce access control:

```csharp
public class MyPermissionChecker : IPermissionChecker
{
    public bool? HasPermission(Player player, CommandDefinition command)
    {
        var permission = command.GetTag("permission");
        if (permission == null)
            return null; // No permission requirement, nothing to decide
        
        return HasPlayerPermission(player, permission);
    }

    private bool HasPlayerPermission(Player player, string permission) => false; // your own logic
}
```

`[RequiresPermission("admin")]` is a shorthand for `[CommandTag("permission", "admin")]`:

```csharp
[PlayerCommand("ban")]
[RequiresPermission("admin")]
public void BanCommand(Player player, Player target)
{
    target.Ban("Banned by an admin");
}
```

### Permission Checking

Implement <xref:SampSharp.Entities.SAMP.Commands.IPermissionChecker> to define custom permission logic for player commands. Without a permission checker, every command is allowed.

A checker returns `true` to allow a command, `false` to deny it, or `null` if it has no opinion about the command. Permissions are also checked when a player enters invalid arguments, so a player does not see the usage of a command which they may not use.

```csharp
public class MyPermissionChecker : IPermissionChecker
{
    public bool? HasPermission(Player player, CommandDefinition command)
    {
        // Check if the command has a "permission" tag
        var permission = command.GetTag("permission");
        if (permission == null)
            return null; // Not handled by this checker

        // Check your permission system
        return player.IsAdmin || HasPlayerPermission(player, permission);
    }

    private bool HasPlayerPermission(Player player, string permission)
    {
        // Implement your game's permission system here
        return false;
    }
}
```

Register your permission checker in your startup class:

```csharp
services.AddSingleton<IPermissionChecker, MyPermissionChecker>();
```

#### Multiple permission checkers

You can register any number of permission checkers, for example one for each feature of your game mode:

```csharp
services.AddSingleton<IPermissionChecker, AdminPermissionChecker>();
services.AddSingleton<IPermissionChecker, VipPermissionChecker>();
```

The checkers are consulted in the order in which they were registered. The first one which returns `true` or `false` decides, and the remaining checkers are not consulted. If all of them return `null`, the player may use the command.

Return `null` for every command a checker is not responsible for. A checker which returns `true` for those commands keeps the checkers after it from denying them.

## Return Values

Command methods can return values to indicate success or failure:

- `void` - Standard synchronous command execution (always treated as success)
- `bool` - Returns `true` to indicate success, or `false` to indicate the command was not recognized (proceeds as if command was not found)
- `Task` - Asynchronous command execution (always treated as success)
- `Task<bool>` - For synchronous completion, the bool indicates success/failure. For async completion, the task completion is assumed to be success regardless of the return value

## Listing Commands

The <xref:SampSharp.Entities.SAMP.Commands.IPlayerCommandService> provides access to all registered commands:

```csharp
[PlayerCommand(Name = "help")]
public void HelpCommand(Player player, IPlayerCommandService commands)
{
    player.SendClientMessage("--- Available Commands ---");
    
    var commandList = commands.Registry.GetAll()
        .OrderBy(c => c.Name)
        .ToList();

    foreach (var cmd in commandList)
    {
        var aliases = cmd.Aliases.Count > 0 
            ? $" ({string.Join(", ", cmd.Aliases.Select(a => $"/{a.Name}"))})" 
            : "";
        player.SendClientMessage($"/{cmd.Name}{aliases}");
    }
}
```

## Customization

### Built-in Messages

The prefix, color and permission message used by the default messages can be changed when enabling the commands:

```csharp
context.UseEntities()
    .UsePlayerCommands(options =>
    {
        options.UsageMessagePrefix = "Use:";
        options.UsageMessageColor = new Color(255, 255, 0, 255);
        options.PermissionDeniedMessage = "You cannot do that.";   // null disables the message
        options.PermissionDeniedMessageColor = new Color(255, 0, 0, 255);
    })
    .UseConsoleCommands();
```

### Custom Text Formatting

Implement <xref:SampSharp.Entities.SAMP.Commands.ICommandTextFormatter> to customize how command usage, not found, and other error messages are formatted. This is useful for localization or custom message styles.

```csharp
public class MyCommandTextFormatter : ICommandTextFormatter
{
    public string FormatCommandUsage(string commandName, string? group, CommandParameterInfo[] parameters, bool includeSlash = true)
    {
        var prefix = includeSlash ? "/" : "";
        var groupPrefix = group != null ? $"{group} " : "";
        var paramStr = string.Join(" ", parameters.Select(p => 
            p.IsRequired ? $"<{p.Name}>" : $"[{p.Name}]"
        ));
        
        return $"{prefix}{groupPrefix}{commandName} {paramStr}".Trim();
    }
}
```

Register your custom formatter in your startup class to replace the default:

```csharp
services.RemoveAll(typeof(ICommandTextFormatter));
services.AddSingleton<ICommandTextFormatter, MyCommandTextFormatter>();
```

### Custom Parameter Type Parsing

A parser implements <xref:SampSharp.Entities.SAMP.Commands.ICommandParameterParser>. It consumes its input from `inputText` and returns `false` if the input does not match:

```csharp
public class Vector3Parser : ICommandParameterParser
{
    private readonly FloatParser _float = new();

    public bool TryParse(IServiceProvider services, ref StringSpan inputText, out object? result)
    {
        var rest = inputText;
        if (_float.TryParse(services, ref rest, out var x) &&
            _float.TryParse(services, ref rest, out var y) &&
            _float.TryParse(services, ref rest, out var z))
        {
            inputText = rest;
            result = new Vector3((float)x!, (float)y!, (float)z!);
            return true;
        }

        result = null;
        return false;
    }
}
```

To use a parser for one specific parameter, apply `[CommandParameter]` to it. The attribute can also change the name shown in usage messages:

```csharp
[PlayerCommand("goto")]
public void GotoCommand(Player player, [CommandParameter("position", typeof(Vector3Parser))] Vector3 target)
{
    player.Position = target;
}
```

To use it for every parameter of that type, provide your own <xref:SampSharp.Entities.SAMP.Commands.ICommandParameterParserFactory>. The easiest way is to extend <xref:SampSharp.Entities.SAMP.Commands.DefaultCommandParameterParserFactory>:

```csharp
public class MyCommandParameterParserFactory : DefaultCommandParameterParserFactory
{
    public override ICommandParameterParser? CreateParser(ParameterInfo[] parameters, int index)
    {
        var param = parameters[index];
        var paramType = param.ParameterType;

        // Handle custom type
        if (paramType == typeof(Vector3))
        {
            return new Vector3Parser();
        }

        // Fall back to default types
        return base.CreateParser(parameters, index);
    }
}
```

Register your custom parser factory in your startup class:

```csharp
services.RemoveAll(typeof(ICommandParameterParserFactory));
services.AddSingleton<ICommandParameterParserFactory, MyCommandParameterParserFactory>();
```
