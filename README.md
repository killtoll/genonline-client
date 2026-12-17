# KT | Game fixes

Eight changes for the Generals Online client. Each title opens a short example you can try. The diff beside it shows just that fix.

[Bug reports and fixes](KT/BUGS-AND-ISSUES.md) · [Test results](KT/TESTING.md) · [Separate Ultra HD client](https://github.com/killtoll/genonline-client/tree/kt/client-64bit-120hz-8k)

| Report | What went wrong | What changes | Code |
| --- | --- | --- | --- |
| 47 | [Detecting a cloaked unit during EMP](KT/BUGS-AND-ISSUES.md#case-1) | A working scanner can reveal a disabled target. | [Diff](https://github.com/killtoll/genonline-client/commit/eb03ece7ed37aea8fca31baafd6c106e263f5d05) |
| 1994 | [Cloaked vehicles with no driver](KT/BUGS-AND-ISSUES.md#case-2) | An abandoned vehicle becomes visible within normal sight range. | [Diff](https://github.com/killtoll/genonline-client/commit/420bd4b7680692b2b806969e1874dcc516906052) |
| 461 | [Shared sight after a vehicle changes hands](KT/BUGS-AND-ISSUES.md#case-3) | USA Intelligence releases its view when the effect expires. | [Diff](https://github.com/killtoll/genonline-client/commit/5dadfa2b22014f4020a00220873b07c6d3c67372) |
| 2446 | [A Ranger boarding an empty vehicle](KT/BUGS-AND-ISSUES.md#case-4) | The first eligible soldier takes control instead of riding as a passenger. | [Diff](https://github.com/killtoll/genonline-client/commit/fff82f5a45281fc03895e1c4d880de1d6156f15a) |
| 3622 | [Texture position after a reset](KT/BUGS-AND-ISSUES.md#case-5) | A stationary texture returns to the offset set by the artist. | [Diff](https://github.com/killtoll/genonline-client/commit/b4e4534c96fdbfcc042ecd8293cb25ab5c93b7df) |
| 3626 | [Playing an animation backwards](KT/BUGS-AND-ISSUES.md#case-6) | A reverse animation loops to its last frame without skipping. | [Diff](https://github.com/killtoll/genonline-client/commit/976a30800c8408bea3db7cc61f8bec36d715a5e0) |
| 13 | [Guard with a pilot in the group](KT/BUGS-AND-ISSUES.md#case-7) | A Humvee can guard while the pilot keeps moving. | [Diff](https://github.com/killtoll/genonline-client/commit/c7c9bf806986905de8a617d20166e7a0a0aa7760) |
| Quick Match | [Quick Match stuck after pressing OK](KT/BUGS-AND-ISSUES.md#case-8) | A late key gets another chance to arrive. A failed start returns control to the player. | [Diff](https://github.com/killtoll/genonline-client/commit/0260e9436b145102730a381114ed77bd5064c054) |

## What has been checked

Quick Match went from **7 to 12 successful starts in 12 local rounds** with the same five interruptions. One group boarding test is still open. The [test notes](KT/TESTING.md) cover both results and the limits of the other checks.

All ten changed C++ files compiled individually with the eight fixes in place. The gameplay checks were run in smaller groups. A full build and playthrough with all eight still need testing.

## About this branch

Maintained by [killtoll](https://github.com/killtoll). This is a modified build of the [Generals Online source at 2026.12.5 RC2](https://github.com/killtoll/genonline-client/tree/21d106202e349137c1db3522160d7499300471ac). The numbers in the table identify the original bug reports. Quick Match came from a separate player report.

[Original project notes](https://github.com/killtoll/genonline-client/blob/21d106202e349137c1db3522160d7499300471ac/README.md) · [License and additional terms](LICENSE.md)
