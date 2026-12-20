using System.Globalization;
using System.IO;
using System.Text;

namespace PinTop;

/// <summary>Small text log for troubleshooting. Writes to %LOCALAPPDATA%\PinTop\pin.log.</summary>
internal static class DebugLog
{
    private static readonly object Gate = new();
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    public static string FilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PinTop",
        "pin.log");

    public static void Write(string message)
    {
        try
        {
            lock (Gate)
            {
                string? directory = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
                              + " " + message + Environment.NewLine;
                File.AppendAllText(FilePath, line, Utf8NoBom);
            }
        }
        catch
        {
            // Logging must never break the app.
        }
    }
}
