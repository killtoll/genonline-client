# KT Ultra HD build notes

[Setup and measurements](../../README.md) · [Recorded run data](Ultra-results.json) · [Distribution hashes](Builds.json)

## Source

The source tree already contains the x64, timing, high resolution and Ultra changes. The starting point is [2026.12.5 RC2](https://github.com/killtoll/genonline-client/tree/21d106202e349137c1db3522160d7499300471ac). All 34 changed engine and renderer files match the build folder after line ending normalization. The seven graphics hashes in the run data use Windows line endings.

The local preview used Visual Studio 18 Build Tools with MSVC 14.44, the x64 toolchain, CMake with Ninja Multi-Config, Release and the `x64-windows-static-md` vcpkg triplet. Build in a separate directory with its own dependencies. Select the `z_generals` target, modern media on, Generals and game tools off, and `RTS_GAMEMEMORY_ENABLE=OFF`. Keep unsigned plugins disabled. The standard Win32 preset targets a different architecture.

Regenerate the Direct3D 11 shader headers before linking. The preview used bgfx `shaderc` with the Windows platform, `s_5_0` fragment profile, optimization level 3 and the project’s `varying.def.sc`. Use `--bin2c` and write the output under `ggc_bgfx_shaders` in the build directory.

| Input | Header stem | Define |
| --- | --- | --- |
| fs_uber | fs_uber_dx11 | Default |
| fs_uber | fs_uber_array_dx11 | GGC_UBER_STAGE0_ARRAY=1 |
| fs_uber | fs_uber_frameconst_dx11 | GGC_UBER_FRAME_TEXTURE=1 |
| fs_scene_composite | fs_scene_composite_dx11 | Default |
| fs_ssao | fs_ssao_dx11 | Default |
| fs_bloom_blur | fs_bloom_blur_dx11 | Default |
| fs_scene_depth | fs_scene_depth_dx11 | Default |

Each header is named after its stem with `.bin.h` appended. The [Windows Forms launcher](KTLauncherUltra.cs) uses System.Drawing and System.Windows.Forms and targets x64. The original local build used a prepared build directory. A clean build from a new machine still needs verification.

## Files in the download

[Prepare.cmd](Prepare.cmd) runs [assemble.py](assemble.py) locally. It checks each archive, extracts the preview and comparison images, and uses the [data packer](../../GenOnline/tools/pack_genonline_data.py) on the baseline source data. It copies the same executable under two names for the launcher. The setup stops if a checksum differs or a Ready folder already exists.

The preview keeps its own settings under `Client/LocalSettings` and saves under `Client/Profile`. After launch, check `Client/LocalSettings/KT-display.log` for the actual scene size. The retail game, installed plugins, user profiles, account files and replays are excluded from the download.

The original performance runs used the local build in [Ultra-results.json](Ultra-results.json). In the distributed copies of the game and crash handler, local user folder names in compiler diagnostics were replaced with generic names. The executable code sections match byte for byte. [Builds.json](Builds.json) records both file hashes and the unchanged code hashes. The distributed executables are unsigned.

## Libraries and license

The original source archives for FFmpeg and OpenAL Soft are in [sources](sources/). Both match the SHA-512 values in the [vcpkg ports](../../GenOnline/cmake/ports/). The client folder includes the library notices and licenses. See the [project license](../../LICENSE.md) for the original copyright and additional terms.
