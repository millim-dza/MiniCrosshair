# MiniCrosshair

**English** | [简体中文](README.zh-CN.md)

A lightweight, portable **screen crosshair overlay for Windows** — a single-file WinForms
application with **zero third-party dependencies**. No installer, no background network
traffic, about 35 MB of RAM. Double-click and go.

[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](https://www.gnu.org/licenses/gpl-3.0)
[![build](https://github.com/millim-dza/MiniCrosshair/actions/workflows/build.yml/badge.svg)](https://github.com/millim-dza/MiniCrosshair/actions/workflows/build.yml)
[![Platform](https://img.shields.io/badge/platform-Windows%207%20%7C%208%20%7C%2010%20%7C%2011-informational)](#requirements)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.6%2B-512BD4)](#requirements)
[![Latest release](https://img.shields.io/github/v/release/millim-dza/MiniCrosshair)](https://github.com/millim-dza/MiniCrosshair/releases)

![MiniCrosshair control panel](screenshots/panel-crosshair.png)

---

## Features

- **5 crosshair styles** — cross, dot, ring, T-shape, X-shape.
- **Fully customizable** — length, thickness, center gap, dot size, outline, opacity (20–100%).
- **8 preset colors + custom color picker**.
- **Live preview** in the control panel; changes apply instantly.
- **DPI-aware UI** — the panel scales with the system DPI (no clipped text on 125%/150%/200%).
- **Click-through & always on top** — the overlay never steals clicks or focus from the game.
- **Multi-monitor support** with X/Y offset fine-tuning.
- **Global hotkeys** for show/hide, color, style, size, dot and panel recall.
- **Single instance** — launching again just brings the panel back instead of stacking overlays.
- **Start with Windows** (optional), optionally minimized to the taskbar.
- **Remember everything** — settings, panel position and last tab are saved automatically.
- **First-run guide** and a full **About** dialog.
- **English and Chinese UI strings** (the UI is Chinese by default).

![Crosshair styles](screenshots/crosshair-styles.png)

---

## Download & run

1. Download `MiniCrosshair.exe` from the [latest release](https://github.com/millim-dza/MiniCrosshair/releases).
2. Put it anywhere (it is a single portable file) and double-click it.
3. The crosshair appears in the center of the screen and the control panel opens.
4. Optional: right-click the exe → *Send to* → *Desktop (create shortcut)* for a desktop shortcut.

> The binary is unsigned. Some antivirus products may warn about an unknown executable —
> you can build it yourself from source (see below) if you prefer.

### Requirements

- Windows 7 / 8 / 10 / 11 (Windows 10 or 11 recommended)
- .NET Framework 4.6 or newer (preinstalled on Windows 10/11)

---

## Hotkeys

All hotkeys are global and can be disabled in the settings.

| Hotkey | Action |
| --- | --- |
| `Ctrl + Alt + X` | Show / hide the crosshair |
| `Ctrl + Alt + Z` | Open the control panel (restore from minimized) |
| `Ctrl + Alt + C` | Cycle crosshair color |
| `Ctrl + Alt + S` | Cycle crosshair style |
| `Ctrl + Alt + ↑ / ↓` | Bigger / smaller crosshair |
| `Ctrl + Alt + D` | Toggle center dot |
| `Ctrl + Alt + Q` | Quit immediately |

---

## Using the control panel

### Crosshair tab

Choose style, color (8 presets or any color), length, thickness, center gap, dot size and
opacity. Enable/disable the center dot and the black outline. The preview updates live.

### Position tab

Pick the monitor and fine-tune the X/Y offset if the game's crosshair is not perfectly
centered. The overlay is click-through, so it never interferes with aiming or clicking.

![Position tab](screenshots/panel-position.png)

### Settings tab

Open the panel on startup, start with Windows, start minimized on Windows login, enable or
disable global hotkeys, open the About/Help dialogs.

![Settings tab](screenshots/panel-settings.png)

### Closing the panel

Clicking **X** does not kill the crosshair by default — it asks whether to minimize the
panel (crosshair keeps running) or quit the program. You can remember the choice.
When the panel is minimized, use the taskbar button, `Ctrl + Alt + Z`, or launch the exe
again (single instance) to bring it back.

---

## Configuration

- Settings file: `%APPDATA%\MiniCrosshair\settings.ini` (UTF-8, saved automatically).
- Delete the file to reset everything to defaults.
- Existing `1.x` settings are migrated automatically on first run of `2.0`.
- Windows autostart writes only the per-user registry value:
  `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run` → `MiniCrosshair`.

---

## Build from source

No Visual Studio required — the Windows-bundled .NET Framework C# compiler is enough.

```bat
build.cmd
```

Or manually:

```bat
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ ^
  /codepage:65001 /win32icon:app.ico /win32manifest:app.manifest ^
  /out:MiniCrosshair.exe ^
  /r:System.dll /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  Crosshair.cs
```

The source is a single UTF-8 file (`Crosshair.cs`, ~2000 lines). `app.manifest` declares
system-DPI awareness and `asInvoker` (no admin rights needed). The same command runs in
GitHub Actions on every push (see `.github/workflows/build.yml`).

### Project layout

| Path | Description |
| --- | --- |
| `Crosshair.cs` | Entire application source (UI, overlay rendering, config, hotkeys) |
| `app.manifest` | DPI-awareness / compatibility manifest |
| `app.ico` | Application icon (multi-size) |
| `build.cmd` | One-click build script |
| `screenshots/` | UI screenshots used in this README |
| `.github/workflows/build.yml` | CI: builds the exe and attaches it to tagged releases |

---

## FAQ

**The crosshair is not visible in my game.**
The game must run in *borderless windowed* or *windowed fullscreen* mode. Exclusive
fullscreen bypasses the desktop compositor, so no third-party overlay can appear.

**The game runs as administrator but the crosshair does not appear.**
Run MiniCrosshair as administrator as well — Windows isolates overlay windows between
integrity levels.

**Is it detected by anti-cheat software?**
MiniCrosshair does not read or write game memory, does not inject DLLs and does not
communicate over the network. It is just a transparent, always-on-top topmost window.
Some anti-cheat systems (e.g. Vanguard) block any third-party overlay; do not use it in
competitive environments where overlays are not allowed.

**I cannot find the tray icon.**
Modern Windows hides new tray icons by default: *Settings → Personalization → Taskbar →
Other system tray icons*. Even without a tray icon the panel can always be reached via the
taskbar button or `Ctrl + Alt + Z`.

**The overlay size looks different from the panel.**
Crosshair dimensions are physical pixels; the panel scales with the system DPI. Use
`Ctrl + Alt + ↑ / ↓` or the panel sliders to resize the crosshair.

---

## Disclaimer

This project is not affiliated with, endorsed by, or sponsored by any game or anti-cheat
vendor. It is a general-purpose desktop overlay utility. **You are responsible for
following the rules of the games and platforms you use it with.** Using overlays in
competitive multiplayer games may violate their terms of service.

---

## Contributing

Issues and pull requests are welcome. Please keep the project dependency-free (only
`System.Windows.Forms` / `System.Drawing` / .NET Framework), keep `Crosshair.cs` compiling
with the stock .NET Framework compiler, and test your change on Windows 10/11.

1. Fork the repository.
2. Create a feature branch: `git switch -c feature/my-change`.
3. Build with `build.cmd` and test manually.
4. Open a pull request describing the change.

## License

Licensed under the **GNU General Public License v3.0** — see [LICENSE](LICENSE).
Copyright (C) 2026 millim-dza and contributors.
