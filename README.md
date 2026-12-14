# Khmer IME

A lightweight, cross-platform Khmer / English (`EN` ↔ `KH`) keyboard input switcher for **macOS** (Apple Silicon & Intel) and **Windows 10/11**.

## Download (Release `v1.0.0`)

Download the latest release from [**Releases (`v1.0.0`)**](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/tag/v1.0.0):

| Platform | File | Description | SHA-256 |
| --- | --- | --- | --- |
| **macOS** (Apple Silicon & Intel) | [`KhmerIME-Installer.pkg`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.0/KhmerIME-Installer.pkg) | Universal installer (`arm64` + `x86_64`, macOS 11.0+), installs to `/Applications/KhmerIME.app` | `649c497613cc3b00081770456b41d31c921e0424c23913649c9ff08572bd6ce8` |
| **Windows 10/11** (Installer) | [`KhmerIME-Setup.exe`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.0/KhmerIME-Setup.exe) | Installs to `%LOCALAPPDATA%\Programs\KhmerIME`, creates Start Menu & Desktop shortcuts, and registers an Add/Remove Programs uninstaller | `036cf0284234045b7365942bff67b8426e6fcb52422ff0d4da4ed69c5180b035` |
| **Windows 10/11** (Portable) | [`KhmerIME.exe`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.0/KhmerIME.exe) | Standalone single-file executable using Windows' built-in `.NET Framework 4.x` | `b30eaf8f19f99f4775a7be94a5f40d3d36b537d51177b334324a12153a43d6a0` |

## Key Features

- **Instant `EN` ↔ `KH` Switching**: Toggle via keyboard shortcut, Menu Bar / System Tray icon, Dock / Taskbar icon, or the draggable non-focus-stealing **Floating Icon** (`Small` 32px, `Medium` 44px, `Large` 64px).
- **Customizable Switch Shortcut**:
  - Default: **Ctrl + Shift** (tap together to switch).
  - Presets: `Cmd + Shift` / `Option + Shift` on macOS, `Alt + Shift` on Windows, `Ctrl + Space`, `Option/Alt + Space`, `Option/Alt + Z`.
  - **Custom shortcut…** interactive recorder, or **Off** to disable shortcut switching.
- **Smart Passthrough**: Preserves OS shortcuts (`Cmd`, `Ctrl`, `Option`/`Alt`) and automatically pauses translation inside macOS Secure Input / password fields.
- **Customizable JSON Dictionary (`dict.json`)**: Hot-reloadable key-mapping dictionary supporting lowercase keys (`"a"`), `"SHIFT_A"`, `"CAP_A"`, `"CAP_SHIFT_A"`, punctuation/symbols, and multi-character Khmer Unicode sequences.

## Installation & Setup

### macOS (Apple Silicon & Intel)

1. Download and open [`KhmerIME-Installer.pkg`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.0/KhmerIME-Installer.pkg).
   - If macOS Gatekeeper blocks the unsigned package, Control-click (right-click) `KhmerIME-Installer.pkg` → **Open**, or allow it under **System Settings → Privacy & Security**.
2. On first launch, grant **Accessibility** permission in **System Settings → Privacy & Security → Accessibility** so `KhmerIME` can translate keyboard input. (Reinstalling `KhmerIME-Installer.pkg` automatically resets stale Accessibility permissions from older builds so macOS can re-authorize the updated app cleanly.)

### Windows 10/11

- **Installer**: Run [`KhmerIME-Setup.exe`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.0/KhmerIME-Setup.exe) (per-user install, no administrator privileges required).
- **Portable**: Place [`KhmerIME.exe`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.0/KhmerIME.exe) in any folder and run it directly. Right-click the tray or floating icon to toggle **Run at Windows startup** if desired.

## Dictionary Configuration (`dict.json`)

`KhmerIME` looks for `dict.json` in the following order:

- **macOS**:
  1. `~/Library/Application Support/KhmerIME/dict.json`
  2. Bundled `KhmerIME.app/Contents/Resources/dict.json`
- **Windows**:
  1. `%APPDATA%\KhmerIME\dict.json`
  2. `dict.json` next to `KhmerIME.exe`
  3. Embedded `dict.json` resource inside `KhmerIME.exe` (if present at build time)

Example `dict.json`:

```json
{
  "a": "ក",
  "SHIFT_A": "ខ",
  "CAP_A": "គ",
  "CAP_SHIFT_A": "ឃ"
}
```

Use **Open dict folder** and **Reload dict.json** from the right-click menu on the Menu Bar / System Tray or Floating Icon to edit and reload mappings without restarting.

## Building from Source

### macOS

Requires Xcode Command Line Tools (`xcode-select --install`):

```bash
./build.sh      # Builds universal KhmerIME.app (arm64 + x86_64)
./build-pkg.sh  # Builds KhmerIME-Installer.pkg
```

### Windows (Native)

Run `windows\build.bat` (uses Windows' built-in `.NET Framework 4.x` `csc.exe`) to build `windows\KhmerIME.exe`, and compile `windows\installer.nsi` with NSIS (`makensis windows\installer.nsi`) to build `windows\KhmerIME-Setup.exe`.

### Windows (Cross-Build on macOS)

Requires `mono` and `makensis` (`brew install mono makensis`):

```bash
./windows/build-on-mac.sh
```

## Project Structure

```text
.
├── Info.plist                  # macOS app bundle metadata
├── main.swift                  # macOS Khmer IME source (CGEventTap + NSPanel)
├── build.sh                    # Universal macOS app build script
├── build-pkg.sh                # macOS .pkg installer build script
├── en.png / kh.png             # EN / KH indicator icons
└── windows/
    ├── Program.cs              # Windows Khmer IME source (WH_KEYBOARD_LL + WinForms)
    ├── installer.nsi           # NSIS installer script
    ├── build.bat               # Windows native build script
    ├── build-on-mac.sh         # macOS cross-build script for Windows binaries
    ├── app.ico                 # Windows application icon
    ├── en.png / kh.png         # EN / KH indicator icons
    └── README.md               # Windows-specific notes
```



asdasdasdasdasdasdasdasdasdasdasd