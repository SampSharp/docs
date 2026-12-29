---
title: Troubleshooting and FAQ
uid: troubleshooting
description: "Solutions when the component, a Pawn script or the .NET runtime fails to load."
---

# Troubleshooting and FAQ

## The SampSharp component fails to load

While starting, the server logs one of these errors after `Loading component SampSharp.dll` or `Loading component SampSharp.so`:

```text
Failed to load component: %1 is not a valid Win32 application.
```

```text
Failed to load component: <path>: wrong ELF class: ELFCLASS64.
```

The server and the component are built for different architectures. This usually means you are running a 32-bit (x86) open.mp server with the 64-bit SampSharp component. The builds on the official open.mp releases page are 32-bit.

Use the x64 build from the [SampSharp open.mp x64 releases page](https://github.com/SampSharp/openmultiplayer-x64-builds/releases) instead, or use the server which comes with your project (see <xref:quick-start>). To stay on a 32-bit server on Windows, use the 32-bit component instead, see <xref:download>.

## A Pawn script such as gungame is loaded

If the server log shows a Pawn script such as `gungame` being loaded, your server's `config.json` still starts it, and it runs alongside your gamemode. Empty the script lists in the `pawn` section:

```json
"pawn": {
    "legacy_plugins": [],
    "main_scripts": [],
    "side_scripts": []
}
```

Keep any entries in `legacy_plugins` which you need.

## The .NET runtime fails to load

The component logs `Failed to initialize the .NET host framework resolver` or `Failed to initialize the .NET runtime` when it can't start .NET. Check that:

- The .NET runtime of the same architecture as the server (normally 64-bit) is installed on the machine which runs the server, in the version your gamemode targets.
- `sampsharp.directory` in `config.json` points to the folder with your gamemode, and `sampsharp.assembly` is the name of your gamemode assembly without `.dll`. The defaults are `gamemode` and `GameMode`.
- That folder contains the `.runtimeconfig.json` file of your gamemode. Copy the complete output of `dotnet publish`.

## Version mismatch

See <xref:version-mismatch> if the server reports a SampSharp version mismatch or says that open.mp is too old.

## Getting help

Ask on [Discord](https://discord.gg/gwcHpqp), or [report a bug on GitHub](https://github.com/ikkentim/SampSharp/issues). Include your server log and the versions of the component and the `SampSharp.Sdk` package.
