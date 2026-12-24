// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Core;
using Snap.Hutao.Remastered.Core.Diagnostics;
using Snap.Hutao.Remastered.Core.ExceptionService;
using Snap.Hutao.Remastered.Core.LifeCycle.InterProcess.FullTrust;
using Snap.Hutao.Remastered.Core.Setting;
using Snap.Hutao.Remastered.Factory.Process;
using Snap.Hutao.Remastered.Service.Game.FileSystem;
using Snap.Hutao.Remastered.Service.Game.Configuration;
using Snap.Hutao.Remastered.Service.Game.ContentDelivery;
using Snap.Hutao.Remastered.Service.Game.Launching.Context;
using Snap.Hutao.Remastered.Service.Plugin;
using System.IO;
using System.IO.MemoryMappedFiles;
using Windows.Devices.Input;
using Win32PInvoke = global::Windows.Win32.PInvoke;

namespace Snap.Hutao.Remastered.Service.Game.Island;

public sealed class GameIslandInterop : IGameIslandInterop
{
    private const string IslandEnvironmentName = "4F3E8543-40F7-4808-82DC-21E48A6037A7";

    private readonly bool resume;

    private string? islandPath;
    private PluginGameLibrary[] gameLibraries = [];
    private int accumulatedBadStateCount;

    public GameIslandInterop(bool resume)
    {
        this.resume = resume;
    }

    public async ValueTask BeforeAsync(BeforeLaunchExecutionContext context)
    {
        if (resume)
        {
            return;
        }

        GameInstallationInfo installation = GameInstallationReader.Read(context.FileSystem.GameFilePath, context.FileSystem.GameConfigurationFilePath, context.FileSystem.ScriptVersionFilePath, context.FileSystem.IsExecutableOversea);
        if (installation.HasVersionConflict)
        {
            throw HutaoException.NotSupported(SH.ServiceGameIslandVersionConflict);
        }
        if (installation.InstalledVersion is not { } gameVersion)
        {
            throw HutaoException.NotSupported(SH.ServiceGameIslandFileSystemGetGameVersionFailed);
        }
        string repoPath = Path.Combine(HutaoRuntime.GetDataRepositoryDirectory(), "Snap.ContentDelivery");
        string islandName = OfflineContentDelivery.IslandFileName(gameVersion);
        islandPath = OfflineContentDelivery.IsEnabled
            ? OfflineContentDelivery.RequireFile(islandName)
            : Path.Combine(repoPath, islandName);
        // All BeforeAsync handlers run before CreateProcess. Leave the later check
        // as well, in case the module is removed after this preflight.
        if (!File.Exists(islandPath))
        {
            throw HutaoException.InvalidOperation(SH.ServiceGameIslandTargetVersionFileNotExists);
        }
        // Snapshot only approved active packages, before creating the game process.
        await context.TaskContext.SwitchToMainThreadAsync();
        gameLibraries = context.ServiceProvider.GetRequiredService<PluginService>().GetGameLibrariesForLaunch();
        await context.TaskContext.SwitchToBackgroundAsync();
        foreach (PluginGameLibrary library in gameLibraries)
        {
            using FileStream verified = library.OpenVerified();
        }
    }

