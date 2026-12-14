#!/bin/bash
# Build KhmerIME.app (universal: Apple Silicon + Intel)
# Cần: xcode-select --install
set -euo pipefail
cd "$(dirname "$0")"

APP="KhmerIME.app"
rm -rf "$APP" build
mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources" build

echo "==> Compiling (arm64)"
swiftc -O -target arm64-apple-macos11 main.swift -o build/KhmerIME-arm64
echo "==> Compiling (x86_64)"
swiftc -O -target x86_64-apple-macos11 main.swift -o build/KhmerIME-x86_64
lipo -create build/KhmerIME-arm64 build/KhmerIME-x86_64 -output "$APP/Contents/MacOS/KhmerIME"

cp Info.plist "$APP/Contents/"
cp en.png kh.png "$APP/Contents/Resources/"
if [ -f dict.json ]; then
    cp dict.json "$APP/Contents/Resources/"
else
    echo "!! Chưa có dict.json cạnh build.sh — app sẽ tìm ở ~/Library/Application Support/KhmerIME/"
fi

echo "==> Making AppIcon.icns"
ICONSET="build/AppIcon.iconset"
mkdir -p "$ICONSET"
for s in 16 32 128 256 512; do
    sips -z $s $s kh.png --out "$ICONSET/icon_${s}x${s}.png" >/dev/null
    d=$((s * 2))
    sips -z $d $d kh.png --out "$ICONSET/icon_${s}x${s}@2x.png" >/dev/null
done
iconutil -c icns "$ICONSET" -o "$APP/Contents/Resources/AppIcon.icns"

echo "==> Signing (ad-hoc)"
codesign --force --deep --sign - "$APP"

rm -rf build
echo "OK: $APP"
