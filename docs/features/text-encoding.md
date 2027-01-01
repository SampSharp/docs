---
title: Text encoding
uid: text-encoding
description: "How text is converted between .NET strings and open.mp, and how to use a code page such as Windows-1251."
---

# Text encoding

.NET strings are UTF-16, while open.mp and the client work with bytes. SampSharp converts between the two with one encoding, <xref:SampSharp.OpenMp.Core.Std.StringViewMarshaller>`.Encoding`, which is UTF-8 by default.

The encoding works in both directions: for the text you send, such as messages, dialogs and text draws, and for the text you receive, such as chat, commands and dialog input. open.mp passes the bytes on without converting them.

The client shows text with the code page of the player's Windows installation. Characters outside ASCII only show correctly if your encoding matches that code page.

## Using a code page

Set the encoding once, when your gamemode starts. This example uses Windows-1251, for Cyrillic text:

```csharp
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;
using SampSharp.OpenMp.Core;
using SampSharp.OpenMp.Core.Std;

public class Startup : IEcsStartup
{
    public void Initialize(IStartupContext context)
    {
        context.UseEntities();
    }

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void Configure(IEcsBuilder builder)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        StringViewMarshaller.Encoding = Encoding.GetEncoding(1251);
    }
}
```

Code pages such as Windows-1251 are only available after you register <xref:System.Text.CodePagesEncodingProvider>. Use an encoding which is compatible with ASCII. UTF-16 and UTF-32 don't work.

## Using another encoding for a while

`StringViewMarshaller.BeginScope` overrides the encoding until you dispose the scope which it returns:

```csharp
using (StringViewMarshaller.BeginScope(Encoding.GetEncoding(1251)))
{
    player.SendClientMessage("Привет");
}
```

A scope follows your code across `await`, and scopes can be nested. It doesn't affect the code which called your `async` method.

There is no setting per player. If your players need different encodings, send the text to each player within a scope for that player. A message to all players is converted once, so everyone receives the same bytes.

> [!WARNING]
> open.mp can raise an event while a call inside a scope is running. The handlers of that event then use the encoding of the scope too. Keep scopes as small as possible.

## The server log

Messages which you write to the server log are always UTF-8.
