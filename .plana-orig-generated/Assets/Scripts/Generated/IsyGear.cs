/// <summary>
/// The nine gear items: three rods, three baits, three hole sizes.
///
/// Every item's effect is EXTRA DAYLIGHT, and that is a deliberate restriction rather than a
/// shortage of ideas: the solvability proof replays its reference line on the bare capacity,
/// so an effect that only ever raises the ceiling can never turn a workable field into an
/// unworkable one. A discount on an action would have to be folded into the proof, and a
/// proof that has to track the player's wallet is a proof nobody trusts.
///
/// The first item of each slot is owned from the start, so the picker is never empty and a
/// player who has bought nothing still has a complete entry to file.
/// </summary>
public static class IsyGear
{
    public const int SlotRod = 0;

    public const int SlotBait = 1;

    public const int SlotHole = 2;

    public const int SlotCount = 3;

    public const int TiersPerSlot = 3;

    public static int Index(int slot, int tier)
    {
        return IsyConfig.ClampInt(slot, 0, SlotCount - 1) * TiersPerSlot + IsyConfig.ClampInt(tier, 0, TiersPerSlot - 1);
    }

    public static int SlotOf(int index)
    {
        return IsyConfig.ClampInt(index, 0, IsyConfig.GearCount - 1) / TiersPerSlot;
    }

    public static int TierOf(int index)
    {
        return IsyConfig.ClampInt(index, 0, IsyConfig.GearCount - 1) % TiersPerSlot;
    }

    public static string SlotWord(int slot)
    {
        if (slot == SlotBait)
        {
            return "BAIT";
        }

        if (slot == SlotHole)
        {
            return "HOLE SIZE";
        }

        return "ROD";
    }

    public static string Name(int slot, int tier)
    {
        int at = IsyConfig.ClampInt(tier, 0, TiersPerSlot - 1);
        if (slot == SlotBait)
        {
            if (at == 1)
            {
                return "SPOON";
            }

            if (at == 2)
            {
                return "JIG HEAD";
            }

            return "GRUB";
        }

        if (slot == SlotHole)
        {
            if (at == 1)
            {
                return "150 MM";
            }

            if (at == 2)
            {
                return "200 MM";
            }

            return "120 MM";
        }

        if (at == 1)
        {
            return "SPRING ROD";
        }

        if (at == 2)
        {
            return "CARBON ROD";
        }

        return "SHORT ROD";
    }

    public static string NameOf(int index)
    {
        return Name(SlotOf(index), TierOf(index));
    }

    /// <summary>Price in ice credits. The first tier of each slot is free, which is why it
    /// is the one the ledger starts on.</summary>
    public static int Price(int index)
    {
        int slot = SlotOf(index);
        int tier = TierOf(index);
        if (tier == 0)
        {
            return 0;
        }

        if (slot == SlotRod)
        {
            return tier == 1 ? 80 : 180;
        }

        if (slot == SlotBait)
        {
            return tier == 1 ? 60 : 140;
        }

        return tier == 1 ? 70 : 160;
    }

    /// <summary>Daylight the item adds to a session's ceiling.</summary>
    public static int Bonus(int index)
    {
        int slot = SlotOf(index);
        int tier = TierOf(index);
        if (tier == 0)
        {
            return 0;
        }

        if (slot == SlotRod)
        {
            return tier == 1 ? 12 : 24;
        }

        if (slot == SlotBait)
        {
            return tier == 1 ? 10 : 20;
        }

        return tier == 1 ? 8 : 16;
    }

    public static string EffectLine(int index)
    {
        int bonus = Bonus(index);
        if (bonus <= 0)
        {
            return "NO BONUS - OWNED FROM THE START";
        }

        return "PLUS " + bonus.ToString() + " DAYLIGHT";
    }

    /// <summary>Default tier of a slot: the free one.</summary>
    public static int FreeTier
    {
        get { return 0; }
    }
}
