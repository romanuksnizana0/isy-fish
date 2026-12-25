/// <summary>
/// One expedition, start to finish: the field, the daylight left, which cell is under the
/// spud bar and how much of the six-step checklist is signed off.
///
/// Daylight drains with WALL CLOCK, one unit a second, so a session where the player never
/// touches anything lasts a hundred and eighty seconds. That is the C.5 contract from both
/// ends at once: the review capture's first gameplay frame lands near second fifteen and its
/// last near second thirty, deep inside a live session showing the board rather than a
/// result card, and the only way out before the window closes is finishing the work. Every
/// step signed off pays twenty units back, so the meter is refillable by player action and
/// the goal is reachable inside a real session rather than only on paper.
///
/// The controls are deliberately NOT a latched tool. A tap on a cell probes it the first
/// time and selects it every time; the three keys in the floating bar then act on whatever
/// is selected. That way every key has a visible enabled state the player can read before
/// pressing it, and every press either does something large or says plainly why it cannot -
/// where a latched tool would have made the same tap mean three different things depending
/// on a mode nothing in a screenshot shows.
///
/// No engine type is named here. The headless sweep replays this exact class, so "every
/// generated field can be worked" is a fact about the code that ships.
/// </summary>
public sealed class IsyRun
{
    public const int StatePlaying = 0;

    public const int StateWon = 1;

    public const int StateLost = 2;

    /// <summary>Why the session ended, for the result card to say it in the game's words.</summary>
    public const int EndNone = 0;

    public const int EndSigned = 1;

    public const int EndDark = 2;

    public const int EndWalkedOut = 3;

    /// <summary>What the last tap did. The view reads it to pick the confirmation to play,
    /// so a tap that achieved nothing can say so instead of looking broken.</summary>
    public const int ActNone = 0;

    public const int ActProbe = 1;

    public const int ActRidge = 2;

    public const int ActDrill = 3;

    public const int ActMark = 4;

    public const int ActBlocked = 5;

    public const int ActWind = 6;

    public const int ActSelect = 7;

    public IsyLayout Layout { get; private set; }

    public float Daylight { get; private set; }

    /// <summary>The meter's ceiling. Gear bought in the collection raises it and nothing
    /// ever lowers it, which is what keeps the solvability proof honest: the reference line
    /// is replayed on the BARE capacity, so a field it can work is a field any equipped
    /// player can work.</summary>
    public float Capacity { get; private set; }

    public float Elapsed { get; private set; }

    public int State { get; private set; }

    public int Ending { get; private set; }

    /// <summary>The cell the bar's keys act on, or minus one before the first tap.</summary>
    public int Selected { get; private set; }

    public int Probes { get; private set; }

    public int Drills { get; private set; }

    public int Markers { get; private set; }

    public int RidgeHits { get; private set; }

    /// <summary>The thickest honest reading taken this session, which is what the ledger
    /// carries back to the hub.</summary>
    public int BestReading { get; private set; }

    /// <summary>The step index finished by the last tap, or minus one. The view uses it to
    /// punch exactly the chip that changed.</summary>
    public int JustFinished { get; private set; }

    public int LastAct { get; private set; }

    public int LastCell { get; private set; }

    public bool WindLogged { get; private set; }

    public IsyRun Init(IsyLayout layout)
    {
        return this.Init(layout, 0f);
    }

    public IsyRun Init(IsyLayout layout, float bonusDaylight)
    {
        this.Layout = layout;
        this.Capacity = IsyConfig.DaylightStart + (bonusDaylight < 0f ? 0f : bonusDaylight);
        this.Daylight = this.Capacity;
        this.Elapsed = 0f;
        this.State = StatePlaying;
        this.Ending = EndNone;
        this.Selected = -1;
        this.Probes = 0;
        this.Drills = 0;
        this.Markers = 0;
        this.RidgeHits = 0;
        this.BestReading = 0;
        this.JustFinished = -1;
        this.LastAct = ActNone;
        this.LastCell = -1;
        this.WindLogged = false;
        return this;
    }

    public float DaylightShare
    {
        get { return IsyConfig.Clamp(this.Daylight / this.Capacity, 0f, 1f); }
    }

