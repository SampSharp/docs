---
title: SampSharp on 32-bit Linux
uid: linux-x86
description: "Why SampSharp does not support 32-bit Linux: how legacy SampSharp used to run there, what changed, and what to do now."
---

# SampSharp on 32-bit Linux

SampSharp does not support 32-bit (x86) Linux:

- **SampSharp v1.x (open.mp)** has never supported it. On Linux it runs on the 64-bit server only.
- **SampSharp v0.x (SA-MP)** used to run on it. Starting with version 0.12, this is no longer officially supported.

The reason is the same for both: there is no dependable .NET runtime for 32-bit Linux.

## Why This Matters for SA-MP

The SA-MP server is a 32-bit program. Its plugins have to be 32-bit too, and SampSharp loads .NET inside the server process, so the .NET runtime also has to be 32-bit. On a Linux SA-MP server, legacy SampSharp therefore depends entirely on a .NET runtime for 32-bit Linux. A 64-bit runtime cannot be used instead, even on a 64-bit machine.

## How It Used to Work

SampSharp ran on Linux from its early releases:

- **Up to 0.7**, it used [Mono](https://www.mono-project.com/), which was available for 32-bit Linux.
- **From 0.8**, it used .NET Core, and later .NET.

Microsoft never published .NET for 32-bit Linux. Running SampSharp there relied on builds which others compiled from the .NET sources, such as [Servarr/dotnet-linux-x86](https://github.com/Servarr/dotnet-linux-x86) and, for a while, a .NET 6 build which was linked from this documentation.

The setup looked like this:

1. Install the SampSharp plugin, `libSampSharp.so`, and add `plugins libSampSharp.so` to `server.cfg`.
2. Extract a community build of the runtime to the `runtime` folder of the server.
3. Install the 32-bit system libraries which .NET needs, see <xref:legacy-troubleshooting>.

This worked, but it was never something Microsoft tested or serviced: a bug in such a build could only be fixed by whoever compiled it.

## What Changed

**The last build which worked reliably is out of support.** For many users, .NET 6 was the last community build which ran their server. Microsoft [ended support for .NET 6](https://dotnet.microsoft.com/platform/support/policy/dotnet-core) in November 2024, so it no longer receives security updates.

**Newer builds are unreliable.** With community builds of .NET 8, several users saw their server stop while the runtime was initializing: it [used up memory and crashed](https://github.com/ikkentim/SampSharp/issues/438#issuecomment-2436448190), or [was killed](https://github.com/ikkentim/SampSharp/issues/438#issuecomment-2560335042). A user who compiled the runtime themselves [got an out of memory error](https://github.com/ikkentim/SampSharp/issues/438#issuecomment-3784313049). Others reported that it worked for them, but there was no way to tell beforehand, and nothing SampSharp could fix. The whole discussion is in [issue #438](https://github.com/ikkentim/SampSharp/issues/438).

**.NET is removing 32-bit Linux.** The .NET team [removed the linux-x86 code](https://github.com/dotnet/runtime/issues/136997) from the runtime, starting with .NET 12. Its reasons were that the port was not tested and already broken in places, that nobody maintained it, and that Linux distributions are moving away from 32-bit. Community builds of .NET 12 and later can therefore no longer be made from the official sources.

Supporting a platform means testing it, and fixing what breaks. Neither is possible when the runtime underneath is unsupported, out of date or no longer exists.

## What "Not Officially Supported" Means

- The releases of legacy SampSharp still contain the Linux plugin, `libSampSharp.so`.
- The legacy libraries target `net6.0` as well as `net10.0`, so a game mode can still run on a .NET 6 community build.
- Problems which only occur on 32-bit Linux are not fixed.

You can keep running a server this way, at your own risk. The .NET 6 runtime has known security issues which will not be fixed, which matters for a server which accepts connections from the internet.

## What to Do Instead

| Option | Notes |
|---|---|
| Move to SampSharp v1.x on a 64-bit open.mp server | The recommended option. It runs on Linux with a current .NET. See <xref:migration-guide> |
| Run legacy SampSharp on a Windows server | Microsoft publishes the x86 .NET Runtime for Windows. See <xref:legacy-production> |
| Stay on 32-bit Linux with .NET 6 | Unsupported, see above |

See <xref:platform-support> for all supported platforms.
