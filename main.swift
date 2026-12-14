// main.swift — Khmer IME cho macOS
//
// Tương đương bản Windows:
//   WH_KEYBOARD_LL hook   -> CGEventTap
//   SendInput UNICODE     -> CGEvent.keyboardSetUnicodeString
//   Icon khay hệ thống    -> icon trên thanh menu (click trái = đổi, phải = menu)
//   Nút taskbar           -> icon Dock (click = đổi chế độ, focus trả về app đang gõ)
//   Icon nổi kéo thả      -> NSPanel không lấy focus
//
// Build: ./build.sh   (cần Xcode Command Line Tools: xcode-select --install)

import Cocoa
import Carbon.HIToolbox

private let kMarker: Int64 = 0x4B48494D   // "KHIM" — đánh dấu sự kiện do mình tạo

// MARK: - Dịch keycode -> ký tự theo layout bàn phím hiện tại

final class KeyTranslator: NSObject {
    private var layoutData: Data?

    override init() {
        super.init()
        refresh()
        DistributedNotificationCenter.default().addObserver(
            self, selector: #selector(refresh),
            name: NSNotification.Name(kTISNotifySelectedKeyboardInputSourceChanged as String),
            object: nil)
    }

    @objc func refresh() {
        layoutData = Self.layoutData(TISCopyCurrentASCIICapableKeyboardLayoutInputSource()?.takeRetainedValue())
            ?? Self.layoutData(TISCopyCurrentKeyboardLayoutInputSource()?.takeRetainedValue())
    }

    private static func layoutData(_ source: TISInputSource?) -> Data? {
        guard let source = source,
              let ptr = TISGetInputSourceProperty(source, kTISPropertyUnicodeKeyLayoutData) else { return nil }
        let cfData = Unmanaged<CFData>.fromOpaque(ptr).takeUnretainedValue()
        return cfData as Data
    }

    func translate(_ keyCode: UInt16, shift: Bool, caps: Bool) -> String? {
        guard let data = layoutData else { return nil }
        var modifiers: UInt32 = 0
        if shift { modifiers |= UInt32(shiftKey >> 8) }
        if caps  { modifiers |= UInt32(alphaLock >> 8) }

        var deadKeyState: UInt32 = 0
        var length = 0
        var chars = [UniChar](repeating: 0, count: 8)
        let maxLength = chars.count

        let status: OSStatus = data.withUnsafeBytes { raw -> OSStatus in
            guard let base = raw.baseAddress else { return -1 }
            let layout = base.assumingMemoryBound(to: UCKeyboardLayout.self)
            return UCKeyTranslate(layout, keyCode, UInt16(kUCKeyActionDown), modifiers,
                                  UInt32(LMGetKbdType()),
                                  OptionBits(1 << kUCKeyTranslateNoDeadKeysBit),
                                  &deadKeyState, maxLength, &length, &chars)
        }
        guard status == noErr, length > 0 else { return nil }
        return String(utf16CodeUnits: chars, count: length)
    }
}

// MARK: - Icon nổi

final class FloatingPanel: NSPanel {
    override var canBecomeKey: Bool { false }
    override var canBecomeMain: Bool { false }
}

final class FloatingView: NSView {
    var image: NSImage? { didSet { needsDisplay = true } }
    var onClick: (() -> Void)?
    var onMoved: (() -> Void)?
    var menuProvider: (() -> NSMenu)?

    private var startMouse  = NSPoint.zero
    private var startOrigin = NSPoint.zero
    private var dragging    = false
    private var tracking    = false
    private var pressed     = false { didSet { alphaValue = pressed ? 0.75 : 1.0 } }

    override func acceptsFirstMouse(for event: NSEvent?) -> Bool { true }

    override func draw(_ dirtyRect: NSRect) {
        NSGraphicsContext.current?.imageInterpolation = .high
        image?.draw(in: bounds, from: .zero, operation: .sourceOver, fraction: 1.0)
    }

    override func mouseDown(with event: NSEvent) {
        if event.modifierFlags.contains(.control) {   // Ctrl+click = chuột phải
            showMenu(event)
            return
        }
        startMouse  = NSEvent.mouseLocation
        startOrigin = window?.frame.origin ?? .zero
        dragging = false
        tracking = true
        pressed  = true
    }

    override func mouseDragged(with event: NSEvent) {
        guard tracking else { return }
        let p  = NSEvent.mouseLocation
        let dx = p.x - startMouse.x
        let dy = p.y - startMouse.y
        if !dragging && (abs(dx) >= 3 || abs(dy) >= 3) { dragging = true }
        if dragging {
            window?.setFrameOrigin(NSPoint(x: startOrigin.x + dx, y: startOrigin.y + dy))
        }
    }

    override func mouseUp(with event: NSEvent) {
        guard tracking else { return }
        let wasDragging = dragging
        tracking = false
        dragging = false
        pressed  = false
        if wasDragging { onMoved?() } else { onClick?() }
    }

    override func rightMouseDown(with event: NSEvent) {
        showMenu(event)
    }

    private func showMenu(_ event: NSEvent) {
        guard let menu = menuProvider?() else { return }
        NSMenu.popUpContextMenu(menu, with: event, for: self)
    }
}

// MARK: - Phím tắt chuyển chế độ

struct SwitchShortcut: Equatable {
    static let relevantFlags: CGEventFlags = [.maskControl, .maskShift, .maskAlternate, .maskCommand]

    var modifiers: CGEventFlags
    var keyCode: UInt16?

    init(modifiers: CGEventFlags, keyCode: UInt16?) {
        self.modifiers = modifiers.intersection(Self.relevantFlags)
        self.keyCode = keyCode
    }

    var isDisabled: Bool { modifiers.isEmpty && keyCode == nil }
    var isModifierOnly: Bool { !modifiers.isEmpty && keyCode == nil }

    static let off = SwitchShortcut(modifiers: [], keyCode: nil)
    static let ctrlShift = SwitchShortcut(modifiers: [.maskControl, .maskShift], keyCode: nil)
    static let cmdShift = SwitchShortcut(modifiers: [.maskCommand, .maskShift], keyCode: nil)
    static let optShift = SwitchShortcut(modifiers: [.maskAlternate, .maskShift], keyCode: nil)
    static let optSpace = SwitchShortcut(modifiers: [.maskAlternate], keyCode: UInt16(kVK_Space))
    static let ctrlSpace = SwitchShortcut(modifiers: [.maskControl], keyCode: UInt16(kVK_Space))
    static let optZ = SwitchShortcut(modifiers: [.maskAlternate], keyCode: UInt16(kVK_ANSI_Z))

