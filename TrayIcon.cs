using System.Drawing;
using System.Windows.Forms;

namespace PinTop;

/// <summary>Loads the tray icon from the embedded pintop.ico resource.</summary>
internal static class TrayIcon
{
    private const string ResourceName = "PinTop.pintop.ico";

    public static Icon Create()
    {
        using Stream? stream = typeof(TrayIcon).Assembly.GetManifestResourceStream(ResourceName);
        if (stream is null)
            return (Icon)SystemIcons.Application.Clone();

        // Pick the frame that matches the tray size (16x16 at 100% scaling).
        return new Icon(stream, SystemInformation.SmallIconSize);
    }
}
