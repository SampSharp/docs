---
title: Deployment
uid: deployment
description: "Run your gamemode on a server or in a Docker image."
---

# Deployment

The [development server](xref:development-server) is meant for your own machine. To run your gamemode for players, install it on a server, or build a Docker image.

## On a Server

1. Install an open.mp server, the SampSharp component and the .NET runtime, as described on the [download page](xref:download).
2. Publish your gamemode:

   ```powershell
   dotnet publish -c Release -o publish
   ```

3. Copy the contents of `publish` to the server's `gamemode` folder.
4. In the server's `config.json`, set `sampsharp.assembly` to the name of your project.

`appsettings.json` files are only part of the output when your project file says so, see <xref:configuration#environments>.

## With Docker

The image `ghcr.io/ikkentim/sampsharp` contains the x64 open.mp server with its components and the SampSharp component, for `linux/amd64`. It contains no .NET runtime: your image adds the version your gamemode targets.

> [!NOTE]
> Images are published together with SampSharp releases, starting with the release after `1.0.0-prerelease2`.

Put this `Dockerfile` next to your project, and replace `<version>` with the version of your `SampSharp.Sdk` package:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish MyFirstGameMode.csproj -c Release -o /publish

FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/runtime:10.0 AS dotnet

FROM --platform=linux/amd64 ghcr.io/ikkentim/sampsharp:<version>
COPY --from=dotnet /usr/share/dotnet /usr/share/dotnet
COPY --from=build /publish gamemode
COPY config.json .
```

Add a `config.json` which names your assembly:

```json
{
    "name": "My server",
    "sampsharp": {
        "assembly": "MyFirstGameMode"
    }
}
```

Add a `.dockerignore` file with these lines:

```text
**/bin/
**/obj/
```

Then build and run the image:

```powershell
docker build -t my-server .
```

```powershell
docker run -it -p 7777:7777/udp my-server
```

### Layout of the Image

The server runs in `/server`:

| Path | Contents |
|---|---|
| `/server/gamemode/` | Your published gamemode |
| `/server/config.json` | open.mp configuration |
| `/server/components/` | open.mp components and `SampSharp.so` |
| `/server/scriptfiles/` | Data written by your gamemode |

The entry point is `./omp-server`, so the arguments of `docker run` are passed to the server.

### Components, Data and Bans

Add a component by copying its Linux x64 `.so` file into the image:

```dockerfile
COPY MyComponent.so components/
```

A container loses its files when you remove it. Mount a volume on `/server/scriptfiles` to keep the data your gamemode writes there:

```powershell
docker run -it -p 7777:7777/udp -v my-server-data:/server/scriptfiles my-server
```

open.mp writes `bans.json` to `/server`, outside that volume. To keep your bans, create the file on the host first and mount it:

```powershell
docker run -it -p 7777:7777/udp -v "${PWD}/bans.json:/server/bans.json" my-server
```

### Running as an Unprivileged User

The image runs as `root` by default. To run as the unprivileged `app` user, add `USER $APP_UID` as the last step of your `Dockerfile`, and use `COPY --chown=$APP_UID:$APP_UID` for files the server has to write to.

### Tags

| Tag | Contents |
|---|---|
| `<version>` | A SampSharp release, with the newest open.mp it was built with |
| `<version>-openmp<openmp version>` | A SampSharp release with a specific open.mp version |
| `<major>.<minor>`, `latest` | The newest stable release (not published for prereleases) |
