using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using LunaShell.App.Commands;
using LunaShell.App.Models;
using LunaShell.App.Services;
using LunaShell.Core;

namespace LunaShell.App.ViewModels;

public sealed class MainViewModel : ObservableObject, IDisposable
{
    private readonly SettingsStore store;
    private readonly DispatcherTimer timer;
    private ShellSettings settings;
    private DateTime now = DateTime.Now;
    public ShellSettings Settings => settings;
    public IReadOnlyList<LaunchItem> Applications { get; }
    public string Clock => now.ToString(settings.Use24Hour ? "HH:mm" : "h:mm tt", CultureInfo.CurrentCulture);
    public string Date => now.ToString("D", CultureInfo.CurrentCulture);
    public DateTime Today => now.Date;
    public RelayCommand MoonCommand { get; }
    public RelayCommand LauncherCommand { get; }
    public RelayCommand CalendarCommand { get; }
    public RelayCommand SettingsCommand { get; }
    public RelayCommand ExitCommand { get; }
    public event Action<string>? PanelRequested;
    public event Action? SettingsChanged;

    public MainViewModel(SettingsStore store, ApplicationDiscovery discovery)
    {
        this.store = store;
        settings = store.Load();
        var icons = new ShellIconCache();
        Applications = discovery.Discover().Select(item => item with { Icon = icons.Get(item.Target) }).ToArray();
        MoonCommand = new(() => PanelRequested?.Invoke("home"));
        LauncherCommand = new(() => PanelRequested?.Invoke("apps"));
        CalendarCommand = new(() => PanelRequested?.Invoke("calendar"));
        SettingsCommand = new(() => PanelRequested?.Invoke("settings"));
        ExitCommand = new(() => Application.Current.Shutdown());
        timer = new DispatcherTimer(DispatcherPriority.Background);
        timer.Tick += Tick;
        ScheduleTick();
    }

    private void ScheduleTick()
    {
        var current = DateTime.Now;
        timer.Interval = TimeSpan.FromMilliseconds(60000 - current.TimeOfDay.TotalMilliseconds % 60000 + 30);
        timer.Start();
    }
    private void Tick(object? sender, EventArgs e)
    {
        timer.Stop();
        now = DateTime.Now;
        Notify(nameof(Clock)); Notify(nameof(Date)); Notify(nameof(Today));
        ScheduleTick();
    }
    public void Apply(ShellSettings next)
    {
        next = next.Validated();
        try { store.Save(next); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("No se pudo guardar la configuración. " + ex.Message, "Luna Shell");
            return;
        }
        settings = next;
        ThemeService.Apply(settings.Theme);
        Notify(nameof(Settings)); Notify(nameof(Clock));
        SettingsChanged?.Invoke();
    }
    public void Launch(LaunchItem item)
    {
        try { ApplicationDiscovery.Launch(item); }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            MessageBox.Show($"No se pudo abrir {item.Name}. {ex.Message}", "Luna Shell");
        }
    }
    public void Dispose() { timer.Stop(); timer.Tick -= Tick; }
}
