# Operation Lake Monster • Rehearsal 01

Use a trusted private network. Everyone on it can see the board. The command key travels over plain HTTP. Use a disposable key, keep ports off the internet and leave names and coordinates out. No domain or internet connection is needed during play.

## Stage before leaving home

On a laptop or 64-bit Pi with Docker Compose, while online, from this branch's Mission directory run

```sh
export HQ_KEY=$(openssl rand -hex 16)
printf '%s\n' "$HQ_KEY"
docker compose up -d --build
```

Keep that terminal open. After staging, use `docker compose up -d --no-build --pull never` with HQ_KEY set for an offline start. Use `docker compose stop` to stop. SQLite lives in the history volume. Run one server instance. Keep mission.yaml unchanged during play. It uses JSON syntax valid in YAML and the loader accepts only that subset.

## Three screens

Substitute the host's LAN IP for HOST. Allow local TCP 8080 on the trusted network. Devices must be able to reach the host over Wi-Fi.

- Command opens http://HOST:8080/?hq and enters the printed key.
- Parents open http://HOST:8080/ for the read-only board.
- Projector opens http://HOST:8080/?screen in full screen.

Disconnect internet while keeping Wi-Fi active. Confirm stop 1 once by radio. Check all screens show C and 5 Honks within a few seconds. Stop 3 opens deliveries. Select Parent sponsors before an order to waive the charge. Record fulfilled orders once. The paper wallet stays with the walking adult. Essentials are always free.

After stop 5 return to HQ for [MCGUFFIN]. Confirm recovery. Reset only after the rehearsal because it clears the log. Use the printed dispatch sheet if disconnected. The diagram tracks reported stops only. Keep an adult with the group.

## Scope

Static client polls every 1.5 seconds. No GPS, geographic map, radio integration or public hosting. The automated test assumes a fresh isolated Docker volume and resets its game. Never run it against an active mission.
