using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Khmer IME")]
[assembly: AssemblyProduct("Khmer IME")]
[assembly: AssemblyVersion("1.0.1.0")]
[assembly: AssemblyFileVersion("1.0.1.0")]

namespace KhmerIME
{
    internal static class Program
    {
        private static Mutex _instanceMutex;

        [STAThread]
        private static void Main()
        {
            bool createdNew;
            _instanceMutex = new Mutex(true, "Local\\OrgNextOcrKhmerIME_SingleInstance", out createdNew);
            if (!createdNew)
            {
                return;
            }

            try
            {
                NativeMethods.SetProcessDPIAware();
            }
            catch
            {
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (IMEContext context = new IMEContext())
            {
                Application.Run(context);
            }

            GC.KeepAlive(_instanceMutex);
        }
    }

    internal static class NativeMethods
    {
        public const int WH_KEYBOARD_LL = 13;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const int WM_MOUSEACTIVATE = 0x0021;
        public const int WM_HOTKEY = 0x0312;
        public const int MA_NOACTIVATE = 3;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_WIN = 0x0008;
        public const uint MOD_NOREPEAT = 0x4000;

        public const int VK_OEM_1 = 0xBA;
        public const int VK_OEM_PLUS = 0xBB;
        public const int VK_OEM_COMMA = 0xBC;
        public const int VK_OEM_MINUS = 0xBD;
        public const int VK_OEM_PERIOD = 0xBE;
        public const int VK_OEM_2 = 0xBF;
        public const int VK_OEM_3 = 0xC0;
        public const int VK_OEM_4 = 0xDB;
        public const int VK_OEM_5 = 0xDC;
        public const int VK_OEM_6 = 0xDD;
        public const int VK_OEM_7 = 0xDE;

        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;

        public const uint INPUT_KEYBOARD = 1;
        public const uint KEYEVENTF_KEYUP = 0x0002;
        public const uint KEYEVENTF_UNICODE = 0x0004;

        public const uint MAPVK_VK_TO_CHAR = 2;

        public const int VK_BACK = 0x08;
        public const int VK_TAB = 0x09;
        public const int VK_RETURN = 0x0D;
        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;
        public const int VK_CAPITAL = 0x14;
        public const int VK_ESCAPE = 0x1B;
        public const int VK_SPACE = 0x20;
        public const int VK_PRIOR = 0x21;
        public const int VK_NEXT = 0x22;
        public const int VK_END = 0x23;
        public const int VK_HOME = 0x24;
        public const int VK_LEFT = 0x25;
        public const int VK_UP = 0x26;
        public const int VK_RIGHT = 0x27;
        public const int VK_DOWN = 0x28;
        public const int VK_INSERT = 0x2D;
        public const int VK_DELETE = 0x2E;
        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;
        public const int VK_F1 = 0x70;
        public const int VK_F24 = 0x87;
        public const int VK_LSHIFT = 0xA0;
        public const int VK_RSHIFT = 0xA1;
        public const int VK_LCONTROL = 0xA2;
        public const int VK_RCONTROL = 0xA3;
        public const int VK_LMENU = 0xA4;
        public const int VK_RMENU = 0xA5;

        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;
        public const int ULW_ALPHA = 0x02;

        public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        public delegate void WinEventDelegate(
            IntPtr hWinEventHook,
            uint eventType,
            IntPtr hwnd,
            int idObject,
            int idChild,
            uint dwEventThread,
            uint dwmsEventTime);

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public INPUTUNION u;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct INPUTUNION
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
            public POINT(int x, int y)
            {
                this.x = x;
                this.y = y;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int cx;
            public int cy;
            public SIZE(int cx, int cy)
            {
                this.cx = cx;
                this.cy = cy;
            }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern short GetKeyState(int nVirtKey);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern IntPtr GetKeyboardLayout(uint idThread);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int ToUnicodeEx(
            uint wVirtKey,
            uint wScanCode,
            byte[] lpKeyState,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pwszBuff,
            int cchBuff,
            uint wFlags,
            IntPtr dwhkl);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        public static extern IntPtr SetWinEventHook(
            uint eventMin,
            uint eventMax,
            IntPtr hmodWinEventProc,
            WinEventDelegate lpfnWinEventProc,
            uint idProcess,
            uint idThread,
            uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UpdateLayeredWindow(
            IntPtr hwnd,
            IntPtr hdcDst,
            ref POINT pptDst,
            ref SIZE psize,
            IntPtr hdcSrc,
            ref POINT pprSrc,
            int crKey,
            ref BLENDFUNCTION pblend,
            int dwFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr handle);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    }

    internal sealed class HotKeyWindow : NativeWindow, IDisposable
    {
        public Action OnHotKey;

        public HotKeyWindow()
        {
            CreateHandle(new CreateParams());
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY && OnHotKey != null)
            {
                OnHotKey();
            }
            base.WndProc(ref m);
        }

        public void Dispose()
        {
            if (Handle != IntPtr.Zero)
            {
                DestroyHandle();
            }
        }
    }

    internal static class SimpleJsonDict
    {
        public static Dictionary<string, string> Parse(byte[] bytes)
        {
            if (bytes == null)
            {
                throw new FormatException("Empty JSON data.");
            }
            int offset = 0;
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                offset = 3;
            }
            string text = Encoding.UTF8.GetString(bytes, offset, bytes.Length - offset);
            Parser parser = new Parser(text);
            return parser.ParseObject();
        }

        private sealed class Parser
        {
            private readonly string _s;
            private int _i;

            public Parser(string s)
            {
                _s = s;
                _i = 0;
            }

            public Dictionary<string, string> ParseObject()
            {
                SkipWs();
                if (!Consume('{'))
                {
                    throw new FormatException("dict.json must be a JSON object { \"key\": \"value\", ... }");
                }

                Dictionary<string, string> dict = new Dictionary<string, string>(StringComparer.Ordinal);
                SkipWs();
                if (Peek() == '}')
                {
                    _i++;
                    return dict;
                }

                while (true)
                {
                    SkipWs();
                    string key = ParseString();
                    SkipWs();
                    if (!Consume(':'))
                    {
                        throw new FormatException("Expected ':' in JSON object.");
                    }
                    SkipWs();

                    string strVal;
                    if (Peek() == '"')
                    {
                        strVal = ParseString();
                        if (key.Length > 0 && strVal.Length > 0)
                        {
                            dict[key] = strVal;
                        }
                    }
                    else
                    {
                        SkipValue();
                    }

                    SkipWs();
                    if (Consume(','))
                    {
                        continue;
                    }
                    if (Consume('}'))
                    {
                        break;
                    }
                    throw new FormatException("Expected ',' or '}' in JSON object.");
                }

                return dict;
            }

