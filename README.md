# Khmer IME

A lightweight, cross-platform Khmer / English (`EN` ↔ `KH`) keyboard input switcher for **macOS** (Apple Silicon & Intel) and **Windows 10/11**.

## Download (Release `v1.0.1`)

Download the latest release from [**Releases (`v1.0.1`)**](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/tag/v1.0.1):

| Platform | File | Description | SHA-256 |
| --- | --- | --- | --- |
| **macOS** (Apple Silicon & Intel) | [`KhmerIME-Installer.pkg`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.1/KhmerIME-Installer.pkg) | Universal installer (`arm64` + `x86_64`, macOS 11.0+), installs to `/Applications/KhmerIME.app` | `96ea937c15e806e3627624c43f52ef2a8e9203c5fa4e21dd7f594c325b19802c` |
| **Windows 10/11** (Installer) | [`KhmerIME-Setup.exe`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.1/KhmerIME-Setup.exe) | Installs to `%LOCALAPPDATA%\Programs\KhmerIME`, creates Start Menu & Desktop shortcuts, and registers an Add/Remove Programs uninstaller | `d6441198c565dcf7fde8589ba3b9367a9380fbffbbd7224a48f45391517e776a` |
| **Windows 10/11** (Portable) | [`KhmerIME.exe`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.1/KhmerIME.exe) | Standalone single-file executable using Windows' built-in `.NET Framework 4.x` | `09723d0a35fc7162b4f6a029ef55bef5f2ebe366bbbb2ee264eefa243471623c` |

## Key Features

- **Instant `EN` ↔ `KH` Switching**: Toggle via keyboard shortcut, Menu Bar / System Tray icon, Dock / Taskbar icon, or the draggable non-focus-stealing **Floating Icon** (`Small` 32px, `Medium` 44px, `Large` 64px).
- **Customizable Switch Shortcut**:
  - Default: **Ctrl + Shift** (tap together to switch).
  - Presets: `Cmd + Shift` / `Option + Shift` on macOS, `Alt + Shift` on Windows, `Ctrl + Space`, `Option/Alt + Space`, `Option/Alt + Z`.
  - **Custom shortcut…** interactive recorder, or **Off** to disable shortcut switching.
- **Smart Passthrough**: Preserves OS shortcuts (`Cmd`, `Ctrl`, `Option`/`Alt`) and automatically pauses translation inside macOS Secure Input / password fields.
- **Customizable JSON Dictionary (`dict.json`)**: Hot-reloadable key-mapping dictionary supporting lowercase keys (`"a"`), `"SHIFT_A"`, `"CAP_A"`, `"CAP_SHIFT_A"`, punctuation/symbols, and multi-character Khmer Unicode sequences.

## Release & Update Notes

### `v1.0.1`
- **Reliable Switch Shortcuts (macOS & Windows)**:
  - Added OS-level hotkey registration (`RegisterEventHotKey` on macOS, `RegisterHotKey` on Windows) for key+modifier shortcuts.
  - Added global and local `NSEvent` modifier fallback monitors on macOS when the event tap is not yet active (automatically starting the tap or prompting for Accessibility when toggling to `KH`).
  - Refined left/right modifier tracking on Windows and added toggle debouncing to prevent accidental double-switches.
- **Keyboard Layout Resilience**:
  - Prefer the ASCII-capable keyboard layout (`TISCopyCurrentASCIICapableKeyboardLayoutInputSource`) on macOS.
  - Fall back to virtual-key ASCII mapping on Windows when `ToUnicodeEx` produces non-ASCII output under non-US layouts.
- **Bundled Default Khmer Dictionary (`dict.json`)**:
  - Included the default 94-key Khmer Unicode dictionary inside `KhmerIME.app`, embedded inside `KhmerIME.exe`, and packaged in `KhmerIME-Setup.exe` so Khmer input works out of the box.
- **macOS Installer Accessibility Reset**:
  - `KhmerIME-Installer.pkg` automatically runs `tccutil reset Accessibility org.nextocr.KhmerIME` during post-install so reinstalling or upgrading cleanly refreshes macOS Accessibility authorization.

### `v1.0.0`
- Initial cross-platform release for macOS (`arm64` + `x86_64`) and Windows 10/11.

## Installation & Setup

### macOS (Apple Silicon & Intel)

1. Download and open [`KhmerIME-Installer.pkg`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.1/KhmerIME-Installer.pkg).
   - If macOS Gatekeeper blocks the unsigned package, Control-click (right-click) `KhmerIME-Installer.pkg` → **Open**, or allow it under **System Settings → Privacy & Security**.
2. On first launch, grant **Accessibility** permission in **System Settings → Privacy & Security → Accessibility** so `KhmerIME` can translate keyboard input. (Reinstalling `KhmerIME-Installer.pkg` automatically resets stale Accessibility permissions from older builds so macOS can re-authorize the updated app cleanly.)

### Windows 10/11

- **Installer**: Run [`KhmerIME-Setup.exe`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.1/KhmerIME-Setup.exe) (per-user install, no administrator privileges required).
- **Portable**: Place [`KhmerIME.exe`](https://github.com/EBC-AI-DEV/KhmerIME-Installer/releases/download/v1.0.1/KhmerIME.exe) in any folder and run it directly. Right-click the tray or floating icon to toggle **Run at Windows startup** if desired.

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
├── dict.json                   # Default Khmer Unicode key-mapping dictionary
├── build.sh                    # Universal macOS app build script
├── build-pkg.sh                # macOS .pkg installer build script
├── en.png / kh.png             # EN / KH indicator icons
└── windows/
    ├── Program.cs              # Windows Khmer IME source (WH_KEYBOARD_LL + WinForms)
    ├── dict.json               # Default Khmer Unicode key-mapping dictionary
    ├── installer.nsi           # NSIS installer script
    ├── build.bat               # Windows native build script
    ├── build-on-mac.sh         # macOS cross-build script for Windows binaries
    ├── app.ico                 # Windows application icon
    ├── en.png / kh.png         # EN / KH indicator icons
    └── README.md               # Windows-specific notes
```