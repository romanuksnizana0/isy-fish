/// <summary>
/// One cell of the ice field: what it really is, whether it has been probed, what the probe
/// read, and what the player has since done to it.
///
/// There is no constructor anywhere in this project - a type the serializer can build is a
/// type that gets built at times the scene does not exist - so the shape is a field
/// initializer plus an Init that sets the values and hands the object back.
/// </summary>
public sealed class IsyCell
{
    /// <summary>Thick, honest ice. A reading here counts toward the solid-readings step.</summary>
    public const int Solid = 0;

    /// <summary>Thin ice. Legal to mark, never to drill.</summary>
    public const int Thin = 1;

    /// <summary>Slush over a spring: a reading with no step credit of its own beyond the
    /// slush step, and a warning the player should act on.</summary>
    public const int Slush = 2;

    /// <summary>A pressure ridge. Probing one costs a hard bite of daylight and locks the
    /// cell out for the rest of the session.</summary>
    public const int Ridge = 3;

    /// <summary>A deep hole: the only legal drill target.</summary>
    public const int Deep = 4;

    public int Index { get; private set; }

    public int State { get; private set; }

    /// <summary>The thickness the probe reports, in whole centimetres.</summary>
    public int Reading { get; private set; }

    public bool Probed { get; private set; }

    public bool Marked { get; private set; }

    public bool Drilled { get; private set; }

    /// <summary>A ridge that has already bitten cannot bite twice.</summary>
    public bool Spent { get; private set; }

    public IsyCell Init(int index, int state, int reading)
    {
        this.Index = index;
        this.State = state;
        this.Reading = reading;
        this.Probed = false;
        this.Marked = false;
        this.Drilled = false;
        this.Spent = false;
        return this;
    }

    public IsyCell Copy()
    {
        IsyCell clone = new IsyCell().Init(this.Index, this.State, this.Reading);
        clone.Probed = this.Probed;
        clone.Marked = this.Marked;
        clone.Drilled = this.Drilled;
        clone.Spent = this.Spent;
        return clone;
    }

    public void Probe()
    {
        this.Probed = true;
    }

    public void Mark()
    {
        this.Marked = true;
    }

    public void Drill()
    {
        this.Drilled = true;
    }

    public void Spend()
    {
        this.Spent = true;
    }

    /// <summary>A ridge is the one cell whose state is known the moment it is probed and
    /// whose only remaining use is as a place not to stand.</summary>
    public bool IsRidge
    {
        get { return this.State == Ridge; }
    }

    public bool CanProbe
    {
        get { return !this.Probed && !this.Spent; }
    }

    public bool CanDrill
    {
        get { return this.Probed && !this.Drilled && this.State == Deep; }
    }

    public bool CanMark
    {
        get { return this.Probed && !this.Marked && !this.Drilled && this.State != Ridge; }
    }

    /// <summary>The word a probed cell shows on the board. Unprobed cells show nothing at
    /// all, which is the whole point of probing one.</summary>
    public string StateWord()
    {
        if (this.State == Thin)
        {
            return "THIN";
        }

        if (this.State == Slush)
        {
            return "SLUSH";
        }

        if (this.State == Ridge)
        {
            return "RIDGE";
        }

        if (this.State == Deep)
        {
            return "DEEP";
        }

        return "SOLID";
    }
}