    static let presets: [SwitchShortcut] = [
        .ctrlShift, .cmdShift, .optShift, .optSpace, .ctrlSpace, .optZ
    ]

    static let functionKeyCodes: Set<UInt16> = [
        UInt16(kVK_F1), UInt16(kVK_F2), UInt16(kVK_F3), UInt16(kVK_F4),
        UInt16(kVK_F5), UInt16(kVK_F6), UInt16(kVK_F7), UInt16(kVK_F8),
        UInt16(kVK_F9), UInt16(kVK_F10), UInt16(kVK_F11), UInt16(kVK_F12),
        UInt16(kVK_F13), UInt16(kVK_F14), UInt16(kVK_F15), UInt16(kVK_F16),
        UInt16(kVK_F17), UInt16(kVK_F18), UInt16(kVK_F19), UInt16(kVK_F20),
    ]

    private static let specialKeyNames: [UInt16: String] = [
        UInt16(kVK_Space): "Space",
        UInt16(kVK_Return): "Return",
        UInt16(kVK_ANSI_KeypadEnter): "Enter",
        UInt16(kVK_Tab): "Tab",
        UInt16(kVK_Delete): "Delete",
        UInt16(kVK_ForwardDelete): "FwdDel",
        UInt16(kVK_Escape): "Esc",
        UInt16(kVK_LeftArrow): "←",
        UInt16(kVK_RightArrow): "→",
        UInt16(kVK_UpArrow): "↑",
        UInt16(kVK_DownArrow): "↓",
        UInt16(kVK_Home): "Home",
        UInt16(kVK_End): "End",
        UInt16(kVK_PageUp): "PgUp",
        UInt16(kVK_PageDown): "PgDn",
        UInt16(kVK_F1): "F1", UInt16(kVK_F2): "F2", UInt16(kVK_F3): "F3", UInt16(kVK_F4): "F4",
        UInt16(kVK_F5): "F5", UInt16(kVK_F6): "F6", UInt16(kVK_F7): "F7", UInt16(kVK_F8): "F8",
        UInt16(kVK_F9): "F9", UInt16(kVK_F10): "F10", UInt16(kVK_F11): "F11", UInt16(kVK_F12): "F12",
        UInt16(kVK_F13): "F13", UInt16(kVK_F14): "F14", UInt16(kVK_F15): "F15", UInt16(kVK_F16): "F16",
        UInt16(kVK_F17): "F17", UInt16(kVK_F18): "F18", UInt16(kVK_F19): "F19", UInt16(kVK_F20): "F20",
    ]

    var serialized: String {
        if isDisabled { return "off" }
        var parts: [String] = []
        if modifiers.contains(.maskControl)   { parts.append("ctrl") }
        if modifiers.contains(.maskAlternate) { parts.append("opt") }
        if modifiers.contains(.maskShift)     { parts.append("shift") }
        if modifiers.contains(.maskCommand)   { parts.append("cmd") }
        if let kc = keyCode { parts.append("key:\(kc)") }
        return parts.joined(separator: "+")
    }

    static func parse(_ raw: String) -> SwitchShortcut {
        let trimmed = raw.trimmingCharacters(in: .whitespacesAndNewlines)
        if trimmed == "off" { return .off }
        guard !trimmed.isEmpty else { return .ctrlShift }

        var mods: CGEventFlags = []
        var kc: UInt16?
        for token in trimmed.split(separator: "+").map(String.init) {
            switch token {
            case "ctrl":  mods.insert(.maskControl)
            case "opt":   mods.insert(.maskAlternate)
            case "shift": mods.insert(.maskShift)
            case "cmd":   mods.insert(.maskCommand)
            default:
                if token.hasPrefix("key:"), let parsed = UInt16(token.dropFirst(4)) {
                    kc = parsed
                } else {
                    return .ctrlShift
                }
            }
        }
        let result = SwitchShortcut(modifiers: mods, keyCode: kc)
        return result.isDisabled ? .ctrlShift : result
    }

    static func modifierCount(_ flags: CGEventFlags) -> Int {
        var count = 0
        if flags.contains(.maskControl)   { count += 1 }
        if flags.contains(.maskAlternate) { count += 1 }
        if flags.contains(.maskShift)     { count += 1 }
        if flags.contains(.maskCommand)   { count += 1 }
        return count
    }

    static func flags(from nsFlags: NSEvent.ModifierFlags) -> CGEventFlags {
        var flags: CGEventFlags = []
        if nsFlags.contains(.control) { flags.insert(.maskControl) }
        if nsFlags.contains(.shift)   { flags.insert(.maskShift) }
        if nsFlags.contains(.option)  { flags.insert(.maskAlternate) }
        if nsFlags.contains(.command) { flags.insert(.maskCommand) }
        return flags
    }

    private static func keyLabel(for keyCode: UInt16, using translator: KeyTranslator) -> String {
        if let special = specialKeyNames[keyCode] { return special }
        if let s = translator.translate(keyCode, shift: false, caps: false)?.trimmingCharacters(in: .whitespacesAndNewlines),
           !s.isEmpty,
           s.unicodeScalars.allSatisfy({ $0.value >= 0x21 && $0.value != 0x7F }) {
            return s.uppercased()
        }
        return "Key\(keyCode)"
    }

    func compactSymbols(using translator: KeyTranslator) -> String {
        if isDisabled { return "Off" }
        var out = ""
        if modifiers.contains(.maskControl)   { out += "⌃" }
        if modifiers.contains(.maskAlternate) { out += "⌥" }
        if modifiers.contains(.maskShift)     { out += "⇧" }
        if modifiers.contains(.maskCommand)   { out += "⌘" }
        if let kc = keyCode { out += Self.keyLabel(for: kc, using: translator) }
        return out
    }

