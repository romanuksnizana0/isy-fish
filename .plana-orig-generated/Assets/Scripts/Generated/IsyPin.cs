/// <summary>
/// The nine worked pins: three to a region, opened one at a time by completing an
/// expedition checklist, and each one the gate to its region's species.
///
/// The unlock rule is written here once so the map, the hub card and the ledger's catch
/// picker all answer the same question the same way.
/// </summary>
public static class IsyPin
{
    /// <summary>Pins are opened in order, so a player always knows what is next and the
    /// first expedition is never a wall. The first one is open on a fresh install.</summary>
    public static int FirstPin
    {
        get { return 0; }
    }

    public static bool IsOpen(int pin, int opened)
    {
        return pin < opened;
    }

    /// <summary>The pin the hub offers: the first one not yet signed off, or the last one
    /// again once the whole lake is worked - which is a re-run, not a dead end.</summary>
    public static int NextPin(int opened)
    {
        return IsyConfig.ClampInt(opened, 0, IsyConfig.PinCount - 1);
    }

    public static bool AllWorked(int opened)
    {
        return opened >= IsyConfig.PinCount;
    }

    /// <summary>What a locked pin says about itself, named rather than merely refused.</summary>
    public static string LockLine(int pin)
    {
        if (pin <= 0)
        {
            return "OPEN FROM THE START";
        }

        return "SIGN OFF " + IsyConfig.Pin(pin - 1) + " FIRST";
    }

    public static string RegionLine(int pin)
    {
        return IsyConfig.Region(IsyConfig.RegionOfPin(pin));
    }

    /// <summary>A region counts as open once any of its three pins is signed off, which is
    /// what lets its species into the ledger.</summary>
    public static bool RegionOpen(int region, int opened)
    {
        return opened > region * 3;
    }

    public static int RegionsOpen(int opened)
    {
        int total = 0;
        for (int i = 0; i < IsyConfig.RegionCount; i++)
        {
            if (RegionOpen(i, opened))
            {
                total = total + 1;
            }
        }

        return total;
    }
}
