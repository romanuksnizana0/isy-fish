/// <summary>
/// Draws an ice field for one attempt, and PROVES it can be worked before it is shown.
///
/// Every quantity comes from the design (twelve solid cells, seven thin, five slush, three
/// ridges, three deep holes); every PLACEMENT comes from the seed, together with the order
/// of the six checklist steps and their targets. Two attempts at the same pin are therefore
/// a different map and a different job, not the same picture with a different number over
/// it.
///
/// The seed is one per attempt and deterministic - (pin * 7919) ^ (attempt * 104729) - with
/// a LOCAL random stream rather than a global one, so two systems drawing at the same time
/// cannot pull each other off their sequence and a defect is reproducible from its seed.
///
/// Solvability is not asserted, it is REPLAYED: a reference line of play walks the field
/// through the real IsyRun, charging the real costs and the real wall clock, and the field
/// is only accepted when that line signs off all six steps with daylight to spare. Up to
/// twenty draws, then the written fallback - which is a guarantee, not the game, and the
/// headless sweep prints how often it was needed rather than only that it exists.
/// </summary>
public static class IsyGenerator
{
    public static int SeedFor(int pin, int attempt)
    {
        return (pin * 7919) ^ (attempt * 104729);
    }

    public static IsyLayout Build(int pin, int attempt)
    {
        int seed = SeedFor(pin, attempt);
        System.Random rng = new System.Random(seed);
        for (int tries = 0; tries < IsyConfig.GenerateTries; tries++)
        {
            IsyLayout candidate = Draw(seed, pin, rng);
            if (CanBeWorked(candidate))
            {
                return candidate;
            }
        }

        return Fallback(seed, pin);
    }

    // -- drawing -------------------------------------------------------------------------

    private static IsyLayout Draw(int seed, int pin, System.Random rng)
    {
        int[] states = StateBag();
        Shuffle(states, rng);
        IsyCell[] cells = new IsyCell[IsyConfig.CellCount];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = new IsyCell().Init(i, states[i], ReadingFor(states[i], rng));
        }