    func readableTitle(using translator: KeyTranslator) -> String {
        if isDisabled { return "Off" }
        var parts: [String] = []
        if modifiers.contains(.maskControl)   { parts.append("Ctrl") }
        if modifiers.contains(.maskAlternate) { parts.append("Option") }
        if modifiers.contains(.maskShift)     { parts.append("Shift") }
        if modifiers.contains(.maskCommand)   { parts.append("Cmd") }
        if let kc = keyCode { parts.append(Self.keyLabel(for: kc, using: translator)) }
        return parts.joined(separator: " + ")
    }

    func menuTitle(using translator: KeyTranslator) -> String {
        if isDisabled { return "Off" }
        let readable = readableTitle(using: translator)
        if modifiers.isEmpty { return readable }
        return "\(readable) (\(compactSymbols(using: translator)))"
    }
}

// MARK: - Bộ điều khiển chính

final class IMEController: NSObject, NSApplicationDelegate {
    private(set) var isKhmer = false
    private var dict: [String: String] = [:]
    private var tap: CFMachPort?
    private var swallowed = Set<UInt16>()
    private let translator = KeyTranslator()
    private var images: [NSImage] = []          // 0 = EN, 1 = KH
    private var statusItem: NSStatusItem!
    private var panel: FloatingPanel?
    private var floatingView: FloatingView?
    private var lastApp: NSRunningApplication?
    private var permissionTimer: Timer?
    private let defaults = UserDefaults.standard
    private var shortcut: SwitchShortcut = .ctrlShift
    private var prevMods: CGEventFlags = []
    private var modTapArmed = false
    private var isRecordingShortcut = false
    private var mouseMonitors: [Any] = []
    private var hotKeyRef: EventHotKeyRef?
    private var hotKeyHandlerRef: EventHandlerRef?
    private var lastToggleTime: TimeInterval = 0

    private var supportDir: URL {
        FileManager.default.urls(for: .applicationSupportDirectory, in: .userDomainMask)[0]
            .appendingPathComponent("KhmerIME", isDirectory: true)
    }

    // MARK: Khởi động

    func applicationDidFinishLaunching(_ notification: Notification) {
        // Chỉ cho chạy một bản
        if let bid = Bundle.main.bundleIdentifier {
            let others = NSRunningApplication.runningApplications(withBundleIdentifier: bid)
                .filter { $0 != NSRunningApplication.current }
            if !others.isEmpty {
                NSApp.terminate(nil)
                return
            }
        }

        defaults.register(defaults: [
            "showFloating": true,
            "showDock": true,
            "floatingSize": 44,
            "switchShortcut": SwitchShortcut.ctrlShift.serialized,
        ])
        shortcut = SwitchShortcut.parse(defaults.string(forKey: "switchShortcut") ?? SwitchShortcut.ctrlShift.serialized)

        let globalMouse = NSEvent.addGlobalMonitorForEvents(
            matching: [.leftMouseDown, .rightMouseDown, .otherMouseDown]
        ) { [weak self] _ in
            self?.modTapArmed = false
        }
        if let globalMouse = globalMouse { mouseMonitors.append(globalMouse) }
        if let localMouse = NSEvent.addLocalMonitorForEvents(
            matching: [.leftMouseDown, .rightMouseDown, .otherMouseDown],
            handler: { [weak self] event in
                self?.modTapArmed = false
                return event
            }
        ) {
            mouseMonitors.append(localMouse)
        }
        if let globalFlags = NSEvent.addGlobalMonitorForEvents(
            matching: .flagsChanged
        ) { [weak self] event in
            guard let self = self, self.tap == nil, !self.isRecordingShortcut else { return }
            let mods = SwitchShortcut.flags(from: event.modifierFlags)
            self.processModifierFlagsChanged(mods: mods, keyCode: event.keyCode, isMousePressed: NSEvent.pressedMouseButtons != 0)
        } {
            mouseMonitors.append(globalFlags)
        }
        if let localFlags = NSEvent.addLocalMonitorForEvents(
            matching: .flagsChanged,
            handler: { [weak self] event in
                if let self = self, self.tap == nil, !self.isRecordingShortcut {
                    let mods = SwitchShortcut.flags(from: event.modifierFlags)
                    self.processModifierFlagsChanged(mods: mods, keyCode: event.keyCode, isMousePressed: NSEvent.pressedMouseButtons != 0)
                }
                return event
            }
        ) {
            mouseMonitors.append(localFlags)
        }
        if let globalKeyDown = NSEvent.addGlobalMonitorForEvents(
            matching: .keyDown
        ) { [weak self] _ in
            guard let self = self, self.tap == nil else { return }
            self.modTapArmed = false
        } {
            mouseMonitors.append(globalKeyDown)
        }
        if let localKeyDown = NSEvent.addLocalMonitorForEvents(
            matching: .keyDown,
            handler: { [weak self] event in
                if let self = self, self.tap == nil {
                    self.modTapArmed = false
                }
                return event
            }
        ) {
            mouseMonitors.append(localKeyDown)
        }

        images = [
            loadImage("en", fallbackText: "EN", color: NSColor(calibratedRed: 0.24, green: 0.25, blue: 0.29, alpha: 1)),
            loadImage("kh", fallbackText: "KH", color: NSColor(calibratedRed: 0.0, green: 0.35, blue: 0.71, alpha: 1)),
        ]

        setupStatusItem()
        trackFrontmostApp()
        applyDockPolicy()
        if defaults.bool(forKey: "showFloating") { showPanel() }

        NotificationCenter.default.addObserver(
            self, selector: #selector(screensChanged),
            name: NSApplication.didChangeScreenParametersNotification, object: nil)

        setupCarbonHotKeyHandler()
        updateRegisteredHotKey()
        startTap()
        updateIndicators()
        if let err = loadDict() { showAlert(err, style: .warning) }
    }

    func applicationWillTerminate(_ notification: Notification) {
        if let t = tap { CGEvent.tapEnable(tap: t, enable: false) }
        if let ref = hotKeyRef {
            UnregisterEventHotKey(ref)
            hotKeyRef = nil
        }
        if let handler = hotKeyHandlerRef {
            RemoveEventHandler(handler)
            hotKeyHandlerRef = nil
        }
        for monitor in mouseMonitors { NSEvent.removeMonitor(monitor) }
        mouseMonitors.removeAll()
    }

