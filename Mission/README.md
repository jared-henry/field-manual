# ADMIN-01 • Operation Lake Monster
## From a blank card to the first radio check-in

**Tonight's finish line** — press **Confirm radio stop 1** on your iPhone. A second browser should show C, 5 Honks and Monster menu. Repeat the connection test without internet.

🔵 II Technician · 🌐 Local networking · 💻 Terminal · 📱 Browser  
🧰 Pi 5 with cooler and suitable USB-C supply, spare microSD (32 GB or larger suggested), reader, Ethernet cable, home Wi-Fi router, Mac and phone.

Use a private home network for this rehearsal. Plug the Pi into a **LAN** port. A switch works if it connects back to that router. The router supplies addresses and Wi-Fi. The Pi serves the app. A switch alone won't give phones Wi-Fi. Leave solar, custom power wiring, public DNS and port forwarding out of this build.

**Privacy** — Anyone who can reach port 8080 can read mission progress. Command checks a shared key on each change. HTTP sends it in clear text. Keep this on a trusted isolated network, use a disposable key and keep names, locations and secrets out of the game. Never post the key or a screenshot containing it. GitHub Pages cannot run this server.

## 1 • Prepare the card on your Mac

Already have a bootable 64-bit Raspberry Pi OS installation with SSH? Skip to step 2 using its existing username and hostname. Back up any data before changing an existing Pi.