    public bool LowDaylight
    {
        get { return this.Daylight <= this.Capacity * 0.25f; }
    }

    public int StepsDone
    {
        get
        {
            int total = 0;
            for (int i = 0; i < this.Layout.Steps.Length; i++)
            {
                if (this.Layout.Steps[i].Complete)
                {
                    total = total + 1;
                }
            }

            return total;
        }
    }

    public IsyCell SelectedCell
    {
        get { return this.Layout.Cell(this.Selected); }
    }

    public bool CanDrillNow
    {
        get
        {
            IsyCell cell = this.SelectedCell;
            return this.State == StatePlaying && cell != null && cell.CanDrill;
        }
    }

    public bool CanMarkNow
    {
        get
        {
            IsyCell cell = this.SelectedCell;
            return this.State == StatePlaying && cell != null && cell.CanMark;
        }
    }

    public bool CanLogWind
    {
        get { return this.State == StatePlaying && !this.WindLogged; }
    }

    /// <summary>Advance the daylight clock. Nothing else in the session moves on its own:
    /// the field holds its state between taps, so the board a review frame catches is the
    /// board the player left.</summary>
    public void Tick(float seconds)
    {
        if (this.State != StatePlaying || seconds <= 0f)
        {
            return;
        }

        this.Elapsed = this.Elapsed + seconds;
        this.Drain(seconds * IsyConfig.DaylightDrain);
    }

    private void Drain(float amount)
    {
        this.Daylight = this.Daylight - amount;
        if (this.Daylight > 0f)
        {
            return;
        }

        this.Daylight = 0f;
        this.State = StateLost;
        this.Ending = EndDark;
    }

    private void Refill()
    {
        this.Daylight = IsyConfig.Clamp(this.Daylight + IsyConfig.StepRefill, 0f, this.Capacity);
    }

    /// <summary>
    /// Tap a cell. An untested one is probed - which costs daylight and is the real decision
    /// of the game - and a tested one is simply taken under the bar, which costs nothing. The
    /// return value is one of the Act constants, so the caller can confirm the action
    /// visibly even when it was refused.
    /// </summary>
    public int TapCell(int index)
    {
        this.JustFinished = -1;
        this.LastCell = index;
        if (this.State != StatePlaying)
        {
            this.LastAct = ActBlocked;
            return this.LastAct;
        }

        IsyCell cell = this.Layout.Cell(index);
        if (cell == null)
        {
            this.LastAct = ActBlocked;
            return this.LastAct;
        }

        this.Selected = index;
        if (!cell.CanProbe)
        {
            this.LastAct = ActSelect;
            return this.LastAct;
        }

        this.LastAct = this.RunProbe(cell);
        return this.LastAct;
    }

    private int RunProbe(IsyCell cell)
    {
        cell.Probe();
        this.Probes = this.Probes + 1;
        this.Drain(IsyConfig.ProbeCost);
        if (cell.IsRidge)
        {
            cell.Spend();
            this.RidgeHits = this.RidgeHits + 1;
            this.Drain(IsyConfig.RidgeCost);
            return ActRidge;
        }

        if (cell.State == IsyCell.Solid)
        {
            this.NoteReading(cell.Reading);
            this.Credit(IsyStep.LogSolid);
        }

        if (cell.State == IsyCell.Slush)
        {
            this.Credit(IsyStep.ReadSlush);
        }

        if (cell.State == IsyCell.Deep)
        {
            this.NoteReading(cell.Reading);
        }

        return ActProbe;
    }

    /// <summary>Drill the selected cell. Only a tested deep hole takes an auger, which is
    /// why the key is dark until one is under the bar.</summary>
    public int TapDrill()
    {
        this.JustFinished = -1;
        if (!this.CanDrillNow)
        {
            this.LastAct = ActBlocked;
            return this.LastAct;
        }

        IsyCell cell = this.SelectedCell;
        cell.Drill();
        this.LastCell = cell.Index;
        this.Drills = this.Drills + 1;
        this.Drain(IsyConfig.DrillCost);
        this.Credit(IsyStep.DrillDeep);
        this.LastAct = ActDrill;
        return this.LastAct;
    }

