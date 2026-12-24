# Wandering Horde Sandbox

**Four sandbox options for wandering hordes in 7 Days to Die V3.5 (PC).**

The game gives the Blood Moon its own sandbox settings, but wandering hordes are hard-wired. This mod
adds on/off, size, strength and frequency to the **World** tab of the sandbox menu, directly in front
of the Blood Moon settings. With the default values the game behaves exactly as it does without the
mod.

An independent development by **Eltern vs Zombies**, released under the **MIT License**.
Player download page: [Nexus Mods](https://www.nexusmods.com/games/7daystodie) (search for
*Wandering Horde Sandbox*).

---

## Features

| Option | Values | Default |
|--------|--------|---------|
| Wandering hordes | No, Yes | Yes |
| Size | 100, 150, 200, 300, 400, 500, 750, 1000 % | 100 % (2 to 11 zombies) |
| Strength | Light, Normal, Strong, Very strong, Extreme | Normal |
| Frequency | 50, 100, 200, 300, 400 % | 100 % (about every 12 to 24 in-game hours) |

- The vanilla value is marked `(Default)` on every option.
- Strength mixes feral, radiated and elite zombies into the horde as the game stage grows. The share
  of harder zombies, as an example:

  | Game stage | Strong | Very strong | Extreme |
  |-----------|--------|-------------|---------|
  | 10 | 0 % | 0 % | 9 % |
  | 50 | 3 % | 34 % | 74 % |
  | 100 | 40 % | 78 % | 86 % |

- The maximum enemy type sandbox option still applies; pure animal hordes get no harder variants.
- The settings are stored in your own sandbox presets and inside the world's sandbox code.
- English and German texts.

Setting wandering hordes to `No` only switches off the automatic hordes. The console command
`spawnwandering h` still works and spawns a horde in normal size.

---

## Installation

1. Download `Wandering-Horde-Sandbox-<version>.zip` from the
   [Releases page](https://github.com/hewal-dev/WanderingHordeSandbox/releases) (or build from
   source, below).
2. Extract the `WanderingHordeSandbox` folder into your mods directory:

   ```
   .../7 Days To Die/Mods/WanderingHordeSandbox/
   ```

   It should contain `WanderingHordeSandbox.dll`, `ModInfo.xml` and `Config/Localization.csv`.
   **Do not add `0Harmony.dll` here:** the game ships Harmony itself in `<Mods>/0_TFP_Harmony/`
   (Harmony 2.13) and an extra copy inside a mod folder can produce errors at startup.
3. **Disable EAC** (Easy Anti-Cheat) - required for any Harmony mod.
4. Start the game. `[WanderingHordeSandbox] Version 1.0.0 aktiv ...` appears in the client log.

Multiplayer: the mod runs on the server or host and has to be installed there. Install it on your own
machine as well if you want to change the options in the menu. Players joining without the mod have
not been tested.

---

## Building from Source

The mod is plain C# compiled against the game's own assemblies. Nothing is bundled from the game -
you compile against your own local installation.

### Requirements

- **7 Days to Die v3.x** installed locally (used only as a compile-time reference)
- **Mono** (`mcs`) on Linux, or the .NET Framework compiler (`csc`) on Windows
- `0Harmony.dll` from your own installation at `<Game>/Mods/0_TFP_Harmony/0Harmony.dll`
  (Harmony 2.13, MIT-licensed). The build script picks it up automatically - never copy a Harmony
  DLL into a mod folder.

### Linux (Mono)

```bash
# auto-detect the game directory
bash build.sh

# or point it explicitly
bash build.sh "/path/to/7 Days To Die"
GAME_DIR="/path/to/7 Days To Die" bash build.sh
```

The script checks its prerequisites (compiler, game assemblies, Harmony, `netstandard.dll`) and fails
with a clear message if something is missing. It writes `bin/WanderingHordeSandbox.dll` and prepares
the ready-to-copy runtime tree in `dist/WanderingHordeSandbox/` (DLL, `ModInfo.xml`, `Config/`).

### Windows

No MSBuild project is shipped - the compile line from `build.sh` maps directly to the compiler:

```bat
csc -target:library -out:WanderingHordeSandbox.dll ^
    -lib:"C:\Program Files (x86)\Steam\steamapps\common\7 Days To Die\7DaysToDie_Data\Managed" ^
    -r:Assembly-CSharp.dll -r:LogLibrary.dll -r:MemoryPack.dll -r:UnityEngine.CoreModule.dll ^
    -r:"C:\Program Files (x86)\Steam\steamapps\common\7 Days To Die\Mods\0_TFP_Harmony\0Harmony.dll" ^
    -r:netstandard.dll ^
    WanderingHordeSandbox.cs
```

Then copy `WanderingHordeSandbox.dll`, `ModInfo.xml` and `Config/` into
`.../7 Days To Die/Mods/WanderingHordeSandbox/`.

---

## How it works

- `SandboxOptionManager` keeps its options in a dictionary; the mod registers four new entries with
  the IDs 640 to 643 in the `World` category, which puts them directly in front of the Blood Moon
  options. The IDs are also stored in the sandbox code (two letters per ID), so they must not change
  after release, otherwise saved codes lose their values.
- Vanilla computes the horde stage as `game stage % 50` and starts the horde list over again, and none
  of those 50 stages contains feral or radiated zombies. The strength option therefore does not raise
  the game stage; it derives a share of harder zombie variants from the real game stage and swaps the
  zombie types of the horde accordingly. The real game stage is captured in `ResetPartyLevel` before
  vanilla shortens it.
- `SandboxOptionManager.Init()` runs before the mods are loaded, so the mod registers its options and
  reloads the presets afterwards, otherwise values from saved presets would be lost.

---

## Compatibility

Blood Moon hordes are not changed.

Mods that change the size of wandering hordes themselves, for example *Bigger Hordes*, multiply with
the size option - use only one of the two if you want predictable sizes. Universal compatibility with
every spawn or overhaul mod is not guaranteed.

Known limitations: at a game stage of exactly 50, 100, 150 and so on no wandering horde spawns
(vanilla behaviour); when the cap of simultaneously living zombies (normally 64) is reached, the rest
of the horde follows later; animal-only hordes keep their vanilla strength.

---

## Project Layout

```
WanderingHordeSandbox/
├── WanderingHordeSandbox.cs     Sandbox options, horde stage logic, Harmony patches
├── ModInfo.xml                  Mod metadata (version lives here)
├── Config/Localization.csv      English and German option texts
├── build.sh                     Portable build script (Mono), creates bin/ and dist/
├── tools/build_nexus_media.py   Builds the Nexus promo images from screenshots (Pillow)
├── CHANGELOG.md                 Player-facing version history
├── NEXUS_DESCRIPTION_EN.md      Mod page text (BBCode)
└── LICENSE                      MIT
```

---

## Credits and License

Developed by **Eltern vs Zombies** - [YouTube channel](https://www.youtube.com/@ElternVSZombies).

Uses [Harmony](https://github.com/pardeike/Harmony) (MIT), which 7 Days to Die ships with the game
itself; no Harmony binary is part of this repository or of the release package.

Licensed under the MIT License, see [LICENSE](LICENSE). The mod may be modified and included in other
projects, such as overhauls, as long as **Eltern vs Zombies** is credited as the original author.

This project is not affiliated with or endorsed by The Fun Pimps.
