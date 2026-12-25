/// <summary>
/// Every number and every sentence the app is built from.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and exactly 1080 x 2400 on the capture phone. A canvas unit is
/// therefore a screenshot pixel, and the review scenario's taps are SOLVED out of the
/// figures below rather than estimated from a picture: tapFracY is y / 2400 exactly, and
/// tapFracX is 0.5 + (x - 540) / 1200, the midpoint of the two plausible canvas widths.
///
/// The field geometry lives here too, because the board layout and the capture scenario
/// have to agree exactly - two copies of a cell pitch is how a tap starts landing in the
/// gap between cells.
///
/// Nothing in this file names an engine type, and that is deliberate: this file plus the
/// cell, layout, step, generator, run, safety and daily models form a rules layer a plain
/// compiler can replay outside Unity. That is what turns "every generated field can be
/// worked" into a fact about the code that ships rather than about a second copy written
/// for a test.
/// </summary>
public static class IsyConfig
{
    // -- arithmetic, written out so the rules layer stays engine-free ------------------

    public static float Clamp(float value, float low, float high)
    {
        if (value < low)
        {
            return low;
        }

        if (value > high)
        {
            return high;
        }

        return value;
    }

    public static int ClampInt(int value, int low, int high)
    {
        if (value < low)
        {
            return low;
        }

        if (value > high)
        {
            return high;
        }

        return value;
    }

    public static int RoundToInt(float value)
    {
        return value < 0f ? (int)(value - 0.5f) : (int)(value + 0.5f);
    }

    // -- canvas -----------------------------------------------------------------------

    public static float CanvasWidth { get; } = 1080f;

    public static float CanvasHeight { get; } = 2400f;

    public static float CanvasHalf { get; } = 540f;

    /// <summary>Content stays off the outer band so a 21:9 phone cannot clip it.</summary>
    public static float SideGuard { get; } = 40f;

    public static float ContentWidth
    {
        get { return CanvasWidth - SideGuard * 2f; }
    }

    /// <summary>The smallest any control is allowed to be. 132 canvas units is about 48 dp
    /// on a 1080-wide presentation.</summary>
    public static float TouchFloor { get; } = 132f;

    /// <summary>A backdrop picture narrower than this was never drawn as one, so stretching
    /// it over 2400 units would be a blurry semi-transparent smear.</summary>
    public static int BackdropFloorPx { get; } = 400;

    // -- type -------------------------------------------------------------------------

    /// <summary>The size that actually ships on a long line: autosize shrinks a line that
    /// does not fit down to exactly this, so it sits above the 24 unit readability floor
    /// rather than at it.</summary>
    public static float FontMin { get; } = 30f;

    public static float HeroSize { get; } = 86f;

    public static float TitleSize { get; } = 52f;

    public static float CtaSize { get; } = 50f;

    public static float ValueSize { get; } = 54f;

    public static float BodySize { get; } = 34f;

    public static float CaptionSize { get; } = 30f;

    public static float MicroSize { get; } = 30f;

    /// <summary>The only line break in the app. Word wrapping is off everywhere, so every
    /// break is placed by hand with this.</summary>
    public static string Br { get; } = "\n";

    // -- motion -----------------------------------------------------------------------

    public static float FadeSeconds { get; } = 0.28f;

    public static float RiseUnits { get; } = 24f;

    public static float PunchSeconds { get; } = 0.22f;

    public static float RevealSeconds { get; } = 0.25f;

    public static float DrillSeconds { get; } = 0.35f;

    public static float ShakeSeconds { get; } = 0.26f;

    public static float BannerSeconds { get; } = 1.6f;

    /// <summary>The splash backstop. It is the worst case, never a wait: the template
    /// reporting start-up finished ends the card on that same frame.</summary>
    public static float SplashBackstop { get; } = 120f;

    // -- shared screen furniture -------------------------------------------------------

    public static float HeaderY { get; } = 210f;

    public static float HeaderKeySize { get; } = 148f;

    public static float BackKeyX { get; } = 112f;

    public static float PauseKeyX { get; } = 968f;

    public static float FooterY { get; } = 2200f;

    // -- the hub -----------------------------------------------------------------------

    public static float HubMarkX { get; } = 110f;

    public static float HubMarkSize { get; } = 140f;

    public static float HubCreditsX { get; } = 860f;

    public static float HubCreditsWidth { get; } = 360f;

    public static float HubCreditsHeight { get; } = 112f;

    public static float HubCtaX { get; } = 310f;

    public static float HubCtaY { get; } = 520f;

    public static float HubCtaWidth { get; } = 540f;

    public static float HubCtaHeight { get; } = 400f;

    public static float HubSideX { get; } = 830f;

    public static float HubSideWidth { get; } = 420f;

    public static float HubSideHeight { get; } = 190f;

    public static float HubProgressY { get; } = 415f;

    public static float HubCollectionY { get; } = 625f;

    public static float HubLedgerY { get; } = 835f;

    public static float HubWideWidth { get; } = 1000f;