1. Install [Raspberry Pi Imager](https://www.raspberrypi.com/software/). Insert the spare card. Disconnect other removable drives to avoid selecting the wrong one.
2. Select Raspberry Pi 5, then Raspberry Pi OS Lite (64-bit) under the other Raspberry Pi OS variants. Select the card by capacity. **Writing erases that card.**
3. In OS customization set hostname **circus-hq** (omit .local), username **ringmaster**, a unique login password and the correct keyboard and time zone (America/Chicago). These are example names used below.
4. Leave wireless credentials blank for Ethernet. If using Wi-Fi instead, configure your private network name, password and country. Avoid guest Wi-Fi.
5. Under Remote Access enable SSH. Choose public-key authentication if you have a working Mac SSH key. Import only its public half. Otherwise use password authentication on your trusted home LAN. No cloud account is needed.
6. Write, verify and eject. With power disconnected, insert the card and connect Ethernet. Connect power last. Allow several minutes for first boot. Lite has no desktop.

## 2 • Connect from Mac Terminal

```sh
ssh ringmaster@circus-hq.local
```

If the name fails, look in the router's connected devices for circus-hq. Substitute the Pi's address, for example `ssh ringmaster@192.168.1.42`. Confirm the device before accepting its first host key. For a fingerprint check, run `ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub` on a directly connected Pi console. Password entry shows no characters.

**From here, run shell commands on the Pi over SSH.** Run one block at a time. Stop on errors.

```sh
hostname
hostname -I
dpkg --print-architecture
cat /etc/os-release
```

Expect **arm64** and a Debian-based OS. If you see armhf, use a spare card with the 64-bit image. Record the router-assigned LAN IPv4 address. Ignore Docker bridge addresses. A DHCP reservation on the router can keep this address stable.

```sh
sudo apt update
sudo apt full-upgrade
sudo apt install -y git curl ca-certificates openssl
sudo reboot
```

The SSH connection will close. After boot, repeat the SSH command from the Mac.

## 3 • Install Docker on the Pi while online

For a fresh 64-bit Pi OS install. If `sudo docker compose version` already works, skip installation. On a previously configured host check [Docker's Debian prerequisites](https://docs.docker.com/engine/install/debian/) for conflicting packages before changing anything.

```sh
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/debian/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc
sudo tee /etc/apt/sources.list.d/docker.sources >/dev/null <<EOF
Types: deb
URIs: https://download.docker.com/linux/debian
Suites: $(. /etc/os-release && echo "$VERSION_CODENAME")
Components: stable
Architectures: $(dpkg --print-architecture)
Signed-By: /etc/apt/keyrings/docker.asc
EOF
sudo apt update
sudo apt install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
sudo systemctl enable --now docker
sudo docker compose version
sudo docker run --rm hello-world
```

Look for a Compose version and **Hello from Docker!**. Keep using sudo for Docker commands.

## 4 • Build Mission Control once

```sh
cd ~
git clone --branch mission-control/rehearsal --single-branch https://github.com/jared-henry/field-manual.git
cd ~/field-manual/Mission
```

If already cloned, check `git branch --show-current` in the repository. Confirm mission-control/rehearsal before continuing. Run all remaining Compose commands from **~/field-manual/Mission**.

```sh
umask 077
if [ ! -e .env ]; then
  openssl rand -hex 12 | sed 's/^/HQ_KEY=/' > .env
fi
chmod 600 .env
git check-ignore .env
sudo docker compose up -d --build
sudo docker compose ps
```

The first build downloads images and packages. Expect hq to show Up and port 8080. The local .env file keeps the key across restarts. Never commit it. The image and SQLite volume stay on this Pi.

```sh
curl -fsS http://127.0.0.1:8080/state
echo
ip -4 -brief address show scope global
```

Expect JSON with the mission title and a balance of 0 on a fresh game. Pick the Ethernet or Wi-Fi address matching your router's device list. Drop the /24 or similar suffix. For the key, run this privately and copy only the characters after the equals sign.

```sh
cat .env
```

## 5 • Connect the phones

**iPhone** — Settings → Wi-Fi → select the router's private network. Check for the checkmark. Tap the info button beside it to inspect the IP address and router. Open Safari and type the full HTTP address in the address bar. If prompted for local network access by your browser, allow it for this connection.

**Android** — Settings → Network & internet → Internet (on some phones, Connections → Wi-Fi). Join the same private network. Open Chrome and enter the full HTTP address. If the field router has no internet, choose to stay connected when offered.

Replace **192.168.1.42** in every example with the **Pi's** address. Using localhost on a phone points back to the phone.

| Device | Example URL | What to do |
| --- | --- | --- |
| Parent phone | http://192.168.1.42:8080/ | Watch progress. No key needed. |
| Your iPhone | http://192.168.1.42:8080/?hq | Type the disposable HQ key. The first action checks it. |
| Mac or projector browser | http://192.168.1.42:8080/?screen | Open full screen. No key needed. |

Bookmark the URLs without credentials. Reloading Command clears its key field. The browser polls every 1.5 seconds while active. Bring sleeping screens back to the foreground.

## 6 • Rehearse with two screens

1. Open the projector view on the Mac and Command on the phone. From a fresh game, radio “HQ, field team reporting stop one.” Tap **Confirm radio stop 1** once.
2. Check both screens for **C**, **5 Honks**, and **Monster menu**. If the phone loses its connection, inspect the log before retrying.
3. Confirm stops 2 and 3. Expect **CLO** and 15 Honks. Record one disguise delivery for 7. Expect 8 remaining. Tick **Parent sponsors** for one free order. Confirm the balance stays 8.
4. Confirm stops 4 and 5. Expect **CLOWN** and 18 remaining. Back at HQ, confirm recovery of [MCGUFFIN]. Reset only when ready to erase this rehearsal.
5. Run `sudo docker compose restart hq`. After startup reload both screens. The same game should return. Never run `docker compose down -v` on a game you want to keep.
6. For an offline test use a dedicated router with its WAN unplugged. Leave LAN and Wi-Fi active. On the test phone enable airplane mode, then turn Wi-Fi back on and rejoin. Recheck the Pi address if routers changed. Load a fresh page and verify an update. Restore normal phone service afterward. Avoid interrupting household internet.

## 7 • Pack down and restart

For a portable setup leave the container running when shutting down the Pi with `sudo poweroff`. Wait for shutdown before disconnecting power. Docker's restart policy should bring HQ back at boot. If you stopped it manually, reconnect by SSH and run this offline.

```sh
cd ~/field-manual/Mission
sudo docker compose up -d --no-build --pull never
sudo docker compose ps
```

## Troubleshooting by symptom

| Symptom | Check |
| --- | --- |
| SSH times out | Check power, Ethernet link, router leases and the Imager SSH setting. Try the numeric IP. |
| Pi curl fails | Run `sudo docker compose logs --tail=60 hq` and `sudo docker compose ps -a`. Check .env and the build result. |
| Pi curl works, phone times out | Open the same LAN URL on the Mac. Check the selected Wi-Fi, guest/client isolation, VPN routing and local firewall. Keep port 8080 LAN-only. |
| Browser reports TLS error | Enter http:// explicitly. The rehearsal has no HTTPS endpoint. |
| Board opens with no buttons | Use /?hq exactly. / and /?screen are spectator views. |
| Check HQ key | Re-enter the value from .env without HQ_KEY=. If rotated, recreate hq with `sudo docker compose up -d --force-recreate --no-build --pull never`. |
| Another update arrived | A second device changed the game. Verify the dispatch log before acting. |
| HQ disconnected | Treat displayed progress as stale. Use the paper dispatch sheet until reconnected. |

Keep an adult with the field team. The walking adult holds the physical wallet. Essentials are always free. The route shows reported stops only.

## Scope

Static client polls every 1.5 seconds. No GPS, geographic map, radio integration or public hosting. The automated test assumes a fresh isolated Docker volume and resets its game. Never run it against an active mission.

## Reference manuals

[Raspberry Pi imaging and first boot](https://www.raspberrypi.com/documentation/computers/getting-started.html) · [Docker Engine on Debian](https://docs.docker.com/engine/install/debian/) · [Apple Wi-Fi](https://support.apple.com/en-us/111107) · [Android Wi-Fi](https://support.google.com/android/answer/12759978)