    public async ValueTask WaitForExitAsync(LaunchExecutionContext context, CancellationToken token = default)
    {
        MemoryMappedFile file;
        if (resume)
        {
            try
            {
                file = MemoryMappedFile.OpenExisting(IslandEnvironmentName);
            }
            catch (FileNotFoundException)
            {
                // https://github.com/DGP-Studio/Snap.Hutao.Remastered/issues/2540
                // Simply return if the game is running without island injected previously
                return;
            }
        }
        else
        {
            file = MemoryMappedFile.CreateOrOpen(IslandEnvironmentName, 1024);
        }

        using (file)
        {
            using (MemoryMappedViewAccessor accessor = file.CreateViewAccessor())
            {
                nint handle = accessor.SafeMemoryMappedViewHandle.DangerousGetHandle();
                InitializeIslandEnvironment(handle, context.LaunchOptions, context.IsOversea);
                if (!resume)
                {
                    if (context.Process is not FullTrustProcess fullTrustProcess)
                    {
                        throw HutaoException.InvalidOperation("Process is not full trust");
                    }

                    ArgumentException.ThrowIfNullOrEmpty(islandPath);
                    if (!File.Exists(islandPath))
                    {
                        throw HutaoException.InvalidOperation(SH.ServiceGameIslandTargetVersionFileNotExists);
                    }

                    if (OfflineContentDelivery.IsEnabled)
                    {
                        // Recheck the package after preflight, before using its existing module.
                        islandPath = OfflineContentDelivery.RequireFile(Path.GetFileName(islandPath));
                    }
                    fullTrustProcess.LoadLibrary(FullTrustLoadLibraryRequest.Create("Island", islandPath));
                    // Preserve the existing v1 game-library extension point. The approved
                    // package determines the payload; no arbitrary PID/path ABI is exposed.
                    foreach (PluginGameLibrary library in gameLibraries)
                    {
                        using FileStream verified = library.OpenVerified();
                        fullTrustProcess.LoadLibrary(FullTrustLoadLibraryRequest.Create(
                            $"{library.PluginName}::{Path.GetFileName(library.RelativePath)}", library.FullPath));
                    }
                    fullTrustProcess.ResumeMainThread();
                }

                await PeriodicUpdateIslandEnvironmentAsync(context, handle, token).ConfigureAwait(false);
            }
        }
    }

    private static unsafe void InitializeIslandEnvironment(nint handle, LaunchOptions options, bool isOversea)
    {
        IslandEnvironment* pIslandEnvironment = (IslandEnvironment*)handle;

        pIslandEnvironment->IsOversea = isOversea;
        pIslandEnvironment->ProvideOffsets = Win32.Foundation.BOOL.FALSE;

        if (LocalSetting.Get(SettingKeys.LaunchForceUsingTouchScreen, false))
        {
            pIslandEnvironment->UsingTouchScreen = IsIntegratedTouchPresent();
        }
        else
        {
            pIslandEnvironment->UsingTouchScreen = options.UsingTouchScreen.Value;
        }

        UpdateIslandEnvironment(handle, options);
    }

