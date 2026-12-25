/// <summary>
/// One generated ice field: the thirty cells, the six checklist steps in the order this
/// attempt asks for them, and the weather the day was logged under.
///
/// It is a plain data object with no engine type in sight, so the generator, the solvability
/// proof and the whole session can be replayed by a plain compiler outside Unity.
/// </summary>
public sealed class IsyLayout
{
    public int Seed { get; private set; }

    public int Pin { get; private set; }

    public int Weather { get; private set; }

    public IsyCell[] Cells { get; private set; }

    public IsyStep[] Steps { get; private set; }

    /// <summary>True when this field came from the written fallback rather than from the
    /// generator. It is a guarantee, not the game, so a run that uses it is worth counting.</summary>
    public bool Fallback { get; private set; }

    public IsyLayout Init(int seed, int pin, int weather, IsyCell[] cells, IsyStep[] steps, bool fallback)
    {
        this.Seed = seed;
        this.Pin = pin;
        this.Weather = weather;
        this.Cells = cells;
        this.Steps = steps;
        this.Fallback = fallback;
        return this;
    }

    public IsyLayout Copy()
    {
        IsyCell[] cells = new IsyCell[this.Cells.Length];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = this.Cells[i].Copy();
        }

        IsyStep[] steps = new IsyStep[this.Steps.Length];
        for (int i = 0; i < steps.Length; i++)
        {
            steps[i] = this.Steps[i].Copy();
        }

        return new IsyLayout().Init(this.Seed, this.Pin, this.Weather, cells, steps, this.Fallback);
    }

    public IsyCell Cell(int index)
    {
        if (this.Cells == null || index < 0 || index >= this.Cells.Length)
        {
            return null;
        }

        return this.Cells[index];
    }

    public IsyCell Cell(int col, int row)
    {
        return this.Cell(IsyConfig.CellIndex(col, row));
    }

    public int CountOf(int state)
    {
        int total = 0;
        for (int i = 0; i < this.Cells.Length; i++)
        {
            if (this.Cells[i].State == state)
            {
                total = total + 1;
            }
        }

        return total;
    }

    /// <summary>Edge cells that are not ridges: the only places an exit marker may go.</summary>
    public int LegalMarkers()
    {
        int total = 0;
        for (int i = 0; i < this.Cells.Length; i++)
        {
            if (IsyConfig.IsEdge(i) && !this.Cells[i].IsRidge)
            {
                total = total + 1;
            }
        }

        return total;
    }

    /// <summary>How much of a kind this attempt's checklist asks for. Zero when the step is
    /// not on this attempt's list at all.</summary>
    public int TargetOf(int kind)
    {
        for (int i = 0; i < this.Steps.Length; i++)
        {
            if (this.Steps[i].Kind == kind)
            {
                return this.Steps[i].Target;
            }
        }

        return 0;
    }

    /// <summary>A short fingerprint of the field, used by the headless sweep to prove two
    /// consecutive attempts really differ rather than only carrying a different number in
    /// the HUD.</summary>
    public string Fingerprint()
    {
        string line = "";
        for (int i = 0; i < this.Cells.Length; i++)
        {
            line = line + this.Cells[i].State.ToString();
        }

        line = line + "|";
        for (int i = 0; i < this.Steps.Length; i++)
        {
            line = line + this.Steps[i].Kind.ToString() + "x" + this.Steps[i].Target.ToString() + ",";
        }

        return line;
    }
}
