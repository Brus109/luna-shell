using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using LunaShell.App.Models;
using LunaShell.App.Services;
using LunaShell.App.ViewModels;
using LunaShell.Core;

namespace LunaShell.App.Views;

public partial class BarWindow : Window
{
    private readonly MainViewModel model;
    private readonly WindowsPlacement.WinEventProc callback;
    private nint hwnd, foregroundHook, locationHook;
    private PanelWindow? panel;
    private bool suppressed;
    private bool queued;

    public BarWindow(MainViewModel model)
    {
        InitializeComponent();
        this.model = model;
        DataContext = model;
        Width = model.Settings.BarWidth;
        callback = OnWinEvent;
        model.PanelRequested += OpenPanel;
        model.SettingsChanged += Place;
        SourceInitialized += InitializeSource;
        Loaded += (_, _) => { Place(); CheckFullscreen(); };
        Closed += Cleanup;
    }
    private void InitializeSource(object? sender, EventArgs e)
    {
        hwnd = new WindowInteropHelper(this).Handle;
        HwndSource.FromHwnd(hwnd)?.AddHook(WindowMessage);
        foregroundHook = WindowsPlacement.SetWinEventHook(3, 3, 0, callback, 0, 0, 0);
        locationHook = WindowsPlacement.SetWinEventHook(0x800B, 0x800B, 0, callback, 0, 0, 0);
    }
    private nint WindowMessage(nint handle, int msg, nint w, nint l, ref bool handled)
    {
        if (msg is 0x007E or 0x02E0 or 0x001A) QueueRefresh(true);
        return 0;
    }
    private void OnWinEvent(nint hook, uint evt, nint window, int obj, int child, uint thread, uint time)
    {
        if (evt == 3 || (obj == 0 && child == 0 && WindowsPlacement.IsForeground(window))) QueueRefresh(false);
    }
    private bool needsPlacement;
    private void QueueRefresh(bool reposition)
    {
        needsPlacement |= reposition;
        if (queued) return;
        queued = true;
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            queued = false;
            if (needsPlacement) { needsPlacement = false; Place(); }
            CheckFullscreen();
        }));
    }
    private void Place()
    {
        if (hwnd == 0) return;
        var area = WindowsPlacement.Work(hwnd);
        var scale = WindowsPlacement.Scale(hwnd);
        // Ten buttons, two separators, clock and the surface padding.
        var bounds = BarPosition.Calculate(area, model.Settings, scale, 530);
        SizeToContent = SizeToContent.Manual;
        Width = bounds.Width / scale;
        Height = bounds.Height / scale;
        WindowsPlacement.Move(hwnd, bounds);
    }
    private void CheckFullscreen()
    {
        if (hwnd == 0) return;
        bool full = WindowsPlacement.ForegroundFullscreen(hwnd, panel == null ? 0 : new WindowInteropHelper(panel).Handle);
        if (full == suppressed) return;
        suppressed = full;
        if (full)
        {
            panel?.Close();
            Hide();
        }
        else
        {
            ShowActivated = false;
            Show();
            Place();
        }
    }
    internal void RequestPanel(string kind) => OpenPanel(kind);
    private void OpenPanel(string kind)
    {
        if (panel?.Kind == kind) { panel.Close(); return; }
        panel?.Close();
        panel = new PanelWindow(model, kind) { Owner = this };
        panel.Closed += (_, _) => panel = null;
        panel.Show();
        var panelHandle = new WindowInteropHelper(panel).Handle;
        var area = WindowsPlacement.Work(hwnd);
        var bar = WindowsPlacement.Bounds(hwnd);
        var scale = WindowsPlacement.Scale(hwnd);
        int width = Math.Min((int)(panel.Width * scale), area.Right - area.Left);
        int height = Math.Min((int)(panel.Height * scale), area.Bottom - area.Top);
        int gap = (int)(12 * scale);
        int x = model.Settings.Side == BarSide.Left ? bar.Right + gap : bar.Left - gap - width;
        x = Math.Clamp(x, area.Left, Math.Max(area.Left, area.Right - width));
        int y = Math.Clamp(bar.Top + (bar.Bottom - bar.Top - height) / 2, area.Top, Math.Max(area.Top, area.Bottom - height));
        WindowsPlacement.Move(panelHandle, new(x, y, width, height));
        panel.AnimateIn(model.Settings.Animations);
    }
    private void LaunchClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: LaunchItem item }) model.Launch(item);
    }
    private void Cleanup(object? sender, EventArgs e)
    {
        model.PanelRequested -= OpenPanel;
        model.SettingsChanged -= Place;
        panel?.Close();
        if (foregroundHook != 0) WindowsPlacement.UnhookWinEvent(foregroundHook);
        if (locationHook != 0) WindowsPlacement.UnhookWinEvent(locationHook);
        Application.Current.Shutdown();
    }
}
