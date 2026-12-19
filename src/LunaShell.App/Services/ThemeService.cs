using System.Windows;
using LunaShell.Core;

namespace LunaShell.App.Services;

public static class ThemeService
{
    public static void Apply(ShellTheme theme)
    {
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var next = new ResourceDictionary
        {
            Source = new Uri($"Resources/{ThemeSelection.ResourceName(theme)}.xaml", UriKind.Relative)
        };
        dictionaries[0] = next;
    }
}
