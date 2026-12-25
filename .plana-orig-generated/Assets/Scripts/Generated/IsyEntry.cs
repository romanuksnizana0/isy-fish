/// <summary>
/// One filed ledger entry: the four things the brief asks the app to record, plus the pin
/// it was recorded at and the day it was filed on.
///
/// It is written to the store as a short packed line rather than as a document, because the
/// whole record is five small integers and a format of its own would need a version and a
/// corruption story to go with it.
/// </summary>
public sealed class IsyEntry
{
    public const int NoSpecies = -1;

    public int Day { get; private set; }

    public int Pin { get; private set; }

    public int ThicknessCm { get; private set; }

    public int Weather { get; private set; }

    public int Rod { get; private set; }

    public int Bait { get; private set; }

    public int Hole { get; private set; }

    /// <summary>The species logged, or NoSpecies when the trip came back empty - which is a
    /// real outcome and is recorded as one rather than left blank.</summary>
    public int Species { get; private set; }

    public int LengthCm { get; private set; }

    public IsyEntry Init(int day, int pin, int thicknessCm, int weather, int rod, int bait, int hole, int species, int lengthCm)
    {
        this.Day = day;
        this.Pin = pin;
        this.ThicknessCm = thicknessCm;
        this.Weather = weather;
        this.Rod = rod;
        this.Bait = bait;
        this.Hole = hole;
        this.Species = species;
        this.LengthCm = lengthCm;
        return this;
    }

    public bool HasCatch
    {
        get { return this.Species >= 0; }
    }

    /// <summary>The packed line the store keeps. Fields are separated by a character that
    /// cannot appear in any of them, and a reader that meets a short line rejects it rather
    /// than guessing.</summary>
    public string Pack()
    {
        return this.Day.ToString() + ";" + this.Pin.ToString() + ";" + this.ThicknessCm.ToString() + ";" +
               this.Weather.ToString() + ";" + this.Rod.ToString() + ";" + this.Bait.ToString() + ";" +
               this.Hole.ToString() + ";" + this.Species.ToString() + ";" + this.LengthCm.ToString();
    }

    public static IsyEntry Unpack(string line)
    {
        if (line == null || line.Length == 0)
        {
            return null;
        }

        string[] parts = line.Split(';');
        if (parts.Length < 9)
        {
            return null;
        }

        int[] values = new int[9];
        for (int i = 0; i < 9; i++)
        {
            int parsed = 0;
            if (!int.TryParse(parts[i], out parsed))
            {
                return null;
            }

            values[i] = parsed;
        }

        return new IsyEntry().Init(values[0], values[1], values[2], values[3], values[4],
                                   values[5], values[6], values[7], values[8]);
    }

    /// <summary>The one-line summary the hub's last-entry card shows.</summary>
    public string CatchLine(int unit)
    {
        if (!this.HasCatch)
        {
            return "NO CATCH RECORDED";
        }

        return IsySpecies.Name(this.Species) + "   " + IsySafety.Length(this.LengthCm, unit);
    }

    public string GearLine()
    {
        return IsyGear.Name(IsyGear.SlotRod, this.Rod) + " / " +
               IsyGear.Name(IsyGear.SlotBait, this.Bait) + " / " +
               IsyGear.Name(IsyGear.SlotHole, this.Hole);
    }
}
