using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Globalization;
using LunaShell.App.Services;
using LunaShell.App.ViewModels;
using LunaShell.App.Views;
using LunaShell.Core;

namespace LunaShell.App;

public partial class App : Application
{
    private MainViewModel? model;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));
        bool diagnostics = e.Args.Length == 2 && e.Args[0] == "--diagnostics";
        bool profile = e.Args.Length == 2 && e.Args[0] == "--profile";
        var store = new SettingsStore(diagnostics || profile
            ? Path.Combine(Path.GetTempPath(), "LunaShellDiagnostics", Guid.NewGuid().ToString("N"), "settings.json")
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LunaShell", "settings.json"));
        model = new MainViewModel(store, new ApplicationDiscovery());
        ThemeService.Apply(model.Settings.Theme);
        var bar = new BarWindow(model);
        MainWindow = bar;
        bar.Show();
        if (profile)
            bar.ContentRendered += async (_, _) =>
            {
                try { await ProcessProfile.Run(model, e.Args[1]); }
                catch (Exception ex) { File.WriteAllText(e.Args[1] + ".error.txt", ex.ToString()); }
                finally { Shutdown(); }
            };
        if (diagnostics)
            bar.ContentRendered += async (_, _) =>
            {
                try { await VisualDiagnostics.Run(bar, model, e.Args[1]); }
                catch (Exception ex) { File.WriteAllText(Path.Combine(e.Args[1], "diagnostic-error.txt"), ex.ToString()); }
                finally { Shutdown(); }
            };
    }

    protected override void OnExit(ExitEventArgs e)
    {
        model?.Dispose();
        base.OnExit(e);
    }
}
