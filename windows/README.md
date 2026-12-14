# Khmer IME for Windows

Ready-to-run Windows executables and source files matching the macOS app.

## Ready-to-Run Files

- **`KhmerIME-Setup.exe`** — Windows Setup installer (installs to `%LOCALAPPDATA%\Programs\KhmerIME`, creates Start Menu & Desktop shortcuts, and registers Add/Remove Programs uninstaller).
- **`KhmerIME.exe`** — Portable standalone Windows executable (requires `.NET Framework 4.x`, built into Windows 10/11).

## Dictionary (`dict.json`)

`KhmerIME.exe` looks for `dict.json` in this order:
1. `%APPDATA%\KhmerIME\dict.json`
2. Next to `KhmerIME.exe`
3. Embedded inside `KhmerIME.exe` (if `dict.json` was present when built)

You can also right-click the tray/floating icon and choose **Open dict folder** and **Reload dict.json**.

## Switch Shortcut

- Default shortcut: **Ctrl + Shift** (tap together to switch between `EN` and `KH`).
- Right-click the tray or floating icon → **Switch shortcut** to pick a preset (`Ctrl + Shift`, `Alt + Shift`, `Ctrl + Space`, `Alt + Space`, `Alt + Z`), choose **Custom shortcut…** to record any shortcut, or **Off** to disable.

## Rebuilding

- **On Windows**: Double-click `build.bat` (uses Windows' built-in `.NET Framework 4.x` `csc.exe`, no extra tools needed).
- **On macOS**: Run `./build-on-mac.sh` (uses `mono` + `makensis`).
