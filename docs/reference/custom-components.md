---
title: Bindings for Other Components
uid: custom-components
description: "Write a C++ proxy and a C# binding to use another open.mp component."
---

# Bindings for Other Components

SampSharp has bindings for the components which come with open.mp. To use another C++ component from C#, you write two small things:

1. A **proxy**: a native library which exports a plain C function for each method you want to call.
2. A **binding**: a C# declaration, for which SampSharp generates the calls.

This needs knowledge of C++. A mistake in a signature can crash the server.

## The proxy

C# cannot call a C++ interface directly. The proxy translates a C function call into the method call. SampSharp does this for open.mp with the macros in [`proxy-api.hpp`](https://github.com/ikkentim/SampSharp/blob/main/src/sampsharp-component/proxy-api.hpp), which you can copy together with `platform.hpp` from the same folder. For a component with this interface:

```cpp
struct IGreetingComponent : public IComponent
{
    PROVIDE_UID(0x1234567890abcdef);

    virtual int greet(IPlayer& player, int times) = 0;
};
```

the proxy is:

```cpp
#include "proxy-api.hpp"
#include "greeting-component.hpp"

PROXY(IGreetingComponent, int, greet, IPlayer&, int);
```

This exports a function `IGreetingComponent_greet`, which takes the component as its first argument. Build it as a shared library, for each platform and architecture you run your server on. The comments in `proxy-api.hpp` describe the rules for the types in a signature.

## The binding

Declare the component as a `readonly partial struct` in a namespace. Name the struct and its methods after the C++ ones, and give the name of your library:

```csharp
using SampSharp.OpenMp.Core;
using SampSharp.OpenMp.Core.Api;

namespace MyGameMode.Bindings;

[OpenMpApi(typeof(IComponent), Library = "GreetingProxy")]
public readonly partial struct IGreetingComponent
{
    public static UID ComponentId => new(0x1234567890abcdef);

    public partial int Greet(IPlayer player, int times);
}
```

`ComponentId` is the value of `PROVIDE_UID` of the component. A method `Greet` calls the export `IGreetingComponent_greet`.

The project needs `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`. The compiler reports mistakes in the declaration with `SASH` errors, see [Analyzer errors](#analyzer-errors).

Put the proxy library next to your gamemode assembly, and the component itself in the `components` folder of the server, see [Components](xref:development-server#components).

## Using it

```csharp
using MyGameMode.Bindings;
using SampSharp.OpenMp.Core.Api;

public class GreetingSystem(SampSharpEnvironment environment) : ISystem
{
    [PlayerCommand]
    public void Greet(Player player)
    {
        var greetings = environment.Components.QueryComponent<IGreetingComponent>();

        if (!greetings.HasValue)
        {
            player.SendClientMessage("The greeting component is not installed.");
            return;
        }

        greetings.Greet(player, 3);
    }
}
```

For events of a component, declare a `partial interface` with `[OpenMpEventHandler]` in the same way. The proxy then needs a handler class, made with the `PROXY_EVENT_HANDLER_` macros. The [bindings and proxies of SampSharp](https://github.com/ikkentim/SampSharp/tree/main/src) are examples of all of this.

## Analyzer errors

| Code | Meaning |
|---|---|
| `SASH0001` | A type has no `[Extension]` attribute, which it needs as an extension |
| `SASH0002` | An event handler interface cannot be generic |
| `SASH0003` | A binding struct has to be `readonly partial` |
| `SASH0004` | A binding method cannot marshal a `ref` return value of this type |
| `SASH0005` | The project needs `AllowUnsafeBlocks` |
| `SASH0006` | A base type given to `[OpenMpApi]` is not a binding itself |
| `SASH0007` | A binding struct cannot have fields |
| `SASH0008` | An event cannot marshal a `ref` return value of this type |
| `SASH0009` | Two declarations use the same native function with different signatures |