    private static unsafe IslandEnvironmentView UpdateIslandEnvironment(nint handle, LaunchOptions options, int gameProcessId = 0)
    {
        IslandEnvironment* pIslandEnvironment = (IslandEnvironment*)handle;
        pIslandEnvironment->ProvideOffsets = Win32.Foundation.BOOL.FALSE;

        pIslandEnvironment->EnableSetFieldOfView = options.IsSetFieldOfViewEnabled.Value;
        pIslandEnvironment->FieldOfView = options.TargetFov.Value;
        pIslandEnvironment->DisablePlayerPerspective = options.DisablePlayerPerspective.Value;
        pIslandEnvironment->DisablePlayerDiveMosaic = options.DisablePlayerDiveMosaic.Value;
        pIslandEnvironment->DisableFog = options.DisableFog.Value;
        bool frameRateEnabled = options.IsSetTargetFrameRateEnabled.Value;
        bool backgroundFrameRateEnabled = options.IsBackgroundFrameRateEnabled.Value;
        uint foregroundProcessId = 0;
        if (frameRateEnabled && backgroundFrameRateEnabled && gameProcessId > 0)
        {
            global::Windows.Win32.Foundation.HWND foregroundWindow = Win32PInvoke.GetForegroundWindow();
            if (!foregroundWindow.IsNull && Win32PInvoke.GetWindowThreadProcessId(foregroundWindow, &foregroundProcessId) == 0)
            {
                foregroundProcessId = 0;
            }
        }

        pIslandEnvironment->EnableSetTargetFrameRate = frameRateEnabled;
        pIslandEnvironment->TargetFrameRate = IslandFrameRate.SelectTarget(
            frameRateEnabled,
            options.TargetFps.Value,
            backgroundFrameRateEnabled,
            options.BackgroundTargetFps.Value,
            gameProcessId,
            foregroundProcessId);
        pIslandEnvironment->RemoveOpenTeamProgress = options.RemoveOpenTeamProgress.Value;
        pIslandEnvironment->HideQuestBanner = options.HideQuestBanner.Value;
        pIslandEnvironment->DisableEventCameraMove = options.DisableEventCameraMove.Value;
        pIslandEnvironment->DisableShowDamageText = options.DisableShowDamageText.Value;
        pIslandEnvironment->RedirectCombineEntry = options.RedirectCombineEntry.Value;
        pIslandEnvironment->ResinListItemId000106Allowed = options.ResinListItemId000106Allowed.Value;
        pIslandEnvironment->ResinListItemId000201Allowed = options.ResinListItemId000201Allowed.Value;
        pIslandEnvironment->ResinListItemId107009Allowed = options.ResinListItemId107009Allowed.Value;
        pIslandEnvironment->ResinListItemId107012Allowed = options.ResinListItemId107012Allowed.Value;
        pIslandEnvironment->ResinListItemId220007Allowed = options.ResinListItemId220007Allowed.Value;
        pIslandEnvironment->DisplayPaimon = options.DisplayPaimon.Value;
        pIslandEnvironment->HideGrass = options.HideGrass.Value;
        pIslandEnvironment->DebugMode = options.DebugMode.Value;
        pIslandEnvironment->HidePlayerInfo = options.HidePlayerInfo.Value;
        pIslandEnvironment->GamepadHotSwitchEnabled = options.GamepadHotSwitchEnabled.Value;
        pIslandEnvironment->EnableInLevelClockPageSpeedUp = options.EnableInLevelClockPageSpeedUp.Value;
        pIslandEnvironment->CombineHotkey = options.CombineMenuHotkey.Value;
        pIslandEnvironment->WeakMapCheck = options.WeakMapCheck.Value;
        pIslandEnvironment->FastSkipTalk = options.FastSkipTalk.Value;
        pIslandEnvironment->RedirectCatherine = options.RedirectCatherine.Value;
        pIslandEnvironment->LegacyPaimonMenu = options.LegacyPaimonMenu.Value;

        return pIslandEnvironment->View;
    }

    private static bool IsIntegratedTouchPresent()
    {
        IReadOnlyList<PointerDevice> devices = PointerDevice.GetPointerDevices();

        // ReSharper disable once ForCanBeConvertedToForeach
        // https://github.com/microsoft/CsWinRT/issues/747
        for (int i = 0; i < devices.Count; i++)
        {
            PointerDevice device = devices[i];
            if (device is { PointerDeviceType: PointerDeviceType.Touch, IsIntegrated: true })
            {
                return true;
            }
        }

        return false;
    }

    private async ValueTask PeriodicUpdateIslandEnvironmentAsync(LaunchExecutionContext context, nint handle, CancellationToken token)
    {
        int gameProcessId = context.Process.Id;
        using (PeriodicTimer timer = new(TimeSpan.FromMilliseconds(500)))
        {
            while (await timer.WaitForNextTickAsync(token).ConfigureAwait(false))
            {
                if (!context.Process.IsRunning)
                {
                    break;
                }

                IslandEnvironmentView view = UpdateIslandEnvironment(handle, context.LaunchOptions, gameProcessId);

                if (view.State is IslandState.None or IslandState.Stopped)
                {
                    if (Interlocked.Increment(ref accumulatedBadStateCount) >= 10)
                    {
                        HutaoException.Throw($"UnlockerIsland in bad state for too long, last state: {view.State}");
                    }
                }
                else
                {
                    unsafe
                    {
                        // Size 由 DLL 写入（DLL 侧不再校验 Provider 的大小），这里只由 UI 判断版本是否匹配
                        if (view.State is IslandState.Started && view.Size < sizeof(IslandEnvironment))
                        {
                            HutaoException.Throw("IslandEnvironment size mismatch");
                        }
                    }

                    Interlocked.Exchange(ref accumulatedBadStateCount, 0);
                }
            }
        }
    }
}