            private string ParseString()
            {
                if (!Consume('"'))
                {
                    throw new FormatException("Expected '\"' in JSON string.");
                }

                StringBuilder sb = new StringBuilder();
                while (_i < _s.Length)
                {
                    char c = _s[_i++];
                    if (c == '"')
                    {
                        return sb.ToString();
                    }
                    if (c == '\\')
                    {
                        if (_i >= _s.Length)
                        {
                            throw new FormatException("Unterminated escape in JSON string.");
                        }
                        char esc = _s[_i++];
                        switch (esc)
                        {
                            case '"': sb.Append('"'); break;
                            case '\\': sb.Append('\\'); break;
                            case '/': sb.Append('/'); break;
                            case 'b': sb.Append('\b'); break;
                            case 'f': sb.Append('\f'); break;
                            case 'n': sb.Append('\n'); break;
                            case 'r': sb.Append('\r'); break;
                            case 't': sb.Append('\t'); break;
                            case 'u':
                                if (_i + 4 > _s.Length)
                                {
                                    throw new FormatException("Invalid \\uXXXX escape in JSON string.");
                                }
                                ushort code = ushort.Parse(_s.Substring(_i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                                _i += 4;
                                sb.Append((char)code);
                                break;
                            default:
                                throw new FormatException("Invalid escape sequence in JSON string.");
                        }
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }

                throw new FormatException("Unterminated JSON string.");
            }

            private void SkipValue()
            {
                SkipWs();
                char c = Peek();
                if (c == '"')
                {
                    ParseString();
                }
                else if (c == '{')
                {
                    _i++;
                    SkipWs();
                    if (Peek() == '}')
                    {
                        _i++;
                        return;
                    }
                    while (true)
                    {
                        SkipWs();
                        ParseString();
                        SkipWs();
                        if (!Consume(':'))
                        {
                            throw new FormatException("Expected ':' in nested JSON object.");
                        }
                        SkipValue();
                        SkipWs();
                        if (Consume(','))
                        {
                            continue;
                        }
                        if (Consume('}'))
                        {
                            break;
                        }
                        throw new FormatException("Malformed nested JSON object.");
                    }
                }
                else if (c == '[')
                {
                    _i++;
                    SkipWs();
                    if (Peek() == ']')
                    {
                        _i++;
                        return;
                    }
                    while (true)
                    {
                        SkipValue();
                        SkipWs();
                        if (Consume(','))
                        {
                            continue;
                        }
                        if (Consume(']'))
                        {
                            break;
                        }
                        throw new FormatException("Malformed JSON array.");
                    }
                }
                else
                {
                    while (_i < _s.Length)
                    {
                        char ch = _s[_i];
                        if (ch == ',' || ch == '}' || ch == ']' || char.IsWhiteSpace(ch))
                        {
                            break;
                        }
                        _i++;
                    }
                }
            }

            private void SkipWs()
            {
                while (_i < _s.Length && char.IsWhiteSpace(_s[_i]))
                {
                    _i++;
                }
            }

            private char Peek()
            {
                return _i < _s.Length ? _s[_i] : '\0';
            }

            private bool Consume(char expected)
            {
                if (_i < _s.Length && _s[_i] == expected)
                {
                    _i++;
                    return true;
                }
                return false;
            }
        }
    }

    internal struct SwitchShortcut : IEquatable<SwitchShortcut>
    {
        public const int ModCtrl = 1;
        public const int ModAlt = 2;
        public const int ModShift = 4;
        public const int ModWin = 8;
        public const int AllMods = ModCtrl | ModAlt | ModShift | ModWin;

        public readonly int Modifiers;
        public readonly int KeyCode;

        public SwitchShortcut(int modifiers, int keyCode)
        {
            Modifiers = modifiers & AllMods;
            KeyCode = keyCode;
        }

        public bool IsDisabled
        {
            get { return Modifiers == 0 && KeyCode == 0; }
        }

        public bool IsModifierOnly
        {
            get { return Modifiers != 0 && KeyCode == 0; }
        }

        public static readonly SwitchShortcut Off = new SwitchShortcut(0, 0);
        public static readonly SwitchShortcut CtrlShift = new SwitchShortcut(ModCtrl | ModShift, 0);
        public static readonly SwitchShortcut AltShift = new SwitchShortcut(ModAlt | ModShift, 0);
        public static readonly SwitchShortcut CtrlSpace = new SwitchShortcut(ModCtrl, NativeMethods.VK_SPACE);
        public static readonly SwitchShortcut AltSpace = new SwitchShortcut(ModAlt, NativeMethods.VK_SPACE);
        public static readonly SwitchShortcut AltZ = new SwitchShortcut(ModAlt, 0x5A);

        public static readonly SwitchShortcut[] Presets = new SwitchShortcut[]
        {
            CtrlShift,
            AltShift,
            CtrlSpace,
            AltSpace,
            AltZ
        };

        public static bool IsFunctionKey(int vkCode)
        {
            return vkCode >= NativeMethods.VK_F1 && vkCode <= NativeMethods.VK_F24;
        }

        public static int ModifierCount(int mods)
        {
            int count = 0;
            if ((mods & ModCtrl) != 0) count++;
            if ((mods & ModAlt) != 0) count++;
            if ((mods & ModShift) != 0) count++;
            if ((mods & ModWin) != 0) count++;
            return count;
        }

        public string Serialize()
        {
            if (IsDisabled)
            {
                return "off";
            }
            List<string> parts = new List<string>();
            if ((Modifiers & ModCtrl) != 0) parts.Add("ctrl");
            if ((Modifiers & ModAlt) != 0) parts.Add("alt");
            if ((Modifiers & ModShift) != 0) parts.Add("shift");
            if ((Modifiers & ModWin) != 0) parts.Add("win");
            if (KeyCode > 0) parts.Add("key:" + KeyCode.ToString(CultureInfo.InvariantCulture));
            return string.Join("+", parts.ToArray());
        }

        public static SwitchShortcut Parse(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return CtrlShift;
            }
            string trimmed = raw.Trim().ToLowerInvariant();
            if (trimmed == "off")
            {
                return Off;
            }
            if (trimmed.Length == 0)
            {
                return CtrlShift;
            }

            int mods = 0;
            int vk = 0;
            string[] tokens = trimmed.Split('+');
            for (int i = 0; i < tokens.Length; i++)
            {
                string t = tokens[i];
                if (t == "ctrl") mods |= ModCtrl;
                else if (t == "alt") mods |= ModAlt;
                else if (t == "shift") mods |= ModShift;
                else if (t == "win") mods |= ModWin;
                else if (t.StartsWith("key:", StringComparison.Ordinal))
                {
                    int parsed;
                    if (int.TryParse(t.Substring(4), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed) && parsed > 0)
                    {
                        vk = parsed;
                    }
                    else
                    {
                        return CtrlShift;
                    }
                }
                else
                {
                    return CtrlShift;
                }
            }

            SwitchShortcut result = new SwitchShortcut(mods, vk);
            return result.IsDisabled ? CtrlShift : result;
        }

        public static string KeyLabel(int vkCode)
        {
            switch (vkCode)
            {
                case NativeMethods.VK_SPACE: return "Space";
                case NativeMethods.VK_RETURN: return "Enter";
                case NativeMethods.VK_TAB: return "Tab";
                case NativeMethods.VK_BACK: return "Backspace";
                case NativeMethods.VK_DELETE: return "Delete";
                case NativeMethods.VK_INSERT: return "Insert";
                case NativeMethods.VK_ESCAPE: return "Esc";
                case NativeMethods.VK_LEFT: return "\u2190";
                case NativeMethods.VK_RIGHT: return "\u2192";
                case NativeMethods.VK_UP: return "\u2191";
                case NativeMethods.VK_DOWN: return "\u2193";
                case NativeMethods.VK_HOME: return "Home";
                case NativeMethods.VK_END: return "End";
                case NativeMethods.VK_PRIOR: return "PgUp";
                case NativeMethods.VK_NEXT: return "PgDn";
            }

            if (vkCode >= NativeMethods.VK_F1 && vkCode <= NativeMethods.VK_F24)
            {
                return "F" + (vkCode - NativeMethods.VK_F1 + 1).ToString(CultureInfo.InvariantCulture);
            }
            if ((vkCode >= 0x30 && vkCode <= 0x39) || (vkCode >= 0x41 && vkCode <= 0x5A))
            {
                return ((char)vkCode).ToString();
            }

            uint mapped = NativeMethods.MapVirtualKey((uint)vkCode, NativeMethods.MAPVK_VK_TO_CHAR) & 0xFFFF;
            if (mapped >= 0x21 && mapped != 0x7F)
            {
                return ((char)mapped).ToString().ToUpperInvariant();
            }

            return "Key" + vkCode.ToString(CultureInfo.InvariantCulture);
        }

        public string ReadableTitle()
        {
            if (IsDisabled)
            {
                return "Off";
            }
            List<string> parts = new List<string>();
            if ((Modifiers & ModCtrl) != 0) parts.Add("Ctrl");
            if ((Modifiers & ModAlt) != 0) parts.Add("Alt");
            if ((Modifiers & ModShift) != 0) parts.Add("Shift");
            if ((Modifiers & ModWin) != 0) parts.Add("Win");
            if (KeyCode > 0) parts.Add(KeyLabel(KeyCode));
            return string.Join(" + ", parts.ToArray());
        }

        public bool Equals(SwitchShortcut other)
        {
            return Modifiers == other.Modifiers && KeyCode == other.KeyCode;
        }

        public override bool Equals(object obj)
        {
            if (obj is SwitchShortcut)
            {
                return Equals((SwitchShortcut)obj);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (Modifiers * 397) ^ KeyCode;
        }

        public static bool operator ==(SwitchShortcut left, SwitchShortcut right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(SwitchShortcut left, SwitchShortcut right)
        {
            return !left.Equals(right);
        }
    }

    internal sealed class FloatingForm : Form
    {
        private Bitmap _image;
        private Point _startMouse;
        private Point _startLocation;
        private bool _tracking;
        private bool _dragging;
        private bool _pressed;

        public Action OnToggle;
        public Action OnMoved;
        public Action<Point> OnRequestMenu;

        public FloatingForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(44, 44);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED
                            | NativeMethods.WS_EX_TOPMOST
                            | NativeMethods.WS_EX_TOOLWINDOW
                            | NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        public void SetImage(Bitmap image)
        {
            _image = image;
            RenderLayered();
        }

        public void SetFloatingSize(int size)
        {
            Size = new Size(size, size);
            RenderLayered();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RenderLayered();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_MOUSEACTIVATE)
            {
                m.Result = (IntPtr)NativeMethods.MA_NOACTIVATE;
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Right ||
                (e.Button == MouseButtons.Left && (Control.ModifierKeys & Keys.Control) == Keys.Control))
            {
                if (OnRequestMenu != null)
                {
                    OnRequestMenu(Cursor.Position);
                }
                return;
            }
            if (e.Button == MouseButtons.Left)
            {
                _startMouse = Cursor.Position;
                _startLocation = Location;
                _tracking = true;
                _dragging = false;
                _pressed = true;
                RenderLayered();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_tracking)
            {
                return;
            }
            Point p = Cursor.Position;
            int dx = p.X - _startMouse.X;
            int dy = p.Y - _startMouse.Y;
            if (!_dragging && (Math.Abs(dx) >= 3 || Math.Abs(dy) >= 3))
            {
                _dragging = true;
            }
            if (_dragging)
            {
                Location = new Point(_startLocation.X + dx, _startLocation.Y + dy);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (!_tracking)
            {
                return;
            }
            bool wasDragging = _dragging;
            _tracking = false;
            _dragging = false;
            _pressed = false;
            RenderLayered();

            if (wasDragging)
            {
                if (OnMoved != null) OnMoved();
            }
            else
            {
                if (OnToggle != null) OnToggle();
            }
        }

        public void RenderLayered()
        {
            if (!IsHandleCreated || _image == null || Width <= 0 || Height <= 0)
            {
                return;
            }

            using (Bitmap scaled = new Bitmap(Width, Height, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(scaled))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(_image, 0, 0, Width, Height);
                }

                IntPtr screenDc = IntPtr.Zero;
                IntPtr memDc = IntPtr.Zero;
                IntPtr hBitmap = IntPtr.Zero;
                IntPtr oldBitmap = IntPtr.Zero;
                try
                {
                    screenDc = NativeMethods.GetDC(IntPtr.Zero);
                    memDc = NativeMethods.CreateCompatibleDC(screenDc);
                    hBitmap = scaled.GetHbitmap(Color.FromArgb(0));
                    oldBitmap = NativeMethods.SelectObject(memDc, hBitmap);

                    NativeMethods.SIZE size = new NativeMethods.SIZE(Width, Height);
                    NativeMethods.POINT src = new NativeMethods.POINT(0, 0);
                    NativeMethods.POINT dst = new NativeMethods.POINT(Left, Top);
                    NativeMethods.BLENDFUNCTION blend = new NativeMethods.BLENDFUNCTION();
                    blend.BlendOp = NativeMethods.AC_SRC_OVER;
                    blend.BlendFlags = 0;
                    blend.SourceConstantAlpha = _pressed ? (byte)191 : (byte)255;
                    blend.AlphaFormat = NativeMethods.AC_SRC_ALPHA;

                    NativeMethods.UpdateLayeredWindow(
                        Handle,
                        screenDc,
                        ref dst,
                        ref size,
                        memDc,
                        ref src,
                        0,
                        ref blend,
                        NativeMethods.ULW_ALPHA);
                }
                finally
                {
                    if (oldBitmap != IntPtr.Zero) NativeMethods.SelectObject(memDc, oldBitmap);
                    if (hBitmap != IntPtr.Zero) NativeMethods.DeleteObject(hBitmap);
                    if (memDc != IntPtr.Zero) NativeMethods.DeleteDC(memDc);
                    if (screenDc != IntPtr.Zero) NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
                }
            }
        }
    }

    internal sealed class TaskbarForm : Form
    {
        public Action OnTaskbarActivated;

        public TaskbarForm()
        {
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(-32000, -32000);
            Size = new Size(1, 1);
            Opacity = 0.0;
            ShowInTaskbar = true;
            Text = "EN - Khmer IME";
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (OnTaskbarActivated != null)
            {
                OnTaskbarActivated();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }
    }

    internal sealed class ShortcutRecorderForm : Form
    {
        private readonly Label _captureLabel;
        private readonly Label _hintLabel;
        private readonly Button _saveButton;
        private int _pendingPeakMods;
        private bool _keyPressedDuringHold;
        private SwitchShortcut _captured;
        private bool _hasCaptured;

        public SwitchShortcut CapturedShortcut
        {
            get { return _captured; }
        }

        public ShortcutRecorderForm(SwitchShortcut current)
        {
            Text = "Khmer IME";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(370, 200);
            Font = SystemFonts.MessageBoxFont;

            Label heading = new Label();
            heading.Text = "Record Switch Shortcut";
            heading.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 10.5f, FontStyle.Bold);
            heading.SetBounds(20, 16, 330, 22);
            Controls.Add(heading);

            Label desc = new Label();
            desc.Text = "Press Ctrl, Alt, or Win with a key (e.g. Alt + Z), or tap two modifiers together (e.g. Ctrl + Shift).";
            desc.ForeColor = SystemColors.GrayText;
            desc.SetBounds(20, 42, 330, 34);
            Controls.Add(desc);

            Panel box = new Panel();
            box.BorderStyle = BorderStyle.FixedSingle;
            box.BackColor = SystemColors.Window;
            box.SetBounds(20, 82, 330, 40);
            Controls.Add(box);

            _captureLabel = new Label();
            _captureLabel.Text = "Press shortcut\u2026";
            _captureLabel.TextAlign = ContentAlignment.MiddleCenter;
            _captureLabel.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11f, FontStyle.Bold);
            _captureLabel.Dock = DockStyle.Fill;
            box.Controls.Add(_captureLabel);

            _hintLabel = new Label();
            _hintLabel.Text = "Current: " + current.ReadableTitle() + "  \u2022  Esc to cancel";
            _hintLabel.ForeColor = SystemColors.GrayText;
            _hintLabel.SetBounds(20, 130, 330, 18);
            Controls.Add(_hintLabel);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.SetBounds(190, 158, 76, 28);
            cancelButton.Click += delegate
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            Controls.Add(cancelButton);

            _saveButton = new Button();
            _saveButton.Text = "Save";
            _saveButton.Enabled = false;
            _saveButton.SetBounds(274, 158, 76, 28);
            _saveButton.Click += delegate
            {
                if (_hasCaptured)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
            Controls.Add(_saveButton);
        }

        public bool HandleHookKey(int vkCode, bool isDown, bool isUp, int mods, bool isModKey)
        {
            if (isModKey)
            {
                if (mods == 0)
                {
                    if (!_keyPressedDuringHold && SwitchShortcut.ModifierCount(_pendingPeakMods) >= 2)
                    {
                        _captured = new SwitchShortcut(_pendingPeakMods, 0);
                        _hasCaptured = true;
                        _captureLabel.Text = _captured.ReadableTitle();
                        _hintLabel.ForeColor = SystemColors.GrayText;
                        _hintLabel.Text = "Press Enter or click Save to apply";
                        _saveButton.Enabled = true;
                    }
                    else
                    {
                        _captureLabel.Text = _hasCaptured ? _captured.ReadableTitle() : "Press shortcut\u2026";
                    }
                    _pendingPeakMods = 0;
                    _keyPressedDuringHold = false;
                }
                else if (!_keyPressedDuringHold)
                {
                    if ((mods & ~_pendingPeakMods) != 0)
                    {
                        _pendingPeakMods = mods;
                    }
                    _captureLabel.Text = new SwitchShortcut(mods, 0).ReadableTitle() + "\u2026";
                }
                return false;
            }

            if (isUp)
            {
                return true;
            }

            if (isDown)
            {
                if (vkCode == NativeMethods.VK_ESCAPE && mods == 0)
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return true;
                }
                if (vkCode == NativeMethods.VK_RETURN && mods == 0)
                {
                    if (_hasCaptured)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    return true;
                }

                _keyPressedDuringHold = true;
                _pendingPeakMods = 0;

                bool hasPrimary = (mods & (SwitchShortcut.ModCtrl | SwitchShortcut.ModAlt | SwitchShortcut.ModWin)) != 0;
                bool isFn = SwitchShortcut.IsFunctionKey(vkCode);
                bool isShiftSpace = (mods == SwitchShortcut.ModShift && vkCode == NativeMethods.VK_SPACE);

                if (hasPrimary || isFn || isShiftSpace)
                {
                    _captured = new SwitchShortcut(mods, vkCode);
                    _hasCaptured = true;
                    _captureLabel.Text = _captured.ReadableTitle();
                    _hintLabel.ForeColor = SystemColors.GrayText;
                    _hintLabel.Text = "Press Enter or click Save to apply";
                    _saveButton.Enabled = true;
                }
                else
                {
                    _hintLabel.ForeColor = Color.DarkOrange;
                    _hintLabel.Text = "Include Ctrl, Alt, or Win \u2014 or tap 2 modifiers like Ctrl + Shift";
                }
                return true;
            }

            return false;
        }
    }

