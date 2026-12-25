/// <summary>
/// The daily drill: three readings to judge, drawn from the day itself rather than from the
/// clock, so reopening the panel on the same day shows the same three readings and a player
/// cannot reroll a question they got wrong.
///
/// The correct verdict is DERIVED from the safety standard in force, which is what makes the
/// settings row a real choice: switching to the vehicle standard really does change the
/// answer to the same question.
/// </summary>
public sealed class IsyDaily
{
    public const int VerdictGo = 0;

    public const int VerdictCaution = 1;

    public const int VerdictNoGo = 2;

    public int ThicknessCm { get; private set; }

    public int Weather { get; private set; }

    /// <summary>The condition note. Some of them pull the verdict a band lower than the bare
    /// thickness suggests, which is the whole reason a drill is worth doing.</summary>
    public int Note { get; private set; }

    public IsyDaily Init(int thicknessCm, int weather, int note)
    {
        this.ThicknessCm = thicknessCm;
        this.Weather = weather;
        this.Note = note;
        return this;
    }

    public string NoteWord()
    {
        if (this.Note == 1)
        {
            return "SLUSH OVER A SPRING";
        }

        if (this.Note == 2)
        {
            return "FRESH CRACK UNDERFOOT";
        }

        if (this.Note == 3)
        {
            return "SNOW LOAD ON CLEAR ICE";
        }

        return "CLEAR BLACK ICE";
    }

    /// <summary>A note worse than clear ice drops the verdict one band below the bare
    /// reading, so the number alone is never the whole answer.</summary>
    public int Answer(int standard)
    {
        int band = IsySafety.Band(this.ThicknessCm, standard);
        int penalty = this.Note == 0 ? 0 : 1;
        int result = band - penalty;
        if (result <= IsySafety.BandUnsafe)
        {
            return VerdictNoGo;
        }

        if (result == IsySafety.BandCaution)
        {
            return VerdictCaution;
        }

        return VerdictGo;
    }

    public static string VerdictWord(int verdict)
    {
        if (verdict == VerdictCaution)
        {
            return "CAUTION";
        }

        if (verdict == VerdictNoGo)
        {
            return "NO GO";
        }

        return "GO";
    }

    /// <summary>The three readings of a given day. One seed per day, taken from the day
    /// number rather than from the time, so the drill is the same question all day.</summary>
    public static IsyDaily[] Readings(int dayNumber)
    {
        int seed = (dayNumber * 7919) ^ 104729;
        System.Random rng = new System.Random(seed);
        IsyDaily[] readings = new IsyDaily[IsyConfig.DailyReadings];
        for (int i = 0; i < readings.Length; i++)
        {
            int thickness = rng.Next(4, IsyConfig.ThicknessMaxCm + 1);
            int weather = rng.Next(0, IsyConfig.WeatherCount);
            int note = rng.Next(0, 4);
            readings[i] = new IsyDaily().Init(thickness, weather, note);
        }

        return readings;
    }
}
