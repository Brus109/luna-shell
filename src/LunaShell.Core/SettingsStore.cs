using System.Text.Json;

namespace LunaShell.Core;

public sealed class SettingsStore(string path)
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public ShellSettings Load()
    {
        try
        {
            if (!File.Exists(path)) return new();
            return (JsonSerializer.Deserialize<ShellSettings>(File.ReadAllText(path), Options) ?? new()).Validated();
        }
        catch (JsonException) { PreserveCorrupt(); return new(); }
        catch (IOException) { return new(); }
        catch (UnauthorizedAccessException) { return new(); }
    }

    private void PreserveCorrupt()
    {
        try { File.Move(path, path + ".corrupt-" + Guid.NewGuid().ToString("N")); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    public void Save(ShellSettings settings)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        Directory.CreateDirectory(directory);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(settings.Validated(), Options));
            File.Move(temporary, path, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}