    public static float HubTrioY { get; } = 1045f;

    public static float HubTrioWidth { get; } = 320f;

    /// <summary>Centre x of the three small routes on the hub, left to right.</summary>
    public static float HubTrioX(int index)
    {
        if (index <= 0)
        {
            return 200f;
        }

        if (index == 1)
        {
            return 540f;
        }

        return 880f;
    }

    public static float HubWatchY { get; } = 1300f;

    public static float HubWatchHeight { get; } = 280f;

    public static float HubEntryY { get; } = 1620f;

    public static float HubEntryHeight { get; } = 320f;

    public static float HubPinY { get; } = 1960f;

    public static float HubPinHeight { get; } = 320f;

    // -- the expedition field ----------------------------------------------------------

    public static int Cols { get; } = 5;

    public static int Rows { get; } = 6;

    public static int CellCount
    {
        get { return Cols * Rows; }
    }

    public static float BoardLeft { get; } = 65f;

    public static float BoardTop { get; } = 660f;

    public static float Pitch { get; } = 190f;

    public static float Tile { get; } = 178f;

    public static float BoardWidth
    {
        get { return Pitch * Cols; }
    }

    public static float BoardHeight
    {
        get { return Pitch * Rows; }
    }

    public static float BoardBottom
    {
        get { return BoardTop + BoardHeight; }
    }

    public static float BoardCentreY
    {
        get { return BoardTop + BoardHeight * 0.5f; }
    }

    /// <summary>Centre x of a column, measured from the left edge of the design column.</summary>
    public static float CellX(int col)
    {
        return BoardLeft + Pitch * (col + 0.5f);
    }

    /// <summary>Centre y of a row, measured DOWN from the top of the canvas. Row 0 is the
    /// near shore and row 5 the far one.</summary>
    public static float CellY(int row)
    {
        return BoardTop + Pitch * (row + 0.5f);
    }

    public static int CellIndex(int col, int row)
    {
        return row * Cols + col;
    }

    public static int ColOf(int index)
    {
        return index % Cols;
    }

    public static int RowOf(int index)
    {
        return index / Cols;
    }

    public static bool IsEdge(int index)
    {
        int col = ColOf(index);
        int row = RowOf(index);
        return col == 0 || col == Cols - 1 || row == 0 || row == Rows - 1;
    }

    // -- the expedition HUD ------------------------------------------------------------

    public static float MeterY { get; } = 360f;

    public static float MeterHeight { get; } = 72f;

    public static float ChipRowY { get; } = 500f;

    public static float ChipWidth { get; } = 152f;

    public static float ChipHeight { get; } = 156f;

    public static float ChipPitch { get; } = 164f;

    public static float ChipFirstX { get; } = 130f;

    public static float ChipX(int index)
    {
        return ChipFirstX + ChipPitch * index;
    }

    public static float HintY { get; } = 614f;

    public static float BarY { get; } = 1970f;

    public static float BarHeight { get; } = 250f;

    public static float ToolRowY { get; } = 1920f;

    public static float ToolWidth { get; } = 300f;

    /// <summary>The three bar keys stand clear of the 132 unit touch floor.</summary>
    public static float ToolHeight { get; } = 140f;

    /// <summary>Centre x of the three action keys, left to right.</summary>
    public static float ToolX(int index)
    {
        if (index <= 0)
        {
            return 200f;
        }

        if (index == 1)
        {
            return 540f;
        }

        return 880f;
    }

    /// <summary>The line under the keys that says what is under the spud bar, which is what
    /// makes their enabled states legible.</summary>
    public static float SelectionY { get; } = 2045f;

    public static float StatusY { get; } = 2140f;

    // -- run balance (C.5: a baseline run outlasts the capture window) ------------------

    /// <summary>Daylight at the start of a session, in units. It drains one unit a second,
    /// so an expedition where the player never taps anything lasts 180 seconds - three
    /// times the 60 second floor, and far beyond the last review frame near second 30.</summary>
    public static float DaylightStart { get; } = 180f;

    public static float DaylightDrain { get; } = 1f;

    public static float ProbeCost { get; } = 2f;

    public static float DrillCost { get; } = 6f;

    public static float MarkCost { get; } = 2f;

    public static float RidgeCost { get; } = 25f;

    /// <summary>What clearing one checklist step pays back. Six steps return 120 units, so
    /// the goal is reachable inside a real session: the meter is refillable by player
    /// action, which is the other half of the C.5 contract.</summary>
    public static float StepRefill { get; } = 20f;

    /// <summary>The wall-clock a reference line of play is charged for one deliberate tap.
    /// The headless sweep uses it to prove a generated field can really be worked inside
    /// the daylight budget rather than only on paper.</summary>
    public static float ActionSeconds { get; } = 1.4f;

    public static int StepCount { get; } = 6;

    public static int SolidTarget { get; } = 3;

    public static int ThinTarget { get; } = 2;

    public static int SlushTarget { get; } = 2;

    public static int DeepTarget { get; } = 1;

    public static int MarkerTarget { get; } = 2;