    internal sealed class IMEContext : ApplicationContext
    {
        private const long kMarker = 0x4B48494DL;

        private bool _isKhmer;
        private Dictionary<string, string> _dict = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly HashSet<uint> _swallowed = new HashSet<uint>();

        private IntPtr _hookHandle;
        private NativeMethods.LowLevelKeyboardProc _hookProc;
        private IntPtr _winEventHook;
        private NativeMethods.WinEventDelegate _winEventProc;
        private IntPtr _lastExternalHwnd = IntPtr.Zero;
        private readonly uint _myPid;

        private Bitmap[] _bitmaps;
        private Icon[] _icons;
        private NotifyIcon _trayIcon;
        private TaskbarForm _taskbarForm;
        private FloatingForm _floatingForm;
        private readonly ContextMenuStrip _menu;

        private SwitchShortcut _shortcut = SwitchShortcut.CtrlShift;
        private int _prevMods;
        private bool _modTapArmed;
        private bool _isRecordingShortcut;
        private ShortcutRecorderForm _recorderForm;
        private bool _suppressTaskbarToggle;
        private HotKeyWindow _hotKeyWindow;
        private int _lastToggleTick;
        private bool _hasToggled;

        private bool _lCtrl;
        private bool _rCtrl;
        private bool _lShift;
        private bool _rShift;
        private bool _lAlt;
        private bool _rAlt;
        private bool _lWin;
        private bool _rWin;
        private int _lCtrlTick;
        private int _rCtrlTick;
        private int _lShiftTick;
        private int _rShiftTick;
        private int _lAltTick;
        private int _rAltTick;
        private int _lWinTick;
        private int _rWinTick;

