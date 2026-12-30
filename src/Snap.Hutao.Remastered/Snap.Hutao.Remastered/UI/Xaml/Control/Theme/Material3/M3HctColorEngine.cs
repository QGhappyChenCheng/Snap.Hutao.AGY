// Copyright (c) Snap Hutao AGY. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.UI.Xaml.Control.Theme.Material3;

/// <summary>
/// Immutable ARGB color value used by the pure-BCL Material Design 3 tonal color engine.
/// </summary>
public readonly record struct M3Argb(byte A, byte R, byte G, byte B)
{
    public M3Argb WithAlpha(byte alpha) => new(alpha, R, G, B);

    public uint ToUInt32() => ((uint)A << 24) | ((uint)R << 16) | ((uint)G << 8) | B;

    public static M3Argb FromUInt32(uint argb)
        => new((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb);

    public static M3Argb FromRgb(byte r, byte g, byte b) => new(0xFF, r, g, b);

    public string ToHex() => $"#{A:X2}{R:X2}{G:X2}{B:X2}";
}

/// <summary>
/// Complete Material Design 3 semantic color role palette for a single theme mode (Light or Dark).
/// </summary>
public sealed record M3ColorScheme(
    bool IsDark,
    M3Argb Primary,
    M3Argb OnPrimary,
    M3Argb PrimaryContainer,
    M3Argb OnPrimaryContainer,
    M3Argb Secondary,
    M3Argb OnSecondary,
    M3Argb SecondaryContainer,
    M3Argb OnSecondaryContainer,
    M3Argb Tertiary,
    M3Argb OnTertiary,
    M3Argb TertiaryContainer,
    M3Argb OnTertiaryContainer,
    M3Argb Error,
    M3Argb OnError,
    M3Argb ErrorContainer,
    M3Argb OnErrorContainer,
    M3Argb Surface,
    M3Argb SurfaceDim,
    M3Argb SurfaceBright,
    M3Argb SurfaceContainerLowest,
    M3Argb SurfaceContainerLow,
    M3Argb SurfaceContainer,
    M3Argb SurfaceContainerHigh,
    M3Argb SurfaceContainerHighest,
    M3Argb OnSurface,
    M3Argb OnSurfaceVariant,
    M3Argb Outline,
    M3Argb OutlineVariant,
    M3Argb InverseSurface,
    M3Argb InverseOnSurface,
    M3Argb InversePrimary,
    M3Argb Scrim,
    M3Argb Shadow,
    M3Argb StateLayerHover,
    M3Argb StateLayerPressed,
    M3Argb PrimaryStateLayerHover,
    M3Argb PrimaryStateLayerPressed);

/// <summary>
/// Pure-BCL perceptual tonal palette generator implementing Material Design 3 color roles.
/// Uses sRGB ↔ linear RGB ↔ CIELAB / LCH conversion so it has zero WinUI dependencies,
/// is fully Native AOT compatible, and can be unit tested directly.
/// </summary>
public static class M3HctColorEngine
{
    public const uint DefaultSeedArgb = 0xFFC83E37;

    private const double Xn = 95.047;
    private const double Yn = 100.0;
    private const double Zn = 108.883;

    public static M3Argb GetPresetSeedColor(M3ColorSeedPreset preset, M3Argb? systemAccent = null)
        => preset switch
        {
            M3ColorSeedPreset.HutaoCrimson => M3Argb.FromUInt32(0xFFC83E37),
            M3ColorSeedPreset.SystemAccent => systemAccent is { A: > 0 } accent ? accent.WithAlpha(0xFF) : M3Argb.FromUInt32(DefaultSeedArgb),
            M3ColorSeedPreset.Pyro => M3Argb.FromUInt32(0xFFD84315),
            M3ColorSeedPreset.Hydro => M3Argb.FromUInt32(0xFF1565C0),
            M3ColorSeedPreset.Anemo => M3Argb.FromUInt32(0xFF00897B),
            M3ColorSeedPreset.Electro => M3Argb.FromUInt32(0xFF6A1B9A),
            M3ColorSeedPreset.Dendro => M3Argb.FromUInt32(0xFF2E7D32),
            M3ColorSeedPreset.Cryo => M3Argb.FromUInt32(0xFF0277BD),
            M3ColorSeedPreset.Geo => M3Argb.FromUInt32(0xFFC68400),
            _ => M3Argb.FromUInt32(DefaultSeedArgb),
        };

    public static M3ColorScheme CreateScheme(M3ColorSeedPreset preset, bool isDark, M3Argb? systemAccent = null, bool wallpaperBlend = false)
        => CreateScheme(GetPresetSeedColor(preset, systemAccent), isDark, wallpaperBlend);

    public static M3ColorScheme CreateScheme(M3Argb seed, bool isDark, bool wallpaperBlend = false)
    {
        (_, double seedChroma, double seedHue) = ArgbToLch(seed);

        // Ensure neutral/achromatic seeds still produce a tasteful tinted palette.
        double primaryChroma = Math.Clamp(Math.Max(seedChroma, 36.0), 36.0, 56.0);
        double secondaryChroma = Math.Clamp(seedChroma * 0.32, 12.0, 20.0);
        double tertiaryHue = NormalizeHue(seedHue + 60.0);
        double tertiaryChroma = Math.Clamp(Math.Max(seedChroma * 0.45, 22.0), 20.0, 32.0);
        double neutralChroma = Math.Clamp(seedChroma * 0.08, 3.0, 6.0);
        double neutralVariantChroma = Math.Clamp(seedChroma * 0.14, 6.0, 10.0);

        // Material Design 3 standard error hue (~25° in CIELAB red/orange-red axis)
        const double errorHue = 28.0;
        const double errorChroma = 68.0;

        M3ColorScheme scheme = isDark
            ? new M3ColorScheme(
                IsDark: true,
                Primary: LchToArgb(80.0, primaryChroma, seedHue),
                OnPrimary: LchToArgb(18.0, primaryChroma, seedHue),
                PrimaryContainer: LchToArgb(28.0, primaryChroma, seedHue),
                OnPrimaryContainer: LchToArgb(92.0, primaryChroma, seedHue),
                Secondary: LchToArgb(80.0, secondaryChroma, seedHue),
                OnSecondary: LchToArgb(18.0, secondaryChroma, seedHue),
                SecondaryContainer: LchToArgb(28.0, secondaryChroma, seedHue),
                OnSecondaryContainer: LchToArgb(92.0, secondaryChroma, seedHue),
                Tertiary: LchToArgb(80.0, tertiaryChroma, tertiaryHue),
                OnTertiary: LchToArgb(18.0, tertiaryChroma, tertiaryHue),
                TertiaryContainer: LchToArgb(28.0, tertiaryChroma, tertiaryHue),
                OnTertiaryContainer: LchToArgb(92.0, tertiaryChroma, tertiaryHue),
                Error: LchToArgb(80.0, errorChroma, errorHue),
                OnError: LchToArgb(18.0, errorChroma, errorHue),
                ErrorContainer: LchToArgb(28.0, errorChroma, errorHue),
                OnErrorContainer: LchToArgb(92.0, errorChroma, errorHue),
                Surface: LchToArgb(8.0, neutralChroma, seedHue),
                SurfaceDim: LchToArgb(6.0, neutralChroma, seedHue),
                SurfaceBright: LchToArgb(24.0, neutralChroma, seedHue),
                SurfaceContainerLowest: LchToArgb(4.0, neutralChroma, seedHue),
                SurfaceContainerLow: LchToArgb(10.0, neutralChroma, seedHue),
                SurfaceContainer: LchToArgb(13.0, neutralChroma, seedHue),
                SurfaceContainerHigh: LchToArgb(17.0, neutralChroma, seedHue),
                SurfaceContainerHighest: LchToArgb(22.0, neutralChroma, seedHue),
                OnSurface: LchToArgb(91.0, neutralChroma, seedHue),
                OnSurfaceVariant: LchToArgb(78.0, neutralVariantChroma, seedHue),
                Outline: LchToArgb(58.0, neutralVariantChroma, seedHue),
                OutlineVariant: LchToArgb(30.0, neutralVariantChroma, seedHue),
                InverseSurface: LchToArgb(91.0, neutralChroma, seedHue),
                InverseOnSurface: LchToArgb(18.0, neutralChroma, seedHue),
                InversePrimary: LchToArgb(40.0, primaryChroma, seedHue),
                Scrim: M3Argb.FromRgb(0, 0, 0),
                Shadow: M3Argb.FromRgb(0, 0, 0),
                StateLayerHover: LchToArgb(91.0, neutralChroma, seedHue).WithAlpha(0x14),
                StateLayerPressed: LchToArgb(91.0, neutralChroma, seedHue).WithAlpha(0x1F),
                PrimaryStateLayerHover: LchToArgb(18.0, primaryChroma, seedHue).WithAlpha(0x14),
                PrimaryStateLayerPressed: LchToArgb(18.0, primaryChroma, seedHue).WithAlpha(0x1F))
            : new M3ColorScheme(
                IsDark: false,
                Primary: LchToArgb(38.0, primaryChroma, seedHue),
                OnPrimary: M3Argb.FromRgb(255, 255, 255),
                PrimaryContainer: LchToArgb(90.0, primaryChroma * 0.85, seedHue),
                OnPrimaryContainer: LchToArgb(12.0, primaryChroma, seedHue),
                Secondary: LchToArgb(38.0, secondaryChroma, seedHue),
                OnSecondary: M3Argb.FromRgb(255, 255, 255),
                SecondaryContainer: LchToArgb(90.0, secondaryChroma, seedHue),
                OnSecondaryContainer: LchToArgb(12.0, secondaryChroma, seedHue),
                Tertiary: LchToArgb(38.0, tertiaryChroma, tertiaryHue),
                OnTertiary: M3Argb.FromRgb(255, 255, 255),
                TertiaryContainer: LchToArgb(90.0, tertiaryChroma, tertiaryHue),
                OnTertiaryContainer: LchToArgb(12.0, tertiaryChroma, tertiaryHue),
                Error: LchToArgb(40.0, errorChroma, errorHue),
                OnError: M3Argb.FromRgb(255, 255, 255),
                ErrorContainer: LchToArgb(91.0, errorChroma * 0.7, errorHue),
                OnErrorContainer: LchToArgb(14.0, errorChroma, errorHue),
                Surface: LchToArgb(98.0, neutralChroma, seedHue),
                SurfaceDim: LchToArgb(87.0, neutralChroma, seedHue),
                SurfaceBright: LchToArgb(99.0, neutralChroma, seedHue),
                SurfaceContainerLowest: M3Argb.FromRgb(255, 255, 255),
                SurfaceContainerLow: LchToArgb(96.0, neutralChroma, seedHue),
                SurfaceContainer: LchToArgb(93.5, neutralChroma, seedHue),
                SurfaceContainerHigh: LchToArgb(91.0, neutralChroma, seedHue),
                SurfaceContainerHighest: LchToArgb(88.0, neutralChroma, seedHue),
                OnSurface: LchToArgb(11.0, neutralChroma, seedHue),
                OnSurfaceVariant: LchToArgb(30.0, neutralVariantChroma, seedHue),
                Outline: LchToArgb(48.0, neutralVariantChroma, seedHue),
                OutlineVariant: LchToArgb(78.0, neutralVariantChroma, seedHue),
                InverseSurface: LchToArgb(20.0, neutralChroma, seedHue),
                InverseOnSurface: LchToArgb(95.0, neutralChroma, seedHue),
                InversePrimary: LchToArgb(80.0, primaryChroma, seedHue),
                Scrim: M3Argb.FromRgb(0, 0, 0),
                Shadow: M3Argb.FromRgb(0, 0, 0),
                StateLayerHover: LchToArgb(11.0, neutralChroma, seedHue).WithAlpha(0x14),
                StateLayerPressed: LchToArgb(11.0, neutralChroma, seedHue).WithAlpha(0x1F),
                PrimaryStateLayerHover: M3Argb.FromRgb(255, 255, 255).WithAlpha(0x14),
                PrimaryStateLayerPressed: M3Argb.FromRgb(255, 255, 255).WithAlpha(0x1F));

        return wallpaperBlend ? ApplyWallpaperBlend(scheme) : scheme;
    }

    public static M3ColorScheme ApplyWallpaperBlend(M3ColorScheme scheme)
        => scheme with
        {
            Surface = scheme.Surface.WithAlpha(0xE0),                   // ~88%
            SurfaceContainerLowest = scheme.SurfaceContainerLowest.WithAlpha(0xEB), // ~92%
            SurfaceContainerLow = scheme.SurfaceContainerLow.WithAlpha(0xE0),       // ~88%
            SurfaceContainer = scheme.SurfaceContainer.WithAlpha(0xE6),             // ~90%
            SurfaceContainerHigh = scheme.SurfaceContainerHigh.WithAlpha(0xED),     // ~93%
            SurfaceContainerHighest = scheme.SurfaceContainerHighest.WithAlpha(0xF5), // ~96%
        };

    public static double ComputeRelativeLuminance(M3Argb color)
    {
        double r = SrgbToLinear(color.R);
        double g = SrgbToLinear(color.G);
        double b = SrgbToLinear(color.B);
        return (0.2126 * r) + (0.7152 * g) + (0.0722 * b);
    }

    public static double ComputeContrastRatio(M3Argb first, M3Argb second)
    {
        double l1 = ComputeRelativeLuminance(first);
        double l2 = ComputeRelativeLuminance(second);
        double lighter = Math.Max(l1, l2);
        double darker = Math.Min(l1, l2);
        return (lighter + 0.05) / (darker + 0.05);
    }

    private static (double L, double C, double H) ArgbToLch(M3Argb color)
    {
        double r = SrgbToLinear(color.R) * 100.0;
        double g = SrgbToLinear(color.G) * 100.0;
        double b = SrgbToLinear(color.B) * 100.0;

        double x = (r * 0.4124564) + (g * 0.3575761) + (b * 0.1804375);
        double y = (r * 0.2126729) + (g * 0.7151522) + (b * 0.0721750);
        double z = (r * 0.0193339) + (g * 0.1191920) + (b * 0.9503041);

        double fx = LabF(x / Xn);
        double fy = LabF(y / Yn);
        double fz = LabF(z / Zn);

        double l = (116.0 * fy) - 16.0;
        double a = 500.0 * (fx - fy);
        double labB = 200.0 * (fy - fz);

        double c = Math.Sqrt((a * a) + (labB * labB));
        double h = NormalizeHue(Math.Atan2(labB, a) * (180.0 / Math.PI));
        return (l, c, h);
    }

    private static M3Argb LchToArgb(double lightness, double chroma, double hue)
    {
        double l = Math.Clamp(lightness, 0.0, 100.0);
        double hRad = NormalizeHue(hue) * (Math.PI / 180.0);
        double cosH = Math.Cos(hRad);
        double sinH = Math.Sin(hRad);

        // Binary-search the maximum in-gamut chroma up to the requested target chroma
        // to preserve target perceptual lightness and hue without harsh RGB clipping.
        if (TryLabToLinearRgb(l, chroma * cosH, chroma * sinH, out double rr, out double gg, out double bb))
        {
            return LinearRgbToArgb(rr, gg, bb);
        }

        double low = 0.0;
        double high = Math.Max(0.0, chroma);
        double bestR = 0.0, bestG = 0.0, bestB = 0.0;
        TryLabToLinearRgb(l, 0.0, 0.0, out bestR, out bestG, out bestB);

        for (int i = 0; i < 16; i++)
        {
            double mid = (low + high) * 0.5;
            if (TryLabToLinearRgb(l, mid * cosH, mid * sinH, out double tr, out double tg, out double tb))
            {
                bestR = tr;
                bestG = tg;
                bestB = tb;
                low = mid;
            }
            else
            {
                high = mid;
            }
        }

        return LinearRgbToArgb(bestR, bestG, bestB);
    }

    private static bool TryLabToLinearRgb(double l, double a, double labB, out double r, out double g, out double b)
    {
        double fy = (l + 16.0) / 116.0;
        double fx = (a / 500.0) + fy;
        double fz = fy - (labB / 200.0);

        double x = (LabFInv(fx) * Xn) / 100.0;
        double y = (LabFInv(fy) * Yn) / 100.0;
        double z = (LabFInv(fz) * Zn) / 100.0;

        r = (x * 3.2404542) + (y * -1.5371385) + (z * -0.4985314);
        g = (x * -0.9692660) + (y * 1.8760108) + (z * 0.0415560);
        b = (x * 0.0556434) + (y * -0.2040259) + (z * 1.0572252);

        const double eps = -1e-4;
        const double max = 1.0 + 1e-4;
        return r >= eps && r <= max && g >= eps && g <= max && b >= eps && b <= max;
    }

    private static M3Argb LinearRgbToArgb(double r, double g, double b)
        => M3Argb.FromRgb(LinearToSrgb(r), LinearToSrgb(g), LinearToSrgb(b));

    private static double SrgbToLinear(byte value)
    {
        double v = value / 255.0;
        return v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
    }

    private static byte LinearToSrgb(double linear)
    {
        double clamped = Math.Clamp(linear, 0.0, 1.0);
        double srgb = clamped <= 0.0031308 ? clamped * 12.92 : (1.055 * Math.Pow(clamped, 1.0 / 2.4)) - 0.055;
        return (byte)Math.Clamp((int)Math.Round(srgb * 255.0), 0, 255);
    }

    private static double LabF(double t)
    {
        const double delta = 6.0 / 29.0;
        return t > (delta * delta * delta) ? Math.Cbrt(t) : (t / (3.0 * delta * delta)) + (4.0 / 29.0);
    }

    private static double LabFInv(double f)
    {
        const double delta = 6.0 / 29.0;
        return f > delta ? f * f * f : 3.0 * delta * delta * (f - (4.0 / 29.0));
    }

    private static double NormalizeHue(double hue)
    {
        double h = hue % 360.0;
        return h < 0.0 ? h + 360.0 : h;
    }
}