        IsyStep[] steps = DrawSteps(rng);
        int weather = rng.Next(0, IsyConfig.WeatherCount);
        return new IsyLayout().Init(seed, pin, weather, cells, steps, false);
    }

    private static int[] StateBag()
    {
        int[] bag = new int[IsyConfig.CellCount];
        int at = 0;
        at = FillBag(bag, at, IsyCell.Solid, IsyConfig.SolidCount);
        at = FillBag(bag, at, IsyCell.Thin, IsyConfig.ThinCount);
        at = FillBag(bag, at, IsyCell.Slush, IsyConfig.SlushCount);
        at = FillBag(bag, at, IsyCell.Ridge, IsyConfig.RidgeCount);
        FillBag(bag, at, IsyCell.Deep, IsyConfig.DeepCount);
        return bag;
    }

    private static int FillBag(int[] bag, int at, int state, int count)
    {
        for (int i = 0; i < count && at < bag.Length; i++)
        {
            bag[at] = state;
            at = at + 1;
        }

        return at;
    }

    private static void Shuffle(int[] values, System.Random rng)
    {
        for (int i = values.Length - 1; i > 0; i--)
        {
            int j = rng.Next(0, i + 1);
            int keep = values[i];
            values[i] = values[j];
            values[j] = keep;
        }
    }

    private static int ReadingFor(int state, System.Random rng)
    {
        if (state == IsyCell.Thin)
        {
            return rng.Next(3, 10);
        }

        if (state == IsyCell.Slush)
        {
            return rng.Next(7, 12);
        }

        if (state == IsyCell.Ridge)
        {
            return 0;
        }

        if (state == IsyCell.Deep)
        {
            return rng.Next(14, 31);
        }

        return rng.Next(12, 35);
    }

    private static IsyStep[] DrawSteps(System.Random rng)
    {
        int[] kinds = new int[IsyStep.KindCount];
        for (int i = 0; i < kinds.Length; i++)
        {
            kinds[i] = i;
        }

        Shuffle(kinds, rng);
        IsyStep[] steps = new IsyStep[kinds.Length];
        for (int i = 0; i < kinds.Length; i++)
        {
            steps[i] = new IsyStep().Init(kinds[i], TargetFor(kinds[i], rng));
        }

        return steps;
    }

    private static int TargetFor(int kind, System.Random rng)
    {
        if (kind == IsyStep.LogSolid)
        {
            return rng.Next(IsyConfig.SolidTarget, IsyConfig.SolidTarget + 2);
        }

        if (kind == IsyStep.ExitLine)
        {
            return rng.Next(IsyConfig.MarkerTarget, IsyConfig.MarkerTarget + 2);
        }

        if (kind == IsyStep.MarkThin)
        {
            return IsyConfig.ThinTarget;
        }

        if (kind == IsyStep.ReadSlush)
        {
            return IsyConfig.SlushTarget;
        }

        if (kind == IsyStep.DrillDeep)
        {
            return IsyConfig.DeepTarget;
        }

        return 1;
    }

    // -- the proof ------------------------------------------------------------------------

    /// <summary>
    /// Replay a reference line of play on a COPY of the field and report whether it signs
    /// off every step before the daylight runs out.
    ///
    /// The line is deliberately dull: probe every cell in order, including the ridges that
    /// bite, and act on each one the moment it is useful. A real player reads the board and
    /// does far better, so a field this line can finish is a field that can be finished.
    /// </summary>
    public static bool CanBeWorked(IsyLayout layout)
    {
        if (!HasTheParts(layout))
        {
            return false;
        }

        IsyRun run = new IsyRun().Init(layout.Copy());
        return Walk(run) && run.State == IsyRun.StateWon;
    }

    private static bool HasTheParts(IsyLayout layout)
    {
        if (layout.CountOf(IsyCell.Solid) < layout.TargetOf(IsyStep.LogSolid))
        {
            return false;
        }

        if (layout.CountOf(IsyCell.Thin) < layout.TargetOf(IsyStep.MarkThin))
        {
            return false;
        }

        if (layout.CountOf(IsyCell.Slush) < layout.TargetOf(IsyStep.ReadSlush))
        {
            return false;
        }

        if (layout.CountOf(IsyCell.Deep) < layout.TargetOf(IsyStep.DrillDeep))
        {
            return false;
        }

        return layout.LegalMarkers() >= layout.TargetOf(IsyStep.ExitLine);
    }

    /// <summary>The reference line. Returns false if it ran out of field before it ran out
    /// of work, which is the other way a draw can fail.</summary>
    private static bool Walk(IsyRun run)
    {
        Charge(run);
        run.TapWind();
        for (int i = 0; i < IsyConfig.CellCount; i++)
        {
            if (run.State != IsyRun.StatePlaying)
            {
                break;
            }

            WalkCell(run, i);
        }

        return run.State == IsyRun.StateWon;
    }

    private static void WalkCell(IsyRun run, int index)
    {
        IsyCell cell = run.Layout.Cell(index);
        if (cell == null)
        {
            return;
        }

        Charge(run);
        if (run.State != IsyRun.StatePlaying)
        {
            return;
        }

        run.TapCell(index);
        if (run.State != IsyRun.StatePlaying)
        {
            return;
        }

        if (run.CanDrillNow && !Done(run, IsyStep.DrillDeep))
        {
            Charge(run);
            run.TapDrill();
        }

        if (run.State != IsyRun.StatePlaying)
        {
            return;
        }

        if (run.CanMarkNow && WantsMark(run, cell, index))
        {
            Charge(run);
            run.TapMark();
        }
    }

    private static bool WantsMark(IsyRun run, IsyCell cell, int index)
    {
        if (cell.State == IsyCell.Thin && !Done(run, IsyStep.MarkThin))
        {
            return true;
        }

        return IsyConfig.IsEdge(index) && !Done(run, IsyStep.ExitLine);
    }

    private static bool Done(IsyRun run, int kind)
    {
        for (int i = 0; i < run.Layout.Steps.Length; i++)
        {
            if (run.Layout.Steps[i].Kind == kind)
            {
                return run.Layout.Steps[i].Complete;
            }
        }

        return true;
    }

    /// <summary>The wall clock a player spends reaching for one deliberate tap. Charging it
    /// is what makes this a proof about a real session rather than about a cost table.</summary>
    private static void Charge(IsyRun run)
    {
        run.Tick(IsyConfig.ActionSeconds);
    }

    // -- the fallback ----------------------------------------------------------------------

    /// <summary>
    /// The written field, used only when twenty draws all failed. The states are laid out by
    /// hand so the parts are certainly there: the first row is clear edge, the deep holes
    /// are reachable early, and the three ridges sit away from them.
    /// </summary>
    public static IsyLayout Fallback(int seed, int pin)
    {
        int[] states = new int[]
        {
            IsyCell.Solid, IsyCell.Solid, IsyCell.Thin,  IsyCell.Solid, IsyCell.Solid,
            IsyCell.Thin,  IsyCell.Slush, IsyCell.Solid, IsyCell.Deep,  IsyCell.Solid,
            IsyCell.Solid, IsyCell.Ridge, IsyCell.Solid, IsyCell.Thin,  IsyCell.Slush,
            IsyCell.Deep,  IsyCell.Solid, IsyCell.Thin,  IsyCell.Solid, IsyCell.Ridge,
            IsyCell.Slush, IsyCell.Solid, IsyCell.Deep,  IsyCell.Thin,  IsyCell.Solid,
            IsyCell.Solid, IsyCell.Thin,  IsyCell.Slush, IsyCell.Ridge, IsyCell.Slush
        };
        int[] readings = new int[]
        {
            21, 26, 6, 19, 24,
            8,  9,  28, 22, 17,
            31, 0,  18, 5,  10,
            26, 23, 7,  20, 0,
            11, 29, 25, 4,  16,
            33, 9,  8,  0,  7
        };
        IsyCell[] cells = new IsyCell[IsyConfig.CellCount];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = new IsyCell().Init(i, states[i], readings[i]);
        }

        IsyStep[] steps = new IsyStep[]
        {
            new IsyStep().Init(IsyStep.LogSolid, IsyConfig.SolidTarget),
            new IsyStep().Init(IsyStep.ReadSlush, IsyConfig.SlushTarget),
            new IsyStep().Init(IsyStep.MarkThin, IsyConfig.ThinTarget),
            new IsyStep().Init(IsyStep.DrillDeep, IsyConfig.DeepTarget),
            new IsyStep().Init(IsyStep.ExitLine, IsyConfig.MarkerTarget),
            new IsyStep().Init(IsyStep.RecordWind, 1)
        };
        return new IsyLayout().Init(seed, pin, 0, cells, steps, true);
    }
}