    public static int SolidCount { get; } = 12;

    public static int ThinCount { get; } = 7;

    public static int SlushCount { get; } = 5;

    public static int RidgeCount { get; } = 3;

    public static int DeepCount { get; } = 3;

    public static int GenerateTries { get; } = 20;

    /// <summary>
    /// The idle backstop. A review capture is a blind tap script: a `waitLoader` step is a
    /// sleep plus a settle poll, so the first gameplay frame lands twelve to twenty seconds
    /// after the tap that opened the panel. A backstop that fired sooner would play the
    /// session itself and the scenario's own taps would land on a screen it had already
    /// moved on from, so the FIRST one is deliberately longer than that whole window.
    /// </summary>
    public static float IdleFirst { get; } = 27f;

    public static float IdleLater { get; } = 18f;

    // -- payouts ------------------------------------------------------------------------

    public static int CreditsPerEntry { get; } = 25;

    public static int CreditsPerExpedition { get; } = 120;

    public static int CreditsPerAttempt { get; } = 20;

    public static int CreditsPerDrill { get; } = 40;

    // -- the ledger ----------------------------------------------------------------------

    public static int ThicknessMaxCm { get; } = 40;

    public static int ThicknessStepCm { get; } = 1;

    public static int LengthMinCm { get; } = 8;

    public static int LengthMaxCm { get; } = 120;

    public static int LengthStepCm { get; } = 2;

    public static int HistoryLength { get; } = 12;

    public static int PinCount { get; } = 9;

    public static int RegionCount { get; } = 3;

    public static int SpeciesCount { get; } = 5;

    public static int GearCount { get; } = 9;

    public static int WeatherCount { get; } = 6;

    public static int DailyReadings { get; } = 3;

    // -- words ----------------------------------------------------------------------------
    // Every string the player can read lives here, so a sweep for the store name has ONE
    // place to look. The store name never appears: not as a whole, and not one word of it.

    public static string Loading { get; } = "LOADING ICE DATA";

    public static string On { get; } = "ON";

    public static string Off { get; } = "OFF";

    public static string Play { get; } = "START EXPEDITION";

    public static string Again { get; } = "LOG AGAIN";

    public static string MenuWord { get; } = "MENU";

    public static string Credits { get; } = "CREDITS";

    public static string Disclaimer { get; } = "ICE CREDITS ARE A TALLY, NOT MONEY. NO PURCHASES, NO WAGERS, NO ADVERTS.";

    public static string OfflineNote { get; } = "ALL DATA IS STORED ON THIS DEVICE - NO ACCOUNT, NO NETWORK.";

    public static string HintLine { get; } = "TAP A CELL TO TEST THE ICE - DRILL WHERE IT READS DEEP";

    public static string DialHint { get; } = "DRAG THE DIAL TO SET ICE THICKNESS";

    public static string EmptyEntries { get; } = "NO ENTRIES YET - OPEN THE LEDGER TO FILE THE FIRST ONE";

    public static string EmptyPins { get; } = "NO PINS UNLOCKED - RUN AN EXPEDITION";

    public static string EmptyLogged { get; } = "NOTHING LOGGED YET - RECORD A CATCH TO REVEAL A CARD";

    public static string EmptyHistory { get; } = "NO READINGS YET - FILE A LEDGER ENTRY";

    public static string EmptyRegions { get; } = "NO REGION OPEN - UNLOCK A PIN FIRST";

    public static string LockedHint { get; } = "UNLOCK IN COLLECTION";

    // -- labels by index -------------------------------------------------------------------

    public static string Weather(int index)
    {
        if (index == 1)
        {
            return "OVERCAST";
        }

        if (index == 2)
        {
            return "SNOW";
        }

        if (index == 3)
        {
            return "WIND";
        }

        if (index == 4)
        {
            return "WHITEOUT";
        }

        if (index == 5)
        {
            return "THAW";
        }

        return "CLEAR";
    }

    public static string Region(int index)
    {
        if (index == 1)
        {
            return "NARROWS";
        }

        if (index == 2)
        {
            return "DEEPWATER";
        }

        return "SHOAL";
    }

    /// <summary>The nine worked pins, three to a region.</summary>
    public static string Pin(int index)
    {
        int at = ClampInt(index, 0, PinCount - 1);
        if (at == 0)
        {
            return "REED BAR";
        }

        if (at == 1)
        {
            return "GRAVEL SHELF";
        }

        if (at == 2)
        {
            return "SUNKEN FENCE";
        }

        if (at == 3)
        {
            return "STONE GATE";
        }

        if (at == 4)
        {
            return "OLD FERRY RUN";
        }

        if (at == 5)
        {
            return "CURRENT SEAM";
        }

        if (at == 6)
        {
            return "COLD TROUGH";
        }

        if (at == 7)
        {
            return "BLACK SHELF";
        }

        return "LANTERN DEEP";
    }

    public static int RegionOfPin(int pin)
    {
        return ClampInt(pin, 0, PinCount - 1) / 3;
    }
}
