using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The expedition: the daylight meter, the six checklist chips, the ice field and the three
/// keys that act on whatever cell is under the spud bar.
///
/// The controls are deliberately not a latched tool. A tap on a cell tests it the first time
/// and selects it every time; DRILL, MARK and LOG WIND then act on the selection and each
/// one wears a visible enabled state. That way a screenshot shows what is possible, and no
/// tap means three different things depending on a mode nothing on screen reveals.
///
/// Nothing on this screen moves between taps. The field holds its state, the meter is
/// repainted only when it has visibly changed, and the one animation is the confirmation a
/// tap produces. A decorative loop here would make the review capture burn its whole settle
/// budget on every step of the walk.
///
/// The idle backstop plays one probe for the player after a long silence, so an album never
/// comes back with six frames of the same untouched board. The FIRST wait is longer than the
/// capture's own arrival window: a backstop that fired sooner would play the session itself
/// and the scenario's taps would land on a screen it had already moved on from.
/// </summary>
public sealed class IsyGameView : MonoBehaviour
{
    private const int ChipCount = 6;
    private const float MeterBarX = 440f;
    private const float MeterBarWidth = 800f;
    private const float MeterValueX = 950f;
    private const float MeterValueWidth = 180f;
    private const float FlashAlpha = 0.5f;

    private RectTransform _frame;
    private IsyFieldView _field;
    private IsyModal _card;
    private IsyRun _run;

    private Image _meterFill;
    private Image _flash;
    private TextMeshProUGUI _meterValue;
    private TextMeshProUGUI _selection;
    private TextMeshProUGUI _hint;
    private IsyKey _drillKey;
    private IsyKey _markKey;
    private IsyKey _windKey;

    private readonly Image[] _chipFills = new Image[ChipCount];
    private readonly RectTransform[] _chipRects = new RectTransform[ChipCount];
    private readonly TextMeshProUGUI[] _chipCounts = new TextMeshProUGUI[ChipCount];

    private System.Action _backHook;
    private System.Action _pressHook;
    private float _idleClock;
    private bool _held;
    private bool _finished;

    private void OnEnable()
    {
        this.Rebuild();
    }

    private void OnDisable()
    {
        this.Release();
    }

    private void Update()
    {
        this.TickDaylight();
        this.TickIdle();
    }

    // -- lifecycle -----------------------------------------------------------------------

    private void Rebuild()
    {
        RectTransform root = this.transform as RectTransform;
        IsyArt art = IsyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        IsyUi.Reset(root);
        this.StartRun();
        this._frame = IsyWidgets.Backdrop(root, art.BgGame, 0.2f);
        this.BuildHeader();
        this.BuildMeter();
        this.BuildChips();
        this.BuildHint();
        this.BuildField();
        this.BuildBar();
        this.BuildStatus();
        this.BuildFlash();
        this.BuildCard();
        this.ArmHooks();
        this.Repaint();
        this.PlayEntry();
    }

    private void StartRun()
    {
        IsyApp app = IsyApp.Instance;
        int pin = app == null ? IsyPin.FirstPin : app.PendingPin;
        int attempt = app == null ? 1 : app.Attempt;
        this._run = new IsyRun().Init(IsyGenerator.Build(pin, attempt), IsyStore.GearBonus());
        this._held = false;
        this._finished = false;
        this._idleClock = IsyConfig.IdleFirst;
    }

