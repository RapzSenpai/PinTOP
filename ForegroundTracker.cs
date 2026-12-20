namespace PinTop;

/// <summary>
/// Remembers the last normal app window that was in the foreground.
/// The tray menu uses it because clicking the tray moves focus to the taskbar.
/// </summary>
internal sealed class ForegroundTracker : IDisposable
{
    private readonly NativeMethods.WinEventDelegate _callback;
    private IntPtr _hook;

    public IntPtr LastWindow { get; private set; }

    public ForegroundTracker()
    {
        _callback = OnForegroundChanged;
        _hook = NativeMethods.SetWinEventHook(
            NativeMethods.EVENT_SYSTEM_FOREGROUND,
            NativeMethods.EVENT_SYSTEM_FOREGROUND,
            IntPtr.Zero,
            _callback,
            0,
            0,
            NativeMethods.WINEVENT_OUTOFCONTEXT | NativeMethods.WINEVENT_SKIPOWNPROCESS);
    }

    private void OnForegroundChanged(
        IntPtr hWinEventHook,
        uint eventType,
        IntPtr hwnd,
        int idObject,
        int idChild,
        uint dwEventThread,
        uint dwmsEventTime)
    {
        if (idObject != 0 || idChild != 0 || hwnd == IntPtr.Zero)
            return;

        IntPtr root = WindowPinner.ResolveRoot(hwnd);
        if (WindowPinner.IsPinnableTarget(root))
            LastWindow = root;
    }

    public void Dispose()
    {
        if (_hook != IntPtr.Zero)
        {
            NativeMethods.UnhookWinEvent(_hook);
            _hook = IntPtr.Zero;
        }
    }
}
