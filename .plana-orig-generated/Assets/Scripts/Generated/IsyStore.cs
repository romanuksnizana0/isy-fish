using UnityEngine;

/// <summary>
/// Everything the ledger remembers between sessions: the entries themselves, which pins are
/// open, the best length logged of each species, which gear is owned and selected, the ice
/// credits, the daily streak and the four settings.
///
/// It is PlayerPrefs behind named accessors rather than a save file, because the record is a
/// short list of packed lines and a format of its own would need a version and a corruption
/// story to go with it. Every write flushes, so a force-stop a frame later still keeps it.
///
/// Nothing here delegates to another class's property. A wrapper whose getter merely calls
/// another getter is a nested cross-class accessor, and the obfuscator's flattening pass can
/// lift it into a decoy whose captured state comes back null - which shows up as a crash at
/// the one place the balance is read, in a build nobody can attach a debugger to.
///
/// Every read is total: a key that was never written answers with the value a fresh install
/// should show, so the first launch is an ordinary case rather than a special one.
/// </summary>
public static class IsyStore
{
    private const string KeyCredits = "ldg_credits";
    private const string KeyPins = "ldg_pins";
    private const string KeyEntryCount = "ldg_entry_n";
    private const string KeyEntry = "ldg_entry_";
    private const string KeySpecies = "ldg_species_";
    private const string KeyGearOwned = "ldg_gear_";
    private const string KeyGearPick = "ldg_gearpick_";
    private const string KeyStreak = "ldg_streak";
    private const string KeyDrillDay = "ldg_drillday";
    private const string KeyUnit = "ldg_unit";
    private const string KeyStandard = "ldg_standard";
    private const string KeyContrast = "ldg_contrast";
    private const string KeyMotion = "ldg_motion";
    private const string KeyLastWeather = "ldg_lastweather";

    /// <summary>How many entries are kept. The history strip shows twelve and the stats
    /// count all of them, so a cap well above both keeps the record honest without letting
    /// the preference file grow without end.</summary>
    public const int EntryCap = 48;

    /// <summary>Raised when a write throws, so the ledger can say so on screen rather than
    /// losing an entry in silence.</summary>
    public static System.Action OnWriteFailed { get; set; }

    // -- credits ---------------------------------------------------------------------------

    public static int Credits
    {
        get { return PlayerPrefs.GetInt(KeyCredits, 0); }
    }

    public static void AddCredits(int amount)
    {
        if (amount == 0)
        {
            return;
        }

        int total = PlayerPrefs.GetInt(KeyCredits, 0) + amount;
        Write(KeyCredits, total < 0 ? 0 : total);
    }

    public static bool SpendCredits(int amount)
    {
        int total = PlayerPrefs.GetInt(KeyCredits, 0);
        if (total < amount)
        {
            return false;
        }

        Write(KeyCredits, total - amount);
        return true;
    }

    // -- pins -------------------------------------------------------------------------------

    /// <summary>How many pins are open. A fresh install starts with the first one open so a
    /// first expedition is never a locked door.</summary>
    public static int PinsOpen
    {
        get { return IsyConfig.ClampInt(PlayerPrefs.GetInt(KeyPins, 1), 1, IsyConfig.PinCount); }
    }

    public static void OpenPin(int pin)
    {
        int wanted = IsyConfig.ClampInt(pin + 1, 1, IsyConfig.PinCount);
        if (wanted <= PlayerPrefs.GetInt(KeyPins, 1))
        {
            return;
        }

        Write(KeyPins, wanted);
    }

    // -- entries ------------------------------------------------------------------------------

    public static int EntryCount
    {
        get { return IsyConfig.ClampInt(PlayerPrefs.GetInt(KeyEntryCount, 0), 0, EntryCap); }
    }

    /// <summary>Entry zero is the NEWEST. The ledger writes to the front so the hub's
    /// last-entry card and the history strip never have to count backwards.</summary>
    public static IsyEntry Entry(int index)
    {
        if (index < 0 || index >= EntryCount)
        {
            return null;
        }

        return IsyEntry.Unpack(PlayerPrefs.GetString(KeyEntry + index.ToString(), ""));
    }

