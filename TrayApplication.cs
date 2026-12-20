using System.Drawing;
using System.Windows.Forms;

namespace PinTop;

internal sealed class TrayApplication : ApplicationContext
{
    private readonly HotkeyWindow _hotkey;
    private readonly WindowPinner _pinner = new();
    private readonly ForegroundTracker _foreground = new();
    private readonly OverlayForm _overlay = new();
    private readonly NotifyIcon _tray;
    private readonly Icon _trayIcon;
    private readonly ContextMenuStrip _menu;
    private readonly Font _menuFont;
    private readonly Font _boldFont;
    private readonly ToolStripMenuItem _startupItem;
    private bool _cleanedUp;

    public TrayApplication(HotkeyWindow hotkey)
    {
        _hotkey = hotkey;
        _hotkey.HotkeyPressed += OnHotkeyPressed;

        _menuFont = new Font(Fonts.Ui, 9f);
        _boldFont = new Font(Fonts.Ui, 9f, FontStyle.Bold);

        var pinItem = new ToolStripMenuItem("Pin / Unpin active window", null, (_, _) => Toggle(_foreground.LastWindow))
        {
            Font = _boldFont,
        };
        _startupItem = new ToolStripMenuItem("Start with Windows", null, OnStartupClicked);

        _menu = new ContextMenuStrip
        {
            RenderMode = ToolStripRenderMode.System, // follows the native light/dark menu style
            Font = _menuFont,
        };
        _menu.Items.Add(pinItem);
        _menu.Items.Add(_startupItem);
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add(new ToolStripMenuItem("Exit", null, (_, _) => ExitApp()));
        _menu.Opening += OnMenuOpening;

        _trayIcon = TrayIcon.Create();
        _tray = new NotifyIcon
        {
            Icon = _trayIcon,
            Text = "PinTop - Win + Ctrl + T",
            ContextMenuStrip = _menu,
            Visible = true,
        };
    }

    private void OnMenuOpening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _startupItem.Checked = Startup.IsEnabled();
    }

    private void OnStartupClicked(object? sender, EventArgs e)
    {
        bool enable = !_startupItem.Checked;
        Startup.SetEnabled(enable);
        _startupItem.Checked = Startup.IsEnabled();
    }

    private void OnHotkeyPressed()
    {
        if (_cleanedUp)
            return;
        Toggle(IntPtr.Zero);
    }

    private void Toggle(IntPtr fallbackWindow)
    {
        try
        {
            // Target is resolved and pinned before any overlay is shown.
            PinOutcome outcome = _pinner.ToggleActiveWindow(out IntPtr target, fallbackWindow);

            switch (outcome)
            {
                case PinOutcome.Pinned:
                    ShowFeedback("Pinned", target);
                    break;
                case PinOutcome.Unpinned:
                    ShowFeedback("Unpinned", target);
                    break;
                case PinOutcome.Failed:
                    ShowFeedback("Can't pin", target);
                    break;
            }
        }
        catch (Exception ex)
        {
            DebugLog.Write("Toggle: exception " + ex);
        }
    }

    private void ShowFeedback(string text, IntPtr target)
    {
        if (target == IntPtr.Zero || !NativeMethods.GetWindowRect(target, out NativeMethods.RECT rect))
        {
            DebugLog.Write("Overlay: skipped, no target rect for text=\"" + text + "\" hwnd=0x" + target.ToInt64().ToString("X") + "");
            return;
        }

        var bounds = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);
        uint dpi = NativeMethods.GetDpiForWindow(target);
        _overlay.ShowMessage(text, bounds, dpi);
    }

    private void ExitApp()
    {
        Cleanup();
        ExitThread();
    }

    protected override void ExitThreadCore()
    {
        Cleanup();
        base.ExitThreadCore();
    }

    private void Cleanup()
    {
        if (_cleanedUp)
            return;
        _cleanedUp = true;

        _hotkey.HotkeyPressed -= OnHotkeyPressed;
        _foreground.Dispose();
        _overlay.HideNow();
        _pinner.UnpinAll();

        _tray.Visible = false;
        _tray.Dispose();
        _menu.Dispose();
        _overlay.Dispose();
        _trayIcon.Dispose();
        _menuFont.Dispose();
        _boldFont.Dispose();
    }
}
