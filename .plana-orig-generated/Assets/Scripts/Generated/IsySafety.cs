/// <summary>
/// The ice-safety arithmetic the whole app agrees on: which band a thickness falls in under
/// the standard in force, how to say it in the unit the player chose, and what verdict the
/// daily drill expects.
///
/// There is ONE copy of this rule. Two copies is how the hub card and the dial come to
/// disagree about the same number, and a ledger whose two screens contradict each other is
/// worse than one that is merely wrong.
/// </summary>
public static class IsySafety
{
    public const int BandUnsafe = 0;

    public const int BandCaution = 1;

    public const int BandSafe = 2;

    public const int StandardFoot = 0;

    public const int StandardVehicle = 1;

    /// <summary>Walking on it: twelve centimetres clear, seven to twelve with care.</summary>
    public static int SafeFloorCm(int standard)
    {
        return standard == StandardVehicle ? 30 : 12;
    }

    public static int CautionFloorCm(int standard)
    {
        return standard == StandardVehicle ? 20 : 7;
    }

    public static int Band(int thicknessCm, int standard)
    {
        if (thicknessCm >= SafeFloorCm(standard))
        {
            return BandSafe;
        }

        if (thicknessCm >= CautionFloorCm(standard))
        {
            return BandCaution;
        }

        return BandUnsafe;
    }

    public static string BandWord(int band)
    {
        if (band == BandSafe)
        {
            return "SAFE";
        }

        if (band == BandCaution)
        {
            return "CAUTION";
        }

        return "UNSAFE";
    }

    public static string StandardWord(int standard)
    {
        return standard == StandardVehicle ? "VEHICLE" : "RECREATIONAL";
    }

    /// <summary>The legend under the dial, rewritten whenever the standard changes - which
    /// is how that settings row confirms itself on the screen the player is already on.</summary>
    public static string Legend(int standard, int unit)
    {
        return "SAFE " + Measure(SafeFloorCm(standard), unit) + "   CAUTION " + Measure(CautionFloorCm(standard), unit);
    }

    // -- units ---------------------------------------------------------------------------

    public const int UnitCm = 0;

    public const int UnitInch = 1;

    public static string UnitWord(int unit)
    {
        return unit == UnitInch ? "IN" : "CM";
    }

    /// <summary>Whole inches, rounded the way a tape measure is read.</summary>
    public static int ToInches(int centimetres)
    {
        return IsyConfig.RoundToInt(centimetres / 2.54f);
    }

    public static int MaxInUnit(int unit)
    {
        return unit == UnitInch ? ToInches(IsyConfig.ThicknessMaxCm) : IsyConfig.ThicknessMaxCm;
    }

    /// <summary>A thickness written out in the unit in force, number and unit together.</summary>
    public static string Measure(int centimetres, int unit)
    {
        return Amount(centimetres, unit) + " " + UnitWord(unit);
    }

    public static string Amount(int centimetres, int unit)
    {
        if (unit == UnitInch)
        {
            return ToInches(centimetres).ToString();
        }

        return centimetres.ToString();
    }

    /// <summary>A length in the ledger's catch note. Inches for the imperial reader, and the
    /// same rounding rule as the ice.</summary>
    public static string Length(int centimetres, int unit)
    {
        return Amount(centimetres, unit) + " " + UnitWord(unit);
    }
}
