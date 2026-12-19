using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using LunaShell.Core;

namespace LunaShell.App.Services;

public sealed class ShellIconCache
{
    private readonly LookupCache<string, ImageSource?> cache = new(Extract);
    public ImageSource? Get(string? target) => target == null ? null : cache.Get(target);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ShellFileInfo
    {
        public nint Icon;
        public int IconIndex;
        public uint Attributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string DisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string TypeName;
    }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern nint SHGetFileInfo(string path, uint attributes, out ShellFileInfo info, uint size, uint flags);
    [DllImport("user32.dll")] private static extern bool DestroyIcon(nint icon);
    [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
    private static extern int AssocQueryString(uint flags, uint kind, string association, string? extra,
        StringBuilder? output, ref uint length);

    private static ImageSource? Extract(string target)
    {
        try
        {
            string path = target;
            if (target == "explorer.exe")
                path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), target);
            else if (Uri.TryCreate(target, UriKind.Absolute, out var uri) && !uri.IsFile)
            {
                uint size = 0;
                AssocQueryString(0, 2, uri.Scheme, "open", null, ref size);
                if (size == 0) return null;
                var buffer = new StringBuilder((int)size);
                if (AssocQueryString(0, 2, uri.Scheme, "open", buffer, ref size) != 0) return null;
                path = buffer.ToString();
            }
            if (!File.Exists(path)) return null;
            if (SHGetFileInfo(path, 0, out var info, (uint)Marshal.SizeOf<ShellFileInfo>(), 0x100) == 0 || info.Icon == 0)
                return null;
            try
            {
                var image = Imaging.CreateBitmapSourceFromHIcon(info.Icon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                image.Freeze();
                return image;
            }
            finally { DestroyIcon(info.Icon); }
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or ExternalException) { return null; }
    }
}
