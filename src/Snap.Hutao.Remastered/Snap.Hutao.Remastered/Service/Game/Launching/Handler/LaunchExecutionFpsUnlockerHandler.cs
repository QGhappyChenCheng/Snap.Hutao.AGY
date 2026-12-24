// Licensed under the MIT license.

using Snap.Hutao.Remastered.Core;
using Snap.Hutao.Remastered.Core.ExceptionService;
using Snap.Hutao.Remastered.Service.Game.Launching.Context;
using Snap.Hutao.Remastered.Service.Notification;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Snap.Hutao.Remastered.Service.Game.Launching.Handler;

/// <summary>
/// Manages the standalone MIT-licensed 34736384/genshin-fps-unlock (v3.6.1) helper process.
/// When only FPS unlock is enabled, FullTrust / Snap.ContentDelivery / UnlockerIsland are never loaded.
/// </summary>
public sealed class LaunchExecutionFpsUnlockerHandler : AbstractLaunchExecutionHandler
{
    private const string FolderName = "FpsUnlocker";
    private const string HelperExecutableName = "Snap.Hutao.FpsUnlocker.exe";
    private const string StubLibraryName = "UnlockerStub.dll";
    private const string StateFileName = "FpsUnlocker.state";
    private const string StatusFileName = "FpsUnlocker.status";

    private string? helperPath;
    private string? stubPath;

    public override ValueTask BeforeAsync(BeforeLaunchExecutionContext context)
    {
        if (!context.LaunchOptions.UsesExternalFpsUnlocker)
        {
            return ValueTask.CompletedTask;
        }

        string directory = InstalledLocation.GetAbsolutePath(FolderName);
        helperPath = Path.Combine(directory, HelperExecutableName);
        stubPath = Path.Combine(directory, StubLibraryName);

        if (!File.Exists(helperPath))
        {
            throw HutaoException.InvalidOperation($"未找到独立帧率解锁器：{helperPath}。请确认便携包完整解压。");
        }

        if (!File.Exists(stubPath))
        {
            throw HutaoException.InvalidOperation($"未找到 genshin-fps-unlock 组件：{stubPath}。请确认便携包完整解压。");
        }

        return ValueTask.CompletedTask;
    }

    public override ValueTask ExecuteAsync(LaunchExecutionContext context)
    {
        if (!context.LaunchOptions.UsesExternalFpsUnlocker)
        {
            return ValueTask.CompletedTask;
        }

        ExecuteCoreAsync(context).SafeForget();
        return ValueTask.CompletedTask;
    }

    private async ValueTask ExecuteCoreAsync(LaunchExecutionContext context)
    {
        bool managesConnectionState = !context.LaunchOptions.RequiresLegacyIslandInjection;
        string dataDir = HutaoRuntime.DataDirectory;
        string statePath = Path.Combine(dataDir, StateFileName);
        string statusPath = Path.Combine(dataDir, StatusFileName);

        string exe = helperPath ?? Path.Combine(InstalledLocation.GetAbsolutePath(FolderName), HelperExecutableName);
        string stub = stubPath ?? Path.Combine(InstalledLocation.GetAbsolutePath(FolderName), StubLibraryName);

        try
        {
            TryDeleteFile(statusPath);
            string lastState = FpsUnlockerStateFormatter.FormatState(
                enabled: context.LaunchOptions.IsSetTargetFrameRateEnabled.Value,
                targetFps: context.LaunchOptions.TargetFps.Value,
                bgEnabled: context.LaunchOptions.IsBackgroundFrameRateEnabled.Value,
                bgFps: context.LaunchOptions.BackgroundTargetFps.Value);
            WriteStateAtomic(statePath, lastState);

            int gamePid = context.Process.Id;
            string arguments = $"--pid {gamePid} --state \"{statePath}\" --status \"{statusPath}\" --stub \"{stub}\"";

            ProcessStartInfo startInfo = Environment.IsPrivilegedProcess
                ? new()
                {
                    FileName = exe,
                    Arguments = arguments,
                    WorkingDirectory = Path.GetDirectoryName(exe)!,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                }
                : new()
                {
                    FileName = exe,
                    Arguments = arguments,
                    WorkingDirectory = Path.GetDirectoryName(exe)!,
                    UseShellExecute = true,
                    Verb = "runas",
                    WindowStyle = ProcessWindowStyle.Hidden,
                };

            using Process? helper = Process.Start(startInfo);
            if (helper is null)
            {
                context.Messenger.Send(InfoBarMessage.Warning("无法启动独立帧率解锁器（genshin-fps-unlock）。"));
                return;
            }

            string lastStatus = string.Empty;
            using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(250));
            while (await timer.WaitForNextTickAsync(CancellationToken.None).ConfigureAwait(false))
            {
                if (!context.Process.IsRunning)
                {
                    break;
                }

                string nextState = FpsUnlockerStateFormatter.FormatState(
                    enabled: context.LaunchOptions.IsIslandEnabled.Value && context.LaunchOptions.IsSetTargetFrameRateEnabled.Value,
                    targetFps: context.LaunchOptions.TargetFps.Value,
                    bgEnabled: context.LaunchOptions.IsBackgroundFrameRateEnabled.Value,
                    bgFps: context.LaunchOptions.BackgroundTargetFps.Value);
                if (!string.Equals(nextState, lastState, StringComparison.Ordinal))
                {
                    WriteStateAtomic(statePath, nextState);
                    lastState = nextState;
                }

                string currentStatus = TryReadStatus(statusPath);
                if (!string.Equals(currentStatus, lastStatus, StringComparison.Ordinal))
                {
                    lastStatus = currentStatus;
                    if (string.Equals(currentStatus, "ready", StringComparison.OrdinalIgnoreCase))
                    {
                        if (managesConnectionState)
                        {
                            await context.TaskContext.SwitchToMainThreadAsync();
                            GameLifeCycle.IsIslandConnected.Value = true;
                        }
                    }
                    else if (currentStatus.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
                    {
                        string detail = currentStatus["error:".Length..].Trim();
                        context.Messenger.Send(InfoBarMessage.Warning($"帧率解锁器异常（genshin-fps-unlock）：{detail}"));
                        break;
                    }
                }
            }
        }
        catch (Win32Exception ex)
        {
            // e.g. user canceled UAC prompt (ERROR_CANCELLED = 1223) — never kill the game process.
            context.Messenger.Send(InfoBarMessage.Warning($"已取消或无法提权启动帧率解锁器（genshin-fps-unlock）：{ex.Message}"));
        }
        catch (Exception ex)
        {
            context.Messenger.Send(InfoBarMessage.Warning($"帧率解锁器运行异常（genshin-fps-unlock）：{ex.Message}"));
        }
        finally
        {
            try
            {
                WriteStateAtomic(statePath, FpsUnlockerStateFormatter.FormatState(false, 60, false, 60, stop: true));
            }
            catch
            {
                // Best-effort shutdown signal
            }

            if (managesConnectionState)
            {
                await context.TaskContext.SwitchToMainThreadAsync();
                GameLifeCycle.IsIslandConnected.Value = false;
            }
        }
    }

    private static void WriteStateAtomic(string path, string content)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string temp = path + ".tmp";
        File.WriteAllText(temp, content, Encoding.UTF8);
        File.Move(temp, path, overwrite: true);
    }

    private static string TryReadStatus(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                return string.Empty;
            }

            using FileStream fs = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using StreamReader sr = new(fs, Encoding.UTF8);
            return sr.ReadToEnd().Trim();
        }
        catch
        {
            return string.Empty;
        }
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Ignore stale status cleanup failures
        }
    }
}
