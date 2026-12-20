using System.Threading;
using System.Windows.Forms;

namespace PinTop;

internal static class Program
{
    private const string MutexName = @"Local\PinTop.SingleInstance";

    [STAThread]
    private static void Main()
    {
        // One instance only.
        using var mutex = new Mutex(initiallyOwned: true, MutexName, out bool createdNew);
        if (!createdNew)
            return;

        try
        {
            ApplicationConfiguration.Initialize();
            Application.SetColorMode(SystemColorMode.System); // native light/dark menus on Windows 11

            DebugLog.Write("PinTop started. pid=" + Environment.ProcessId + " log=" + DebugLog.FilePath);

            using var hotkey = new HotkeyWindow();
            if (!hotkey.TryRegister(out int error))
            {
                DebugLog.Write("Hotkey: RegisterHotKey failed. error=" + error);
                string detail = error == 1409
                    ? "Another app (for example Microsoft PowerToys) already uses Win + Ctrl + T."
                    : $"Windows returned error {error}.";
                MessageBox.Show(
                    $"PinTop could not register the hotkey Win + Ctrl + T.\n\n{detail}\n\nClose the app that uses it, then start PinTop again.",
                    "PinTop",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var app = new TrayApplication(hotkey);
            Application.Run(app);
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }
}
