using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace MACROMAKER
{
    internal class MacroRecorder
    {
        private static List<MacroEvent> events = new List<MacroEvent>();
        private static Stopwatch stopwatch = new Stopwatch();

        private const int WH_KEYBOARD_LL = 13;
        private const int WH_MOUSE_LL = 14;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;

        private static IntPtr keyboardHookID = IntPtr.Zero;
        private static IntPtr mouseHookID = IntPtr.Zero;

        private static LowLevelProc keyboardProc = KeyboardHookCallback;
        private static LowLevelProc mouseProc = MouseHookCallback;

        public static bool IsRecording { get; private set; } = false;

        public static void StartRecording()
        {
            if (IsRecording) return;

            events.Clear();
            stopwatch.Restart();
            IsRecording = true;

            keyboardHookID = SetHook(keyboardProc, WH_KEYBOARD_LL);
            mouseHookID = SetHook(mouseProc, WH_MOUSE_LL);
        }

        public static void StopRecording()
        {
            if (!IsRecording) return;

            UnhookWindowsHookEx(keyboardHookID);
            UnhookWindowsHookEx(mouseHookID);
            stopwatch.Stop();
            IsRecording = false;
            if (events.Count > 0)
                events.RemoveAt(events.Count - 1);
            if (events.Count == 0)
            {
                MessageBox.Show("No se grabó ninguna acción.");
                return;
            }

            File.WriteAllText("macro.json", JsonConvert.SerializeObject(events, Newtonsoft.Json.Formatting.Indented));
        }

        private static IntPtr SetHook(LowLevelProc proc, int hookType)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(hookType, proc,
                    GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private delegate IntPtr LowLevelProc(int nCode, IntPtr wParam, IntPtr lParam);

        private static IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && IsRecording)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                events.Add(new MacroEvent
                {
                    Type = "key",
                    Action = wParam == (IntPtr)WM_KEYDOWN ? "down" : "up",
                    KeyCode = vkCode,
                    Time = stopwatch.Elapsed.TotalSeconds
                });
            }
            return CallNextHookEx(keyboardHookID, nCode, wParam, lParam);
        }

        private static IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && IsRecording)
            {
                GetCursorPos(out POINT pos);
                string action = wParam == (IntPtr)WM_LBUTTONDOWN ? "down" :
                                wParam == (IntPtr)WM_LBUTTONUP ? "up" : "";

                if (action != "")
                {
                    events.Add(new MacroEvent
                    {
                        Type = "mouse",
                        Action = action,
                        X = pos.X,
                        Y = pos.Y,
                        Time = stopwatch.Elapsed.TotalSeconds
                    });
                }
            }
            return CallNextHookEx(mouseHookID, nCode, wParam, lParam);
        }
        public static void StopRecording2()
        {
            if (!IsRecording) return;
            IsRecording = false;

            File.WriteAllText("macro.json", JsonConvert.SerializeObject(events, Newtonsoft.Json.Formatting.Indented));
        }

        // --- API Imports ---
        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }
    }
}

