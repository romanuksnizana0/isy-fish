/// <summary>
/// One line of the six-step safety checklist: what it asks for, how much of it is done, and
/// the words the chip wears.
///
/// The ORDER of the six steps and the exact targets are drawn per attempt, so two visits to
/// the same pin are two different jobs rather than the same picture twice. The KINDS are
/// fixed, because the chip strip has to stay legible.
/// </summary>
public sealed class IsyStep
{
    public const int LogSolid = 0;

    public const int MarkThin = 1;

    public const int ReadSlush = 2;

    public const int DrillDeep = 3;

    public const int ExitLine = 4;

    public const int RecordWind = 5;

    public const int KindCount = 6;

    public int Kind { get; private set; }

    public int Target { get; private set; }

    public int Done { get; private set; }

    public IsyStep Init(int kind, int target)
    {
        this.Kind = kind;
        this.Target = target < 1 ? 1 : target;
        this.Done = 0;
        return this;
    }

    public IsyStep Copy()
    {
        IsyStep clone = new IsyStep().Init(this.Kind, this.Target);
        clone.Done = this.Done;
        return clone;
    }

    public bool Complete
    {
        get { return this.Done >= this.Target; }
    }

    /// <summary>Credit one unit of progress. Returns true only on the tap that FINISHES the
    /// step, so the refill and the chip flip can never be paid twice.</summary>
    public bool Credit()
    {
        if (this.Complete)
        {
            return false;
        }

        this.Done = this.Done + 1;
        return this.Complete;
    }

    /// <summary>The caption on the chip, two hand-broken lines so the strip is identical on
    /// every device: word wrapping is off everywhere in this app.</summary>
    public string Caption()
    {
        return this.Verb() + IsyConfig.Br + this.Noun();
    }

    private string Verb()
    {
        if (this.Kind == MarkThin)
        {
            return "MARK";
        }

        if (this.Kind == ReadSlush)
        {
            return "READ";
        }

        if (this.Kind == DrillDeep)
        {
            return "DRILL";
        }

        if (this.Kind == ExitLine)
        {
            return "EXIT";
        }

        if (this.Kind == RecordWind)
        {
            return "LOG";
        }

        return "LOG";
    }

    private string Noun()
    {
        if (this.Kind == MarkThin)
        {
            return "THIN";
        }

        if (this.Kind == ReadSlush)
        {
            return "SLUSH";
        }

        if (this.Kind == DrillDeep)
        {
            return "DEEP";
        }

        if (this.Kind == ExitLine)
        {
            return "LINE";
        }

        if (this.Kind == RecordWind)
        {
            return "WIND";
        }

        return "SOLID";
    }

    /// <summary>The full sentence, used on the how-to screen and in the result card where
    /// there is room for it.</summary>
    public string Sentence()
    {
        if (this.Kind == MarkThin)
        {
            return "MARK " + this.Target.ToString() + " THIN CELLS";
        }

        if (this.Kind == ReadSlush)
        {
            return "READ " + this.Target.ToString() + " SLUSH POCKETS";
        }

        if (this.Kind == DrillDeep)
        {
            return "DRILL " + this.Target.ToString() + " DEEP HOLE";
        }

        if (this.Kind == ExitLine)
        {
            return "SET " + this.Target.ToString() + " EXIT MARKERS";
        }

        if (this.Kind == RecordWind)
        {
            return "RECORD THE WIND";
        }

        return "LOG " + this.Target.ToString() + " SOLID READINGS";
    }
}
