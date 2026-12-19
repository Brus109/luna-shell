using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using LunaShell.App.Models;
using LunaShell.App.ViewModels;

namespace LunaShell.App.Views;

public partial class PanelWindow : Window
{
    private readonly MainViewModel model;
    public string Kind { get; }
    public PanelWindow(MainViewModel model, string kind)
    {
        InitializeComponent();
        this.model = model;
        Kind = kind;
        DataContext = model;
        switch (kind)
        {
            case "calendar":
                Heading.Text = "Calendario";
                CalendarPanel.Visibility = Visibility.Visible;
                CalendarPanel.DataContext = new CalendarViewModel();
                Height = 420;
                break;
            case "settings":
                Heading.Text = "Configuración";
                SettingsPanel.Visibility = Visibility.Visible;
                SettingsPanel.DataContext = new SettingsViewModel(model);
                Height = 590;
                break;
            case "apps":
                Heading.Text = "Acceso rápido";
                AppsPanel.Visibility = Visibility.Visible;
                Height = 340;
                break;
            default:
                Heading.Text = "Inicio";
                HomePanel.Visibility = Visibility.Visible;
                HomeDate.Text = model.Date;
                Height = 260;
                break;
        }
    }
    public void AnimateIn(bool enabled)
    {
        if (!enabled || !SystemParameters.ClientAreaAnimation) return;
        var duration = FindResource("MotionDuration") is Duration d ? d : new Duration(TimeSpan.FromMilliseconds(180));
        var easing = new QuadraticEase { EasingMode = EasingMode.EaseOut };
        Opacity = 0;
        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, duration) { EasingFunction = easing });
        var transform = new TranslateTransform(0, 6);
        if (Content is FrameworkElement content) content.RenderTransform = transform;
        transform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(6, 0, duration) { EasingFunction = easing });
    }
    private void CloseClick(object sender, RoutedEventArgs e) => Close();
    private void LaunchClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: LaunchItem item }) { model.Launch(item); Close(); }
    }
    private void AppsClick(object sender, RoutedEventArgs e) => ChangePanel("apps");
    private void SettingsClick(object sender, RoutedEventArgs e) => ChangePanel("settings");
    private void ChangePanel(string kind)
    {
        if (Owner is BarWindow bar) bar.RequestPanel(kind);
    }
}
