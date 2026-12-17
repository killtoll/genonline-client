# KT Ultra HD

**64-bit Windows · 120 Hz simulation · up to 8K scene rendering**

This is a separate build for skirmishes and private LAN games. It runs the game simulation at 120 updates per second and lets you draw the world at a higher resolution than the screen. The menus and buttons stay at your usual size.

[Download the full preview and source](https://github.com/killtoll/genonline-client/archive/refs/heads/kt/client-64bit-120hz-8k.zip) · [Test results](KT/Ultra/Ultra-results.json) · [Build notes](KT/Ultra/BUILD.md)

## Getting started

You’ll need your own installed copy of Zero Hour, 64-bit Windows, a Direct3D 11 graphics card and Python 3 with the Windows `py` launcher. Use the full download above. The smaller ZIP files inside it are just parts of the setup.

1. Extract the download to a short, writable path such as `C:\KT`. Keep it separate from your game folder.
2. Open `KT\Ultra` and run **Prepare.cmd**. It checks the archives, builds the data pack from the included source and verifies nine client files. This runs locally. A folder named **Ready** holds the result.
3. Close any other running copy of the game. Open **Ready** and run **KT Launcher Ultra HD.exe**.
4. Start with **4K** and **Contact shadows**. Try **Defcon 6** for a quick skirmish. Use **Compare** to move between screenshots of the same scene.

If the launcher greys out a size, choose a smaller one. **Native** uses the screen resolution with 2× anti-aliasing. For private LAN play, everyone needs this same build and their own game installation. Public matchmaking is unsupported.

## What changed

The 64-bit build gives the game more room for large maps. The timing changes let it run more simulation steps per second. The graphics changes add surface detail to terrain and buildings, soften shadow edges and help smoke blend into the ground. The renderer uses the game’s original models and textures.

On a 2560 × 1440 desktop the 8K option draws a 7680 × 4320 scene and scales it down. The interface stays at 2560 × 1440. The launcher also includes the larger **Harbor Compact** map by KT.

## What was tested

| Run | Result |
| --- | --- |
| Defcon 6 at 8K internal resolution | 120 fps and 120.07 simulation updates per second over 14.28 seconds |
| Two 5K runs of about a minute each | 114.68 and 119.70 fps |
| Two LAN clients on the same PC at 4K | Both reached tick 2,790 and closed cleanly |
| Harbor Compact at 5K | The map loaded and the game reduced effects as the load increased |

The solo tests ran in muted, hidden windows. Large battles, a physical 8K display and LAN play across different PCs still need testing. The numbers describe those runs. Your hardware and the size of the battle will affect performance.

[How the package was prepared](KT/Ultra/BUILD.md) · [Checksums](KT/Ultra/SHA256SUMS) · [Launcher source](KT/Ultra/KTLauncherUltra.cs)

This is a modified preview by [killtoll](https://github.com/killtoll) based on [Generals Online 2026.12.5 RC2](https://github.com/killtoll/genonline-client/tree/21d106202e349137c1db3522160d7499300471ac). The [game fixes](https://github.com/killtoll/genonline-client/tree/kt/all-fixes) are on a separate branch. [License and additional terms](LICENSE.md) · [Original project notes](https://github.com/killtoll/genonline-client/blob/21d106202e349137c1db3522160d7499300471ac/README.md)
