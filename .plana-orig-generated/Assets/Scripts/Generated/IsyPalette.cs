using UnityEngine;

/// <summary>
/// Glacier cyan on pale ice: the OCEAN_FRESH preset, with the three safety-band colours
/// added as the only saturated marks on a card.
///
/// Every colour meant for TEXT here is DARK, and that is a constraint rather than a taste.
/// The whole app shares ONE font material carrying ONE outline, and this theme's outline is
/// near-white plate - so a light glyph would be painted over by its own outline and collapse
/// into a smudge. Bright cyan is therefore spent on fills, bars, borders and selection
/// rings, while every caption on a cyan plate is ink.
///
/// The three bands come in two strengths for the same reason: the saturated one fills arcs,
/// chips and bars, and the deepened one says the few words spoken in that colour. Measured
/// against the plate-white outline, the saturated green clears only 3.1 to 1 while its
/// deepened twin clears 6.0 - which is the difference between a readable word and a bruise.
/// </summary>
public static class IsyPalette
{
    private static Color Rgb(int r, int g, int b)
    {
        return new Color(r / 255f, g / 255f, b / 255f, 1f);
    }

    /// <summary>Pale ice. The page ground under every panel.</summary>
    public static Color Ground { get; } = Rgb(232, 244, 248);

    /// <summary>The surface a bento tile or the floating control bar is cut from.</summary>
    public static Color Surface { get; } = Rgb(209, 231, 238);

    /// <summary>A raised face: chips, pickers, the credits badge, modal cards.</summary>
    public static Color Raised { get; } = Rgb(184, 219, 229);

    /// <summary>Recessed ice: bar tracks, strip backings, dividers, sealed plates.</summary>
    public static Color Deep { get; } = Rgb(157, 206, 219);

    /// <summary>Glacier cyan. The primary call to action, meter fill, selection ring.
    /// NEVER a text colour: against the plate-white outline it clears only 2.6 to 1.</summary>
    public static Color Accent { get; } = Rgb(0, 166, 203);

    /// <summary>Fjord navy. Headings, pin markers, and the one accent that is also legible
    /// as a word.</summary>
    public static Color Navy { get; } = Rgb(0, 85, 139);

    /// <summary>Plate white. Modal cards, the splash plate, and the shared text outline.</summary>
    public static Color Plate { get; } = Rgb(244, 251, 254);

    /// <summary>Ink. Every heading, value and button label.</summary>
    public static Color Ink { get; } = Rgb(6, 40, 61);

    /// <summary>Softer ink for body copy, hints and empty-state lines.</summary>
    public static Color InkSoft { get; } = Rgb(12, 74, 107);

    /// <summary>The band fills. Saturated, for arcs, chips, bars and rings.</summary>
    public static Color Safe { get; } = Rgb(47, 158, 107);

    public static Color Caution { get; } = Rgb(217, 146, 43);

    public static Color Unsafe { get; } = Rgb(194, 69, 45);

    /// <summary>The band words. Deepened so each one clears the shared light outline.</summary>
    public static Color SafeText { get; } = Rgb(30, 107, 73);

    public static Color CautionText { get; } = Rgb(138, 90, 18);

    public static Color UnsafeText { get; } = Rgb(138, 43, 31);

    /// <summary>A control that cannot be used yet, and the word on it.</summary>
    public static Color Sealed { get; } = Rgb(176, 198, 206);

    public static Color SealedText { get; } = Rgb(78, 104, 118);

    public static Color WithAlpha(Color source, float alpha)
    {
        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Pull a colour toward the ice ground. A spent cell is the same plate as a
    /// live one with the light taken out of it, so the two read as one object in two
    /// states.</summary>
    public static Color Drained(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Ground.r * amount,
                         source.g * keep + Ground.g * amount,
                         source.b * keep + Ground.b * amount,
                         source.a);
    }

    public static Color Band(int band)
    {
        if (band == IsySafety.BandSafe)
        {
            return Safe;
        }

        if (band == IsySafety.BandCaution)
        {
            return Caution;
        }

        return Unsafe;
    }

    public static Color BandText(int band)
    {
        if (band == IsySafety.BandSafe)
        {
            return SafeText;
        }

        if (band == IsySafety.BandCaution)
        {
            return CautionText;
        }

        return UnsafeText;
    }

    /// <summary>The fill of a cell by what the probe found, so the board is readable by
    /// colour before a single word on it is read.</summary>
    public static Color CellFill(int state)
    {
        if (state == IsyCell.Thin)
        {
            return Rgb(141, 190, 205);
        }

        if (state == IsyCell.Slush)
        {
            return Rgb(166, 178, 190);
        }

        if (state == IsyCell.Ridge)
        {
            return Rgb(198, 142, 130);
        }

        if (state == IsyCell.Deep)
        {
            // Light enough for an INK reading to sit on it. The shared outline is near
            // white, so a pale glyph would vanish into its own edge here as anywhere else.
            return Rgb(124, 170, 200);
        }

        return Rgb(226, 242, 247);
    }

    /// <summary>The word colour on a probed cell. Every one of them is DEEP: the app shares
    /// one font material carrying one near-white outline, so a pale glyph is painted over by
    /// its own edge no matter how dark the plate behind it is. The cell fills are chosen to
    /// be light enough to carry ink rather than the other way round.</summary>
    public static Color CellInk(int state)
    {
        if (state == IsyCell.Ridge)
        {
            return Rgb(74, 24, 18);
        }

        return Ink;
    }

    /// <summary>The high-contrast option darkens the ink and lifts the plates, so the two
    /// settings toggles are visible changes rather than a stored flag.</summary>
    public static Color ContrastInk { get; } = Rgb(4, 27, 41);

    public static Color ContrastPlate { get; } = Rgb(255, 255, 255);
}