    public static bool FileEntry(IsyEntry entry)
    {
        if (entry == null)
        {
            return false;
        }

        int count = EntryCount;
        int keep = count < EntryCap ? count : EntryCap - 1;
        for (int i = keep; i > 0; i--)
        {
            PlayerPrefs.SetString(KeyEntry + i.ToString(), PlayerPrefs.GetString(KeyEntry + (i - 1).ToString(), ""));
        }

        PlayerPrefs.SetString(KeyEntry + "0", entry.Pack());
        PlayerPrefs.SetInt(KeyEntryCount, keep + 1);
        PlayerPrefs.SetInt(KeyLastWeather, entry.Weather);
        if (entry.HasCatch)
        {
            RecordSpecies(entry.Species, entry.LengthCm);
        }

        return Flush();
    }

    /// <summary>The thickest reading ever filed, which is what the hub's ice watch shows
    /// when there is nothing more recent to say.</summary>
    public static int BestIceCm()
    {
        int best = 0;
        int count = EntryCount;
        for (int i = 0; i < count; i++)
        {
            IsyEntry entry = Entry(i);
            if (entry != null && entry.ThicknessCm > best)
            {
                best = entry.ThicknessCm;
            }
        }

        return best;
    }

    public static int LastWeather
    {
        get { return IsyConfig.ClampInt(PlayerPrefs.GetInt(KeyLastWeather, 0), 0, IsyConfig.WeatherCount - 1); }
    }

    // -- species --------------------------------------------------------------------------------

    /// <summary>Best length logged for a species in centimetres, or zero when its card has
    /// never been turned over.</summary>
    public static int SpeciesBest(int species)
    {
        return PlayerPrefs.GetInt(KeySpecies + species.ToString(), 0);
    }

    public static bool SpeciesLogged(int species)
    {
        return SpeciesBest(species) > 0;
    }

    public static int SpeciesLoggedCount()
    {
        int total = 0;
        for (int i = 0; i < IsyConfig.SpeciesCount; i++)
        {
            if (SpeciesBest(i) > 0)
            {
                total = total + 1;
            }
        }

        return total;
    }

    private static void RecordSpecies(int species, int lengthCm)
    {
        string key = KeySpecies + species.ToString();
        if (lengthCm <= PlayerPrefs.GetInt(key, 0))
        {
            return;
        }

        PlayerPrefs.SetInt(key, lengthCm);
    }

    // -- gear -------------------------------------------------------------------------------------

    public static bool GearOwned(int index)
    {
        if (IsyGear.Price(index) <= 0)
        {
            return true;
        }

        return PlayerPrefs.GetInt(KeyGearOwned + index.ToString(), 0) == 1;
    }

    public static void BuyGear(int index)
    {
        Write(KeyGearOwned + index.ToString(), 1);
    }

    public static int GearOwnedCount()
    {
        int total = 0;
        for (int i = 0; i < IsyConfig.GearCount; i++)
        {
            if (GearOwned(i))
            {
                total = total + 1;
            }
        }

        return total;
    }

    /// <summary>The tier selected in a slot. It falls back to the free one, so a slot is
    /// never empty and an entry can always be filed.</summary>
    public static int GearPick(int slot)
    {
        int tier = IsyConfig.ClampInt(PlayerPrefs.GetInt(KeyGearPick + slot.ToString(), IsyGear.FreeTier), 0, IsyGear.TiersPerSlot - 1);
        return GearOwned(IsyGear.Index(slot, tier)) ? tier : IsyGear.FreeTier;
    }

    public static void SetGearPick(int slot, int tier)
    {
        Write(KeyGearPick + slot.ToString(), IsyConfig.ClampInt(tier, 0, IsyGear.TiersPerSlot - 1));
    }

    /// <summary>The daylight the selected gear adds to a session's ceiling.</summary>
    public static float GearBonus()
    {
        int bonus = 0;
        for (int slot = 0; slot < IsyGear.SlotCount; slot++)
        {
            bonus = bonus + IsyGear.Bonus(IsyGear.Index(slot, GearPick(slot)));
        }

        return bonus;
    }

    // -- the daily drill -----------------------------------------------------------------------------

    public static int Streak
    {
        get { return PlayerPrefs.GetInt(KeyStreak, 0); }
    }

    public static int LastDrillDay
    {
        get { return PlayerPrefs.GetInt(KeyDrillDay, -1); }
    }

