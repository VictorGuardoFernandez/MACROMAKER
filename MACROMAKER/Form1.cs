using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace MACROMAKER
{
    public partial class Form1 : Form
    {
        // Constante del mensaje de hotkey
        private const int WM_HOTKEY = 0x0312;

        // API de Windows para registrar hotkeys
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, Keys vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // IDs únicos para cada hotkey
        private const int HOTKEY_ID_RECORD = 1;
        private const int HOTKEY_ID_STOP = 2;
        private const int HOTKEY_ID_PLAY = 3;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Registrar F5, F6, F7 como global hotkeys
            RegisterHotKey(this.Handle, HOTKEY_ID_RECORD, 0, Keys.F5);
            RegisterHotKey(this.Handle, HOTKEY_ID_STOP, 0, Keys.F6);
            RegisterHotKey(this.Handle, HOTKEY_ID_PLAY, 0, Keys.F7);

            lblStatus.Text = "Listo. Usa F5/F6/F7 o los botones.";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Liberar hotkeys
            UnregisterHotKey(this.Handle, HOTKEY_ID_RECORD);
            UnregisterHotKey(this.Handle, HOTKEY_ID_STOP);
            UnregisterHotKey(this.Handle, HOTKEY_ID_PLAY);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();

                switch (id)
                {
                    case HOTKEY_ID_RECORD:
                        StartRecordingFromHotkey();
                        break;

                    case HOTKEY_ID_STOP:
                        StopRecordingFromHotkey();
                        break;

                    case HOTKEY_ID_PLAY:
                        PlayMacroFromHotkey();
                        break;
                }
            }
            base.WndProc(ref m);
        }

        private void StartRecordingFromHotkey()
        {
            if (!MacroRecorder.IsRecording)
            {
                MacroRecorder.StartRecording();
                lblStatus.Text = "Grabando (iniciado con F5)...";
                this.SendToBack();
            }
        }

        private void StopRecordingFromHotkey()
        {
            this.BringToFront();
            if (MacroRecorder.IsRecording)
            {
                MacroRecorder.StopRecording();
                lblStatus.Text = "Grabación detenida (F6).";
            }
            if (MacroPlayer.IsPlaying)
            {
                MacroPlayer.Stop();
                lblStatus.Text = "Reproducción detenida.";
            }
            
        }

        private void PlayMacroFromHotkey()
        {
            if (!MacroRecorder.IsRecording)
            {
                this.SendToBack();
                lblStatus.Text = "Reproduciendo (F7)...";
                List<MacroEvent> events = JsonConvert.DeserializeObject<List<MacroEvent>>(File.ReadAllText("macro.json"));
                MacroPlayer.PlayInfinite(events);
                lblStatus.Text = "Reproducción terminada.";
            }
        }
    }
}
