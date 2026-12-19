using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using LunaShell.App.ViewModels;

namespace LunaShell.App.Services;

internal static class ProcessProfile
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Counters
    {
        public uint Size, PageFaultCount;
        public nuint PeakWorkingSetSize, WorkingSetSize, QuotaPeakPagedPoolUsage,
            QuotaPagedPoolUsage, QuotaPeakNonPagedPoolUsage, QuotaNonPagedPoolUsage,
            PagefileUsage, PeakPagefileUsage, PrivateUsage, PrivateWorkingSetSize, SharedCommitUsage;
    }
    [DllImport("psapi.dll", SetLastError = true)]
    private static extern bool GetProcessMemoryInfo(nint process, ref Counters counters, uint size);

    public static async Task Run(MainViewModel model, string output)
    {
        using var process = Process.GetCurrentProcess();
        var csv = new StringBuilder("seconds,animations,working_set_bytes,private_working_set_bytes,managed_bytes,cpu_percent\n");
        var clock = Stopwatch.StartNew();
        var lastTime = clock.Elapsed.TotalSeconds;
        var lastCpu = process.TotalProcessorTime;
        double startup = (DateTime.Now - process.StartTime).TotalMilliseconds;
        for (int i = 1; i <= 300; i++)
        {
            if (i == 151) model.Apply(model.Settings with { Animations = false });
            await Task.Delay(1000);
            process.Refresh();
            double now = clock.Elapsed.TotalSeconds;
            var cpu = process.TotalProcessorTime;
            double percent = (cpu - lastCpu).TotalSeconds / (now - lastTime) / Environment.ProcessorCount * 100;
            var counters = new Counters { Size = (uint)Marshal.SizeOf<Counters>() };
            bool available = GetProcessMemoryInfo(process.Handle, ref counters, counters.Size);
            csv.AppendLine(FormattableString.Invariant($"{now:F3},{model.Settings.Animations},{process.WorkingSet64},{(available ? counters.PrivateWorkingSetSize.ToString() : "")},{GC.GetTotalMemory(false)},{percent:F4}"));
            lastTime = now;
            lastCpu = cpu;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
        File.WriteAllText(output, csv.ToString());
        File.WriteAllText(output + ".startup.txt", $"ContentRendered desde inicio del proceso: {startup:F0} ms");
    }
}
