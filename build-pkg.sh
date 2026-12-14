#!/bin/bash
# Build KhmerIME-Installer.pkg for macOS
set -euo pipefail
cd "$(dirname "$0")"

PKG="KhmerIME-Installer.pkg"
WORK="build_pkg"

cleanup() {
    rm -rf "$WORK"
}
trap cleanup EXIT

echo "==> Building KhmerIME.app"
./build.sh

rm -rf "$WORK" "$PKG"
mkdir -p "$WORK/root/Applications" "$WORK/scripts" "$WORK/resources"

echo "==> Staging payload"
ditto "KhmerIME.app" "$WORK/root/Applications/KhmerIME.app"

cat > "$WORK/scripts/preinstall" <<'EOF'
#!/bin/bash
killall KhmerIME 2>/dev/null || true
exit 0
EOF
chmod +x "$WORK/scripts/preinstall"

cat > "$WORK/scripts/postinstall" <<'EOF'
#!/bin/bash
xattr -cr "/Applications/KhmerIME.app" 2>/dev/null || true
chmod -R a+rX "/Applications/KhmerIME.app" 2>/dev/null || true
CONSOLE_USER=$(stat -f "%Su" /dev/console 2>/dev/null || true)
if [ -n "$CONSOLE_USER" ] && [ "$CONSOLE_USER" != "root" ] && [ "$CONSOLE_USER" != "loginwindow" ]; then
    CONSOLE_UID=$(id -u "$CONSOLE_USER" 2>/dev/null || true)
    if [ -n "$CONSOLE_UID" ]; then
        launchctl asuser "$CONSOLE_UID" sudo -u "$CONSOLE_USER" tccutil reset Accessibility org.nextocr.KhmerIME 2>/dev/null || true
        launchctl asuser "$CONSOLE_UID" sudo -u "$CONSOLE_USER" open "/Applications/KhmerIME.app" 2>/dev/null || true
    fi
fi
exit 0
EOF
chmod +x "$WORK/scripts/postinstall"

echo "==> Disabling bundle relocation"
pkgbuild --analyze --root "$WORK/root" "$WORK/component.plist" >/dev/null
/usr/libexec/PlistBuddy -c "Set :0:BundleIsRelocatable false" "$WORK/component.plist" 2>/dev/null || \
    /usr/libexec/PlistBuddy -c "Add :0:BundleIsRelocatable bool false" "$WORK/component.plist"
/usr/libexec/PlistBuddy -c "Set :0:BundleIsVersionChecked false" "$WORK/component.plist" 2>/dev/null || \
    /usr/libexec/PlistBuddy -c "Add :0:BundleIsVersionChecked bool false" "$WORK/component.plist"

echo "==> Building component package"
pkgbuild --root "$WORK/root" \
         --component-plist "$WORK/component.plist" \
         --scripts "$WORK/scripts" \
         --identifier org.nextocr.KhmerIME.pkg \
         --version 1.0.1 \
         --install-location / \
         "$WORK/KhmerIME-component.pkg"

cat > "$WORK/resources/welcome.html" <<'EOF'
<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8">
<style>
  :root { color-scheme: light dark; }
  body { font-family: -apple-system, BlinkMacSystemFont, sans-serif; font-size: 13px; line-height: 1.5; margin: 16px; }
  h2 { margin-top: 0; }
  code { font-family: ui-monospace, Menlo, monospace; }
</style>
</head>
<body>
  <h2>Khmer IME</h2>
  <p>This installer will install <strong>Khmer IME</strong> into your <code>/Applications</code> folder.</p>
  <ul>
    <li>Default mode switch shortcut: <strong>Ctrl + Shift</strong> (customizable from the menu bar or floating icon).</li>
    <li>Requires <strong>Accessibility</strong> permission on first launch to translate keyboard input.</li>
  </ul>
</body>
</html>
EOF

cat > "$WORK/resources/conclusion.html" <<'EOF'
<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8">
<style>
  :root { color-scheme: light dark; }
  body { font-family: -apple-system, BlinkMacSystemFont, sans-serif; font-size: 13px; line-height: 1.5; margin: 16px; }
  h2 { margin-top: 0; }
  code { font-family: ui-monospace, Menlo, monospace; }
</style>
</head>
<body>
  <h2>Installation Complete</h2>
  <p><strong>Khmer IME</strong> has been installed to <code>/Applications/KhmerIME.app</code> and launched.</p>
  <p>If prompted, grant Accessibility access in <strong>System Settings &rarr; Privacy &amp; Security &rarr; Accessibility</strong>.</p>
</body>
</html>
EOF

cat > "$WORK/distribution.xml" <<'EOF'
<?xml version="1.0" encoding="utf-8"?>
<installer-gui-script minSpecVersion="2">
    <title>Khmer IME</title>
    <options customize="never" require-scripts="false" hostArchitectures="x86_64,arm64"/>
    <domains enable_anywhere="false" enable_currentUserHome="false" enable_localSystem="true"/>
    <welcome file="welcome.html"/>
    <conclusion file="conclusion.html"/>
    <choices-outline>
        <line choice="default">
            <line choice="org.nextocr.KhmerIME.pkg"/>
        </line>
    </choices-outline>
    <choice id="default"/>
    <choice id="org.nextocr.KhmerIME.pkg" visible="false">
        <pkg-ref id="org.nextocr.KhmerIME.pkg"/>
    </choice>
    <pkg-ref id="org.nextocr.KhmerIME.pkg" version="1.0.1" onConclusion="none">KhmerIME-component.pkg</pkg-ref>
</installer-gui-script>
EOF

echo "==> Building $PKG"
productbuild --distribution "$WORK/distribution.xml" \
             --resources "$WORK/resources" \
             --package-path "$WORK" \
             "$PKG"

echo "OK: $PKG"
