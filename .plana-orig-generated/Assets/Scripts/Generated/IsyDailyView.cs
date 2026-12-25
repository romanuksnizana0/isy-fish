using TMPro;
using UnityEngine;

/// <summary>
/// The daily drill: three readings to judge against the safety standard in force.
///
/// The questions come from the DAY rather than from the clock, so reopening the panel shows
/// the same three readings and a wrong answer cannot be rerolled. The right answer is
/// derived from the standard, which is what makes that settings row a real decision: the
/// same reading is a GO on foot and a NO GO under a vehicle.
///
/// Once the drill is filed the three cards collapse into one plate carrying the streak, so
/// the screen has a finished state of its own instead of showing yesterday's questions with
/// the keys switched off.
/// </summary>
public sealed class IsyDailyView : MonoBehaviour
{
    private const float CardTop = 300f;
    private const float CardHeight = 500f;
    private const float CardGap = 24f;
    private const float CardWidth = 1000f;
    private const float ReadingY = 120f;
    private const float NoteY = 210f;
    private const float KeyRowY = 390f;
    private const float KeyWidth = 290f;
    private const float KeyHeight = 140f;
    private const float KeyPitch = 310f;
    private const float VerdictY = 280f;

    private const float DoneCardY = 900f;
    private const float DoneCardHeight = 620f;
    private const float StreakY = 260f;
    private const float LinkY = 2100f;
    private const float LinkWidth = 760f;
    private const float LinkHeight = 140f;

    private RectTransform _frame;
    private IsyDaily[] _readings;
    private readonly int[] _answers = new int[IsyConfig.DailyReadings];
    private readonly TextMeshProUGUI[] _verdicts = new TextMeshProUGUI[IsyConfig.DailyReadings];
    private System.Action _backHook;

    private void OnEnable()
    {
        this.Rebuild();
    }

    private void OnDisable()
    {
        this.Release();
    }

    private void Rebuild()
    {
        RectTransform root = this.transform as RectTransform;
        IsyArt art = IsyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        IsyUi.Reset(root);
        this.PrepareDay();
        this._frame = IsyWidgets.Backdrop(root, art.BgMain, 0.5f);
        IsyWidgets.Header(this._frame, "DAILY MODE", () => this.GoBack());
        if (IsyStore.DrillDoneToday())
        {
            this.BuildDone();
        }
        else
        {
            this.BuildQuestions();
        }

        this.BuildLink();
        this.ArmHooks();
        this.PlayEntry();
    }

    private void PrepareDay()
    {
        this._readings = IsyDaily.Readings(IsyStore.Today());
        for (int i = 0; i < this._answers.Length; i++)
        {
            this._answers[i] = -1;
        }
    }

