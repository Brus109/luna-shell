using System.Diagnostics;
using System.IO;
using Microsoft.Win32;
using LunaShell.App.Models;
using LunaShell.Core;

namespace LunaShell.App.Services;

public sealed class ApplicationDiscovery
{
    public IReadOnlyList<LaunchItem> Discover() =>
    [
        new("Explorador de archivos", "\uE8B7", "explorer.exe"),
        new("Navegador predeterminado", "\uE774", "https://www.example.com"),
        new("Visual Studio Code", "VS", Find("Visual Studio Code", "code.exe") ?? Find("Code", "code.exe")),
        new("Spotify", "S", Find("Spotify", "Spotify.exe") ?? FindProtocol("spotify")),
        new("Discord", "D", Find("Discord", "Discord.exe"))
    ];

    private static string? Find(string name, string executable)
    {
        var candidates = new List<string>();
        foreach (var root in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            try
            {
                using var key = root.OpenSubKey($@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\{executable}");
                if (key?.GetValue(null) is string path) candidates.Add(path.Trim('"'));
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException) { }
        }
        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
            if (!string.IsNullOrWhiteSpace(dir)) candidates.Add(Path.Combine(dir.Trim('"'), executable));
        var found = ApplicationAvailability.FirstAvailable(candidates, File.Exists);
        if (found != null) return found;

        // Start menu shortcuts cover per-user installations without fixed install paths.
        foreach (var folder in new[] { Environment.SpecialFolder.StartMenu, Environment.SpecialFolder.CommonStartMenu })
        {
            var directory = Environment.GetFolderPath(folder);
            try
            {
                if (Directory.Exists(directory))
                {
                    var shortcut = Directory.EnumerateFiles(directory, "*.lnk", SearchOption.AllDirectories)
                        .FirstOrDefault(p => Path.GetFileNameWithoutExtension(p).Equals(name, StringComparison.OrdinalIgnoreCase));
                    if (shortcut != null) return shortcut;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        return null;
    }

    private static string? FindProtocol(string protocol)
    {
        try
        {
            using var key = Registry.ClassesRoot.OpenSubKey(protocol);
            return key?.GetValue("URL Protocol") != null ? protocol + ":" : null;
        }
        catch (System.Security.SecurityException) { return null; }
    }

    public static void Launch(LaunchItem item)
    {
        if (item.Target != null) Process.Start(new ProcessStartInfo(item.Target) { UseShellExecute = true });
    }
}
