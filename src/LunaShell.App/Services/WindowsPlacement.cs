using System.Runtime.InteropServices;
using LunaShell.Core;

namespace LunaShell.App.Services;

internal static class WindowsPlacement
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct Rect { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo { public int Size; public Rect Monitor, Work; public uint Flags; }
    [DllImport("user32.dll")] private static extern nint MonitorFromWindow(nint hwnd, uint flags);
    [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern bool GetMonitorInfo(nint monitor, ref MonitorInfo info);
    [DllImport("user32.dll")] private static extern uint GetDpiForWindow(nint hwnd);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(nint hwnd, out Rect rect);
    [DllImport("user32.dll")] private static extern nint GetForegroundWindow();
    internal static bool IsForeground(nint hwnd) => hwnd != 0 && GetForegroundWindow() == hwnd;
    [DllImport("user32.dll")] private static extern bool SetWindowPos(nint hwnd, nint after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(nint hwnd);
    [DllImport("user32.dll")] private static extern bool IsIconic(nint hwnd);
    internal delegate void WinEventProc(nint hook, uint evt, nint hwnd, int obj, int child, uint thread, uint time);
    [DllImport("user32.dll")] internal static extern nint SetWinEventHook(uint min, uint max, nint module, WinEventProc callback, uint process, uint thread, uint flags);
    [DllImport("user32.dll")] internal static extern bool UnhookWinEvent(nint hook);

    private static MonitorInfo Info(nint hwnd)
    {
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        GetMonitorInfo(MonitorFromWindow(hwnd, 2), ref info);
        return info;
    }
    internal static double Scale(nint hwnd) => Math.Max(96, (int)GetDpiForWindow(hwnd)) / 96.0;
    internal static WorkArea Work(nint hwnd)
    {
        var r = Info(hwnd).Work;
        return new(r.Left, r.Top, r.Right, r.Bottom);
    }
    internal static void Move(nint hwnd, BarBounds b) =>
        SetWindowPos(hwnd, 0, b.X, b.Y, b.Width, b.Height, 0x0014); // NOZORDER | NOACTIVATE
    internal static Rect Bounds(nint hwnd)
    {
        GetWindowRect(hwnd, out var rect);
        return rect;
    }
    internal static bool ForegroundFullscreen(nint bar, nint panel)
    {
        var fg = GetForegroundWindow();
        if (fg == 0 || fg == bar || fg == panel || !IsWindowVisible(fg) || IsIconic(fg)) return false;
        if (MonitorFromWindow(fg, 2) != MonitorFromWindow(bar, 2)) return false;
        if (!GetWindowRect(fg, out var r)) return false;
        var m = Info(bar).Monitor;
        return r.Left <= m.Left && r.Top <= m.Top && r.Right >= m.Right && r.Bottom >= m.Bottom;
    }
}
