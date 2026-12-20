using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PinTop;

/// <summary>Borderless, click-through pill that fades in and out near the target window.</summary>
internal sealed class OverlayForm : Form
{
    private const int FadeInMs = 120;
    private const int HoldMs = 620;
    private const int FadeOutMs = 180;
    private const int IntervalMs = 15;
    private const double MaxOpacity = 0.95;

    private readonly System.Windows.Forms.Timer _timer;
    private readonly bool _isWindows11;

    private Font? _font;
    private string _text = string.Empty;
    private int _elapsed;
    private bool _showing;

    public OverlayForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.FromArgb(30, 30, 30);
        DoubleBuffered = true;
        AutoScaleMode = AutoScaleMode.None;
        Text = "PinTop";

        _isWindows11 = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000);

        _timer = new System.Windows.Forms.Timer { Interval = IntervalMs };
        _timer.Tick += OnTick;
    }

    // Never take focus from the target window.
    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= (int)(NativeMethods.WS_EX_NOACTIVATE
                               | NativeMethods.WS_EX_TOOLWINDOW
                               | NativeMethods.WS_EX_TRANSPARENT
                               | NativeMethods.WS_EX_LAYERED);
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        if (_isWindows11)
        {
            int preference = NativeMethods.DWMWCP_ROUND;
            NativeMethods.DwmSetWindowAttribute(
                Handle,
                NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE,
                ref preference,
                sizeof(int));
        }
    }

    /// <summary>Shows the pill once near the top of <paramref name="targetBounds"/>.</summary>
    public void ShowMessage(string text, Rectangle targetBounds, uint targetDpi)
    {
        _timer.Stop();

        double scale = (targetDpi == 0 ? 96 : targetDpi) / 96.0;

        _font?.Dispose();
        _font = new Font(Fonts.Ui, 14f * (float)scale, FontStyle.Bold, GraphicsUnit.Pixel);
        _text = text;

        Size textSize = TextRenderer.MeasureText(
            text,
            _font,
            new Size(2000, 2000),
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

        int padX = (int)Math.Round(14 * scale);
        int padY = (int)Math.Round(7 * scale);
        int width = textSize.Width + padX * 2;
        int height = textSize.Height + padY * 2;

        Rectangle workArea = Screen.FromRectangle(targetBounds).WorkingArea;
        int x = targetBounds.Left + (targetBounds.Width - width) / 2;
        int y = targetBounds.Top + (int)Math.Round(16 * scale);
        x = Math.Max(workArea.Left + 4, Math.Min(x, workArea.Right - width - 4));
        y = Math.Max(workArea.Top + 4, Math.Min(y, workArea.Bottom - height - 4));

        // Create the handle without Show() so WinForms never activates the form.
        IntPtr handle = Handle;

        Bounds = new Rectangle(x, y, width, height);

        if (!_isWindows11)
            ApplyCapsuleRegion(width, height);

        _elapsed = 0;
        Opacity = 0;
        _showing = true;

        // Show above the target window without taking focus (SWP_NOACTIVATE).
        NativeMethods.SetWindowPos(
            handle,
            NativeMethods.HWND_TOPMOST,
            x, y, width, height,
            NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);

        Invalidate();
        _timer.Start();
    }

    /// <summary>Hides the pill immediately and stops the fade timer.</summary>
    public void HideNow()
    {
        _timer.Stop();
        _showing = false;
        Opacity = 0;
        HideWindow();
    }

    private void HideWindow()
    {
        if (IsHandleCreated)
            NativeMethods.ShowWindow(Handle, NativeMethods.SW_HIDE);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (_font is null || _text.Length == 0)
            return;

        const TextFormatFlags flags = TextFormatFlags.HorizontalCenter
                                    | TextFormatFlags.VerticalCenter
                                    | TextFormatFlags.SingleLine
                                    | TextFormatFlags.NoPadding
                                    | TextFormatFlags.NoPrefix;

        TextRenderer.DrawText(
            e.Graphics,
            _text,
            _font,
            new Rectangle(0, 0, ClientSize.Width, ClientSize.Height),
            Color.FromArgb(245, 245, 245),
            BackColor,
            flags);
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (!_showing)
        {
            _timer.Stop();
            return;
        }

        _elapsed += IntervalMs;

        if (_elapsed < FadeInMs)
        {
            Opacity = MaxOpacity * (_elapsed / (double)FadeInMs);
        }
        else if (_elapsed < FadeInMs + HoldMs)
        {
            Opacity = MaxOpacity;
        }
        else if (_elapsed < FadeInMs + HoldMs + FadeOutMs)
        {
            double remaining = 1.0 - (_elapsed - FadeInMs - HoldMs) / (double)FadeOutMs;
            Opacity = MaxOpacity * Math.Max(0.0, remaining);
        }
        else
        {
            _timer.Stop();
            _showing = false;
            Opacity = 0;
            HideWindow();
        }
    }

    private void ApplyCapsuleRegion(int width, int height)
    {
        int diameter = Math.Min(width, height);
        using var path = new GraphicsPath();
        path.AddArc(0, 0, diameter, diameter, 90, 180);
        path.AddArc(width - diameter, 0, diameter, diameter, 270, 180);
        path.CloseFigure();

        Region?.Dispose();
        Region = new Region(path);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _showing = false;
            _timer.Dispose();
            _font?.Dispose();
            Region?.Dispose();
        }
        base.Dispose(disposing);
    }
}
