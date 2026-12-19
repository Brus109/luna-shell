using System.Windows.Media;

namespace LunaShell.App.Models;

public sealed record LaunchItem(string Name, string Symbol, string? Target)
{
    public ImageSource? Icon { get; init; }
    public string FallbackGlyph => Name switch
    {
        "Explorador de archivos" => "\uE8B7",
        "Navegador predeterminado" => "\uE774",
        _ => "\uECAA"
    };
    public bool Available => Target is not null;
    public string Hint => Available ? Name : $"{Name} · no disponible";
}
