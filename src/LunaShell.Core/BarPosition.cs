namespace LunaShell.Core;

public readonly record struct WorkArea(int Left, int Top, int Right, int Bottom);
public readonly record struct BarBounds(int X, int Y, int Width, int Height);

public static class BarPosition
{
    // All coordinates are physical pixels. The caller supplies the monitor scale.
    public static BarBounds Calculate(WorkArea area, ShellSettings settings, double scale, double desiredHeight)
    {
        settings = settings.Validated();
        if (!double.IsFinite(scale) || scale <= 0) scale = 1;
        int width = Math.Clamp((int)Math.Round(settings.BarWidth * scale), 1, Math.Max(1, area.Right - area.Left));
        int height = Math.Clamp((int)Math.Round(desiredHeight * scale), 1, Math.Max(1, area.Bottom - area.Top));
        int gap = Math.Min((int)Math.Round(settings.EdgeGap * scale), Math.Max(0, area.Right - area.Left - width));
        int x = settings.Side == BarSide.Left ? area.Left + gap : area.Right - gap - width;
        return new(x, area.Top + (area.Bottom - area.Top - height) / 2, width, height);
    }
}

public static class ApplicationAvailability
{
    public static string? FirstAvailable(IEnumerable<string> candidates, Func<string, bool> exists) =>
        candidates.FirstOrDefault(exists);
}
