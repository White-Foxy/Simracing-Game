<div align="center">

<img src="https://polymotion.ch/PolyMotion_Banner.jpg" alt="PolyMotion" width="100%">

# PolyMotion


**Fast-paced low-poly LAN racing for up to 8 players. Zero lag. No internet required.**

<br>

[![Microsoft Store](https://img.shields.io/badge/Microsoft_Store-Free_Download-0078D4?style=for-the-badge&logo=windows11&logoColor=white)](https://apps.microsoft.com/detail/9PJF5S6QT7N5)
[![itch.io](https://img.shields.io/badge/itch.io-Free_Download-FA5C5C?style=for-the-badge&logo=itchdotio&logoColor=white)](https://polymotion.itch.io/polymotion)
[![Website](https://img.shields.io/badge/polymotion.ch-Visit-00D1FF?style=for-the-badge&logo=googlechrome&logoColor=white)](https://polymotion.ch)

<br>

![Version](https://img.shields.io/badge/version-v2.1.0-00D1FF?style=flat-square&labelColor=020818)
![Unity](https://img.shields.io/badge/Unity-2022.3_LTS-FFFFFF?style=flat-square&logo=unity&logoColor=white&labelColor=020818)
![C#](https://img.shields.io/badge/C%23-3200%2B_lines-9B4F96?style=flat-square&logo=csharp&logoColor=white&labelColor=020818)
![Platform](https://img.shields.io/badge/platform-Windows-0078D4?style=flat-square&logo=windows&logoColor=white&labelColor=020818)
![Players](https://img.shields.io/badge/players-up_to_8-FFB300?style=flat-square&labelColor=020818)
![Made in](https://img.shields.io/badge/made_in-Switzerland-FF0000?style=flat-square&labelColor=020818)

**[Website](https://polymotion.ch)** · **[Documentation](https://polymotion.ch/dokumentation.html)** · **[Changelog](https://polymotion.ch/versions.html)** · **[Support us](https://polymotion.ch/donate.html)** · **[Contact](mailto:team@polymotion.ch)**

</div>

---

## About

<img src="https://polymotion.ch/about-game.jpg" alt="PolyMotion gameplay" align="right" width="45%">

PolyMotion is a fast-paced low-poly car racing game. Race solo for the best lap time, or take on your friends in head-to-head LAN battles with up to 8 players, no accounts, no servers, no internet connection required.

We're a team of three Swiss students. PolyMotion started as our graduation project and grew into a fully published game: gameplay, networking and tooling in C#, with every 3D asset and track layout modeled in-house.

Free on the **Microsoft Store** and **itch.io**.

<br clear="right">

---

## Features

| | |
|:--|:--|
| 🕹️ **Play Your Way** | Time trials, local multiplayer races and competitive sprints — built for quick matches or long sessions. |
| ⚡ **Zero Lag** | Real-time LAN multiplayer with seamless performance every single race. |
| 👥 **Up to 8 Players** | Perfect for parties, classrooms or LAN nights with friends. |
| 🎨 **Custom Cars** | Customisable car colours & liveries. |
| 🌍 **Hand-built Tracks** | Low-poly circuits with checkpoints, lap timing and live standings. |
| 🪶 **Lightweight** | Runs comfortably on modest hardware — 500 MB and a DirectX 11 GPU. |

---

## Screenshots

<div align="center">

<img src="https://polymotion.ch/screenshot1.jpg" alt="PolyMotion screenshot" width="49%"> <img src="https://polymotion.ch/screenshot2.jpg" alt="PolyMotion screenshot" width="49%">
<img src="https://polymotion.ch/screenshot3.jpg" alt="PolyMotion screenshot" width="49%"> <img src="https://polymotion.ch/screenshot4.jpg" alt="PolyMotion screenshot" width="49%">

</div>

---

## Download

<div align="center">

[![Get it on Microsoft Store](https://img.shields.io/badge/Microsoft_Store-Windows-0078D4?style=for-the-badge&logo=windows11&logoColor=white)](https://apps.microsoft.com/detail/9PJF5S6QT7N5)
[![Get it on itch.io](https://img.shields.io/badge/itch.io-Windows-FA5C5C?style=for-the-badge&logo=itchdotio&logoColor=white)](https://polymotion.itch.io/polymotion)

</div>

---

## Multiplayer setup

PolyMotion uses a peer-to-peer model built on **Netcode for GameObjects**. One player hosts, everyone else joins.

| Setting | Value |
|---|---|
| Transport | UDP |
| Port | `7778` |
| Topology | Peer-to-peer (one player acts as host) |
| Scope | Local network |
| Players | Up to 8 |

**Requirements for a working session**

- Port `7778` is allowed through the Windows Firewall (the installer requests this; on a manual build, allow it on first launch).
- Client isolation / AP isolation is disabled on the router or access point.
- Since **v2.0.0**, hosts and clients no longer have to sit on the same subnet.

---

## System requirements

| | 💻 Minimum | 🚀 Recommended |
|---|---|---|
| **OS** | Windows 10 (64-bit) | Windows 11 (64-bit) |
| **CPU** | Intel Core i3 / AMD Ryzen 3 | Intel Core i5 / AMD Ryzen 5 |
| **RAM** | 4 GB | 8 GB |
| **GPU** | DirectX 11 compatible | Dedicated GPU, 2 GB VRAM |
| **Storage** | 500 MB | 1 GB |
| **Network** | LAN / Wi-Fi | Gigabit LAN for 8 players |

---

## Current release · v2.1.0

**🆕 What's new**

- Local multiplayer now works across different subnets
- New race track: **City**
- New car controller with improved handling
- Customisable car colours & liveries
- New lobby settings
- Bug fixes and performance improvements

**🛠 Known issues**

- Rendering issues with trees (billboarding)

📜 **[Full version history →](https://polymotion.ch/versions.html)**

---

## Roadmap

| | |
|:--|:--|
| ⛰️ **Rally Update** | A new rally track with its own environment, plus a dedicated rally car. |
| 🌐 **Web Version** | PolyMotion playable in any browser — at school, on the train, anywhere. |

---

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

---

## Tech stack

<div align="center">

![Unity](https://img.shields.io/badge/Unity-020818?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-020818?style=for-the-badge&logo=csharp&logoColor=9B4F96)
![Netcode](https://img.shields.io/badge/Netcode_for_GameObjects-020818?style=for-the-badge&logo=unity&logoColor=00D1FF)
![MSIX](https://img.shields.io/badge/MSIX_·_Partner_Center-020818?style=for-the-badge&logo=windows&logoColor=0078D4)

</div>

---

## Team

<div align="center">

<table>
<tr>
<td align="center" width="33%">
<img src="https://polymotion.ch/team3.jpg" width="140" alt="Elias"><br>
<b>Elias</b><br>
<sub>Developer</sub><br>
<sub>Gameplay · Networking · Publishing · Website</sub><br>
<a href="https://elias-phy-ja.github.io/Elias-Wyss/">🔗 Website</a>
</td>
<td align="center" width="33%">
<img src="https://polymotion.ch/team2.jpg" width="140" alt="John"><br>
<b>John Saxer</b><br>
<sub>Designer</sub><br>
<sub>3D modeling · Track design</sub>
</td>
<td align="center" width="33%">
<img src="https://polymotion.ch/team1.jpg" width="140" alt="Finn"><br>
<b>Finn Decking</b><br>
<sub>Designer</sub><br>
<sub>3D modeling</sub>
</td>
</tr>
</table>

<i>Built entirely by us — three students from Switzerland.</i>

</div>

---

## Contributing

Found a bug or have a wish? Open an [issue](../../issues) or get in touch at **[team@polymotion.ch](mailto:team@polymotion.ch)**. For larger changes, please open an issue first so we can discuss the direction before you spend time on it.

---

## Support the project

If you enjoy PolyMotion, you can support further development here:

<div align="center">

[![Donate](https://img.shields.io/badge/Support_PolyMotion-00D1FF?style=for-the-badge&labelColor=020818)](https://polymotion.ch/donate.html)

</div>

---

## License

© 2026 PolyMotion Development Team. All rights reserved.
See [Legal](https://polymotion.ch/legal.html) for details.

<div align="center">

<sub>Made in Switzerland 🇨🇭</sub>

</div>