        private bool _showFloating = true;
        private bool _showTaskbar = true;
        private int _floatingSize = 44;
        private bool _floatingPosSet;
        private int _floatingX;
        private int _floatingY;

        private readonly string _supportDir;
        private readonly string _settingsPath;

        public IMEContext()
        {
            _myPid = (uint)Process.GetCurrentProcess().Id;
            _supportDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "KhmerIME");
            _settingsPath = Path.Combine(_supportDir, "settings.ini");

            LoadSettings();

            _bitmaps = new Bitmap[]
            {
                LoadImage("en", "EN", Color.FromArgb(61, 64, 74)),
                LoadImage("kh", "KH", Color.FromArgb(0, 89, 181))
            };
            _icons = new Icon[]
            {
                CreateIconFromBitmap(_bitmaps[0]),
                CreateIconFromBitmap(_bitmaps[1])
            };

            _menu = new ContextMenuStrip();

            _trayIcon = new NotifyIcon();
            _trayIcon.Visible = true;
            _trayIcon.MouseUp += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    Toggle();
                }
                else if (e.Button == MouseButtons.Right)
                {
                    ShowContextMenu(Cursor.Position);
                }
            };

            StartForegroundTracking();

            if (_showTaskbar)
            {
                ShowTaskbarWindow();
            }
            if (_showFloating)
            {
                ShowFloatingWindow();
            }

            InstallHook();
            _hotKeyWindow = new HotKeyWindow();
            _hotKeyWindow.OnHotKey = delegate { Toggle(); };
            UpdateRegisteredHotKey();
            UpdateIndicators();