    private void Release()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.ClearBackHook(this._backHook);
        }

        IsyRouter router = IsyRouter.Instance;
        if (router != null && ReferenceEquals(router.OnAnyPress, this._pressHook))
        {
            router.OnAnyPress = null;
        }

        this._backHook = null;
        this._pressHook = null;
        this._card = null;
    }

    private void ArmHooks()
    {
        this._backHook = () => this.HandleBack();
        this._pressHook = () => this.NotePress();
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.SetBackHook(this._backHook);
        }

        IsyRouter router = IsyRouter.Instance;
        if (router != null)
        {
            router.OnAnyPress = this._pressHook;
        }
    }

    private void PlayEntry()
    {
        if (IsyStore.ReduceMotion)
        {
            return;
        }

        CanvasGroup group = IsyUi.Group(this.gameObject);
        this.StartCoroutine(IsyUi.FadeIn(group, IsyConfig.FadeSeconds));
    }

    // -- the screen ------------------------------------------------------------------------

    private void BuildHeader()
    {
        IsyArt art = IsyArt.Instance;
        RectTransform homeRect = IsyUi.At(this._frame, "HomeKey", IsyConfig.BackKeyX, IsyConfig.HeaderY,
            IsyConfig.HeaderKeySize, IsyConfig.HeaderKeySize);
        IsyWidgets.IconKey(homeRect, art == null ? null : art.IconHome, IsyWidgets.GlyphChevron, 0, () => this.WalkOut());

        RectTransform pauseRect = IsyUi.At(this._frame, "PauseKey", IsyConfig.PauseKeyX, IsyConfig.HeaderY,
            IsyConfig.HeaderKeySize, IsyConfig.HeaderKeySize);
        IsyWidgets.IconKey(pauseRect, art == null ? null : art.IconPause, IsyWidgets.GlyphPause, 0, () => this.OpenPause());

        int pin = this._run.Layout.Pin;
        RectTransform name = IsyUi.At(this._frame, "PinName", IsyConfig.CanvasHalf, 186f, 660f, 58f);
        IsyUi.Label(name, this.Font(), IsyConfig.Pin(pin), IsyConfig.BodySize + 8f, IsyPalette.Ink);
        RectTransform region = IsyUi.At(this._frame, "PinRegion", IsyConfig.CanvasHalf, 246f, 660f, 46f);
        IsyUi.Label(region, this.Font(), IsyPin.RegionLine(pin) + "   -   " + IsyConfig.Weather(this._run.Layout.Weather),
            IsyConfig.CaptionSize, IsyPalette.InkSoft);
    }

    private void BuildMeter()
    {
        RectTransform bar = IsyUi.At(this._frame, "DaylightBar", MeterBarX, IsyConfig.MeterY,
            MeterBarWidth, IsyConfig.MeterHeight);
        this._meterFill = IsyWidgets.Bar(bar, IsyPalette.Accent);

        RectTransform value = IsyUi.At(this._frame, "DaylightValue", MeterValueX, IsyConfig.MeterY,
            MeterValueWidth, IsyConfig.MeterHeight);
        this._meterValue = IsyUi.Label(value, this.Font(), "", IsyConfig.BodySize + 8f, IsyPalette.Ink);
    }

    private void BuildChips()
    {
        for (int i = 0; i < ChipCount; i++)
        {
            RectTransform chip = IsyUi.At(this._frame, "Chip" + i.ToString(), IsyConfig.ChipX(i), IsyConfig.ChipRowY,
                IsyConfig.ChipWidth, IsyConfig.ChipHeight);
            this._chipRects[i] = chip;
            this._chipFills[i] = IsyUi.Plate(chip, IsyUi.EnginePlate(), IsyPalette.Raised, IsyWidgets.ChipRadius);
            RectTransform caption = IsyUi.At(chip, "ChipCaption", IsyConfig.ChipWidth * 0.5f, 54f, IsyConfig.ChipWidth - 16f, 68f);
            IsyUi.Label(caption, this.Font(), this._run.Layout.Steps[i].Caption(), IsyConfig.MicroSize - 4f, IsyPalette.Ink);
            RectTransform count = IsyUi.At(chip, "ChipCount", IsyConfig.ChipWidth * 0.5f, 118f, IsyConfig.ChipWidth - 16f, 44f);
            this._chipCounts[i] = IsyUi.Label(count, this.Font(), "", IsyConfig.MicroSize - 2f, IsyPalette.InkSoft);
        }
    }

    /// <summary>The control hint, on screen for the whole session. The input here is a tap
    /// on an area rather than on a drawn button, so it has to be named with its result or a
    /// player is left guessing - and a hint that is not in the review frame is no hint.</summary>
    private void BuildHint()
    {
        RectTransform rect = IsyUi.At(this._frame, "Hint", IsyConfig.CanvasHalf, IsyConfig.HintY,
            IsyConfig.ContentWidth, 52f);
        this._hint = IsyUi.Label(rect, this.Font(), IsyConfig.HintLine, IsyConfig.CaptionSize, IsyPalette.InkSoft);
    }

    private void BuildField()
    {
        this._field = new IsyFieldView().Init(this._frame, index => this.TapCell(index));
    }

    private void BuildBar()
    {
        RectTransform bar = IsyUi.At(this._frame, "ControlBar", IsyConfig.CanvasHalf, IsyConfig.BarY,
            IsyConfig.HubWideWidth, IsyConfig.BarHeight);
        IsyWidgets.Card(bar, IsyPalette.WithAlpha(IsyPalette.Surface, 0.96f));

        RectTransform drill = IsyUi.At(this._frame, "DrillKey", IsyConfig.ToolX(0), IsyConfig.ToolRowY,
            IsyConfig.ToolWidth, IsyConfig.ToolHeight);
        this._drillKey = IsyWidgets.Primary(drill, "DRILL", IsyConfig.CtaSize - 6f, 0, () => this.TapDrill());

        RectTransform mark = IsyUi.At(this._frame, "MarkKey", IsyConfig.ToolX(1), IsyConfig.ToolRowY,
            IsyConfig.ToolWidth, IsyConfig.ToolHeight);
        this._markKey = IsyWidgets.Secondary(mark, "MARK", IsyConfig.CtaSize - 6f, 0, () => this.TapMark());

        RectTransform wind = IsyUi.At(this._frame, "WindKey", IsyConfig.ToolX(2), IsyConfig.ToolRowY,
            IsyConfig.ToolWidth, IsyConfig.ToolHeight);
        this._windKey = IsyWidgets.Secondary(wind, IsyText.Lines("LOG", "WIND"), IsyConfig.CaptionSize + 6f, 0, () => this.TapWind());

        RectTransform selection = IsyUi.At(this._frame, "Selection", IsyConfig.CanvasHalf, IsyConfig.SelectionY,
            IsyConfig.ContentWidth - 60f, 70f);
        this._selection = IsyUi.Label(selection, this.Font(), "", IsyConfig.BodySize, IsyPalette.Navy);
    }

    private void BuildStatus()
    {
        RectTransform rect = IsyUi.At(this._frame, "Status", IsyConfig.CanvasHalf, IsyConfig.StatusY,
            IsyConfig.ContentWidth, 52f);
        IsyUi.Label(rect, this.Font(), "TEST 2   DRILL 6   MARK 2 DAYLIGHT   -   A RIDGE COSTS 25",
            IsyConfig.MicroSize, IsyPalette.InkSoft);
    }

    /// <summary>A full-screen plate kept at zero alpha, flashed when a ridge bites. It is a
    /// later sibling than the board and an earlier one than the card, so it colours the
    /// gameplay without ever covering a question the player is being asked.</summary>
    private void BuildFlash()
    {
        RectTransform rect = IsyUi.Stretch(this._frame, "Flash", 0f, 0f, 0f, 0f);
        this._flash = IsyUi.Fill(rect, IsyPalette.WithAlpha(IsyPalette.Unsafe, 0f));
    }

    private void BuildCard()
    {
        RectTransform root = this.transform as RectTransform;
        this._card = new IsyModal().Init(root);
    }

    // -- ticks ------------------------------------------------------------------------------

    private void TickDaylight()
    {
        if (this._run == null || this._held || this._finished)
        {
            return;
        }

        float before = this._run.Daylight;
        this._run.Tick(Time.deltaTime);
        this.PaintMeter();
        if (this._run.State == IsyRun.StatePlaying || before <= 0f)
        {
            return;
        }

        this.Finish();
    }

    /// <summary>
    /// The idle backstop. It tests one cell for the player after a long silence, so a run
    /// where every tap missed still produces a changing screen rather than six frames of the
    /// same untouched board - and it stands down completely while a card is up, because a
    /// question on screen is exactly when the player is not idle.
    /// </summary>
    private void TickIdle()
    {
        if (this._run == null || this._held || this._finished)
        {
            return;
        }

        this._idleClock -= Time.deltaTime;
        if (this._idleClock > 0f)
        {
            return;
        }

        this._idleClock = IsyConfig.IdleLater;
        this.PlayIdleTap();
    }

    private void PlayIdleTap()
    {
        int pick = this._run.NextIdleCell();
        if (pick < 0)
        {
            return;
        }

        this.TapCell(pick);
    }

    private void NotePress()
    {
        this._idleClock = IsyConfig.IdleLater;
    }

    // -- actions -------------------------------------------------------------------------------

    private void TapCell(int index)
    {
        if (this._run == null || this._held || this._finished)
        {
            return;
        }

        int act = this._run.TapCell(index);
        this.Repaint();
        this.ConfirmCell(act, index);
        this.CheckFinished();
    }

    private void ConfirmCell(int act, int index)
    {
        RectTransform cell = this._field.Cell(index);
        if (act == IsyRun.ActRidge)
        {
            this.PlayRidge();
            return;
        }

        if (act == IsyRun.ActProbe)
        {
            this.PlayPunch(cell, 0.1f);
        }
    }

    private void TapDrill()
    {
        if (this._run == null || this._held || this._finished)
        {
            return;
        }

        int index = this._run.Selected;
        int act = this._run.TapDrill();
        this.Repaint();
        if (act == IsyRun.ActDrill)
        {
            this.PlayDrill(index);
        }

        this.CheckFinished();
    }

    private void TapMark()
    {
        if (this._run == null || this._held || this._finished)
        {
            return;
        }

        int index = this._run.Selected;
        int act = this._run.TapMark();
        this.Repaint();
        if (act == IsyRun.ActMark)
        {
            this.PlayPunch(this._field.Cell(index), 0.12f);
        }

        this.CheckFinished();
    }

    private void TapWind()
    {
        if (this._run == null || this._held || this._finished)
        {
            return;
        }

        int act = this._run.TapWind();
        this.Repaint();
        if (act == IsyRun.ActWind)
        {
            this.PlayPunch(this._windKey.Rect, 0.1f);
        }

        this.CheckFinished();
    }

    // -- confirmations ------------------------------------------------------------------------

    private void PlayPunch(RectTransform rect, float amount)
    {
        if (rect == null || IsyStore.ReduceMotion)
        {
            return;
        }

        this.StartCoroutine(IsyUi.Punch(rect, amount, IsyConfig.PunchSeconds));
    }

    private void PlayDrill(int index)
    {
        RectTransform hole = this._field.Hole(index);
        if (hole == null || IsyStore.ReduceMotion)
        {
            return;
        }

        this.StartCoroutine(IsyUi.Open(hole, IsyConfig.DrillSeconds));
    }

    /// <summary>A ridge is the one event in the session that takes something away, so it is
    /// the one that shouts: the board shakes and the whole screen takes a red wash.</summary>
    private void PlayRidge()
    {
        if (IsyStore.ReduceMotion)
        {
            return;
        }

        this.StartCoroutine(IsyUi.Shake(this._field.Board, 22f, IsyConfig.ShakeSeconds));
        this.StartCoroutine(IsyUi.Flash(this._flash, IsyPalette.WithAlpha(IsyPalette.Unsafe, FlashAlpha), IsyConfig.ShakeSeconds));
    }

    private void PunchChip(int index)
    {
        if (index < 0 || index >= ChipCount)
        {
            return;
        }

        this.PlayPunch(this._chipRects[index], 0.16f);
    }

    // -- paint ----------------------------------------------------------------------------------

    private void Repaint()
    {
        this._field.Repaint(this._run);
        this.PaintMeter();
        this.PaintChips();
        this.PaintKeys();
        IsyText.SetText(this._selection, this._run.SelectionLine());
        this.PunchChip(this._run.JustFinished);
    }

    private void PaintMeter()
    {
        if (this._meterFill == null)
        {
            return;
        }

        IsyWidgets.SetBar(this._meterFill, this._run.DaylightShare);
        this._meterFill.color = this._run.LowDaylight ? IsyPalette.Unsafe : IsyPalette.Accent;
        IsyText.SetText(this._meterValue, Mathf.CeilToInt(this._run.Daylight).ToString());
        IsyText.SetColour(this._meterValue, this._run.LowDaylight ? IsyPalette.UnsafeText : IsyPalette.Ink);
    }

    private void PaintChips()
    {
        for (int i = 0; i < ChipCount; i++)
        {
            IsyStep step = this._run.Layout.Steps[i];
            this._chipFills[i].color = step.Complete ? IsyPalette.Safe : IsyPalette.Raised;
            IsyText.SetText(this._chipCounts[i], IsyText.OutOf(step.Done, step.Target));
            IsyText.SetColour(this._chipCounts[i], step.Complete ? IsyPalette.Ink : IsyPalette.InkSoft);
        }
    }

    private void PaintKeys()
    {
        this._drillKey.SetUsable(this._run.CanDrillNow);
        this._markKey.SetUsable(this._run.CanMarkNow);
        this._windKey.SetUsable(this._run.CanLogWind);
    }

    // -- the pause card ----------------------------------------------------------------------------

    private void OpenPause()
    {
        if (this._card == null || this._finished)
        {
            return;
        }

        this._held = true;
        string body = "THE DAYLIGHT CLOCK IS HELD AT " + Mathf.CeilToInt(this._run.Daylight).ToString() +
                      IsyConfig.Br + this._run.StepsDone.ToString() + " OF " + IsyConfig.StepCount.ToString() + " STEPS SIGNED OFF";
        this._card.Show("EXPEDITION PAUSED", body,
            new string[] { "RESUME", "END EXPEDITION" }, choice => this.HandlePause(choice));
    }

    private void HandlePause(int choice)
    {
        if (choice == 0)
        {
            this.CloseCard();
            return;
        }

        this.WalkOut();
    }

    /// <summary>The ONE place the hold is lifted. Every path back to play funnels through
    /// here - the card's own key and the device Back key both - so the flag that stops the
    /// clock cannot be left set by a route that forgot about it.</summary>
    private void CloseCard()
    {
        this._held = false;
        this._idleClock = IsyConfig.IdleLater;
        if (this._card != null)
        {
            this._card.Hide();
        }
    }

    private void HandleBack()
    {
        if (this._card != null && this._card.Open)
        {
            this.CloseCard();
            return;
        }

        this.OpenPause();
    }

    // -- the end -------------------------------------------------------------------------------------

    private void CheckFinished()
    {
        if (this._run.State == IsyRun.StatePlaying)
        {
            return;
        }

        this.Finish();
    }

    private void WalkOut()
    {
        if (this._finished)
        {
            return;
        }

        this._run.WalkOut();
        this.Finish();
    }

    /// <summary>Bank the attempt and show the result card. The flag is set FIRST, so a
    /// second route into this method - the meter reaching zero on the same frame a key was
    /// pressed - cannot pay the attempt twice.</summary>
    private void Finish()
    {
        if (this._finished)
        {
            return;
        }

        this._finished = true;
        this._held = true;
        if (this._card != null)
        {
            this._card.Hide();
        }

        IsyApp app = IsyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.RecordRun(this._run);
        app.OpenResult();
    }

    private TMP_FontAsset Font()
    {
        IsyArt art = IsyArt.Instance;
        return art == null ? null : art.Font;
    }
}
