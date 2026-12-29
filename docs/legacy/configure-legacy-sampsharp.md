---
title: Configuring and Debugging Legacy SampSharp
uid: legacy-configure-legacy-sampsharp
---

# Configuring and Debugging Legacy SampSharp

This guide sets up a SA-MP server with legacy SampSharp (v0.x) and runs your game mode on it from Visual Studio.

> [!NOTE]
> Legacy SampSharp officially supports Windows only, see <xref:linux-x86>. These instructions use .NET 10, which needs SampSharp 0.12 or newer. Your game mode can target `net10.0` or `net6.0`.

## Prerequisites

- [Visual Studio](https://visualstudio.microsoft.com/downloads/) 2022 or newer. The Community edition is free.
- The [SA-MP Windows server](https://sa-mp.mp/downloads/), extracted anywhere.

## Set Up the Server

1. Download `SampSharp-{version}.zip` from the [SampSharp releases page](https://github.com/ikkentim/SampSharp/releases/latest) and extract it to your server folder.
2. Download the **x86 binaries** of the .NET Runtime from the [.NET 10 download page](https://dotnet.microsoft.com/download/dotnet/10.0) and extract them to a new folder named `runtime` in your server folder.

   ![x86 of .NET Runtime](images/download-dotnet-windows.png)

3. Edit `server.cfg` in your server folder:
   - Add the line `plugins SampSharp`.
   - Change the line which starts with `gamemode0` to `gamemode0 empty 1`.
   - Remove the line which starts with `filterscripts`.
   - Set a secure `rcon_password`.

   The result looks like this:

   ```text
   echo Executing Server Config...
   lanmode 0
   rcon_password SuperSecretPassword
   maxplayers 50
   port 7777
   hostname SA-MP 0.3 Server
   gamemode0 empty 1
   announce 0
   chatlogging 0
   weburl www.sa-mp.com
   onfoot_rate 40
   incar_rate 40
   weapon_rate 40
   stream_distance 300.0
   stream_rate 1000
   maxnpc 0
   logtimeformat [%H:%M:%S]
   language English
   plugins SampSharp
   ```

## Set Up Visual Studio

1. Create a project. In the **Create a new project** dialog, search for the **SampSharp Game Mode** template.

   ![Find SampSharp in the 'Create a new project' dialog](images/devenv-new-project.png)

2. Right-click the project in the **Solution Explorer** and select **Properties**.
3. Under **Build** > **Output**, set **Base output path** to a new folder named `gamemode` in your server folder.
4. Under **Debug** > **General**, select **Open debug launch profiles UI** and create an **Executable** profile:
   - **Executable**: `samp-server.exe` in your server folder
   - **Working directory**: your server folder

   You can remove the default project profile.

   ![Creating a launch profile](images/devenv-launch-profiles.png)

5. Select **Start Debugging**. The SA-MP server starts with your game mode, and the debugger is attached.

   ![Start Debugging your project](images/devenv-start-debugging.png)

To run your game mode outside Visual Studio, see <xref:legacy-production>.