            string err = LoadDict();
            if (err != null)
            {
                MessageBox.Show(err, "Khmer IME", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowContextMenu(Point screenPoint)
        {
            RebuildMenu();
            _menu.Show(screenPoint);
        }

        private void RebuildMenu()
        {
            _menu.Items.Clear();

            string switchText = _isKhmer ? "Switch to EN" : "Switch to KH";
            if (!_shortcut.IsDisabled)
            {
                switchText = switchText + " (" + _shortcut.ReadableTitle() + ")";
            }
            ToolStripMenuItem toggleItem = new ToolStripMenuItem(switchText);
            toggleItem.Click += delegate { Toggle(); };
            _menu.Items.Add(toggleItem);

            ToolStripMenuItem shortcutMenu = new ToolStripMenuItem("Switch shortcut");
            for (int i = 0; i < SwitchShortcut.Presets.Length; i++)
            {
                SwitchShortcut preset = SwitchShortcut.Presets[i];
                ToolStripMenuItem pItem = new ToolStripMenuItem(preset.ReadableTitle());
                pItem.Checked = (_shortcut == preset);
                pItem.Click += delegate { ApplyShortcut(preset); };
                shortcutMenu.DropDownItems.Add(pItem);
            }
            shortcutMenu.DropDownItems.Add(new ToolStripSeparator());

            bool isPreset = false;
            for (int i = 0; i < SwitchShortcut.Presets.Length; i++)
            {
                if (_shortcut == SwitchShortcut.Presets[i])
                {
                    isPreset = true;
                    break;
                }
            }
            bool isCustom = !_shortcut.IsDisabled && !isPreset;
            ToolStripMenuItem customItem = new ToolStripMenuItem(
                isCustom ? ("Custom: " + _shortcut.ReadableTitle() + "\u2026") : "Custom shortcut\u2026");
            customItem.Checked = isCustom;
            customItem.Click += delegate { RecordCustomShortcut(); };
            shortcutMenu.DropDownItems.Add(customItem);

            shortcutMenu.DropDownItems.Add(new ToolStripSeparator());
            ToolStripMenuItem offItem = new ToolStripMenuItem("Off");
            offItem.Checked = _shortcut.IsDisabled;
            offItem.Click += delegate { ApplyShortcut(SwitchShortcut.Off); };
            shortcutMenu.DropDownItems.Add(offItem);
            _menu.Items.Add(shortcutMenu);

            _menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem floatItem = new ToolStripMenuItem("Show floating icon");
            floatItem.Checked = _showFloating;
            floatItem.Click += delegate
            {
                _showFloating = !_showFloating;
                SaveSettings();
                if (_showFloating) ShowFloatingWindow(); else HideFloatingWindow();
            };
            _menu.Items.Add(floatItem);

            ToolStripMenuItem taskbarItem = new ToolStripMenuItem("Show Taskbar icon");
            taskbarItem.Checked = _showTaskbar;
            taskbarItem.Click += delegate
            {
                _showTaskbar = !_showTaskbar;
                SaveSettings();
                if (_showTaskbar) ShowTaskbarWindow(); else HideTaskbarWindow();
            };
            _menu.Items.Add(taskbarItem);

            ToolStripMenuItem sizeMenu = new ToolStripMenuItem("Floating icon size");
            sizeMenu.Enabled = _showFloating;
            int[] sizes = new int[] { 32, 44, 64 };
            string[] names = new string[] { "Small", "Medium", "Large" };
            for (int i = 0; i < sizes.Length; i++)
            {
                int sz = sizes[i];
                ToolStripMenuItem sItem = new ToolStripMenuItem(names[i]);
                sItem.Checked = (_floatingSize == sz);
                sItem.Click += delegate { SetFloatingSize(sz); };
                sizeMenu.DropDownItems.Add(sItem);
            }
            _menu.Items.Add(sizeMenu);

            ToolStripMenuItem resetItem = new ToolStripMenuItem("Reset icon position");
            resetItem.Enabled = _showFloating;
            resetItem.Click += delegate
            {
                _floatingPosSet = false;
                SaveSettings();
                if (_floatingForm != null)
                {
                    _floatingForm.Location = ClampedOrigin(null, _floatingSize);
                }
            };
            _menu.Items.Add(resetItem);

            _menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem openDictItem = new ToolStripMenuItem("Open dict folder");
            openDictItem.Click += delegate { OpenDictFolder(); };
            _menu.Items.Add(openDictItem);

            ToolStripMenuItem reloadDictItem = new ToolStripMenuItem("Reload dict.json");
            reloadDictItem.Click += delegate { ReloadDict(); };
            _menu.Items.Add(reloadDictItem);

            _menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem quitItem = new ToolStripMenuItem("Quit Khmer IME");
            quitItem.Click += delegate { ExitApplication(); };
            _menu.Items.Add(quitItem);
        }

        private void ApplyShortcut(SwitchShortcut next)
        {
            _shortcut = next;
            _modTapArmed = false;
            SaveSettings();
            UpdateRegisteredHotKey();
            UpdateIndicators();
        }

        private void UpdateRegisteredHotKey()
        {
            if (_hotKeyWindow == null || _hotKeyWindow.Handle == IntPtr.Zero)
            {
                return;
            }
            NativeMethods.UnregisterHotKey(_hotKeyWindow.Handle, 1);

            if (_isRecordingShortcut || _shortcut.IsDisabled || _shortcut.IsModifierOnly || _shortcut.KeyCode <= 0)
            {
                return;
            }

            uint fsMods = 0;
            if ((_shortcut.Modifiers & SwitchShortcut.ModCtrl) != 0) fsMods |= NativeMethods.MOD_CONTROL;
            if ((_shortcut.Modifiers & SwitchShortcut.ModAlt) != 0) fsMods |= NativeMethods.MOD_ALT;
            if ((_shortcut.Modifiers & SwitchShortcut.ModShift) != 0) fsMods |= NativeMethods.MOD_SHIFT;
            if ((_shortcut.Modifiers & SwitchShortcut.ModWin) != 0) fsMods |= NativeMethods.MOD_WIN;

            if (!NativeMethods.RegisterHotKey(_hotKeyWindow.Handle, 1, fsMods | NativeMethods.MOD_NOREPEAT, (uint)_shortcut.KeyCode))
            {
                NativeMethods.RegisterHotKey(_hotKeyWindow.Handle, 1, fsMods, (uint)_shortcut.KeyCode);
            }
        }

        private void RecordCustomShortcut()
        {
            if (_isRecordingShortcut)
            {
                return;
            }
            _suppressTaskbarToggle = true;
            _isRecordingShortcut = true;
            _modTapArmed = false;
            UpdateRegisteredHotKey();

            using (ShortcutRecorderForm dlg = new ShortcutRecorderForm(_shortcut))
            {
                _recorderForm = dlg;
                DialogResult res = dlg.ShowDialog();
                _recorderForm = null;
                _isRecordingShortcut = false;
                _modTapArmed = false;
                _suppressTaskbarToggle = false;
                UpdateRegisteredHotKey();

                if (res == DialogResult.OK)
                {
                    ApplyShortcut(dlg.CapturedShortcut);
                }
            }

            ReturnFocus();
        }

        private bool ShouldDebounceToggle()
        {
            int now = Environment.TickCount;
            if (_hasToggled && unchecked(now - _lastToggleTick) >= 0 && unchecked(now - _lastToggleTick) < 150)
            {
                return true;
            }
            _lastToggleTick = now;
            _hasToggled = true;
            return false;
        }

        private void Toggle()
        {
            if (ShouldDebounceToggle())
            {
                return;
            }
            _isKhmer = !_isKhmer;
            UpdateIndicators();
        }

        private void PostToggle()
        {
            if (ShouldDebounceToggle())
            {
                return;
            }
            _isKhmer = !_isKhmer;
            Control marshal = (_floatingForm != null && _floatingForm.IsHandleCreated)
                ? (Control)_floatingForm
                : _taskbarForm;

            if (marshal != null && marshal.IsHandleCreated)
            {
                try
                {
                    marshal.BeginInvoke(new MethodInvoker(delegate { UpdateIndicators(); }));
                    return;
                }
                catch
                {
                }
            }
            UpdateIndicators();
        }

        private void UpdateIndicators()
        {
            int idx = _isKhmer ? 1 : 0;
            if (_trayIcon != null)
            {
                _trayIcon.Icon = _icons[idx];
                string tip = _isKhmer ? "KH - Khmer" : "EN - English";
                if (!_shortcut.IsDisabled)
                {
                    tip = tip + " (" + _shortcut.ReadableTitle() + ")";
                }
                if (tip.Length > 63)
                {
                    tip = tip.Substring(0, 63);
                }
                _trayIcon.Text = tip;
            }

            if (_taskbarForm != null && !_taskbarForm.IsDisposed)
            {
                _taskbarForm.Icon = _icons[idx];
                _taskbarForm.Text = _isKhmer ? "KH - Khmer IME" : "EN - Khmer IME";
            }

            if (_floatingForm != null && !_floatingForm.IsDisposed)
            {
                _floatingForm.SetImage(_bitmaps[idx]);
            }
        }

        // MARK: Foreground Focus Tracking

        private void StartForegroundTracking()
        {
            IntPtr fg = NativeMethods.GetForegroundWindow();
            RecordExternalWindow(fg);

            _winEventProc = new NativeMethods.WinEventDelegate(OnWinEvent);
            _winEventHook = NativeMethods.SetWinEventHook(
                NativeMethods.EVENT_SYSTEM_FOREGROUND,
                NativeMethods.EVENT_SYSTEM_FOREGROUND,
                IntPtr.Zero,
                _winEventProc,
                0,
                0,
                NativeMethods.WINEVENT_OUTOFCONTEXT);
        }

        private void OnWinEvent(
            IntPtr hWinEventHook,
            uint eventType,
            IntPtr hwnd,
            int idObject,
            int idChild,
            uint dwEventThread,
            uint dwmsEventTime)
        {
            RecordExternalWindow(hwnd);
        }

        private void RecordExternalWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero)
            {
                return;
            }
            uint pid;
            NativeMethods.GetWindowThreadProcessId(hwnd, out pid);
            if (pid != 0 && pid != _myPid)
            {
                _lastExternalHwnd = hwnd;
            }
        }

