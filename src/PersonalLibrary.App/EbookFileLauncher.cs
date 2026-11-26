using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace PersonalLibrary.App;

internal static class EbookFileLauncher
{
    public static void Open(string path)
    {
        if (!File.Exists(path)) throw new IOException("This ebook moved or is unavailable. Refresh the Calibre connection.");
        var viewer = Path.GetExtension(path).Equals(".epub", StringComparison.OrdinalIgnoreCase) ? CalibreViewer() : null;
        try
        {
            if (viewer != null)
            {
                var start = new ProcessStartInfo(viewer) { UseShellExecute = false };
                start.ArgumentList.Add(path); Process.Start(start);
            }
            else Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Win32Exception ex)
        {
            throw new IOException("The ebook is present, but Windows could not open its reader. Install/configure an ebook reader or use Calibre's ebook viewer. File: " + path, ex);
        }
    }

    private static string? CalibreViewer()
    {
        var candidates = new List<string>();
        foreach (var root in new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) })
            if (root.Length > 0) candidates.Add(Path.Combine(root, "Calibre2", "ebook-viewer.exe"));
        foreach (var hive in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            using var key = hive.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\ebook-viewer.exe");
            if (key?.GetValue(null) is string installed) candidates.Add(installed.Trim('"'));
        }
        return candidates.FirstOrDefault(File.Exists);
    }
}