    // Click vào icon Dock khi app đang chạy
    func applicationShouldHandleReopen(_ sender: NSApplication, hasVisibleWindows flag: Bool) -> Bool {
        toggle()
        returnFocus()
        return false
    }

    // MARK: Chế độ

    func toggle() {
        performToggle()
    }

    private func toggleFromTap() {
        DispatchQueue.main.async { [weak self] in
            self?.performToggle()
        }
    }

    private func performToggle() {
        let now = ProcessInfo.processInfo.systemUptime
        if now - lastToggleTime < 0.15 { return }
        lastToggleTime = now

        isKhmer.toggle()
        if isKhmer && tap == nil {
            if AXIsProcessTrusted() {
                _ = createTap()
            } else {
                let opts = [kAXTrustedCheckOptionPrompt.takeUnretainedValue() as String: true] as CFDictionary
                _ = AXIsProcessTrustedWithOptions(opts)
            }
        }
        updateIndicators()
    }

    private func setupCarbonHotKeyHandler() {
        var spec = EventTypeSpec(eventClass: OSType(kEventClassKeyboard), eventKind: UInt32(kEventHotKeyPressed))
        let callback: EventHandlerUPP = { (_, _, _) -> OSStatus in
            DispatchQueue.main.async { ime.toggle() }
            return noErr
        }
        InstallEventHandler(GetApplicationEventTarget(), callback, 1, &spec, nil, &hotKeyHandlerRef)
    }

    private func updateRegisteredHotKey() {
        if let ref = hotKeyRef {
            UnregisterEventHotKey(ref)
            hotKeyRef = nil
        }
        guard !isRecordingShortcut, !shortcut.isDisabled, let kc = shortcut.keyCode else { return }
        var carbonMods: UInt32 = 0
        if shortcut.modifiers.contains(.maskCommand)   { carbonMods |= UInt32(cmdKey) }
        if shortcut.modifiers.contains(.maskShift)     { carbonMods |= UInt32(shiftKey) }
        if shortcut.modifiers.contains(.maskAlternate) { carbonMods |= UInt32(optionKey) }
        if shortcut.modifiers.contains(.maskControl)   { carbonMods |= UInt32(controlKey) }
        let hkID = EventHotKeyID(signature: OSType(0x4B48494D), id: 1)
        let status = RegisterEventHotKey(UInt32(kc), carbonMods, hkID, GetApplicationEventTarget(), 0, &hotKeyRef)
        if status != noErr {
            hotKeyRef = nil
        }
    }

    private func processModifierFlagsChanged(mods: CGEventFlags, keyCode: UInt16, isMousePressed: Bool) {
        let previous = prevMods
        prevMods = mods
        if isMousePressed ||
           ((keyCode == UInt16(kVK_CapsLock) || keyCode == UInt16(kVK_Function)) && mods == previous) {
            modTapArmed = false
            return
        }
        guard shortcut.isModifierOnly else {
            modTapArmed = false
            return
        }
        let target = shortcut.modifiers
        if mods.isEmpty {
            if modTapArmed {
                modTapArmed = false
                toggleFromTap()
            }
        } else if !mods.subtracting(target).isEmpty {
            modTapArmed = false
        } else if mods == target {
            if mods != previous && previous.subtracting(target).isEmpty {
                modTapArmed = true
            }
        } else if modTapArmed {
            modTapArmed = false
            toggleFromTap()
        }
    }

    private func updateIndicators() {
        let img = images[isKhmer ? 1 : 0]
        let tip: String
        if tap == nil {
            tip = "Khmer IME — cần cấp quyền Accessibility"
        } else if shortcut.isDisabled {
            tip = isKhmer ? "KH - Khmer (click để chuyển EN)" : "EN - English (click để chuyển KH)"
        } else {
            let sc = shortcut.readableTitle(using: translator)
            tip = isKhmer ? "KH - Khmer (\(sc) hoặc click để chuyển EN)" : "EN - English (\(sc) hoặc click để chuyển KH)"
        }
        if let button = statusItem?.button {
            button.image = sized(img, 18)
            button.toolTip = tip
        }
        NSApp.applicationIconImage = img
        floatingView?.image = img
        floatingView?.toolTip = tip
    }

    // MARK: Ảnh

    private func loadImage(_ name: String, fallbackText: String, color: NSColor) -> NSImage {
        // Ưu tiên ~/Library/Application Support/KhmerIME/<name>.png (đổi ảnh không cần build lại)
        if let img = NSImage(contentsOf: supportDir.appendingPathComponent("\(name).png")) { return img }
        if let url = Bundle.main.url(forResource: name, withExtension: "png"),
           let img = NSImage(contentsOf: url) { return img }
        return NSImage(size: NSSize(width: 256, height: 256), flipped: false) { rect in
            color.setFill()
            NSBezierPath(roundedRect: rect.insetBy(dx: 8, dy: 8), xRadius: 48, yRadius: 48).fill()
            let attrs: [NSAttributedString.Key: Any] = [
                .font: NSFont.boldSystemFont(ofSize: 110),
                .foregroundColor: NSColor.white,
            ]
            let s = fallbackText as NSString
            let sz = s.size(withAttributes: attrs)
            s.draw(at: NSPoint(x: (rect.width - sz.width) / 2, y: (rect.height - sz.height) / 2),
                   withAttributes: attrs)
            return true
        }
    }

    private func sized(_ img: NSImage, _ pt: CGFloat) -> NSImage {
        let copy = img.copy() as! NSImage
        copy.size = NSSize(width: pt, height: pt)
        return copy
    }

    // MARK: dict.json

    private func dictURL() -> URL? {
        let user = supportDir.appendingPathComponent("dict.json")
        if FileManager.default.fileExists(atPath: user.path) { return user }
        return Bundle.main.url(forResource: "dict", withExtension: "json")
    }

