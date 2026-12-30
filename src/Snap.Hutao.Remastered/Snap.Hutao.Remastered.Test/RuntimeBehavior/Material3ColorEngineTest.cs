// Copyright (c) Snap Hutao AGY. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.UI.Xaml.Control.Theme.Material3;

namespace Snap.Hutao.Remastered.Test.RuntimeBehavior;

[TestClass]
public sealed class Material3ColorEngineTest
{
    [TestMethod]
    public void AllPresetsMeetWcagContrastInLightAndDarkModes()
    {
        foreach (M3ColorSeedPreset preset in Enum.GetValues<M3ColorSeedPreset>())
        {
            foreach (bool isDark in new[] { false, true })
            {
                M3ColorScheme scheme = M3HctColorEngine.CreateScheme(preset, isDark);

                AssertContrastAtLeast(scheme.OnPrimary, scheme.Primary, 4.5, $"{preset} dark={isDark} OnPrimary/Primary");
                AssertContrastAtLeast(scheme.OnPrimaryContainer, scheme.PrimaryContainer, 4.5, $"{preset} dark={isDark} OnPrimaryContainer/PrimaryContainer");
                AssertContrastAtLeast(scheme.OnSecondaryContainer, scheme.SecondaryContainer, 4.5, $"{preset} dark={isDark} OnSecondaryContainer/SecondaryContainer");
                AssertContrastAtLeast(scheme.OnTertiaryContainer, scheme.TertiaryContainer, 4.5, $"{preset} dark={isDark} OnTertiaryContainer/TertiaryContainer");
                AssertContrastAtLeast(scheme.OnError, scheme.Error, 4.5, $"{preset} dark={isDark} OnError/Error");
                AssertContrastAtLeast(scheme.OnErrorContainer, scheme.ErrorContainer, 4.5, $"{preset} dark={isDark} OnErrorContainer/ErrorContainer");
                AssertContrastAtLeast(scheme.OnSurface, scheme.Surface, 4.5, $"{preset} dark={isDark} OnSurface/Surface");
                AssertContrastAtLeast(scheme.OnSurfaceVariant, scheme.SurfaceContainer, 4.5, $"{preset} dark={isDark} OnSurfaceVariant/SurfaceContainer");
                AssertContrastAtLeast(scheme.InverseOnSurface, scheme.InverseSurface, 4.5, $"{preset} dark={isDark} InverseOnSurface/InverseSurface");
            }
        }
    }

    [TestMethod]
    public void SurfaceContainerHierarchyIsMonotonic()
    {
        M3ColorScheme light = M3HctColorEngine.CreateScheme(M3ColorSeedPreset.HutaoCrimson, isDark: false);
        double[] lightLum =
        [
            M3HctColorEngine.ComputeRelativeLuminance(light.SurfaceContainerLowest),
            M3HctColorEngine.ComputeRelativeLuminance(light.SurfaceContainerLow),
            M3HctColorEngine.ComputeRelativeLuminance(light.SurfaceContainer),
            M3HctColorEngine.ComputeRelativeLuminance(light.SurfaceContainerHigh),
            M3HctColorEngine.ComputeRelativeLuminance(light.SurfaceContainerHighest),
        ];

        for (int i = 1; i < lightLum.Length; i++)
        {
            Assert.IsTrue(lightLum[i] < lightLum[i - 1], $"Light SurfaceContainer[{i}] luminance {lightLum[i]:F4} should be < {lightLum[i - 1]:F4}");
        }

        M3ColorScheme dark = M3HctColorEngine.CreateScheme(M3ColorSeedPreset.HutaoCrimson, isDark: true);
        double[] darkLum =
        [
            M3HctColorEngine.ComputeRelativeLuminance(dark.SurfaceContainerLowest),
            M3HctColorEngine.ComputeRelativeLuminance(dark.SurfaceContainerLow),
            M3HctColorEngine.ComputeRelativeLuminance(dark.SurfaceContainer),
            M3HctColorEngine.ComputeRelativeLuminance(dark.SurfaceContainerHigh),
            M3HctColorEngine.ComputeRelativeLuminance(dark.SurfaceContainerHighest),
        ];

        for (int i = 1; i < darkLum.Length; i++)
        {
            Assert.IsTrue(darkLum[i] > darkLum[i - 1], $"Dark SurfaceContainer[{i}] luminance {darkLum[i]:F4} should be > {darkLum[i - 1]:F4}");
        }
    }

    [TestMethod]
    public void WallpaperBlendAppliesReadableAlphaBounds()
    {
        M3ColorScheme blended = M3HctColorEngine.CreateScheme(M3ColorSeedPreset.Hydro, isDark: true, wallpaperBlend: true);

        Assert.IsTrue(blended.SurfaceContainerLow.A is >= 0xD8 and <= 0xF5);
        Assert.IsTrue(blended.SurfaceContainer.A is >= 0xDF and <= 0xF5);
        Assert.IsTrue(blended.SurfaceContainerHigh.A is >= 0xE6 and <= 0xFC);
        Assert.IsTrue(blended.SurfaceContainerHighest.A is >= 0xEE and <= 0xFF);
        Assert.AreEqual(0xFF, blended.Primary.A);
        Assert.AreEqual(0xFF, blended.OnSurface.A);
    }

    [TestMethod]
    public void SystemAccentPresetUsesProvidedColor()
    {
        M3Argb customAccent = M3Argb.FromRgb(0x22, 0xAA, 0xCC);
        M3Argb resolved = M3HctColorEngine.GetPresetSeedColor(M3ColorSeedPreset.SystemAccent, customAccent);
        Assert.AreEqual(customAccent, resolved);

        M3Argb fallback = M3HctColorEngine.GetPresetSeedColor(M3ColorSeedPreset.SystemAccent, systemAccent: null);
        Assert.AreEqual(M3Argb.FromUInt32(M3HctColorEngine.DefaultSeedArgb), fallback);
    }

    private static void AssertContrastAtLeast(M3Argb fg, M3Argb bg, double minimumRatio, string label)
    {
        double ratio = M3HctColorEngine.ComputeContrastRatio(fg, bg);
        Assert.IsTrue(ratio >= minimumRatio, $"{label}: contrast {ratio:F2}:1 ({fg.ToHex()} on {bg.ToHex()}) < {minimumRatio:F2}:1");
    }
}
