/// <summary>
/// The five species the ledger can record, and the region each one belongs to.
///
/// A species only becomes loggable once a pin in its region has been opened by an
/// expedition, which is the join between the session and the tool: the work on the ice
/// decides what the notebook is allowed to carry.
/// </summary>
public static class IsySpecies
{
    public const int Perch = 0;

    public const int Pike = 1;

    public const int Burbot = 2;

    public const int Roach = 3;

    public const int Char = 4;

    public static string Name(int species)
    {
        int at = IsyConfig.ClampInt(species, 0, IsyConfig.SpeciesCount - 1);
        if (at == Pike)
        {
            return "PIKE";
        }

        if (at == Burbot)
        {
            return "BURBOT";
        }

        if (at == Roach)
        {
            return "ROACH";
        }

        if (at == Char)
        {
            return "CHAR";
        }

        return "PERCH";
    }

    /// <summary>The region whose pins have to be open before this one can be logged. The
    /// shoal carries the two common species, so a first expedition always opens something.</summary>
    public static int RegionOf(int species)
    {
        int at = IsyConfig.ClampInt(species, 0, IsyConfig.SpeciesCount - 1);
        if (at == Perch || at == Roach)
        {
            return 0;
        }

        if (at == Pike || at == Burbot)
        {
            return 1;
        }

        return 2;
    }

    /// <summary>The line a locked card wears, which names what would open it rather than
    /// only saying no.</summary>
    public static string LockLine(int species)
    {
        return "LOCKED - OPEN A PIN IN " + IsyConfig.Region(RegionOf(species));
    }

    public static string Habit(int species)
    {
        int at = IsyConfig.ClampInt(species, 0, IsyConfig.SpeciesCount - 1);
        if (at == Pike)
        {
            return "HOLDS THE WEED EDGE AT FIRST LIGHT";
        }

        if (at == Burbot)
        {
            return "WORKS THE BOTTOM AFTER DARK";
        }

        if (at == Roach)
        {
            return "SHOALS OVER CLEAN GRAVEL";
        }

        if (at == Char)
        {
            return "RUNS THE COLD TROUGH IN DEEP WATER";
        }

        return "SITS TIGHT ON THE DROP OFF";
    }

    /// <summary>Which of the five drawn sprites stands for this species. The art contract
    /// draws exactly five, which is why the collection has exactly five cards.</summary>
    public static int Art(int species)
    {
        return IsyConfig.ClampInt(species, 0, IsyConfig.SpeciesCount - 1);
    }
}
