---
title: Platform & Version Support
uid: platform-support
description: "Supported platforms and architectures, and the differences between v1.x and v0.x."
---

# Platform & Version Support

SampSharp comes in two versions, each designed for different server platforms and with different capabilities:

- **SampSharp v1.x (for open.mp)** — A modern rewrite built from the ground up for the open.mp server. It embraces current .NET technologies, runs on 64-bit servers (and on 32-bit servers on Windows), and is built around a powerful ECS (Entity Component System) framework. The traditional gamemode framework of v0.x is not part of v1.x.

- **SampSharp v0.x (Legacy)** — The original implementation targeting SA-MP servers. While it continues to receive maintenance and bug fixes, it is no longer the primary development focus and has inherent architectural limitations.

## Why SampSharp v1.x?

SampSharp v1.x was created to overcome fundamental limitations in the legacy codebase and to take advantage of modern server technology:

### Key Limitations of Legacy (v0.x)

> [!IMPORTANT]
> The legacy version is tied to the 32-bit architecture, which creates several constraints:
> 
> - **32-bit only**: it does not run on 64-bit servers
> - **No supported .NET on 32-bit Linux**: only unsupported community builds are available, see [32-bit Linux](#32-bit-linux)

### Advantages of v1.x

> [!TIP]
> SampSharp v1.x delivers:
> 
> - **open.mp integration**: Built from the ground up to leverage open.mp's component extensibility platform, providing seamless integration with native open.mp features and future updates
> - **Modern .NET support**: New .NET releases on Windows and Linux
> - **Cleaner architecture**: Built with modern C# and design patterns for easier maintenance and feature development

## Support Matrix

### Servers

| Server | Operating system | v1.x | v0.x (Legacy) |
|--------|------------------|------|---------------|
| open.mp, 64-bit (x86_64) | Windows | ✓ Full | ✗ Unsupported |
| open.mp, 64-bit (x86_64) | Linux | ✓ Full | ✗ Unsupported |
| open.mp, 32-bit (x86) | Windows | ◐ Partial ([details](#32-bit-windows)) | ◐ Partial |
| open.mp, 32-bit (x86) | Linux | ✗ Unsupported ([why](#32-bit-linux)) | ✗ Unsupported ([details](#32-bit-linux)) |
| SA-MP | Windows | ✗ Unsupported | ✓ Full |
| SA-MP | Linux | ✗ Unsupported | ✗ Unsupported ([details](#32-bit-linux)) |

### .NET and Frameworks

| Feature | v1.x | v0.x (Legacy) |
|---------|------|---------------|
| Latest .NET on Windows | ✓ Yes | ✓ Yes |
| Latest .NET on Linux | ✓ Yes | ✗ No ([why](#32-bit-linux)) |
| ECS framework | ✓ Yes | ✓ Yes |
| Gamemode framework | ✗ Not planned | ✓ Yes |

- **✓ Full** — Supported and tested
- **◐ Partial** — Works, with limitations
- **✗ Unsupported** — Not available in this version

## 32-bit Windows

SampSharp v1.x runs on the 32-bit (x86) open.mp server on Windows. 64-bit is the default and the recommended platform. On 32-bit, the C# debugger of Visual Studio Code cannot debug your gamemode; Visual Studio can. See <xref:development-server#using-the-32-bit-server>.

## 32-bit Linux

SampSharp does not support 32-bit (x86) Linux, because there is no dependable .NET runtime for it. SampSharp v1.x never did, and SampSharp v0.x no longer officially does starting with 0.12. On Linux, use SampSharp v1.x on a 64-bit (x86_64) server.

<xref:linux-x86> explains why, how this used to work and what your options are.

## Migration from Legacy

If you're currently using SampSharp v0.x and considering upgrading to v1.x, see the <xref:migration-guide> for detailed instructions on how to port your gamemode to the new architecture.

## Getting Started

Ready to start with SampSharp v1.x?

- <xref:quick-start>
- <xref:ecs-overview>

For legacy support and documentation, see the <xref:legacy-docs> section.