    /// Trả về thông báo lỗi, hoặc nil nếu thành công. Lỗi thì giữ nguyên từ điển cũ.
    private func loadDict() -> String? {
        guard let url = dictURL() else {
            return "Không tìm thấy dict.json.\nHãy đặt file vào:\n\(supportDir.path)/dict.json"
        }
        do {
            var data = try Data(contentsOf: url)
            if data.starts(with: [0xEF, 0xBB, 0xBF]) { data = Data(data.dropFirst(3)) }
            guard let obj = try JSONSerialization.jsonObject(with: data) as? [String: Any] else {
                return "dict.json phải là một object JSON { \"key\": \"value\", ... }"
            }
            var d: [String: String] = [:]
            for (k, v) in obj {
                if let s = v as? String, !k.isEmpty, !s.isEmpty { d[k] = s }
            }
            dict = d
            return nil
        } catch {
            return "Lỗi đọc \(url.path):\n\(error.localizedDescription)"
        }
    }

    // MARK: Event tap

    private func startTap() {
        let opts = [kAXTrustedCheckOptionPrompt.takeUnretainedValue() as String: true] as CFDictionary
        if AXIsProcessTrustedWithOptions(opts), createTap() { return }

        // Chưa có quyền: thử lại mỗi 2 giây cho tới khi người dùng cấp quyền
        permissionTimer?.invalidate()
        permissionTimer = Timer.scheduledTimer(withTimeInterval: 2, repeats: true) { [weak self] t in
            guard let self = self else { t.invalidate(); return }
            if AXIsProcessTrusted() && self.createTap() {
                t.invalidate()
                self.permissionTimer = nil
                self.updateIndicators()
            }
        }
    }

    private func createTap() -> Bool {
        if tap != nil { return true }
        let mask = (CGEventMask(1) << CGEventType.keyDown.rawValue) |
                   (CGEventMask(1) << CGEventType.keyUp.rawValue) |
                   (CGEventMask(1) << CGEventType.flagsChanged.rawValue)
        guard let t = CGEvent.tapCreate(tap: .cgSessionEventTap,
                                        place: .headInsertEventTap,
                                        options: .defaultTap,
                                        eventsOfInterest: mask,
                                        callback: tapCallback,
                                        userInfo: nil) else { return false }
        tap = t
        let source = CFMachPortCreateRunLoopSource(kCFAllocatorDefault, t, 0)
        CFRunLoopAddSource(CFRunLoopGetMain(), source, .commonModes)
        CGEvent.tapEnable(tap: t, enable: true)
        return true
    }

    func handle(proxy: CGEventTapProxy, type: CGEventType, event: CGEvent) -> Unmanaged<CGEvent>? {
        let pass = Unmanaged.passUnretained(event)

        // macOS tự tắt tap nếu callback chậm -> bật lại
        if type == .tapDisabledByTimeout || type == .tapDisabledByUserInput {
            if let t = tap { CGEvent.tapEnable(tap: t, enable: true) }
            modTapArmed = false
            prevMods = []
            return pass
        }
        if event.getIntegerValueField(.eventSourceUserData) == kMarker { return pass }
        if isRecordingShortcut {
            modTapArmed = false
            return pass
        }

        let keyCode = UInt16(truncatingIfNeeded: event.getIntegerValueField(.keyboardEventKeycode))
        let flags = event.flags
        let mods = flags.intersection(SwitchShortcut.relevantFlags)

        if type == .flagsChanged {
            processModifierFlagsChanged(mods: mods, keyCode: keyCode, isMousePressed: NSEvent.pressedMouseButtons != 0)
            return pass
        }

        // Key-up: chỉ nuốt nếu key-down tương ứng đã bị nuốt
        if type == .keyUp {
            return swallowed.remove(keyCode) != nil ? nil : pass
        }
        guard type == .keyDown else { return pass }

        modTapArmed = false

        if let targetKey = shortcut.keyCode, keyCode == targetKey && mods == shortcut.modifiers {
            if event.getIntegerValueField(.keyboardEventAutorepeat) == 0 {
                toggleFromTap()
            }
            swallowed.insert(keyCode)
            return nil
        }

        guard isKhmer else { return pass }

        // Giữ nguyên mọi phím tắt Cmd / Ctrl / Option
        if flags.contains(.maskCommand) || flags.contains(.maskControl) || flags.contains(.maskAlternate) {
            return pass
        }
        // Ô mật khẩu (Secure Input): không can thiệp
        if IsSecureEventInputEnabled() { return pass }

        guard let value = lookup(keyCode,
                                 shift: flags.contains(.maskShift),
                                 caps: flags.contains(.maskAlphaShift)) else { return pass }

        swallowed.insert(keyCode)
        post(value, proxy: proxy)
        return nil
    }

    private func lookup(_ keyCode: UInt16, shift: Bool, caps: Bool) -> String? {
        // Phím chữ cái: cùng quy ước khóa như bản Windows (a, SHIFT_A, CAP_A, CAP_SHIFT_A)
        if let base = translator.translate(keyCode, shift: false, caps: false),
           base.unicodeScalars.count == 1,
           let ch = base.unicodeScalars.first,
           ch.value >= 0x61 && ch.value <= 0x7A {
            let lower = String(ch)
            let upper = lower.uppercased()
            let primary: String
            let fallback: String
            switch (caps, shift) {
            case (false, false): primary = lower;                 fallback = lower
            case (false, true):  primary = "SHIFT_" + upper;      fallback = upper
            case (true, false):  primary = "CAP_" + upper;        fallback = upper
            case (true, true):   primary = "CAP_SHIFT_" + upper;  fallback = lower
            }
            return dict[primary] ?? dict[fallback]
        }
        // Phím khác: tra theo ký tự mà layout sinh ra
        guard let s = translator.translate(keyCode, shift: shift, caps: caps), !s.isEmpty else { return nil }
        return dict[s]
    }

    private func post(_ text: String, proxy: CGEventTapProxy) {
        let units = Array(text.utf16)
        let source = CGEventSource(stateID: .privateState)
        var i = 0
        while i < units.count {
            // Mỗi sự kiện chứa tối đa ~20 code unit
            let chunk = Array(units[i ..< Swift.min(i + 20, units.count)])
            for down in [true, false] {
                guard let e = CGEvent(keyboardEventSource: source, virtualKey: 0, keyDown: down) else { continue }
                e.flags = []
                e.keyboardSetUnicodeString(stringLength: chunk.count, unicodeString: chunk)
                e.setIntegerValueField(.eventSourceUserData, value: kMarker)
                e.tapPostEvent(proxy)
            }
            i += 20
        }
    }

    // MARK: Focus