    public static bool DrillDoneToday()
    {
        return PlayerPrefs.GetInt(KeyDrillDay, -1) == Today();
    }

    public static void RecordDrill()
    {
        int today = Today();
        if (PlayerPrefs.GetInt(KeyDrillDay, -1) == today)
        {
            return;
        }

        int streak = PlayerPrefs.GetInt(KeyDrillDay, -1) == today - 1 ? PlayerPrefs.GetInt(KeyStreak, 0) + 1 : 1;
        PlayerPrefs.SetInt(KeyStreak, streak);
        PlayerPrefs.SetInt(KeyDrillDay, today);
        Flush();
    }

    /// <summary>Whole days since the epoch, in UTC so a timezone change cannot hand the
    /// player a second drill. There is no network call anywhere in this app; the device
    /// clock is the only calendar it has.</summary>
    public static int Today()
    {
        System.DateTime epoch = new System.DateTime(1970, 1, 1);
        return (int)(System.DateTime.UtcNow.Date - epoch).TotalDays;
    }

    // -- settings -------------------------------------------------------------------------------------

    public static int Unit
    {
        get { return PlayerPrefs.GetInt(KeyUnit, IsySafety.UnitCm); }
    }

    public static void SetUnit(int unit)
    {
        Write(KeyUnit, IsyConfig.ClampInt(unit, IsySafety.UnitCm, IsySafety.UnitInch));
    }

    public static int Standard
    {
        get { return PlayerPrefs.GetInt(KeyStandard, IsySafety.StandardFoot); }
    }

    public static void SetStandard(int standard)
    {
        Write(KeyStandard, IsyConfig.ClampInt(standard, IsySafety.StandardFoot, IsySafety.StandardVehicle));
    }

    public static bool HighContrast
    {
        get { return PlayerPrefs.GetInt(KeyContrast, 0) == 1; }
    }

    public static void SetHighContrast(bool on)
    {
        Write(KeyContrast, on ? 1 : 0);
    }

    public static bool ReduceMotion
    {
        get { return PlayerPrefs.GetInt(KeyMotion, 0) == 1; }
    }

    public static void SetReduceMotion(bool on)
    {
        Write(KeyMotion, on ? 1 : 0);
    }

    /// <summary>Clear the whole ledger. It is the one destructive action in the app, so it
    /// is spelled out here rather than scattered across the screen that offers it.</summary>
    public static void Reset()
    {
        for (int i = 0; i < EntryCap; i++)
        {
            PlayerPrefs.DeleteKey(KeyEntry + i.ToString());
        }

        for (int i = 0; i < IsyConfig.SpeciesCount; i++)
        {
            PlayerPrefs.DeleteKey(KeySpecies + i.ToString());
        }

        for (int i = 0; i < IsyConfig.GearCount; i++)
        {
            PlayerPrefs.DeleteKey(KeyGearOwned + i.ToString());
        }

        for (int i = 0; i < IsyGear.SlotCount; i++)
        {
            PlayerPrefs.DeleteKey(KeyGearPick + i.ToString());
        }

        PlayerPrefs.DeleteKey(KeyEntryCount);
        PlayerPrefs.DeleteKey(KeyCredits);
        PlayerPrefs.DeleteKey(KeyPins);
        PlayerPrefs.DeleteKey(KeyStreak);
        PlayerPrefs.DeleteKey(KeyDrillDay);
        PlayerPrefs.DeleteKey(KeyLastWeather);
        Flush();
    }

    // -- plumbing ----------------------------------------------------------------------------------------

    private static void Write(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        Flush();
    }

    /// <summary>A write that throws must be visible. The ledger shows a card saying the
    /// entry was not saved rather than letting the player believe it was.</summary>
    private static bool Flush()
    {
        try
        {
            PlayerPrefs.Save();
            return true;
        }
        catch (System.Exception error)
        {
            ReportFailure(error);
            return false;
        }
    }

    private static void ReportFailure(System.Exception error)
    {
        {
#if B_LOGS
            {
                Debug.LogWarning("[store] write failed: " + error.Message);
            }
#endif
        }

        if (OnWriteFailed != null)
        {
            OnWriteFailed();
        }
    }
}
