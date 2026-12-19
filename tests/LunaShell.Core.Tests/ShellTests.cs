using System.Text.Json;
using LunaShell.Core;
using Xunit;

namespace LunaShell.Core.Tests;

public sealed class ShellTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "LunaShellTests", Guid.NewGuid().ToString("N"));
    private string FilePath => Path.Combine(directory, "settings.json");

    [Fact]
    public void DefaultsAreUsable()
    {
        var settings = new ShellSettings();
        Assert.Equal(ShellTheme.Sakura, settings.Theme);
        Assert.Equal(BarSide.Left, settings.Side);
        Assert.True(settings.Animations);
        Assert.Equal(settings, settings.Validated());
    }
    [Fact]
    public void JsonRoundTripPreservesPreferences()
    {
        var settings = new ShellSettings { Theme = ShellTheme.Lunar, Side = BarSide.Right, Use24Hour = false };
        var json = JsonSerializer.Serialize(settings);
        Assert.Contains("Lunar", json);
        Assert.Equal(settings, JsonSerializer.Deserialize<ShellSettings>(json));
    }
    [Fact]
    public void InvalidValuesAreBounded()
    {
        var settings = new ShellSettings { Theme = (ShellTheme)99, Side = (BarSide)99, EdgeGap = -4, BarWidth = 900, IconSize = double.NaN, Opacity = 2 }.Validated();
        Assert.Equal(ShellTheme.Sakura, settings.Theme);
        Assert.Equal(BarSide.Left, settings.Side);
        Assert.Equal(0, settings.EdgeGap);
        Assert.Equal(100, settings.BarWidth);
        Assert.Equal(24, settings.IconSize);
        Assert.Equal(1, settings.Opacity);
    }
    [Fact]
    public void MissingAndCorruptFilesRecoverWithoutLosingOriginal()
    {
        var store = new SettingsStore(FilePath);
        Assert.Equal(new ShellSettings(), store.Load());
        Directory.CreateDirectory(directory);
        File.WriteAllText(FilePath, "{broken");
        Assert.Equal(new ShellSettings(), store.Load());
        Assert.Single(Directory.GetFiles(directory, "*.corrupt-*"));
        var next = new ShellSettings { Theme = ShellTheme.Minimal };
        store.Save(next);
        Assert.Equal(next, store.Load());
        Assert.Empty(Directory.GetFiles(directory, "*.tmp"));
    }
    [Theory]
    [InlineData(ShellTheme.Sakura, "Sakura")]
    [InlineData(ShellTheme.Lunar, "Lunar")]
    [InlineData(ShellTheme.Minimal, "Minimal")]
    [InlineData((ShellTheme)99, "Sakura")]
    public void ThemeNamesAreStable(ShellTheme theme, string expected) =>
        Assert.Equal(expected, ThemeSelection.ResourceName(theme));

    [Fact]
    public void PositionUsesPhysicalPixelsAndNegativeMonitorCoordinates()
    {
        var area = new WorkArea(-1920, 0, 0, 1040);
        var left = BarPosition.Calculate(area, new(), 1.5, 558);
        Assert.Equal(new BarBounds(-1896, 101, 96, 837), left);
        var right = BarPosition.Calculate(area, new() { Side = BarSide.Right }, 1.5, 558);
        Assert.Equal(-120, right.X);
    }
    [Fact]
    public void PositionFitsSmallWorkArea()
    {
        var bounds = BarPosition.Calculate(new(0, 0, 40, 100), new(), 1, 558);
        Assert.Equal(new BarBounds(0, 0, 40, 100), bounds);
    }
    [Fact]
    public void AvailabilityUsesFirstExistingCandidateOrNull()
    {
        Assert.Equal("second", ApplicationAvailability.FirstAvailable(["first", "second"], p => p == "second"));
        Assert.Null(ApplicationAvailability.FirstAvailable(["first"], _ => false));
    }
    public void Dispose() { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
}
