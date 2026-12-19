using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using LunaShell.App.ViewModels;
using LunaShell.App.Views;
using LunaShell.Core;

namespace LunaShell.App.Services;

internal static class VisualDiagnostics
{
    public static async Task Run(BarWindow bar, MainViewModel model, string output)
    {
        Directory.CreateDirectory(output);
        using var process = Process.GetCurrentProcess();
        double startupMs = (DateTime.Now - process.StartTime).TotalMilliseconds;
        await Task.Delay(300);
        await bar.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
        bar.UpdateLayout();
        Capture(bar, Path.Combine(output, "bar-sakura.png"));
        model.Apply(model.Settings with { Theme = ShellTheme.Lunar, Animations = false });
        await bar.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
        Capture(bar, Path.Combine(output, "bar-lunar.png"));
        bar.RequestPanel("calendar");
        await bar.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
        var panel = bar.OwnedWindows.OfType<PanelWindow>().FirstOrDefault();
        if (panel != null) Capture(panel, Path.Combine(output, "calendar.png"));
        panel?.Close();
        model.Apply(model.Settings with { Theme = ShellTheme.Minimal, Animations = false });
        await bar.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
        Capture(bar, Path.Combine(output, "bar-minimal.png"));
        model.Apply(model.Settings with { Theme = ShellTheme.Lunar });
        model.Apply(model.Settings with { Animations = true });
        bar.RequestPanel("settings");
        await Task.Delay(250);
        await bar.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
        panel = bar.OwnedWindows.OfType<PanelWindow>().FirstOrDefault();
        if (panel != null) Capture(panel, Path.Combine(output, "settings.png"));
        panel?.Close();
        var measurements = new List<string> { $"Inicio hasta ContentRendered: {startupMs:F0} ms." };
        foreach (bool animations in new[] { true, false })
        {
            model.Apply(model.Settings with { Animations = animations });
            process.Refresh();
            var cpu = process.TotalProcessorTime;
            var watch = Stopwatch.StartNew();
            await Task.Delay(5000);
            watch.Stop();
            process.Refresh();
            double percent = (process.TotalProcessorTime - cpu).TotalSeconds / watch.Elapsed.TotalSeconds / Environment.ProcessorCount * 100;
            measurements.Add($"Animaciones={animations}: CPU media {percent:F2} % en {watch.Elapsed.TotalSeconds:F1} s; memoria de trabajo {process.WorkingSet64 / 1048576.0:F1} MiB; privada {process.PrivateMemorySize64 / 1048576.0:F1} MiB.");
        }
        File.WriteAllText(Path.Combine(output, "diagnostic.txt"),
            "Diagnóstico de vistas WPF y muestreo breve en reposo.\n" + string.Join("\n", measurements));
    }
    private static void Capture(Window window, string path)
    {
        if (window.Content is not FrameworkElement visual) return;
        int width = Math.Max(1, (int)Math.Ceiling(visual.ActualWidth));
        int height = Math.Max(1, (int)Math.Ceiling(visual.ActualHeight));
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(path);
        encoder.Save(stream);
    }
}
