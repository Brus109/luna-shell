using LunaShell.App.Commands;
using LunaShell.Core;

namespace LunaShell.App.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
    private ShellSettings draft;
    public Array Themes => Enum.GetValues<ShellTheme>();
    public Array Sides => Enum.GetValues<BarSide>();
    public ShellTheme Theme { get => draft.Theme; set { draft = draft with { Theme = value }; Notify(); } }
    public BarSide Side { get => draft.Side; set { draft = draft with { Side = value }; Notify(); } }
    public double EdgeGap { get => draft.EdgeGap; set { draft = draft with { EdgeGap = value }; Notify(); } }
    public double BarWidth { get => draft.BarWidth; set { draft = draft with { BarWidth = value }; Notify(); } }
    public double IconSize { get => draft.IconSize; set { draft = draft with { IconSize = value }; Notify(); } }
    public double Opacity { get => draft.Opacity; set { draft = draft with { Opacity = value }; Notify(); } }
    public bool Animations { get => draft.Animations; set { draft = draft with { Animations = value }; Notify(); } }
    public bool Use24Hour { get => draft.Use24Hour; set { draft = draft with { Use24Hour = value }; Notify(); } }
    public RelayCommand ApplyCommand { get; }
    public RelayCommand ResetCommand { get; }
    public SettingsViewModel(MainViewModel main)
    {
        draft = main.Settings;
        ApplyCommand = new(() => main.Apply(draft));
        ResetCommand = new(() => { draft = new(); Notify(string.Empty); main.Apply(draft); });
    }
}
