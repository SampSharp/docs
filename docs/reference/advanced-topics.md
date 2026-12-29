---
title: Advanced Topics
uid: advanced-topics
description: "Overview of async code, the open.mp API and custom bindings."
---

# Advanced Topics

Most gamemodes only need the [entity component system](xref:ecs-overview). These pages are for when you need more.

| Topic | When you need it |
|---|---|
| <xref:async> | Your gamemode waits for a database, a web request or another slow operation |
| <xref:openmp-api> | open.mp can do something which SampSharp.Entities does not offer |
| <xref:custom-components> | You want to use an open.mp component which SampSharp has no bindings for |

Covered elsewhere:

- [Event middleware](../entity-component-system/events.md#event-middleware) runs code before and after event handlers.
- [Server ticks](xref:systems) with <xref:SampSharp.Entities.ITickingSystem> run code on every tick.
- [Host configuration](xref:startup) replaces the dependency injection container and handles unhandled exceptions.

## Contributing to SampSharp

SampSharp is developed at [ikkentim/SampSharp](https://github.com/ikkentim/SampSharp). The [README](https://github.com/ikkentim/SampSharp#building-for-developers) explains how to build it, and [AGENTS.md](https://github.com/ikkentim/SampSharp/blob/main/AGENTS.md) describes how the code is organised. This documentation is at [SampSharp/docs](https://github.com/SampSharp/docs).