        private void ReturnFocus()
        {
            IntPtr target = _lastExternalHwnd;
            if (target == IntPtr.Zero)
            {
                return;
            }
            Control marshal = (_taskbarForm != null && _taskbarForm.IsHandleCreated)
                ? (Control)_taskbarForm
                : _floatingForm;

            if (marshal != null && marshal.IsHandleCreated)
            {
                try
                {
                    marshal.BeginInvoke(new MethodInvoker(delegate
                    {
                        NativeMethods.SetForegroundWindow(target);
                    }));
                    return;
                }
                catch
                {
                }
            }
            NativeMethods.SetForegroundWindow(target);
        }

        // MARK: Taskbar & Floating Windows

        private void ShowTaskbarWindow()
        {
            if (_taskbarForm != null)
            {
                return;
            }
            _suppressTaskbarToggle = true;
            _taskbarForm = new TaskbarForm();
            _taskbarForm.OnTaskbarActivated = delegate
            {
                if (_suppressTaskbarToggle || _isRecordingShortcut)
                {
                    return;
                }
                Toggle();
                ReturnFocus();
            };
            _taskbarForm.Show();
            _suppressTaskbarToggle = false;
            UpdateIndicators();
        }

        private void HideTaskbarWindow()
        {
            if (_taskbarForm == null)
            {
                return;
            }
            TaskbarForm f = _taskbarForm;
            _taskbarForm = null;
            f.Dispose();
        }

        private Point ClampedOrigin(Point? requested, int size)
        {
            Point o;
            if (requested.HasValue)
            {
                o = requested.Value;
            }
            else if (_floatingPosSet)
            {
                o = new Point(_floatingX, _floatingY);
            }
            else
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                o = new Point(wa.Right - (int)(size * 1.5), wa.Bottom - (int)(size * 1.5));
            }

            Point center = new Point(o.X + size / 2, o.Y + size / 2);
            Screen scr = Screen.FromPoint(center);
            Rectangle bounds = scr.WorkingArea;

            if (o.X < bounds.Left) o.X = bounds.Left;
            if (o.Y < bounds.Top) o.Y = bounds.Top;
            if (o.X > bounds.Right - size) o.X = bounds.Right - size;
            if (o.Y > bounds.Bottom - size) o.Y = bounds.Bottom - size;
            return o;
        }

        private void ShowFloatingWindow()
        {
            if (_floatingForm != null)
            {
                return;
            }
            _floatingForm = new FloatingForm();
            _floatingForm.SetFloatingSize(_floatingSize);
            _floatingForm.Location = ClampedOrigin(null, _floatingSize);
            _floatingForm.OnToggle = delegate { Toggle(); };
            _floatingForm.OnMoved = delegate
            {
                if (_floatingForm == null) return;
                Point o = ClampedOrigin(_floatingForm.Location, _floatingSize);
                _floatingForm.Location = o;
                _floatingPosSet = true;
                _floatingX = o.X;
                _floatingY = o.Y;
                SaveSettings();
            };
            _floatingForm.OnRequestMenu = delegate(Point pt) { ShowContextMenu(pt); };
            _floatingForm.Show();
            UpdateIndicators();
        }

        private void HideFloatingWindow()
        {
            if (_floatingForm == null)
            {
                return;
            }
            FloatingForm f = _floatingForm;
            _floatingForm = null;
            f.Dispose();
        }

        private void SetFloatingSize(int size)
        {
            _floatingSize = size;
            SaveSettings();
            if (_floatingForm != null)
            {
                _floatingForm.SetFloatingSize(size);
                _floatingForm.Location = ClampedOrigin(_floatingForm.Location, size);
            }
        }

        // MARK: Images & Icons

        private Bitmap LoadImage(string name, string fallbackText, Color fallbackColor)
        {
            string[] candidates = new string[]
            {
                Path.Combine(_supportDir, name + ".png"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name + ".png")
            };
            for (int i = 0; i < candidates.Length; i++)
            {
                if (File.Exists(candidates[i]))
                {
                    try
                    {
                        using (FileStream fs = new FileStream(candidates[i], FileMode.Open, FileAccess.Read))
                        using (Image img = Image.FromStream(fs))
                        {
                            return new Bitmap(img);
                        }
                    }
                    catch
                    {
                    }
                }
            }

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream res = asm.GetManifestResourceStream(name + ".png"))
                {
                    if (res != null)
                    {
                        using (Image img = Image.FromStream(res))
                        {
                            return new Bitmap(img);
                        }
                    }
                }
            }
            catch
            {
            }