    private func trackFrontmostApp() {
        let me = ProcessInfo.processInfo.processIdentifier
        if let front = NSWorkspace.shared.frontmostApplication, front.processIdentifier != me {
            lastApp = front
        }
        NSWorkspace.shared.notificationCenter.addObserver(
            forName: NSWorkspace.didActivateApplicationNotification, object: nil, queue: .main
        ) { [weak self] note in
            guard let app = note.userInfo?[NSWorkspace.applicationUserInfoKey] as? NSRunningApplication,
                  app.processIdentifier != me else { return }
            self?.lastApp = app
        }
    }

    private func returnFocus() {
        guard let app = lastApp, !app.isTerminated else { return }
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) {
            app.activate(options: [])
        }
    }

    private func activateSelf() {
        if #available(macOS 14.0, *) {
            NSApp.activate()
        } else {
            NSApp.activate(ignoringOtherApps: true)
        }
    }

    private func showAlert(_ text: String, style: NSAlert.Style) {
        activateSelf()
        let alert = NSAlert()
        alert.messageText = "Khmer IME"
        alert.informativeText = text
        alert.alertStyle = style
        alert.runModal()
        returnFocus()
    }

    // MARK: Thanh menu

    private func setupStatusItem() {
        statusItem = NSStatusBar.system.statusItem(withLength: NSStatusItem.squareLength)
        if let button = statusItem.button {
            button.target = self
            button.action = #selector(statusClicked(_:))
            button.sendAction(on: [.leftMouseUp, .rightMouseUp])
        }
    }

    @objc private func statusClicked(_ sender: Any?) {
        let event = NSApp.currentEvent
        let isMenuClick = event?.type == .rightMouseUp || (event?.modifierFlags.contains(.control) ?? false)
        if isMenuClick {
            statusItem.menu = buildMenu()
            statusItem.button?.performClick(nil)
            statusItem.menu = nil
        } else {
            toggle()
        }
    }

    // MARK: Dock

    private func applyDockPolicy() {
        NSApp.setActivationPolicy(defaults.bool(forKey: "showDock") ? .regular : .accessory)
        updateIndicators()
    }

    // MARK: Icon nổi

    private func floatingSize() -> CGFloat {
        let s = defaults.integer(forKey: "floatingSize")
        return CGFloat((24...128).contains(s) ? s : 44)
    }

    private func clampedOrigin(_ origin: NSPoint?, size: CGFloat) -> NSPoint {
        var o: NSPoint
        if let origin = origin {
            o = origin
        } else if defaults.bool(forKey: "floatingPosSet") {
            o = NSPoint(x: defaults.double(forKey: "floatingX"), y: defaults.double(forKey: "floatingY"))
        } else {
            let vf = NSScreen.main?.visibleFrame ?? NSRect(x: 0, y: 0, width: 800, height: 600)
            o = NSPoint(x: vf.maxX - size * 1.5, y: vf.minY + size * 0.5)
        }
        let center = NSPoint(x: o.x + size / 2, y: o.y + size / 2)
        let screen = NSScreen.screens.first { $0.frame.contains(center) } ?? NSScreen.main
        if let vf = screen?.visibleFrame {
            o.x = Swift.max(vf.minX, Swift.min(o.x, vf.maxX - size))
            o.y = Swift.max(vf.minY, Swift.min(o.y, vf.maxY - size))
        }
        return o
    }

    private func showPanel() {
        guard panel == nil else { return }
        let size = floatingSize()
        let origin = clampedOrigin(nil, size: size)

        let p = FloatingPanel(contentRect: NSRect(origin: origin, size: NSSize(width: size, height: size)),
                              styleMask: [.borderless, .nonactivatingPanel],
                              backing: .buffered, defer: false)
        p.isOpaque = false
        p.backgroundColor = .clear
        p.hasShadow = true
        p.level = .floating
        p.hidesOnDeactivate = false
        p.isReleasedWhenClosed = false
        p.collectionBehavior = [.canJoinAllSpaces, .stationary, .fullScreenAuxiliary, .ignoresCycle]

        let v = FloatingView(frame: NSRect(origin: .zero, size: p.frame.size))
        v.autoresizingMask = [.width, .height]
        v.image = images[isKhmer ? 1 : 0]
        v.onClick = { [weak self] in self?.toggle() }
        v.onMoved = { [weak self] in self?.panelMoved() }
        v.menuProvider = { [weak self] in self?.buildMenu() ?? NSMenu() }
        p.contentView = v

        p.orderFrontRegardless()
        panel = p
        floatingView = v
        updateIndicators()
    }

    private func hidePanel() {
        panel?.orderOut(nil)
        panel = nil
        floatingView = nil
    }

    private func panelMoved() {
        guard let p = panel else { return }
        let o = clampedOrigin(p.frame.origin, size: p.frame.width)
        p.setFrameOrigin(o)
        defaults.set(true, forKey: "floatingPosSet")
        defaults.set(Double(o.x), forKey: "floatingX")
        defaults.set(Double(o.y), forKey: "floatingY")
    }

    @objc private func screensChanged() {
        guard let p = panel else { return }
        p.setFrameOrigin(clampedOrigin(p.frame.origin, size: p.frame.width))
    }

    private func setFloatingSize(_ size: Int) {
        defaults.set(size, forKey: "floatingSize")
        guard let p = panel else { return }
        let s = CGFloat(size)
        let o = clampedOrigin(p.frame.origin, size: s)
        p.setFrame(NSRect(origin: o, size: NSSize(width: s, height: s)), display: true)
    }

    // MARK: Menu

    private func buildMenu() -> NSMenu {
        let menu = NSMenu()
        menu.autoenablesItems = false
        let showFloating = defaults.bool(forKey: "showFloating")

        let switchTitle = shortcut.isDisabled
            ? (isKhmer ? "Switch to EN" : "Switch to KH")
            : "\(isKhmer ? "Switch to EN" : "Switch to KH") (\(shortcut.compactSymbols(using: translator)))"
        addItem(menu, switchTitle, #selector(menuToggle))

        let shortcutMenu = NSMenu()
        shortcutMenu.autoenablesItems = false
        for (idx, preset) in SwitchShortcut.presets.enumerated() {
            let item = addItem(shortcutMenu, preset.menuTitle(using: translator),
                               #selector(menuSelectPreset(_:)), on: shortcut == preset)
            item.tag = idx
        }
        shortcutMenu.addItem(.separator())
        let isCustom = !shortcut.isDisabled && !SwitchShortcut.presets.contains(shortcut)
        let customTitle = isCustom
            ? "Custom: \(shortcut.menuTitle(using: translator))…"
            : "Custom shortcut…"
        addItem(shortcutMenu, customTitle, #selector(menuRecordCustomShortcut), on: isCustom)
        shortcutMenu.addItem(.separator())
        addItem(shortcutMenu, "Off", #selector(menuDisableShortcut), on: shortcut.isDisabled)

        let shortcutItem = NSMenuItem(title: "Switch shortcut", action: nil, keyEquivalent: "")
        shortcutItem.submenu = shortcutMenu
        menu.addItem(shortcutItem)

        menu.addItem(.separator())
        addItem(menu, "Show floating icon", #selector(menuToggleFloating), on: showFloating)
        addItem(menu, "Show Dock icon", #selector(menuToggleDock), on: defaults.bool(forKey: "showDock"))

        let sizeMenu = NSMenu()
        sizeMenu.autoenablesItems = false
        let current = Int(floatingSize())
        for (title, value) in [("Small", 32), ("Medium", 44), ("Large", 64)] {
            let item = addItem(sizeMenu, title, #selector(menuSetSize(_:)), on: current == value)
            item.tag = value
        }
        let sizeItem = NSMenuItem(title: "Floating icon size", action: nil, keyEquivalent: "")
        sizeItem.submenu = sizeMenu
        sizeItem.isEnabled = showFloating
        menu.addItem(sizeItem)
        addItem(menu, "Reset icon position", #selector(menuResetPosition), enabled: showFloating)

        menu.addItem(.separator())
        addItem(menu, "Open dict folder", #selector(menuOpenDictFolder))
        addItem(menu, "Reload dict.json", #selector(menuReload))
        if tap == nil {
            addItem(menu, "Open Accessibility settings…", #selector(menuOpenAccessibility))
        }
        menu.addItem(.separator())
        addItem(menu, "Quit Khmer IME", #selector(menuQuit))
        return menu
    }

    @discardableResult
    private func addItem(_ menu: NSMenu, _ title: String, _ action: Selector,
                         on: Bool = false, enabled: Bool = true) -> NSMenuItem {
        let item = NSMenuItem(title: title, action: action, keyEquivalent: "")
        item.target = self
        item.state = on ? .on : .off
        item.isEnabled = enabled
        menu.addItem(item)
        return item
    }

    @objc private func menuToggle() { toggle() }

    private func applyShortcut(_ newShortcut: SwitchShortcut) {
        shortcut = newShortcut
        defaults.set(newShortcut.serialized, forKey: "switchShortcut")
        modTapArmed = false
        updateRegisteredHotKey()
        updateIndicators()
    }

    @objc private func menuSelectPreset(_ sender: NSMenuItem) {
        guard SwitchShortcut.presets.indices.contains(sender.tag) else { return }
        applyShortcut(SwitchShortcut.presets[sender.tag])
    }

    @objc private func menuDisableShortcut() {
        applyShortcut(.off)
    }

    @objc private func recorderCancel() {
        NSApp.stopModal(withCode: .cancel)
    }

    @objc private func recorderSave() {
        NSApp.stopModal(withCode: .OK)
    }

    @objc private func menuRecordCustomShortcut() {
        guard !isRecordingShortcut else { return }
        isRecordingShortcut = true
        modTapArmed = false
        updateRegisteredHotKey()
        activateSelf()

        let window = NSWindow(
            contentRect: NSRect(x: 0, y: 0, width: 360, height: 195),
            styleMask: [.titled],
            backing: .buffered,
            defer: false
        )
        window.title = "Khmer IME"
        window.level = .floating
        window.isReleasedWhenClosed = false
        window.center()

        final class ModalCloseDelegate: NSObject, NSWindowDelegate {
            func windowWillClose(_ notification: Notification) {
                NSApp.stopModal(withCode: .cancel)
            }
        }
        let closeDelegate = ModalCloseDelegate()
        window.delegate = closeDelegate

        let content = NSView(frame: NSRect(x: 0, y: 0, width: 360, height: 195))
        window.contentView = content

        let heading = NSTextField(labelWithString: "Record Switch Shortcut")
        heading.font = NSFont.systemFont(ofSize: 13, weight: .semibold)
        heading.frame = NSRect(x: 20, y: 158, width: 320, height: 20)
        content.addSubview(heading)

        let desc = NSTextField(wrappingLabelWithString: "Press ⌃, ⌥, or ⌘ with a key (e.g. ⌥Z), or tap two modifiers together (e.g. ⌃⇧).")
        desc.font = NSFont.systemFont(ofSize: 11.5)
        desc.textColor = .secondaryLabelColor
        desc.frame = NSRect(x: 20, y: 120, width: 320, height: 34)
        content.addSubview(desc)

        let box = NSBox(frame: NSRect(x: 20, y: 72, width: 320, height: 40))
        box.boxType = .custom
        box.cornerRadius = 8
        box.borderWidth = 1.5
        box.borderColor = .controlAccentColor
        box.fillColor = .controlBackgroundColor
        content.addSubview(box)

        let captureLabel = NSTextField(labelWithString: "Press shortcut…")
        captureLabel.alignment = .center
        captureLabel.font = NSFont.systemFont(ofSize: 15, weight: .medium)
        captureLabel.frame = NSRect(x: 8, y: 9, width: 304, height: 22)
        box.contentView?.addSubview(captureLabel)

        let hintLabel = NSTextField(labelWithString: "Current: \(shortcut.menuTitle(using: translator))  •  Esc to cancel")
        hintLabel.font = NSFont.systemFont(ofSize: 11)
        hintLabel.textColor = .secondaryLabelColor
        hintLabel.lineBreakMode = .byTruncatingTail
        hintLabel.frame = NSRect(x: 20, y: 48, width: 320, height: 16)
        content.addSubview(hintLabel)

        let saveBtn = NSButton(title: "Save", target: self, action: #selector(recorderSave))
        saveBtn.bezelStyle = .rounded
        saveBtn.isEnabled = false
        saveBtn.frame = NSRect(x: 266, y: 12, width: 74, height: 28)
        content.addSubview(saveBtn)

        let cancelBtn = NSButton(title: "Cancel", target: self, action: #selector(recorderCancel))
        cancelBtn.bezelStyle = .rounded
        cancelBtn.frame = NSRect(x: 184, y: 12, width: 76, height: 28)
        content.addSubview(cancelBtn)

        var pendingPeakMods: CGEventFlags = []
        var keyPressedDuringHold = false
        var captured: SwitchShortcut?

        let monitor = NSEvent.addLocalMonitorForEvents(matching: [.keyDown, .flagsChanged]) { [weak self] event in
            guard let self = self else { return event }
            if event.type == .keyDown {
                let mods = SwitchShortcut.flags(from: event.modifierFlags)
                let kc = event.keyCode
                if kc == UInt16(kVK_Escape) && mods.isEmpty {
                    NSApp.stopModal(withCode: .cancel)
                    return nil
                }
                if (kc == UInt16(kVK_Return) || kc == UInt16(kVK_ANSI_KeypadEnter)) && mods.isEmpty {
                    if captured != nil {
                        NSApp.stopModal(withCode: .OK)
                    }
                    return nil
                }
                if event.isARepeat { return nil }

                keyPressedDuringHold = true
                pendingPeakMods = []

                let hasPrimaryMod = !mods.intersection([.maskControl, .maskAlternate, .maskCommand]).isEmpty
                let isFnKey = SwitchShortcut.functionKeyCodes.contains(kc)
                let isShiftSpace = (mods == .maskShift && kc == UInt16(kVK_Space))

                if hasPrimaryMod || isFnKey || isShiftSpace {
                    let next = SwitchShortcut(modifiers: mods, keyCode: kc)
                    captured = next
                    captureLabel.stringValue = next.menuTitle(using: self.translator)
                    hintLabel.textColor = .secondaryLabelColor
                    hintLabel.stringValue = "Press Return or click Save to apply"
                    saveBtn.isEnabled = true
                } else {
                    hintLabel.textColor = .systemOrange
                    hintLabel.stringValue = "Include ⌃, ⌥, or ⌘ — or tap 2 modifiers like ⌃⇧"
                }
                return nil
            }

            if event.type == .flagsChanged {
                let mods = SwitchShortcut.flags(from: event.modifierFlags)
                if mods.isEmpty {
                    if !keyPressedDuringHold && SwitchShortcut.modifierCount(pendingPeakMods) >= 2 {
                        let next = SwitchShortcut(modifiers: pendingPeakMods, keyCode: nil)
                        captured = next
                        captureLabel.stringValue = next.menuTitle(using: self.translator)
                        hintLabel.textColor = .secondaryLabelColor
                        hintLabel.stringValue = "Press Return or click Save to apply"
                        saveBtn.isEnabled = true
                    } else {
                        captureLabel.stringValue = captured?.menuTitle(using: self.translator) ?? "Press shortcut…"
                    }
                    pendingPeakMods = []
                    keyPressedDuringHold = false
                } else if !keyPressedDuringHold {
                    if !mods.subtracting(pendingPeakMods).isEmpty {
                        pendingPeakMods = mods
                    }
                    let preview = SwitchShortcut(modifiers: mods, keyCode: nil).compactSymbols(using: self.translator)
                    captureLabel.stringValue = "\(preview)…"
                }
                return event
            }

            return event
        }

        let response = NSApp.runModal(for: window)
        if let monitor = monitor { NSEvent.removeMonitor(monitor) }
        window.orderOut(nil)
        isRecordingShortcut = false
        modTapArmed = false
        updateRegisteredHotKey()

        if response == .OK, let captured = captured {
            applyShortcut(captured)
        }
        returnFocus()
    }

    @objc private func menuToggleFloating() {
        let show = !defaults.bool(forKey: "showFloating")
        defaults.set(show, forKey: "showFloating")
        if show { showPanel() } else { hidePanel() }
    }

    @objc private func menuToggleDock() {
        defaults.set(!defaults.bool(forKey: "showDock"), forKey: "showDock")
        applyDockPolicy()
    }

    @objc private func menuSetSize(_ sender: NSMenuItem) { setFloatingSize(sender.tag) }

    @objc private func menuResetPosition() {
        defaults.set(false, forKey: "floatingPosSet")
        guard let p = panel else { return }
        p.setFrameOrigin(clampedOrigin(nil, size: p.frame.width))
    }

    @objc private func menuOpenDictFolder() {
        let fm = FileManager.default
        try? fm.createDirectory(at: supportDir, withIntermediateDirectories: true)
        let target = supportDir.appendingPathComponent("dict.json")
        // Lần đầu: chép dict.json mặc định từ trong app ra để người dùng sửa
        if !fm.fileExists(atPath: target.path),
           let bundled = Bundle.main.url(forResource: "dict", withExtension: "json") {
            try? fm.copyItem(at: bundled, to: target)
        }
        if fm.fileExists(atPath: target.path) {
            NSWorkspace.shared.activateFileViewerSelecting([target])
        } else {
            NSWorkspace.shared.open(supportDir)
        }
    }

    @objc private func menuReload() {
        if let err = loadDict() {
            showAlert(err + "\n\nGiữ nguyên từ điển cũ.", style: .critical)
        } else {
            showAlert("Đã nạp lại dict.json thành công (\(dict.count) mục).", style: .informational)
        }
    }

    @objc private func menuOpenAccessibility() {
        if let url = URL(string: "x-apple.systempreferences:com.apple.preference.security?Privacy_Accessibility") {
            NSWorkspace.shared.open(url)
        }
    }

    @objc private func menuQuit() { NSApp.terminate(nil) }
}

// MARK: - main

let ime = IMEController()

// Callback C cho event tap (không được capture biến -> gọi qua biến toàn cục `ime`)
private func tapCallback(proxy: CGEventTapProxy, type: CGEventType, event: CGEvent,
                         refcon: UnsafeMutableRawPointer?) -> Unmanaged<CGEvent>? {
    return ime.handle(proxy: proxy, type: type, event: event)
}

let app = NSApplication.shared
app.delegate = ime
app.run()
