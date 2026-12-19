using System.Text.Json.Serialization;

namespace LunaShell.Core;

[JsonConverter(typeof(JsonStringEnumConverter<ShellTheme>))]
public enum ShellTheme { Sakura, Lunar, Minimal }
[JsonConverter(typeof(JsonStringEnumConverter<BarSide>))]
public enum BarSide { Left, Right }

public sealed record ShellSettings
{
    public ShellTheme Theme { get; init; } = ShellTheme.Sakura;
    public BarSide Side { get; init; } = BarSide.Left;
    public double EdgeGap { get; init; } = 16;
    public double BarWidth { get; init; } = 64;
    public double IconSize { get; init; } = 24;
    public double Opacity { get; init; } = 0.94;
    public bool Animations { get; init; } = true;
    public bool Use24Hour { get; init; } = true;

    public ShellSettings Validated()
    {
        static double Bound(double value, double min, double max, double fallback) =>
            double.IsFinite(value) ? Math.Clamp(value, min, max) : fallback;
        return this with
        {
            Theme = Enum.IsDefined(Theme) ? Theme : ShellTheme.Sakura,
            Side = Enum.IsDefined(Side) ? Side : BarSide.Left,
            EdgeGap = Bound(EdgeGap, 0, 100, 16),
            BarWidth = Bound(BarWidth, 52, 100, 64),
            IconSize = Bound(IconSize, 16, 36, 24),
            Opacity = Bound(Opacity, 0.5, 1, 0.94)
        };
    }
}

public static class ThemeSelection
{
    public static string ResourceName(ShellTheme theme) => theme switch
    {
        ShellTheme.Lunar => "Lunar",
        ShellTheme.Minimal => "Minimal",
        _ => "Sakura"
    };
}
