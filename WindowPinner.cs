using System.Runtime.InteropServices;

namespace PinTop;

internal enum PinOutcome
{
    Ignored,
    Pinned,
    Unpinned,
    Failed,
}

/// <summary>Toggles topmost state and remembers which windows this app pinned.</summary>
internal sealed class WindowPinner
{
    // Desktop, taskbar and shell surfaces are never useful to pin.
    private static readonly string[] ShellClasses =
    {
        "Progman",
        "WorkerW",
        "Shell_TrayWnd",
        "Shell_SecondaryTrayWnd",
        "Windows.UI.Core.CoreWindow",
        "MultitaskingViewFrame",
    };

    private readonly HashSet<IntPtr> _pinned = new();

    /// <summary>
    /// Toggles topmost on the foreground window (resolved to its root window).
    /// If the foreground window is not pinnable and <paramref name="fallback"/> is pinnable,
    /// the fallback window is used instead.
    /// </summary>
    public PinOutcome ToggleActiveWindow(out IntPtr target, IntPtr fallback = default)
    {
        target = ResolveRoot(NativeMethods.GetForegroundWindow());

        if (!IsPinnableTarget(target))
        {
            IntPtr fallbackRoot = ResolveRoot(fallback);
            if (IsPinnableTarget(fallbackRoot))
            {
                target = fallbackRoot;
            }
            else
            {
                target = IntPtr.Zero;
                DebugLog.Write("Toggle: ignored. fore=[" + Describe(target) + "] fallback=[" + Describe(fallbackRoot) + "]");
                return PinOutcome.Ignored;
            }
        }

        bool wasTopMost = IsTopMost(target);
        IntPtr insertAfter = wasTopMost ? NativeMethods.HWND_NOTOPMOST : NativeMethods.HWND_TOPMOST;

        bool setTopMost = NativeMethods.SetWindowPos(
            target,
            insertAfter,
            0, 0, 0, 0,
            NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
        int setError = Marshal.GetLastWin32Error();

        bool isTopMost = IsTopMost(target);

        if (!setTopMost || isTopMost == wasTopMost)
        {
            // For example, an elevated window owned by another process.
            DebugLog.Write(
                "Toggle: FAILED hwnd=" + Hex(target) +
                " class=\"" + NativeMethods.GetClassName(target) + "\"" +
                " title=\"" + NativeMethods.GetWindowTitle(target) + "\"" +
                " SetWindowPos=" + setTopMost +
                " error=" + setError +
                " wasTopMost=" + wasTopMost +
                " isTopMost=" + isTopMost);
            return PinOutcome.Failed;
        }

        if (isTopMost)
            _pinned.Add(target);
        else
            _pinned.Remove(target);

        Prune();

        PinOutcome outcome = isTopMost ? PinOutcome.Pinned : PinOutcome.Unpinned;
        DebugLog.Write(
            "Toggle: " + outcome +
            " hwnd=" + Hex(target) +
            " class=\"" + NativeMethods.GetClassName(target) + "\"" +
            " title=\"" + NativeMethods.GetWindowTitle(target) + "\"" +
            " SetWindowPos=" + setTopMost +
            " error=" + setError +
            " wasTopMost=" + wasTopMost +
            " isTopMost=" + isTopMost);
        return outcome;
    }

    /// <summary>Removes topmost from every window this app pinned that still exists.</summary>
    public void UnpinAll()
    {
        foreach (IntPtr hwnd in _pinned)
        {
            if (NativeMethods.IsWindow(hwnd) && IsTopMost(hwnd))
            {
                bool ok = NativeMethods.SetWindowPos(
                    hwnd,
                    NativeMethods.HWND_NOTOPMOST,
                    0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
                int error = Marshal.GetLastWin32Error();
                DebugLog.Write("UnpinAll: hwnd=" + Hex(hwnd) + " SetWindowPos=" + ok + " error=" + error);
            }
        }
        _pinned.Clear();
    }

    public static bool IsPinnableTarget(IntPtr hwnd)
        => hwnd != IntPtr.Zero
           && NativeMethods.IsWindow(hwnd)
           && NativeMethods.IsWindowVisible(hwnd)
           && IsPinnable(hwnd);

    /// <summary>Returns the top-level (root) ancestor of a window; the same window if it has none.</summary>
    public static IntPtr ResolveRoot(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero)
            return IntPtr.Zero;

        IntPtr root = NativeMethods.GetAncestor(hwnd, NativeMethods.GA_ROOT);
        return root != IntPtr.Zero ? root : hwnd;
    }

    private static bool IsPinnable(IntPtr hwnd)
    {
        // Never pin our own windows (overlay, dialogs).
        NativeMethods.GetWindowThreadProcessId(hwnd, out uint processId);
        if (processId == (uint)Environment.ProcessId)
            return false;

        string className = NativeMethods.GetClassName(hwnd);
        if (className.Length == 0)
            return false;

        foreach (string shellClass in ShellClasses)
        {
            if (className == shellClass)
                return false;
        }

        if (!NativeMethods.GetWindowRect(hwnd, out NativeMethods.RECT rect))
            return false;

        return rect.Right - rect.Left > 0 && rect.Bottom - rect.Top > 0;
    }

    // WS_EX_TOPMOST (0x8) read with GetWindowLongPtrW(GWL_EXSTYLE = -20), 64-bit safe.
    private static bool IsTopMost(IntPtr hwnd)
        => ((long)NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GWL_EXSTYLE) & NativeMethods.WS_EX_TOPMOST) != 0;

    private void Prune() => _pinned.RemoveWhere(hwnd => !NativeMethods.IsWindow(hwnd));

    private static string Hex(IntPtr hwnd) => "0x" + hwnd.ToInt64().ToString("X");

    private static string Describe(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero)
            return "0x0";
        return Hex(hwnd)
               + " class=\"" + NativeMethods.GetClassName(hwnd) + "\""
               + " title=\"" + NativeMethods.GetWindowTitle(hwnd) + "\""
               + " visible=" + NativeMethods.IsWindowVisible(hwnd);
    }
}
