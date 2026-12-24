// Licensed under the MIT license.

using System.Globalization;

namespace Snap.Hutao.Remastered.Service.Game.Launching.Handler;

public static class FpsUnlockerStateFormatter
{
    public const int MinFps = 10;
    public const int MaxFps = 1000;

    public static int ClampFps(int fps)
    {
        return Math.Clamp(fps, MinFps, MaxFps);
    }

    public static string FormatState(bool enabled, int targetFps, bool bgEnabled, int bgFps, bool stop = false)
    {
        int clampedTarget = ClampFps(targetFps);
        int clampedBg = ClampFps(bgFps);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"enabled={(enabled ? 1 : 0)}\ntargetFps={clampedTarget}\nbgEnabled={(bgEnabled ? 1 : 0)}\nbgFps={clampedBg}\nstop={(stop ? 1 : 0)}\n");
    }

    public static bool RequiresLegacyIslandInjection(
        bool isIslandEnabled,
        bool isSetFieldOfViewEnabled,
        bool disablePlayerPerspective,
        bool disablePlayerDiveMosaic,
        bool disableFog,
        bool removeOpenTeamProgress,
        bool hideQuestBanner,
        bool disableEventCameraMove,
        bool disableShowDamageText,
        bool redirectCombineEntry,
        bool displayPaimon,
        bool hideGrass,
        bool debugMode,
        bool hidePlayerInfo,
        bool usingTouchScreen,
        bool forceUsingTouchScreen,
        bool gamepadHotSwitchEnabled,
        bool enableInLevelClockPageSpeedUp,
        bool weakMapCheck,
        bool fastSkipTalk,
        bool redirectCatherine,
        bool legacyPaimonMenu)
    {
        if (!isIslandEnabled)
        {
            return false;
        }

        return isSetFieldOfViewEnabled
            || disablePlayerPerspective
            || disablePlayerDiveMosaic
            || disableFog
            || removeOpenTeamProgress
            || hideQuestBanner
            || disableEventCameraMove
            || disableShowDamageText
            || redirectCombineEntry
            || displayPaimon
            || hideGrass
            || debugMode
            || hidePlayerInfo
            || usingTouchScreen
            || forceUsingTouchScreen
            || gamepadHotSwitchEnabled
            || enableInLevelClockPageSpeedUp
            || weakMapCheck
            || fastSkipTalk
            || redirectCatherine
            || legacyPaimonMenu;
    }
}
