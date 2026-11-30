// Drop into the .NET 6 v1 project; use SharpCompress 0.48.0 or newer.
using System;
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
    public const string TargetRelease = "v0.1.0-beta.69";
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
    public static async Task<string> UpgradeAsync(string source, bool terminal = false,
        IProgress<string>? progress = null, CancellationToken ct = default)
    {
        var rid = Runtime();
        source=Path.GetFullPath(source);var target=DefaultInstallation();
        var data=OperatingSystem.IsMacOS()?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DartsHub"):target;
        if(Directory.Exists(target)||Directory.Exists(data))throw new IOException("A v2 destination already exists; nothing overwritten.");
        if(!File.Exists(Path.Combine(source,"config.json"))||!File.Exists(Path.Combine(source,"apps-downloadable.json")))throw new IOException("Not a v1 configuration folder.");
        var operation = Guid.NewGuid().ToString("N");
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
        var dataReserved = false;
        var targetReserved = false;
        Process? child = null;
        try
        {
            ct.ThrowIfCancellationRequested();
            ReserveDirectory(data, operation);
            dataReserved = true;
            if (target != data)
            {
                ReserveDirectory(target, operation);
                targetReserved = true;
            }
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
            await WaitForStartupAsync(child, readyFile, ct);
            using (File.Open(Path.Combine(source, ".dartshub-v2-handoff"), FileMode.CreateNew)) { }
            return installed;
        }
        catch (Exception error)
        {
            try
            {
                if (child != null) await StopProcessAsync(child);
                if (targetReserved) Directory.Move(target, FailedDirectory(target, operation));
                if (dataReserved) Directory.Move(data, FailedDirectory(data, operation));
            }
            catch (Exception recoveryError)
            {
                throw new IOException("The upgrade stopped and the incomplete v2 directories could not be moved. Check the v2 installation and migration report.",
                    new AggregateException(error, recoveryError));
            }
            if (!dataReserved) throw;
            throw new IOException("The upgrade stopped. Check the preserved migration report in " + FailedDirectory(data, operation), error);
        }
        finally { child?.Dispose(); }
    }

    static void ReserveDirectory(string destination, string operation)
    {
        var pending = destination + ".v1-migration-pending-" + operation;
        Directory.CreateDirectory(pending);
        try { Directory.Move(pending, destination); }
        finally { if (Directory.Exists(pending)) Directory.Delete(pending); }
    }

    static string FailedDirectory(string directory, string operation) => directory + ".v1-migration-failed-" + operation;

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
