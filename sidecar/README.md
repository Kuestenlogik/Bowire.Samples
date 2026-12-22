# Bowire as a sidecar

[`compose.yaml`](compose.yaml) runs the Harbor **Gate** service (REST / OpenAPI on
`:5152`) with the published Bowire image next to it. Bowire joins Gate's network
namespace (`network_mode: "service:gate"`), so it reaches the service at
`localhost:5152` exactly as Gate sees itself. The setup is described in
[Bowire's sidecar guide](https://github.com/Kuestenlogik/Bowire/blob/main/docs/setup/sidecar.md).

## Run it

From the repository root:

```bash
# 1. Build the Gate image into the local Docker daemon
dotnet publish harbor-demo/src/Kuestenlogik.Bowire.Samples.Gate -c Release \
  -t:PublishContainer -p:ContainerRepository=bowire-samples-gate -p:ContainerImageTag=local

# 2. Start Gate and the Bowire sidecar
docker compose -f sidecar/compose.yaml up
```

Open the workbench at <http://localhost:5080>. The sidebar lists Gate's
`Containers` operations, read from its OpenAPI document. Gate itself answers on
<http://localhost:5152/containers>.

`BOWIRE_VERSION=2.20.1 docker compose -f sidecar/compose.yaml up` pins the Bowire
image; the default is `latest`. Images before 2.20.1 do not start.

## Notes

- A service that shares another's network cannot publish ports, so the workbench
  port `5080` is published on `gate`.
- Gate's `appsettings.json` binds Kestrel to `localhost`; the compose file
  overrides it with `Kestrel__Endpoints__Http__Url=http://+:5152` so the host
  can reach it too. The sidecar alone would not need that.
- The Bowire image runs as the non-root user `app` (uid 1654). The named volume
  `bowire-home` keeps its workspaces and plugins across restarts.
- `docker compose -f sidecar/compose.yaml down -v` removes the containers and the
  volume.
