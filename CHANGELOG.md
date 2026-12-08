# Changelog

All notable changes to this project will be documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0] - 2026-12-08

### Added
- New three-tab control panel (Crosshair / Position / Settings) with live preview.
- Five crosshair styles: cross, dot, ring, T-shape, X-shape.
- Custom color picker in addition to the eight preset colors.
- Crosshair opacity (20%–100%).
- Multi-monitor support with X/Y offset fine-tuning.
- Start with Windows, and start-minimized-on-login options.
- First-run guide, About dialog, and a complete tray menu.
- Global hotkeys: `Ctrl+Alt+S` to cycle styles, plus the previous toggle/color/size/dot/panel/quit keys.
- DPI-aware, manually scaled UI (crisp and unclipped at 125%/150%/200% scaling).
- Settings, panel position and last selected tab are persisted.
- Automatic migration of `1.x` settings files.
- Hotkey-conflict detection and a status bar hint.
- Error logging to `%APPDATA%\MiniCrosshair\error.log`.
- Embedded application manifest (system DPI awareness, Windows 7–11 compatibility, `asInvoker`).
- Assembly metadata / version information (`2.0.0.0`).
- GitHub Actions CI that builds the executable and attaches it to tagged releases.

### Changed
- Closing the panel now offers "minimize" / "quit" / "cancel" with an optional remembered choice.
- Panel is a fixed-size dialog with tooltips on every control and a clearer status bar.
- Tray icon is taken from the executable icon; single-instance wake-up still brings the panel back.

## [1.0.0] - 2026-12-07

### Added
- Initial version: single-file crosshair, control panel, global hotkeys,
  click-through always-on-top overlay, single instance, tray icon,
  and a minimize/quit prompt when closing the panel.
