using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MACROMAKER
{
    internal class MacroPlayer
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, int dwExtraInfo);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);

        private const int MOUSEEVENTF_LEFTDOWN = 0x02;
        private const int MOUSEEVENTF_LEFTUP = 0x04;
        private const int KEYEVENTF_KEYUP = 0x0002;

        private static Thread playThread;
        private static bool stopRequested = false;
        public static bool IsPlaying { get; private set; } = false;

        public static void PlayInfinite(List<MacroEvent> events)
        {
            if (events == null || events.Count == 0 || IsPlaying) return;

            // Precalcular intervalos entre eventos
            List<int> intervals = new List<int>();
            for (int i = 0; i < events.Count; i++)
            {
                if (i == 0)
                    intervals.Add((int)(events[i].Time * 1000));
                else
                    intervals.Add((int)((events[i].Time - events[i - 1].Time) * 1000));
            }

            stopRequested = false;
            IsPlaying = true;

            playThread = new Thread(() =>
            {
                while (!stopRequested)
                {
                    for (int i = 0; i < events.Count; i++)
                    {
                        if (stopRequested) break;

                        Thread.Sleep(intervals[i]);
                        var ev = events[i];

                        if (ev.Type == "mouse")
                        {
                            Cursor.Position = new System.Drawing.Point(ev.X, ev.Y);
                            if (ev.Action == "down") mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                            if (ev.Action == "up") mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                        }
                        else if (ev.Type == "key")
                        {
                            if (ev.Action == "down") keybd_event((byte)ev.KeyCode, 0, 0, 0);
                            if (ev.Action == "up") keybd_event((byte)ev.KeyCode, 0, KEYEVENTF_KEYUP, 0);
                        }
                    }

                    Thread.Sleep(3); // Pequeña pausa entre ciclos
                }

                IsPlaying = false;
            });

            playThread.IsBackground = true;
            playThread.Start();
        }

        public static void Stop()
        {
            stopRequested = true;
            playThread?.Join(1000);
            IsPlaying = false;
        }
    }
}

