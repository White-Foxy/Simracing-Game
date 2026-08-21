[README.md](https://github.com/user-attachments/files/31308428/README.md)
<div align="center">

# PolyMotion

**A low-poly LAN multiplayer racing game built in Unity.**

[![Website](https://img.shields.io/badge/website-polymotion.ch-blue)](https://polymotion.ch)
[![Unity](https://img.shields.io/badge/Unity-2022.3%20LTS-black?logo=unity)](https://unity.com)
[![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)](https://polymotion.ch)
[![License](https://img.shields.io/badge/license-TBD-lightgrey)](#license)

[Website](https://polymotion.ch) · [Documentation](https://polymotion.ch/dokumentation.html) · [Changelog](https://polymotion.ch/versions.html) · [Support the project](https://polymotion.ch/donate.html)

</div>

---

## About

PolyMotion is a local-network multiplayer racing game with a hand-crafted low-poly art style. Up to several players connect over the same LAN and race on custom-built tracks, no accounts, no servers, no internet connection required.

The project was built from scratch over roughly four months by a three-person team: gameplay, networking and tooling in C#, with all 3D assets and track layouts modeled in-house.

Available on the **Microsoft Store** and **itch.io**.

## Features

- **LAN multiplayer** — peer-to-peer over UDP, automatic host discovery on the local subnet
- **Low-poly visuals** — custom terrain, billboard-optimized vegetation and stylized shaders tuned for high frame rates
- **Custom tracks** — hand-modeled circuits with checkpoints, lap timing and placement tracking
- **Zero setup** — one player hosts, everyone else joins; no dedicated server needed
- **Lightweight build** — runs comfortably on modest hardware

## Getting started

### Play

Download the latest release from the [Microsoft Store](https://polymotion.ch) or [itch.io](https://polymotion.ch), or grab a build from the [Releases](../../releases) tab.

## Multiplayer setup

PolyMotion uses a peer-to-peer model built on **Netcode for GameObjects**.

| Setting | Value |
|---|---|
| Transport | UDP |
| Port | `7778` |
| Topology | Peer-to-peer (one player acts as host) |
| Scope | Local network only |

**Requirements for a working session**

- All players are on the **same subnet** — a device on a guest network or a different VLAN will not see the host.
- Port `7778` is allowed through the Windows Firewall (the installer requests this; on a manual build, allow it on first launch).
- Client isolation / AP isolation is disabled on the router or access point.

If clients cannot find a host, the subnet is almost always the cause. Compare the first three octets of each machine's IPv4 address.

## Project structure

```
Assets/
├── Scenes/          # Menu, lobby and track scenes
├── Scripts/
│   ├── Networking/  # Host discovery, connection handling, state sync
│   ├── Vehicle/     # Driving physics, input, camera
│   ├── Race/        # Checkpoints, lap timing, standings
│   └── UI/          # Menus, lobby, HUD
├── Models/          # Low-poly vehicles, props and track meshes
├── Materials/       # Shaders and material variants
└── Prefabs/
```

## Tech stack

**Unity** · **C#** (~3,200 lines) · **Netcode for GameObjects** · **MSIX** packaging via Microsoft Partner Center

## Team

| | |
|---|---|
| **Elias** | Gameplay, networking, tooling, publishing, website |
| **John Saxer** | 3D modeling, track design |
| **Finn Decking** | 3D modeling |

## Contributing

Issues and pull requests are welcome. For larger changes, please open an issue first so we can discuss the direction before you spend time on it.


## Links

- Website & documentation: [polymotion.ch](https://polymotion.ch/dokumentation.html)
- Changelog: [polymotion.ch/changelog](https://polymotion.ch/versions.html)
- Support development: [Ko-fi](https://polymotion.ch/donate.html/)
