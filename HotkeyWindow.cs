using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PinTop;

/// <summary>Hidden message-only window that owns the global hotkey.</summary>
internal sealed class HotkeyWindow : NativeWindow, IDisposable
{
    private const int HotkeyId = 1;
    private static readonly IntPtr HWND_MESSAGE = new(-3);
    private bool _registered;

    public event Action? HotkeyPressed;

    public bool TryRegister(out int errorCode)
    {
        try
        {
            CreateHandle(new CreateParams
            {
                ClassName = "STATIC",
                Caption = "PinTop.Hotkey",
                X = 0,
                Y = 0,
                Width = 0,
                Height = 0,
                Parent = HWND_MESSAGE,
            });
        }
        catch (Win32Exception ex)
        {
            errorCode = ex.NativeErrorCode;
            return false;
        }

        bool ok = NativeMethods.RegisterHotKey(
            Handle,
            HotkeyId,
            NativeMethods.MOD_WIN | NativeMethods.MOD_CONTROL | NativeMethods.MOD_NOREPEAT,
            NativeMethods.VK_T);

        if (!ok)
        {
            errorCode = Marshal.GetLastWin32Error();
            DestroyHandle();
            return false;
        }

        _registered = true;
        errorCode = 0;
        return true;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_HOTKEY && m.WParam.ToInt64() == HotkeyId)
        {
            HotkeyPressed?.Invoke();
            return;
        }
        base.WndProc(ref m);
    }

    public void Dispose()
    {
        if (_registered)
        {
            NativeMethods.UnregisterHotKey(Handle, HotkeyId);
            _registered = false;
        }
        if (Handle != IntPtr.Zero)
            DestroyHandle();
    }
}
