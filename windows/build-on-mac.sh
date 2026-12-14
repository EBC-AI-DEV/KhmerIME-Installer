#!/bin/bash
# Cross-build KhmerIME.exe and KhmerIME-Setup.exe on macOS (requires mono + makensis)
set -euo pipefail
cd "$(dirname "$0")"

if ! command -v mcs >/dev/null 2>&1; then
    echo "[ERROR] mono (mcs) is not installed. Install with: brew install mono"
    exit 1
fi
if ! command -v makensis >/dev/null 2>&1; then
    echo "[ERROR] makensis is not installed. Install with: brew install makensis"
    exit 1
fi

DICT_ARG=""
if [ -f dict.json ]; then
    DICT_ARG="-resource:dict.json,dict.json"
else
    echo "[NOTE] dict.json not found beside build-on-mac.sh — KhmerIME.exe will look in %APPDATA%\\KhmerIME\\dict.json or beside the exe."
fi

echo "==> Compiling KhmerIME.exe (Mono mcs)"
mcs -target:winexe -optimize+ \
    -r:System.dll -r:System.Drawing.dll -r:System.Windows.Forms.dll \
    -win32icon:app.ico \
    -resource:en.png,en.png \
    -resource:kh.png,kh.png \
    $DICT_ARG \
    -out:KhmerIME.exe Program.cs

echo "==> Building KhmerIME-Setup.exe (NSIS)"
makensis installer.nsi

echo "OK: KhmerIME.exe and KhmerIME-Setup.exe"