    private void ArmHooks()
    {
        this._backHook = () => this.GoBack();
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.SetBackHook(this._backHook);
        }
    }

    private void Release()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.ClearBackHook(this._backHook);
        }

        this._backHook = null;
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

    // -- the three questions ----------------------------------------------------------------

    private void BuildQuestions()
    {
        for (int i = 0; i < IsyConfig.DailyReadings; i++)
        {
            this.BuildQuestion(i);
        }
    }

    private void BuildQuestion(int index)
    {
        float y = CardTop + CardHeight * 0.5f + (CardHeight + CardGap) * index;
        RectTransform rect = IsyUi.At(this._frame, "Drill" + index.ToString(), IsyConfig.CanvasHalf, y, CardWidth, CardHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        IsyDaily reading = this._readings[index];
        int unit = IsyStore.Unit;
        float centre = (CardWidth - 4f) * 0.5f;

        RectTransform heading = IsyUi.At(body, "DrillHeading", centre, 42f, CardWidth - 60f, 44f);
        IsyUi.Label(heading, this.Font(), "READING " + (index + 1).ToString(), IsyConfig.CaptionSize, IsyPalette.InkSoft);

        RectTransform value = IsyUi.At(body, "DrillValue", centre, ReadingY, CardWidth - 60f, 100f);
        IsyUi.Label(value, this.Font(), IsySafety.Measure(reading.ThicknessCm, unit) + "   -   " +
            IsyConfig.Weather(reading.Weather), IsyConfig.ValueSize, IsyPalette.Ink);

        RectTransform note = IsyUi.At(body, "DrillNote", centre, NoteY, CardWidth - 60f, 56f);
        IsyUi.Label(note, this.Font(), reading.NoteWord(), IsyConfig.BodySize, IsyPalette.InkSoft);

        RectTransform verdict = IsyUi.At(body, "DrillVerdict", centre, VerdictY, CardWidth - 60f, 56f);
        this._verdicts[index] = IsyUi.Label(verdict, this.Font(), "YOUR CALL?", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        for (int choice = 0; choice < 3; choice++)
        {
            int capturedIndex = index;
            int capturedChoice = choice;
            float x = centre + (choice - 1) * KeyPitch;
            RectTransform key = IsyUi.At(body, "DrillKey" + index.ToString() + "_" + choice.ToString(),
                x, KeyRowY, KeyWidth, KeyHeight);
            IsyWidgets.Secondary(key, IsyDaily.VerdictWord(choice), IsyConfig.CtaSize - 8f, 0,
                () => this.Answer(capturedIndex, capturedChoice));
        }
    }

    /// <summary>Answering writes the verdict into the card itself, so the tap is confirmed
    /// where the player is looking, and the drill is only filed once all three are in.</summary>
    private void Answer(int index, int choice)
    {
        if (this._answers[index] >= 0)
        {
            return;
        }

        this._answers[index] = choice;
        int correct = this._readings[index].Answer(IsyStore.Standard);
        bool right = choice == correct;
        IsyText.SetText(this._verdicts[index], right
            ? "CORRECT   -   " + IsyDaily.VerdictWord(correct)
            : "THE ANSWER IS " + IsyDaily.VerdictWord(correct));
        IsyText.SetColour(this._verdicts[index], right ? IsyPalette.SafeText : IsyPalette.CautionText);
        this.CheckComplete();
    }

    private void CheckComplete()
    {
        for (int i = 0; i < this._answers.Length; i++)
        {
            if (this._answers[i] < 0)
            {
                return;
            }
        }

        this.FileDrill();
    }

    private void FileDrill()
    {
        IsyStore.RecordDrill();
        IsyStore.AddCredits(IsyConfig.CreditsPerDrill);
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.SetBanner("DRILL FILED   PLUS " + IsyConfig.CreditsPerDrill.ToString() + " CREDITS");
        }

        this.Rebuild();
    }

    // -- the finished state ---------------------------------------------------------------------

    private void BuildDone()
    {
        RectTransform rect = IsyUi.At(this._frame, "DoneCard", IsyConfig.CanvasHalf, DoneCardY, CardWidth, DoneCardHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        float centre = (CardWidth - 4f) * 0.5f;

        RectTransform heading = IsyUi.At(body, "DoneHeading", centre, 110f, CardWidth - 60f, 72f);
        IsyUi.Label(heading, this.Font(), "TODAY'S DRILL IS FILED", IsyConfig.TitleSize - 4f, IsyPalette.SafeText);

        RectTransform streak = IsyUi.At(body, "DoneStreak", centre, StreakY, CardWidth - 60f, 130f);
        IsyUi.Label(streak, this.Font(), IsyStore.Streak.ToString(), IsyConfig.HeroSize, IsyPalette.Ink);

        RectTransform caption = IsyUi.At(body, "DoneCaption", centre, 350f, CardWidth - 60f, 50f);
        IsyUi.Label(caption, this.Font(), "DAY STREAK", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        RectTransform line = IsyUi.At(body, "DoneLine", centre, 450f, CardWidth - 80f, 90f);
        IsyUi.Label(line, this.Font(), IsyText.Lines("COME BACK TOMORROW FOR THREE MORE READINGS",
            "THE STANDARD IN FORCE IS " + IsySafety.StandardWord(IsyStore.Standard)),
            IsyConfig.BodySize - 2f, IsyPalette.InkSoft);
    }

    private void BuildLink()
    {
        RectTransform rect = IsyUi.At(this._frame, "LedgerLink", IsyConfig.CanvasHalf, LinkY, LinkWidth, LinkHeight);
        IsyWidgets.Primary(rect, "OPEN THE LEDGER", IsyConfig.CtaSize - 6f, 0, () => this.GoLedger());
    }

    private void GoLedger()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenLedger();
        }
    }

    private void GoBack()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }

    private TMP_FontAsset Font()
    {
        IsyArt art = IsyArt.Instance;
        return art == null ? null : art.Font;
    }
}