    /// <summary>Mark the selected cell. A thin cell marked counts toward the thin-ice step,
    /// and any marked cell on the rim counts toward the exit line - one marker can serve
    /// both, which is a reward for reading the board rather than an accident.</summary>
    public int TapMark()
    {
        this.JustFinished = -1;
        if (!this.CanMarkNow)
        {
            this.LastAct = ActBlocked;
            return this.LastAct;
        }

        IsyCell cell = this.SelectedCell;
        cell.Mark();
        this.LastCell = cell.Index;
        this.Markers = this.Markers + 1;
        this.Drain(IsyConfig.MarkCost);
        if (cell.State == IsyCell.Thin)
        {
            this.Credit(IsyStep.MarkThin);
        }

        if (IsyConfig.IsEdge(cell.Index))
        {
            this.Credit(IsyStep.ExitLine);
        }

        this.LastAct = ActMark;
        return this.LastAct;
    }

    /// <summary>The wind read-out. It needs no cell and costs no daylight, so there is never
    /// a state in which the session offers the player nothing to do.</summary>
    public int TapWind()
    {
        this.JustFinished = -1;
        this.LastCell = -1;
        if (!this.CanLogWind)
        {
            this.LastAct = ActBlocked;
            return this.LastAct;
        }

        this.WindLogged = true;
        this.Credit(IsyStep.RecordWind);
        this.LastAct = ActWind;
        return this.LastAct;
    }

    /// <summary>Walk off the ice deliberately, from the pause card. It is a real outcome
    /// with its own words on the result card rather than a silent return to the hub.</summary>
    public void WalkOut()
    {
        if (this.State != StatePlaying)
        {
            return;
        }

        this.State = StateLost;
        this.Ending = EndWalkedOut;
    }

    private void NoteReading(int reading)
    {
        if (reading > this.BestReading)
        {
            this.BestReading = reading;
        }
    }

    /// <summary>Credit one unit toward a step. Only the tap that FINISHES a step pays the
    /// refill and flips the chip, so a refill can never be banked twice.</summary>
    private void Credit(int kind)
    {
        for (int i = 0; i < this.Layout.Steps.Length; i++)
        {
            IsyStep step = this.Layout.Steps[i];
            if (step.Kind != kind)
            {
                continue;
            }

            if (!step.Credit())
            {
                return;
            }

            this.JustFinished = i;
            this.Refill();
            this.CheckFinished();
            return;
        }
    }

    private void CheckFinished()
    {
        if (this.StepsDone < this.Layout.Steps.Length)
        {
            return;
        }

        this.State = StateWon;
        this.Ending = EndSigned;
    }

    public int Payout
    {
        get { return this.State == StateWon ? IsyConfig.CreditsPerExpedition : IsyConfig.CreditsPerAttempt; }
    }

    /// <summary>The line under the bar: what is under the spud bar right now, and what can
    /// be done to it. It is the read-out that makes the three keys' states legible.</summary>
    public string SelectionLine()
    {
        IsyCell cell = this.SelectedCell;
        if (cell == null)
        {
            return "NO CELL SELECTED";
        }

        string where = "C" + (IsyConfig.ColOf(cell.Index) + 1).ToString() + " R" + (IsyConfig.RowOf(cell.Index) + 1).ToString();
        if (cell.IsRidge)
        {
            return where + " - RIDGE, LOCKED OUT";
        }

        if (cell.Drilled)
        {
            return where + " - HOLE OPEN";
        }

        return where + " - " + cell.StateWord() + " " + cell.Reading.ToString() + " CM";
    }

    /// <summary>The first cell the idle backstop would test. It never picks a ridge: a
    /// backstop that hurt the player would be worse than none.</summary>
    public int NextIdleCell()
    {
        for (int i = 0; i < IsyConfig.CellCount; i++)
        {
            IsyCell cell = this.Layout.Cell(i);
            if (cell != null && cell.CanProbe && !cell.IsRidge)
            {
                return i;
            }
        }

        return -1;
    }
}
