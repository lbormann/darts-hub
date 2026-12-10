// Drop into the .NET 6 v1 project; use SharpCompress 0.48.0 or newer.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Compression;

namespace DartsHub.V1Upgrade;
public static class UpgradeToV2
{
    public const string Repository = "Peschi90/Darts-Hub-2.0";
    public const string TargetRelease = "v0.1.0-beta.76";
    public const int Protocol = 2;
    const string ReadyFileVariable = "DARTSHUB_V1_HANDOFF_READY_FILE";
    public static string ExecutableRelativePath() => OperatingSystem.IsWindows() ? "DartsHub.exe" :
        OperatingSystem.IsMacOS() ? "DartsHub.app/Contents/MacOS/DartsHub" : "DartsHub";
    public static string Runtime()
    {
        if(!Environment.Is64BitOperatingSystem || !Environment.Is64BitProcess) throw new PlatformNotSupportedException("Use a 64-bit v1 build.");
        var os=OperatingSystem.IsWindows()?"win":OperatingSystem.IsLinux()?"linux":OperatingSystem.IsMacOS()?"osx":throw new PlatformNotSupportedException();
        var arch=RuntimeInformation.OSArchitecture==Architecture.Arm64?"arm64":RuntimeInformation.OSArchitecture==Architecture.X64?"x64":throw new PlatformNotSupportedException();
        return os+"-"+arch;
    }
    public static string DefaultInstallation() => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        OperatingSystem.IsWindows()?"DartsHub":OperatingSystem.IsLinux()?"dartshub":"Applications/DartsHub");
    public static string SafeEntry(string root,string name)
    {
        name=name.Replace('\\','/');
        if(name.StartsWith("/") || name.Split('/').Any(p=>p==".." || p.Contains(':'))) throw new InvalidDataException("Unsafe archive path.");
        root=Path.GetFullPath(root);var path=Path.GetFullPath(Path.Combine(root,name));
        if(path!=root && !path.StartsWith(root+Path.DirectorySeparatorChar,OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal))throw new InvalidDataException("Unsafe archive path.");
        return path;
    }
    public static void Extract(string archivePath,string root)
    {
        Directory.CreateDirectory(root);long total=0;
        void Entry(string name, long size, Stream? data, bool directory, bool link, int mode) {
            var path=SafeEntry(root,name);if(link)throw new InvalidDataException("Archive links are not supported.");
            if(directory){Directory.CreateDirectory(path);return;}
            if(data==null||size<0||(total+=size)>10L*1024*1024*1024)throw new InvalidDataException("Archive too large or invalid.");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using(var output=new FileStream(path,FileMode.CreateNew)) {
                var buffer=new byte[65536];long count=0;int read;
                while((read=data.Read(buffer,0,buffer.Length))>0){count+=read;if(count>size)throw new InvalidDataException("Archive size mismatch.");output.Write(buffer,0,read);}
                if(count!=size)throw new InvalidDataException("Truncated archive.");
            }
            if(!OperatingSystem.IsWindows() && ((mode & 73)!=0 || path.EndsWith(".sh",StringComparison.OrdinalIgnoreCase) || Path.GetFileName(path)=="DartsHub")) {using var chmod=Process.Start(Start("/bin/chmod","u+x",path))!;chmod.WaitForExit();if(chmod.ExitCode!=0)throw new IOException("Unable to restore executable mode.");}
        }
        if(archivePath.EndsWith(".zip",StringComparison.OrdinalIgnoreCase)) {
            using var archive=ZipFile.OpenRead(archivePath);
            foreach(var entry in archive.Entries) {
                using var data=entry.Open();var mode=entry.ExternalAttributes>>16;
                Entry(entry.FullName,entry.Length,data,entry.FullName.EndsWith("/"),(mode & 0xF000)==0xA000,mode);
            }
        } else {
            using var file=File.OpenRead(archivePath);using var gzip=new GZipStream(file,CompressionMode.Decompress);
            using var tar=SharpCompress.Readers.ReaderFactory.OpenReader(gzip);
            while(tar.MoveToNextEntry()) {
                var entry=tar.Entry;
                using var data=entry.IsDirectory?null:tar.OpenEntryStream();
                Entry(entry.Key??throw new InvalidDataException(),entry.Size,data,entry.IsDirectory,!string.IsNullOrEmpty(entry.LinkTarget),0);
            }
        }
    }

    static ProcessStartInfo Start(string executable,params string[] args)
    {
        var info=new ProcessStartInfo(executable){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=Path.GetDirectoryName(executable)!};
        foreach(var arg in args)info.ArgumentList.Add(arg);return info;
    }
    public sealed record MigrationResult(string InstalledPath, string? Notice);

    public static async Task<MigrationResult?> UpgradeAsync(string source, bool terminal = false,
        IProgress<string>? progress = null, CancellationToken ct = default,
        Func<IReadOnlyList<string>, Task<bool>>? confirmReplacement = null)
    {
        var rid = Runtime();
        source=Path.GetFullPath(source);var target=DefaultInstallation();
        var data=OperatingSystem.IsMacOS()?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DartsHub"):target;
        if(!File.Exists(Path.Combine(source,"config.json"))||!File.Exists(Path.Combine(source,"apps-downloadable.json")))throw new IOException("Not a v1 configuration folder.");
        var operation = Guid.NewGuid().ToString("N");
        var destinations = (target == data ? new[] { data } : new[] { data, target })
            .Select(path => new MigrationDestination(path, source, operation)).ToArray();
        var occupied = destinations.Where(destination => destination.Existed).Select(destination => destination.Path).ToArray();
        if (occupied.Length > 0)
        {
            if (confirmReplacement == null)
                throw new IOException("An existing Hub 2 directory requires confirmation: " + string.Join(", ", occupied));
            if (!await confirmReplacement(occupied)) return null;
            EnsureHub2Stopped();
        }
        var work=Path.Combine(Path.GetDirectoryName(target)!,".dartshub-v1-upgrade-"+operation);Directory.CreateDirectory(work);
        // Keep the private, uniquely named download cache for diagnosis. Never recursively delete a computed installation path.
        using var http=new HttpClient();http.DefaultRequestHeaders.UserAgent.ParseAdd("DartsHub-V1Upgrade/2");
        using var downloadDeadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        downloadDeadline.CancelAfter(TimeSpan.FromMinutes(20));
        var downloadToken = downloadDeadline.Token;
        progress?.Report("Release prüfen / Checking release");
        var release = JsonNode.Parse(await http.GetStringAsync(
            $"https://api.github.com/repos/{Repository}/releases/tags/{TargetRelease}", downloadToken));
        if (release?["tag_name"]?.GetValue<string>() != TargetRelease || release["draft"]?.GetValue<bool>() != false)
            throw new InvalidDataException("The selected v2 release has not been published.");
        var name="dartshub-"+rid+(rid.StartsWith("win-")?".zip":".tar.gz");
        var asset=release["assets"]!.AsArray().OfType<JsonObject>().SingleOrDefault(a=>a["name"]?.GetValue<string>()==name)??throw new InvalidDataException("The selected v2 release is not fully published.");
        var url=asset["browser_download_url"]!.GetValue<string>();var digest=asset["digest"]?.GetValue<string>()??"";
        if(url != $"https://github.com/{Repository}/releases/download/{TargetRelease}/{name}" || !Regex.IsMatch(digest,@"^sha256:[0-9a-fA-F]{64}$"))throw new InvalidDataException("Unexpected URL or missing SHA256.");
        var download=Path.Combine(work,name);progress?.Report("Download / Herunterladen: "+release["tag_name"]!.GetValue<string>());
        using(var response=await http.GetAsync(url,HttpCompletionOption.ResponseHeadersRead,downloadToken)) {
            response.EnsureSuccessStatusCode();using var input=await response.Content.ReadAsStreamAsync(downloadToken);using var output=File.Create(download);
            var buffer=new byte[1024*1024];long count=0;int read;
            while((read=await input.ReadAsync(buffer.AsMemory(),downloadToken))>0){count+=read;if(count>4L*1024*1024*1024)throw new InvalidDataException("Download too large.");await output.WriteAsync(buffer.AsMemory(0,read),downloadToken);}
        }
        using(var hash=SHA256.Create())using(var input=File.OpenRead(download))
            if(!Convert.ToHexString(hash.ComputeHash(input)).Equals(digest.Substring(7),StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("SHA256 mismatch.");
        var package=Path.Combine(work,"package");Extract(download,package);
        var marker=Path.Combine(package,"v1-migration-protocol.json");
        if(!File.Exists(marker)||JsonNode.Parse(File.ReadAllText(marker))?["protocol"]?.GetValue<int>()!=Protocol)throw new InvalidDataException("The selected v2 release has an incompatible migration protocol.");
        var relative = ExecutableRelativePath();
        var executable=Path.Combine(package,relative);if(!File.Exists(executable))throw new InvalidDataException("Executable missing.");
        if(!OperatingSystem.IsWindows()) {using var chmod=Process.Start(Start("/bin/chmod","u+x",executable))!;await chmod.WaitForExitAsync(ct);if(chmod.ExitCode!=0)throw new IOException("chmod failed.");}
        using var migrationLock = File.Open(Path.Combine(Path.GetDirectoryName(target)!, ".dartshub-v1-upgrade.lock"),
            FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        Process? child = null;
        try
        {
            ct.ThrowIfCancellationRequested();
            foreach (var destination in destinations) destination.VerifyUnchanged();
            if (occupied.Length > 0)
            {
                EnsureHub2Stopped();
                progress?.Report("Vorhandenen Hub 2 sichern / Backing up existing Hub 2");
            }
            foreach (var destination in destinations) destination.Prepare();
            progress?.Report("Konfiguration und Medien übernehmen / Migrating settings and media");
            using (var migration = Process.Start(Start(executable, "--migrate-v1", "--source", source,
                "--destination", data, "--final-directory", data)) ?? throw new IOException("Could not start migration."))
            {
                using var importDeadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
                importDeadline.CancelAfter(TimeSpan.FromMinutes(20));
                try { await migration.WaitForExitAsync(importDeadline.Token); }
                catch (OperationCanceledException)
                {
                    await StopProcessAsync(migration);
                    throw;
                }
                if (migration.ExitCode != 0) throw new IOException("The offline import failed.");
            }
            var report = JsonNode.Parse(File.ReadAllText(Path.Combine(data, "migration-report.json")));
            if (report?["protocol"]?.GetValue<int>() != Protocol || report["ready"]?.GetValue<bool>() != true)
                throw new InvalidDataException("The offline import did not produce a valid report.");
            var notices = new List<string>();
            if (FormatMissingPaths(report["skippedPaths"] as JsonArray) is { } missingPaths) notices.Add(missingPaths);
            if (FormatReportedSettings((report["archivedSettings"] as JsonArray)?.OfType<JsonObject>(),
                    "Diese alten Einstellungen wurden geschützt archiviert. / These legacy settings were saved in the protected archive.") is { } archived)
                notices.Add(archived);
            if (FormatReportedSettings((report["adjustedSettings"] as JsonArray)?.OfType<JsonObject>(),
                    "Diese Einstellungen wurden beim Import angepasst. / These settings were adjusted during import.") is { } adjusted)
                notices.Add(adjusted);
            var reportedIssues = report["issues"]?.AsArray().OfType<JsonObject>().ToArray() ?? Array.Empty<JsonObject>();
            if (FormatReportedSettings(reportedIssues.Where(issue => (string?)issue["Result"] != "MissingBrowser"),
                    "Diese Einstellungen wurden beim Umstieg ausgelassen. / These settings were skipped during migration.") is { } issues)
                notices.Add(issues);
            if (FormatReportedSettings(reportedIssues.Where(issue => (string?)issue["Result"] == "MissingBrowser"),
                    "Für diese Webseiten fehlt der gewählte Browser. / These websites require the selected browser.") is { } browsers)
                notices.Add(browsers);
            var unreadableJson = (report["opaqueLegacyFiles"]?.GetValue<int>() ?? 0) +
                (report["unreadableMediaJson"]?.GetValue<int>() ?? 0);
            if (unreadableJson > 0) notices.Add(
                $"Fehlerhafte JSON-Begleitdateien wurden unverändert gesichert ({unreadableJson}). / " +
                $"Malformed auxiliary JSON files were preserved unchanged ({unreadableJson}).");
            foreach (var warning in report["warnings"]?.AsArray() ?? new JsonArray())
                progress?.Report("Hinweis / Notice: " + warning?.GetValue<string>());
            foreach (var entry in Directory.EnumerateFileSystemEntries(package))
            {
                var destination = Path.Combine(target, Path.GetFileName(entry));
                if (Directory.Exists(entry)) Directory.Move(entry, destination);
                else File.Move(entry, destination);
            }

            var installed = Path.Combine(target, relative);
            var readyFile = Path.Combine(work, "startup.ready");
            var start = terminal
                ? Start(installed, "--tui", "--DartsHub:DataDirectory", data)
                : Start(installed, "--DartsHub:DataDirectory", data);
            start.Environment[ReadyFileVariable] = readyFile;
            progress?.Report("Ersten Start prüfen / Confirming first startup");
            child = Process.Start(start) ?? throw new IOException("Could not start v2.");
            try { await WaitForStartupAsync(child, readyFile, ct); }
            catch (Exception error) when (error is IOException or TimeoutException)
            {
                throw new FirstStartupException(error);
            }
            foreach (var destination in destinations.Where(destination => destination.HasBackup))
                progress?.Report("Sicherung / Backup: " + destination.BackupPath);
            using (File.Open(Path.Combine(source, ".dartshub-v2-handoff"), FileMode.OpenOrCreate)) { }
            if (await TransferAutostartAsync(installed, source) is { } autostartNotice) notices.Add(autostartNotice);
            if (notices.Count > 0) notices.Add("Migrationsbericht / Migration report: " + Path.Combine(data, "migration-report.json"));
            return new(installed, notices.Count == 0 ? null : string.Join(Environment.NewLine + Environment.NewLine, notices));
        }
        catch (Exception error)
        {
            var recoveryErrors = new List<Exception>();
            try { if (child != null) await StopProcessAsync(child); }
            catch (Exception recoveryError) { recoveryErrors.Add(recoveryError); }
            if (recoveryErrors.Count == 0)
            {
                foreach (var destination in Enumerable.Reverse(destinations))
                {
                    try { destination.RollBack(); }
                    catch (Exception recoveryError) { recoveryErrors.Add(recoveryError); }
                }
            }
            if (recoveryErrors.Count > 0)
            {
                var backups = string.Join(Environment.NewLine, destinations.Where(destination => destination.HasBackup)
                    .Select(destination => destination.BackupPath));
                throw new IOException("Wiederherstellung unvollständig / Restore incomplete." + Environment.NewLine + backups,
                    new AggregateException(new[] { error }.Concat(recoveryErrors)));
            }
            if (!destinations.Any(destination => destination.Prepared)) throw;
            var failedReport = Path.Combine(destinations[0].FailedPath, "migration-report.json");
            var reportLocation = File.Exists(failedReport)
                ? "Migrationsbericht / Migration report: " + failedReport
                : "Kein Migrationsbericht erstellt. / No migration report was created.";
            if (error is FirstStartupException)
                reportLocation = error.Message + Environment.NewLine + reportLocation;
            else if (ReadBlockingSettings(failedReport) is { } blockers)
                reportLocation = blockers + Environment.NewLine + Environment.NewLine + reportLocation;
            throw new IOException(reportLocation, error);
        }
        finally { child?.Dispose(); }
    }

    private static async Task<string?> TransferAutostartAsync(string installed, string source)
    {
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(120));
            using var process = Process.Start(Start(installed, "--migrate-v1-autostart", "--source", source))
                ?? throw new IOException("Could not start the autostart transfer.");
            try { await process.WaitForExitAsync(timeout.Token); }
            catch (OperationCanceledException) { await StopProcessAsync(process); throw; }
            if (process.ExitCode == 0) return null;
        }
        catch (Exception ex) { Trace.WriteLine("Could not transfer Hub 1 autostart: " + ex.GetType().Name); }
        return "Der Autostart konnte nicht übernommen werden. Prüfe den bisherigen Eintrag und den Hub-2-Autostart. / " +
            "Autostart could not be transferred. Check the original entry and the Hub 2 autostart setting.";
    }

    private sealed class FirstStartupException : IOException
    {
        public FirstStartupException(Exception error) : base(
            "Der Import war erfolgreich, aber Hub 2 hat seinen ersten Start nicht bestätigt. Prüfe, ob noch ein Hub-2-Dienst läuft. / " +
            "The import succeeded, but Hub 2 did not confirm its first startup. Check for an existing Hub 2 service.", error) { }
    }

    internal static string? FormatMissingPaths(JsonArray? paths) => FormatReportedSettings(paths?.OfType<JsonObject>(),
        "Diese Pfade konnten nicht übernommen werden. / These paths could not be migrated.");

    private static string? ReadBlockingSettings(string reportPath)
    {
        try
        {
            if (!File.Exists(reportPath)) return null;
            var report = JsonNode.Parse(File.ReadAllText(reportPath));
            var entries = (report?["issues"] as JsonArray)?.OfType<JsonObject>()
                .Where(entry => entry["Blocking"]?.GetValue<bool>() == true);
            return FormatReportedSettings(entries, "Hier scheiterte der Import. / These entries stopped the import.");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidOperationException)
        {
            return null;
        }
    }

    private static string? FormatReportedSettings(IEnumerable<JsonObject>? entries, string heading)
    {
        var settings = entries?
            .Select(entry =>
            {
                var app = (string?)entry["LegacyApp"] ?? (string?)entry["App"];
                return string.Join(" · ", new[] { string.IsNullOrWhiteSpace(app) ? (string?)entry["File"] : app,
                    (string?)entry["Argument"], (string?)entry["AppliedValue"] }
                    .Where(part => !string.IsNullOrWhiteSpace(part)));
            })
            .Where(setting => setting.Length > 0)
            .Distinct().ToArray() ?? Array.Empty<string>();
        const int shown = 12;
        if (settings.Length == 0) return null;
        var preview = settings.Take(shown);
        if (settings.Length > shown)
            preview = preview.Append($"Weitere Einträge im Bericht / More entries in the report: {settings.Length - shown}");
        return heading + Environment.NewLine + string.Join(Environment.NewLine, preview);
    }

    static void EnsureHub2Stopped()
    {
        foreach (var name in new[] { "DartsHub", "DartsHub.Gui", "DartsHub.Api", "DartsHub.App", "DartsHub.Tui" })
        {
            var processes = Process.GetProcessesByName(name);
            try
            {
                if (processes.Any(process => !process.HasExited))
                    throw new IOException("Darts-Hub 2.0 zuerst beenden. / Close Darts-Hub 2.0 first.");
            }
            finally { foreach (var process in processes) process.Dispose(); }
        }
    }

    internal sealed class MigrationDestination
    {
        private readonly string _pendingPath;
        public string Path { get; }
        public string BackupPath { get; }
        public string FailedPath { get; }
        public bool Existed { get; }
        public bool HasBackup { get; private set; }
        public bool Prepared { get; private set; }

        public MigrationDestination(string destination, string source, string operation)
        {
            Path = System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(destination));
            source = System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(source));
            var comparison = OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            bool Within(string path, string parent) => path.Equals(parent, comparison) ||
                path.StartsWith(System.IO.Path.EndsInDirectorySeparator(parent) ? parent : parent + System.IO.Path.DirectorySeparatorChar, comparison);
            if (Within(source, Path) || Within(Path, source))
                throw new IOException("Hub-1- und Hub-2-Ordner überschneiden sich. / Hub 1 and Hub 2 folders overlap.");
            InspectDirectory(source);
            Existed = InspectDirectory(Path);
            BackupPath = Path + ".v1-migration-backup-" + operation;
            FailedPath = Path + ".v1-migration-failed-" + operation;
            _pendingPath = Path + ".v1-migration-pending-" + operation;
        }

        public void VerifyUnchanged()
        {
            if (InspectDirectory(Path) != Existed)
                throw new IOException("Der Hub-2-Ordner hat sich geändert. / The Hub 2 destination changed: " + Path);
        }

        public void Prepare()
        {
            VerifyUnchanged();
            if (Existed)
            {
                Directory.Move(Path, BackupPath);
                HasBackup = true;
            }
            Directory.CreateDirectory(_pendingPath);
            try
            {
                Directory.Move(_pendingPath, Path);
                Prepared = true;
            }
            finally { if (Directory.Exists(_pendingPath)) Directory.Delete(_pendingPath); }
        }

        public void RollBack()
        {
            if (Prepared) Directory.Move(Path, FailedPath);
            if (HasBackup)
            {
                Directory.Move(BackupPath, Path);
                HasBackup = false;
            }
        }

        static bool InspectDirectory(string path)
        {
            var exists = true;
            for (var directory = new DirectoryInfo(path); directory != null; directory = directory.Parent)
            {
                try
                {
                    var attributes = File.GetAttributes(directory.FullName);
                    if ((attributes & FileAttributes.ReparsePoint) != 0 || (attributes & FileAttributes.Directory) == 0)
                        throw new IOException("Nur reguläre Ordner verwenden. / Use regular directories: " + directory.FullName);
                }
                catch (FileNotFoundException) { exists = false; }
                catch (DirectoryNotFoundException) { exists = false; }
            }
            return exists;
        }
    }

    static async Task StopProcessAsync(Process process)
    {
        if (process.HasExited) return;
        try { process.Kill(entireProcessTree: true); }
        catch (InvalidOperationException) when (process.HasExited) { return; }
        await process.WaitForExitAsync();
    }

    internal static async Task WaitForStartupAsync(Process child, string readyFile, CancellationToken ct)
    {
        var timer = Stopwatch.StartNew();
        while (timer.Elapsed < TimeSpan.FromMinutes(3))
        {
            if (child.HasExited) throw new IOException("DartsHub 2.0 exited before confirming startup.");
            if (File.Exists(readyFile)) return;
            await Task.Delay(100, ct);
        }
        throw new TimeoutException("DartsHub 2.0 did not confirm startup.");
    }
}
