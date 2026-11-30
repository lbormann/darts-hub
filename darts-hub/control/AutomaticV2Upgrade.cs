using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using DartsHub.V1Upgrade;

namespace darts_hub.control;

internal static class AutomaticV2Upgrade
{
    internal static async Task RunAsync(string source, bool terminal, IProgress<string>? progress)
    {
        var marker = Path.Combine(source, ".dartshub-v2-handoff");
        if (!File.Exists(marker))
        {
            await UpgradeToV2.UpgradeAsync(source, terminal, progress);
            return;
        }

        var executable = Path.Combine(UpgradeToV2.DefaultInstallation(), UpgradeToV2.ExecutableRelativePath());
        if (!File.Exists(executable))
            throw new FileNotFoundException("The migrated v2 installation is no longer present.");
        if (IsRunning(executable)) return;
        var start = new ProcessStartInfo(executable)
        {
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(executable)!
        };
        if (terminal) start.ArgumentList.Add("--tui");
        start.ArgumentList.Add("--wait-for-v1-exit");
        start.ArgumentList.Add(Environment.ProcessId.ToString());
        using var child = Process.Start(start) ?? throw new IOException("v2 could not start.");
    }

    internal static bool TryConfigure(IClassicDesktopStyleApplicationLifetime desktop)
    {
        var source = Helper.GetAppBasePath();
        if (!File.Exists(Path.Combine(source, "config.json")) ||
            !File.Exists(Path.Combine(source, "apps-downloadable.json")))
            return false;

        var status = new TextBlock
        {
            Text = "Darts-Hub 2.0 wird vorbereitet / Preparing Darts-Hub 2.0…",
            TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };
        var window = new Window
        {
            Title = "Darts-Hub 2.0",
            Width = 560, Height = 160, CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Content = new Border { Padding = new Avalonia.Thickness(24), Child = status }
        };
        var previousMode = desktop.ShutdownMode;
        desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        desktop.MainWindow = window;
        bool busy = true;
        window.Closing += (_, e) => { if (busy) e.Cancel = true; };
        window.Opened += async (_, _) =>
        {
            try
            {
                // MainWindow has not started any v1 extensions.
                await RunAsync(source, terminal: false, new Progress<string>(message => status.Text = message));
                busy = false;
                desktop.Shutdown();
            }
            catch (Exception ex)
            {
                Trace.WriteLine("Automatic v2 migration stopped: " + ex.GetType().Name);
                var main = new MainWindow();
                desktop.MainWindow = main;
                main.Show();
                busy = false;
                window.Close();
                desktop.ShutdownMode = previousMode;
                _ = main.RenderMessageBox("Darts-Hub 2.0",
                    ex is PlatformNotSupportedException
                        ? "Für den Umstieg ist ein 64-Bit-Hub erforderlich. / The upgrade requires a 64-bit Hub."
                        : "Der Umstieg wurde nicht abgeschlossen. Darts-Hub v1 bleibt verfügbar. Fehlgeschlagene Versuche und der Migrationsbericht liegen neben dem v2-Datenordner.\n\n" +
                          "The upgrade did not complete. Darts-Hub v1 remains available. Failed attempts and their migration report are stored beside the v2 data directory.",
                    MsBox.Avalonia.Enums.Icon.Warning);
            }
        };
        return true;
    }

    private static bool IsRunning(string executable)
    {
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        foreach (var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(executable)))
        {
            using (process)
            {
                try { if (string.Equals(process.MainModule?.FileName, executable, comparison)) return true; }
                catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            }
        }
        return false;
    }
}
