using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using DartsHub.V1Upgrade;
using darts_hub.UI;
using MsBox.Avalonia.Enums;

namespace darts_hub.control;

internal static class AutomaticV2Upgrade
{
    internal static async Task<bool> RunAsync(string source, bool terminal, IProgress<string>? progress,
        Func<IReadOnlyList<string>, Task<bool>> confirmReplacement, Func<string, Task>? showNotice = null)
    {
        var marker = Path.Combine(source, ".dartshub-v2-handoff");
        if (!File.Exists(marker))
        {
            var result = await UpgradeToV2.UpgradeAsync(source, terminal, progress,
                confirmReplacement: confirmReplacement);
            if (result?.MissingPathsNotice is { } notice)
            {
                try
                {
                    if (showNotice != null) await showNotice(notice);
                    else if (terminal) Console.WriteLine(notice);
                }
                catch (Exception ex) { Trace.WriteLine("Could not display the migration notice: " + ex.GetType().Name); }
            }
            return result != null;
        }

        var executable = Path.Combine(UpgradeToV2.DefaultInstallation(), UpgradeToV2.ExecutableRelativePath());
        if (!File.Exists(executable))
            throw new FileNotFoundException("The migrated v2 installation is no longer present.");
        if (IsRunning(executable)) return true;
        var start = new ProcessStartInfo(executable)
        {
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(executable)!
        };
        if (terminal) start.ArgumentList.Add("--tui");
        start.ArgumentList.Add("--wait-for-v1-exit");
        start.ArgumentList.Add(Environment.ProcessId.ToString());
        using var child = Process.Start(start) ?? throw new IOException("v2 could not start.");
        return true;
    }

    private static string ReplacementPrompt(IReadOnlyList<string> paths) =>
        $"Vorhandenen Hub 2 durch {UpgradeToV2.TargetRelease} ersetzen und die Hub-1-Konfiguration importieren? " +
        "Die bestehenden Ordner werden samt Daten und Schlüsseln daneben gesichert. Schließe einen laufenden Hub 2 vorher.\n\n" +
        $"Replace the existing Hub 2 setup with {UpgradeToV2.TargetRelease} and import the Hub 1 configuration? " +
        "The existing directories, including data and keys, will be backed up beside their current locations. Close Hub 2 first.\n\n" +
        string.Join(Environment.NewLine, paths);

    internal static Task<bool> ConfirmInTerminal(IReadOnlyList<string> paths)
    {
        Console.WriteLine(ReplacementPrompt(paths));
        if (Console.IsInputRedirected) return Task.FromResult(false);
        Console.Write("Ersetzen / Replace? [j/y/N] ");
        var answer = Console.ReadLine()?.Trim();
        return Task.FromResult(string.Equals(answer, "j", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase));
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
        MainWindow OpenHub1()
        {
            var main = new MainWindow();
            desktop.MainWindow = main;
            main.Show();
            busy = false;
            window.Close();
            desktop.ShutdownMode = previousMode;
            return main;
        }
        window.Opened += async (_, _) =>
        {
            try
            {
                // MainWindow has not started any v1 extensions.
                var migrated = await RunAsync(source, terminal: false, new Progress<string>(message => status.Text = message),
                    async paths => await MessageBoxHelper.ShowMessageBox(window, "Darts-Hub 2.0", ReplacementPrompt(paths),
                        Icon.Warning, ButtonEnum.YesNo, width: 580) == ButtonResult.Yes,
                    notice => MessageBoxHelper.ShowMessageBox(window, "Darts-Hub 2.0", notice, Icon.Info, width: 580));
                if (!migrated)
                {
                    OpenHub1();
                    return;
                }
                busy = false;
                desktop.Shutdown();
            }
            catch (Exception ex)
            {
                Trace.WriteLine("Automatic v2 migration stopped: " + ex.GetType().Name);
                var main = OpenHub1();
                _ = main.RenderMessageBox("Darts-Hub 2.0",
                    ex is PlatformNotSupportedException
                        ? "Für den Umstieg ist ein 64-Bit-Hub erforderlich. / The upgrade requires a 64-bit Hub."
                        : "Der Umstieg wurde nicht abgeschlossen. Darts-Hub v1 bleibt verfügbar. / The upgrade did not complete. Darts-Hub v1 remains available.\n\n" +
                          (ex is IOException ? ex.Message : "Kein Migrationsbericht erstellt. / No migration report was created."),
                    Icon.Warning);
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
