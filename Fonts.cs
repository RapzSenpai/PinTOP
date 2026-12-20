using System.Drawing;
using System.Drawing.Text;

namespace PinTop;

internal static class Fonts
{
    private static readonly string UiFamily = ResolveFamily(
        "Segoe UI Variable Text",
        "Segoe UI Variable Small",
        "Segoe UI");

    public static string Ui => UiFamily;

    private static string ResolveFamily(params string[] candidates)
    {
        try
        {
            using var installed = new InstalledFontCollection();
            var names = new HashSet<string>(
                installed.Families.Select(family => family.Name),
                StringComparer.OrdinalIgnoreCase);

            foreach (string candidate in candidates)
            {
                if (names.Contains(candidate))
                    return candidate;
            }
        }
        catch
        {
            // Fall back to the last candidate.
        }

        return candidates[^1];
    }
}
