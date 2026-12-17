# Test results

[All changes](../README.md) · [What changed and how to check it](BUGS-AND-ISSUES.md)

These checks were run on 17 December 2026. Each section names the build used. The eight individual diffs also apply together to [2026.12.5 RC2](https://github.com/killtoll/genonline-client/tree/21d106202e349137c1db3522160d7499300471ac) and reproduce the same 15 source files as the combined patch set.

## Checks on the published source

The [combined source](https://github.com/killtoll/genonline-client/commit/e4338dfe29d5d9f6e5205709e4036f4e92ae1188) matched the files published on GitHub. All ten changed C++ files compiled individually with MSVC 14.44 using the Zero Hour Win32 Release flags and local dependency headers. The compiler reported warnings about signed comparisons, type declarations and arithmetic with enum values. This check stopped at object files. Linking the full game and playing a match with all eight fixes are still open.

The Quick Match and Guard test programs were rebuilt from that source, with RC2 as the comparison build. All 37 Quick Match checks and 184 Guard checks passed. The original Guard case still reproduced in both selection orders.

The mapper tests ran again using the original test executables after their hashes were checked. Both games passed 20 of 20. The archived stealth and paired Quick Match results below were checked again against their recorded data.

## Stealth, sight and vehicle capture

A local x64 build based on RC2 ran scripted encounters with and without the changes. Each check below is an assertion, so one encounter can account for several checks.

| Checks | Passed |
| --- | ---: |
| [EMP and detection](checks/stealth/EMP-checks.json) | 61 / 61 |
| [Crew and sight](checks/stealth/Crew-checks.json) | 64 / 64 |
| [Boarding](checks/stealth/Board-checks.json) | 57 / 58 |
| [Additional cases](checks/stealth/Additional-checks.json) | 77 / 77 |
| [Total](checks/stealth/Summary.json) | **259 / 260** |

The failed check expected five Rangers to fill two passenger seats by frame 840 on a slope. The first Ranger took control once. Neither seat had filled at the deadline. Another soldier arrived later in a longer run.

The test build used the newer simulation and save formats. Compatibility with older saves, retail replays and online matches remains unverified.

## Texture mapping

Tests used the shared mapper in GeneralsGameCode at `80701c6e0`. Both games gave the same results in Win32 Release.

| Changes | Generals | Zero Hour |
| --- | ---: | ---: |
| [Original](checks/textures/before.txt) | 13 / 20 | 13 / 20 |
| [Starting offset only](checks/textures/3622.txt) | 16 / 20 | 16 / 20 |
| [Reverse playback only](checks/textures/3626.txt) | 17 / 20 | 17 / 20 |
| [Both](checks/textures/both.txt) | 20 / 20 | 20 / 20 |

All 800 executions across 20 shuffled repetitions per game passed with both changes. The tests compare coordinates and timing. Visual checks in a running game are still needed.

To repeat the [mapper tests](checks/textures/mapper_test.cpp), configure a test build with `CMAKE_PROJECT_genzh_INCLUDE` set to the absolute path of [mapper-tests.cmake](checks/textures/mapper-tests.cmake). Build `g_googletest` and `z_googletest` in Release. Run [Run-MapperTests.ps1](checks/textures/Run-MapperTests.ps1) with `-BuildDir`, `-LogDir` and `-Stage both`.

## Guard

The 2026.12.5 RC1 [original](checks/guard/baseline-results.txt) lost Guard in either selection order. The [patched checks](checks/guard/fixed-results.txt) passed all 184 assertions. Two headless engine runs checked the command bar, cursor and orders with real units. [First run](checks/guard/engine-results.txt) · [Repeat](checks/guard/engine-repeat.txt)

## Quick Match

Two Windows processes ran the RC1 client functions over a local GameNetworkingSockets connection. The same player stayed connected across a series of rounds. The test interrupted the link after the public keys had been acknowledged and let only one side notice the disconnect. The waiting role alternated on rounds 2, 5, 7, 10 and 12.

| Result | Original | Patched |
| --- | ---: | ---: |
| Normal starts | 7 / 7 | 7 / 7 |
| Starts after interruption | 0 / 5 | 5 / 5 |
| Stuck after OK | 5 | 0 |

A start required one game request per player, matching identities and seed, and both synchronization stages on both peers. A missed repeat recovered after 1,006 ms. With every announcement withheld, the waiting client stopped after five seconds and accepted a new search. Tests also covered cancellation, requeue, duplicate starts, old callbacks and mixed client versions.

The two series plus 12 controls made 36 paired rounds. No EOS module appeared in 1,999 module snapshots. Matchmaking responses, accounts, menus, map loading and the engine behind the start calls were simulated. The test did not enter a live queue, run anti-cheat or play a match. It shows one way the failure can happen. The interruption schedule says nothing about how often real players hit it.

[Paired results](checks/quickmatch/loopback.json) · [37 separate regression checks](checks/quickmatch/regression.txt)