            Bitmap bmp = new Bitmap(256, 256, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                using (GraphicsPath path = RoundedRect(new Rectangle(8, 8, 240, 240), 48))
                using (SolidBrush brush = new SolidBrush(fallbackColor))
                {
                    g.FillPath(brush, path);
                }

                using (Font font = new Font("Segoe UI", 96f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(fallbackText, font, Brushes.White, new RectangleF(0, 0, 256, 256), sf);
                }
            }
            return bmp;
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Icon CreateIconFromBitmap(Bitmap bmp)
        {
            using (Bitmap scaled = new Bitmap(64, 64, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(scaled))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.DrawImage(bmp, 0, 0, 64, 64);
                }
                IntPtr hIcon = scaled.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        // MARK: dict.json

        private string LoadDict()
        {
            string[] fileCandidates = new string[]
            {
                Path.Combine(_supportDir, "dict.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dict.json")
            };

            for (int i = 0; i < fileCandidates.Length; i++)
            {
                if (File.Exists(fileCandidates[i]))
                {
                    try
                    {
                        byte[] data = File.ReadAllBytes(fileCandidates[i]);
                        _dict = SimpleJsonDict.Parse(data);
                        return null;
                    }
                    catch (Exception ex)
                    {
                        return "Error reading " + fileCandidates[i] + ":\n" + ex.Message;
                    }
                }
            }

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream res = asm.GetManifestResourceStream("dict.json"))
                {
                    if (res != null)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            res.CopyTo(ms);
                            _dict = SimpleJsonDict.Parse(ms.ToArray());
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Error reading embedded dict.json:\n" + ex.Message;
            }

            return "dict.json not found.\nPlease place dict.json in:\n" + Path.Combine(_supportDir, "dict.json");
        }

        private void OpenDictFolder()
        {
            try
            {
                Directory.CreateDirectory(_supportDir);
                string target = Path.Combine(_supportDir, "dict.json");
                if (!File.Exists(target))
                {
                    string besideExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dict.json");
                    if (File.Exists(besideExe))
                    {
                        File.Copy(besideExe, target, false);
                    }
                    else
                    {
                        Assembly asm = Assembly.GetExecutingAssembly();
                        using (Stream res = asm.GetManifestResourceStream("dict.json"))
                        {
                            if (res != null)
                            {
                                using (FileStream fs = File.Create(target))
                                {
                                    res.CopyTo(fs);
                                }
                            }
                        }
                    }
                }

                if (File.Exists(target))
                {
                    Process.Start("explorer.exe", "/select,\"" + target + "\"");
                }
                else
                {
                    Process.Start("explorer.exe", "\"" + _supportDir + "\"");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Khmer IME", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReloadDict()
        {
            string err = LoadDict();
            if (err != null)
            {
                MessageBox.Show(err + "\n\nKeeping previous dictionary.", "Khmer IME", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Reloaded dict.json (" + _dict.Count.ToString(CultureInfo.InvariantCulture) + " entries).",
                    "Khmer IME", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // MARK: Settings

        private void LoadSettings()
        {
            if (!File.Exists(_settingsPath))
            {
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(_settingsPath, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    int eq = lines[i].IndexOf('=');
                    if (eq <= 0) continue;
                    string k = lines[i].Substring(0, eq).Trim();
                    string v = lines[i].Substring(eq + 1).Trim();
                    bool bVal;
                    int iVal;
                    if (k == "showFloating" && bool.TryParse(v, out bVal)) _showFloating = bVal;
                    else if (k == "showTaskbar" && bool.TryParse(v, out bVal)) _showTaskbar = bVal;
                    else if (k == "floatingSize" && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out iVal))
                    {
                        if (iVal >= 24 && iVal <= 128) _floatingSize = iVal;
                    }
                    else if (k == "floatingPosSet" && bool.TryParse(v, out bVal)) _floatingPosSet = bVal;
                    else if (k == "floatingX" && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out iVal)) _floatingX = iVal;
                    else if (k == "floatingY" && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out iVal)) _floatingY = iVal;
                    else if (k == "switchShortcut") _shortcut = SwitchShortcut.Parse(v);
                }
            }
            catch
            {
            }
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(_supportDir);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("showFloating=" + _showFloating.ToString());
                sb.AppendLine("showTaskbar=" + _showTaskbar.ToString());
                sb.AppendLine("floatingSize=" + _floatingSize.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("floatingPosSet=" + _floatingPosSet.ToString());
                sb.AppendLine("floatingX=" + _floatingX.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("floatingY=" + _floatingY.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("switchShortcut=" + _shortcut.Serialize());
                File.WriteAllText(_settingsPath, sb.ToString(), Encoding.UTF8);
            }
            catch
            {
            }
        }

        // MARK: Low-Level Keyboard Hook & SendInput

        private void InstallHook()
        {
            _hookProc = new NativeMethods.LowLevelKeyboardProc(HookCallback);
            IntPtr hMod = NativeMethods.GetModuleHandle(null);
            _hookHandle = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _hookProc, hMod, 0);
            if (_hookHandle == IntPtr.Zero)
            {
                _hookHandle = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _hookProc, IntPtr.Zero, 0);
            }
        }

        private static bool IsModifierKey(uint vkCode)
        {
            switch ((int)vkCode)
            {
                case NativeMethods.VK_SHIFT:
                case NativeMethods.VK_LSHIFT:
                case NativeMethods.VK_RSHIFT:
                case NativeMethods.VK_CONTROL:
                case NativeMethods.VK_LCONTROL:
                case NativeMethods.VK_RCONTROL:
                case NativeMethods.VK_MENU:
                case NativeMethods.VK_LMENU:
                case NativeMethods.VK_RMENU:
                case NativeMethods.VK_LWIN:
                case NativeMethods.VK_RWIN:
                    return true;
                default:
                    return false;
            }
        }

        private static bool IsDownAsync(int vKey)
        {
            return (NativeMethods.GetAsyncKeyState(vKey) & 0x8000) != 0;
        }

        private int GetCurrentModifiers(uint vkCode, bool isDown)
        {
            int now = Environment.TickCount;
            if (_lCtrl && (int)vkCode != NativeMethods.VK_LCONTROL && (int)vkCode != NativeMethods.VK_CONTROL && unchecked(now - _lCtrlTick) > 500 && !IsDownAsync(NativeMethods.VK_LCONTROL)) _lCtrl = false;
            if (_rCtrl && (int)vkCode != NativeMethods.VK_RCONTROL && (int)vkCode != NativeMethods.VK_CONTROL && unchecked(now - _rCtrlTick) > 500 && !IsDownAsync(NativeMethods.VK_RCONTROL)) _rCtrl = false;
            if (_lShift && (int)vkCode != NativeMethods.VK_LSHIFT && (int)vkCode != NativeMethods.VK_SHIFT && unchecked(now - _lShiftTick) > 500 && !IsDownAsync(NativeMethods.VK_LSHIFT)) _lShift = false;
            if (_rShift && (int)vkCode != NativeMethods.VK_RSHIFT && (int)vkCode != NativeMethods.VK_SHIFT && unchecked(now - _rShiftTick) > 500 && !IsDownAsync(NativeMethods.VK_RSHIFT)) _rShift = false;
            if (_lAlt && (int)vkCode != NativeMethods.VK_LMENU && (int)vkCode != NativeMethods.VK_MENU && unchecked(now - _lAltTick) > 500 && !IsDownAsync(NativeMethods.VK_LMENU)) _lAlt = false;
            if (_rAlt && (int)vkCode != NativeMethods.VK_RMENU && (int)vkCode != NativeMethods.VK_MENU && unchecked(now - _rAltTick) > 500 && !IsDownAsync(NativeMethods.VK_RMENU)) _rAlt = false;
            if (_lWin && (int)vkCode != NativeMethods.VK_LWIN && unchecked(now - _lWinTick) > 500 && !IsDownAsync(NativeMethods.VK_LWIN)) _lWin = false;
            if (_rWin && (int)vkCode != NativeMethods.VK_RWIN && unchecked(now - _rWinTick) > 500 && !IsDownAsync(NativeMethods.VK_RWIN)) _rWin = false;

            switch ((int)vkCode)
            {
                case NativeMethods.VK_LCONTROL: _lCtrl = isDown; if (isDown) _lCtrlTick = now; break;
                case NativeMethods.VK_RCONTROL: _rCtrl = isDown; if (isDown) _rCtrlTick = now; break;
                case NativeMethods.VK_CONTROL:  _lCtrl = isDown; _rCtrl = isDown; if (isDown) { _lCtrlTick = now; _rCtrlTick = now; } break;
                case NativeMethods.VK_LSHIFT:   _lShift = isDown; if (isDown) _lShiftTick = now; break;
                case NativeMethods.VK_RSHIFT:   _rShift = isDown; if (isDown) _rShiftTick = now; break;
                case NativeMethods.VK_SHIFT:    _lShift = isDown; _rShift = isDown; if (isDown) { _lShiftTick = now; _rShiftTick = now; } break;
                case NativeMethods.VK_LMENU:    _lAlt = isDown; if (isDown) _lAltTick = now; break;
                case NativeMethods.VK_RMENU:    _rAlt = isDown; if (isDown) _rAltTick = now; break;
                case NativeMethods.VK_MENU:     _lAlt = isDown; _rAlt = isDown; if (isDown) { _lAltTick = now; _rAltTick = now; } break;
                case NativeMethods.VK_LWIN:     _lWin = isDown; if (isDown) _lWinTick = now; break;
                case NativeMethods.VK_RWIN:     _rWin = isDown; if (isDown) _rWinTick = now; break;
            }

            int mods = 0;
            if (_lCtrl || _rCtrl) mods |= SwitchShortcut.ModCtrl;
            if (_lAlt || _rAlt) mods |= SwitchShortcut.ModAlt;
            if (_lShift || _rShift) mods |= SwitchShortcut.ModShift;
            if (_lWin || _rWin) mods |= SwitchShortcut.ModWin;
            return mods;
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode < 0)
            {
                return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            int msg = wParam.ToInt32();
            bool isDown = (msg == NativeMethods.WM_KEYDOWN || msg == NativeMethods.WM_SYSKEYDOWN);
            bool isUp = (msg == NativeMethods.WM_KEYUP || msg == NativeMethods.WM_SYSKEYUP);
            if (!isDown && !isUp)
            {
                return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            NativeMethods.KBDLLHOOKSTRUCT info =
                (NativeMethods.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.KBDLLHOOKSTRUCT));

            if (info.dwExtraInfo.ToInt64() == kMarker)
            {
                return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            uint vkCode = info.vkCode;
            bool isModKey = IsModifierKey(vkCode);
            int mods = GetCurrentModifiers(vkCode, isDown);

            if (_isRecordingShortcut && _recorderForm != null && !_recorderForm.IsDisposed)
            {
                _modTapArmed = false;
                bool swallow = false;
                try
                {
                    swallow = _recorderForm.HandleHookKey((int)vkCode, isDown, isUp, mods, isModKey);
                }
                catch
                {
                }
                return swallow ? (IntPtr)1 : NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            if (isModKey)
            {
                int previous = _prevMods;
                _prevMods = mods;

                if (Control.MouseButtons != MouseButtons.None)
                {
                    _modTapArmed = false;
                }
                else if (_shortcut.IsModifierOnly)
                {
                    int target = _shortcut.Modifiers;
                    if (mods == 0)
                    {
                        if (_modTapArmed)
                        {
                            _modTapArmed = false;
                            PostToggle();
                        }
                    }
                    else if ((mods & ~target) != 0)
                    {
                        _modTapArmed = false;
                    }
                    else if (mods == target)
                    {
                        if (mods != previous && (previous & ~target) == 0)
                        {
                            _modTapArmed = true;
                        }
                    }
                    else if (_modTapArmed)
                    {
                        _modTapArmed = false;
                        PostToggle();
                    }
                }
                else
                {
                    _modTapArmed = false;
                }

                return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            if (isUp)
            {
                if (_swallowed.Remove(vkCode))
                {
                    return (IntPtr)1;
                }
                return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            _modTapArmed = false;

            if (_shortcut.KeyCode != 0 && (int)vkCode == _shortcut.KeyCode && mods == _shortcut.Modifiers)
            {
                if (!_swallowed.Contains(vkCode))
                {
                    _swallowed.Add(vkCode);
                    PostToggle();
                }
                return (IntPtr)1;
            }

            if (!_isKhmer)
            {
                return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            if ((mods & (SwitchShortcut.ModCtrl | SwitchShortcut.ModAlt | SwitchShortcut.ModWin)) != 0)
            {
                return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            bool shift = (mods & SwitchShortcut.ModShift) != 0;
            bool caps = (NativeMethods.GetKeyState(NativeMethods.VK_CAPITAL) & 0x0001) != 0;
            string value = Lookup(vkCode, info.scanCode, shift, caps);
            if (value == null)
            {
                return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
            }

            _swallowed.Add(vkCode);
            SendUnicode(value);
            return (IntPtr)1;
        }

        private string Lookup(uint vkCode, uint scanCode, bool shift, bool caps)
        {
            string baseStr = TranslateKey(vkCode, scanCode, false, false);
            if (baseStr != null && baseStr.Length == 1)
            {
                char ch = baseStr[0];
                if (ch >= 'a' && ch <= 'z')
                {
                    string lower = ch.ToString();
                    string upper = lower.ToUpperInvariant();
                    string primary;
                    string fallback;
                    if (!caps && !shift)
                    {
                        primary = lower;
                        fallback = lower;
                    }
                    else if (!caps && shift)
                    {
                        primary = "SHIFT_" + upper;
                        fallback = upper;
                    }
                    else if (caps && !shift)
                    {
                        primary = "CAP_" + upper;
                        fallback = upper;
                    }
                    else
                    {
                        primary = "CAP_SHIFT_" + upper;
                        fallback = lower;
                    }

                    string found;
                    if (_dict.TryGetValue(primary, out found)) return found;
                    if (_dict.TryGetValue(fallback, out found)) return found;
                    return null;
                }
            }

            string s = TranslateKey(vkCode, scanCode, shift, caps);
            if (string.IsNullOrEmpty(s))
            {
                return null;
            }
            string val;
            return _dict.TryGetValue(s, out val) ? val : null;
        }

        private static string TranslateKey(uint vkCode, uint scanCode, bool shift, bool caps)
        {
            byte[] state = new byte[256];
            if (shift) state[NativeMethods.VK_SHIFT] = 0x80;
            if (caps) state[NativeMethods.VK_CAPITAL] = 0x01;

            IntPtr fg = NativeMethods.GetForegroundWindow();
            uint unusedPid;
            uint tid = fg != IntPtr.Zero ? NativeMethods.GetWindowThreadProcessId(fg, out unusedPid) : 0;
            IntPtr hkl = NativeMethods.GetKeyboardLayout(tid);

            StringBuilder sb = new StringBuilder(8);
            uint flags = Environment.OSVersion.Version.Major >= 10 ? 4u : 0u;
            int rc = NativeMethods.ToUnicodeEx(vkCode, scanCode, state, sb, sb.Capacity, flags, hkl);
            if (rc > 0)
            {
                string s = sb.ToString(0, rc);
                if (s.Length == 1 && s[0] >= 0x21 && s[0] <= 0x7E)
                {
                    return s;
                }
            }
            return FallbackAsciiFromVk(vkCode, shift, caps);
        }

        private static string FallbackAsciiFromVk(uint vkCode, bool shift, bool caps)
        {
            if (vkCode >= 0x41 && vkCode <= 0x5A)
            {
                char ch = (char)vkCode;
                bool upper = shift ^ caps;
                return (upper ? ch : char.ToLowerInvariant(ch)).ToString();
            }
            if (vkCode >= 0x30 && vkCode <= 0x39)
            {
                string unshifted = "0123456789";
                string shifted = ")!@#$%^&*(";
                int idx = (int)(vkCode - 0x30);
                return (shift ? shifted[idx] : unshifted[idx]).ToString();
            }
            switch ((int)vkCode)
            {
                case NativeMethods.VK_OEM_1:      return shift ? ":" : ";";
                case NativeMethods.VK_OEM_PLUS:   return shift ? "+" : "=";
                case NativeMethods.VK_OEM_COMMA:  return shift ? "<" : ",";
                case NativeMethods.VK_OEM_MINUS:  return shift ? "_" : "-";
                case NativeMethods.VK_OEM_PERIOD: return shift ? ">" : ".";
                case NativeMethods.VK_OEM_2:      return shift ? "?" : "/";
                case NativeMethods.VK_OEM_3:      return shift ? "~" : "`";
                case NativeMethods.VK_OEM_4:      return shift ? "{" : "[";
                case NativeMethods.VK_OEM_5:      return shift ? "|" : "\\";
                case NativeMethods.VK_OEM_6:      return shift ? "}" : "]";
                case NativeMethods.VK_OEM_7:      return shift ? "\"" : "'";
                default: return null;
            }
        }

        private static void SendUnicode(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            NativeMethods.INPUT[] inputs = new NativeMethods.INPUT[text.Length * 2];
            int idx = 0;
            for (int i = 0; i < text.Length; i++)
            {
                ushort codeUnit = (ushort)text[i];

                inputs[idx].type = NativeMethods.INPUT_KEYBOARD;
                inputs[idx].u.ki.wVk = 0;
                inputs[idx].u.ki.wScan = codeUnit;
                inputs[idx].u.ki.dwFlags = NativeMethods.KEYEVENTF_UNICODE;
                inputs[idx].u.ki.time = 0;
                inputs[idx].u.ki.dwExtraInfo = (IntPtr)kMarker;
                idx++;

                inputs[idx].type = NativeMethods.INPUT_KEYBOARD;
                inputs[idx].u.ki.wVk = 0;
                inputs[idx].u.ki.wScan = codeUnit;
                inputs[idx].u.ki.dwFlags = NativeMethods.KEYEVENTF_UNICODE | NativeMethods.KEYEVENTF_KEYUP;
                inputs[idx].u.ki.time = 0;
                inputs[idx].u.ki.dwExtraInfo = (IntPtr)kMarker;
                idx++;
            }

            NativeMethods.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(NativeMethods.INPUT)));
        }

        private void ExitApplication()
        {
            if (_hotKeyWindow != null)
            {
                if (_hotKeyWindow.Handle != IntPtr.Zero)
                {
                    NativeMethods.UnregisterHotKey(_hotKeyWindow.Handle, 1);
                }
                _hotKeyWindow.Dispose();
                _hotKeyWindow = null;
            }
            if (_hookHandle != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_hookHandle);
                _hookHandle = IntPtr.Zero;
            }
            if (_winEventHook != IntPtr.Zero)
            {
                NativeMethods.UnhookWinEvent(_winEventHook);
                _winEventHook = IntPtr.Zero;
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            HideFloatingWindow();
            HideTaskbarWindow();
            if (_icons != null)
            {
                for (int i = 0; i < _icons.Length; i++)
                {
                    if (_icons[i] != null) _icons[i].Dispose();
                }
            }
            if (_bitmaps != null)
            {
                for (int i = 0; i < _bitmaps.Length; i++)
                {
                    if (_bitmaps[i] != null) _bitmaps[i].Dispose();
                }
            }
            ExitThread();
        }
    }
}
