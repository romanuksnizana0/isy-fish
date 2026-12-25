using TMPro;
using UnityEngine;

/// <summary>
/// How the expedition ended, in this app's own words: the checklist signed off, the daylight
/// window closed, or the player's own decision to walk off the ice.
///
/// It reads the figures the app banked when the session finished rather than holding a live
/// reference to it. The attempt is paid for exactly once, where it ended, so this card can
/// be rebuilt as often as it likes without paying its credits again.
///
/// Both keys are live from the first frame: LOG AGAIN opens the same pin for another
/// attempt - a different field, because the attempt counter has moved - and MENU returns to
/// the hub. A result screen is never a dead end.
/// </summary>
public sealed class IsyResultView : MonoBehaviour
{
    private const float HeaderY = 300f;
    private const float BodyY = 400f;
    private const float PayoutY = 560f;
    private const float PayoutWidth = 620f;
    private const float PayoutHeight = 200f;
    private const float StatTop = 740f;
    private const float StatWidth = 490f;
    private const float StatHeight = 200f;
    private const float StatGap = 20f;
    private const float ListTop = 1260f;
    private const float RowHeight = 86f;
    private const float RowGap = 10f;
    private const float AgainY = 1930f;
    private const float MenuY = 2110f;
    private const float KeyWidth = 760f;
    private const float KeyHeight = 150f;
    private const float SecondaryHeight = 136f;

    private RectTransform _frame;

    private void OnEnable()
    {
        this.Rebuild();
    }

    private void Rebuild()
    {
        RectTransform root = this.transform as RectTransform;
        IsyArt art = IsyArt.Instance;
        IsyApp app = IsyApp.Instance;
        if (root == null || art == null || app == null)
        {
            return;
        }

        IsyUi.Reset(root);
        this._frame = IsyWidgets.Backdrop(root, art.BgGame, 0.52f);
        this.BuildHeadline(app);
        this.BuildPayout(app);
        this.BuildStats(app);
        this.BuildChecklist(app);
        this.BuildKeys(app);
        this.PlayEntry();
    }

    private void PlayEntry()
    {
        if (IsyStore.ReduceMotion)
        {
            return;
        }

        CanvasGroup group = IsyUi.Group(this.gameObject);
        this.StartCoroutine(IsyUi.SlideIn(this._frame, group, IsyConfig.RiseUnits, IsyConfig.FadeSeconds));
    }

    private void BuildHeadline(IsyApp app)
    {
        RectTransform header = IsyUi.At(this._frame, "ResultHeader", IsyConfig.CanvasHalf, HeaderY,
            IsyConfig.ContentWidth, 96f);
        IsyUi.Label(header, this.Font(), app.ResultHeader(), IsyConfig.TitleSize,
            app.LastSigned ? IsyPalette.SafeText : IsyPalette.UnsafeText);

        RectTransform body = IsyUi.At(this._frame, "ResultBody", IsyConfig.CanvasHalf, BodyY,
            IsyConfig.ContentWidth, 62f);
        IsyUi.Label(body, this.Font(), app.ResultBody(), IsyConfig.BodySize, IsyPalette.Ink);
    }

    private void BuildPayout(IsyApp app)
    {
        RectTransform rect = IsyUi.At(this._frame, "PayoutCard", IsyConfig.CanvasHalf, PayoutY,
            PayoutWidth, PayoutHeight);
        RectTransform card = IsyWidgets.Card(rect, IsyPalette.Raised);
        IsyWidgets.Readout(card, rect.sizeDelta - new Vector2(4f, 4f),
            "ICE CREDITS EARNED", "+" + app.LastPayout.ToString(), IsyPalette.Navy);
    }

    private void BuildStats(IsyApp app)
    {
        float left = IsyConfig.CanvasHalf - StatGap * 0.5f - StatWidth * 0.5f;
        float right = IsyConfig.CanvasHalf + StatGap * 0.5f + StatWidth * 0.5f;
        float rowOne = StatTop + StatHeight * 0.5f;
        float rowTwo = rowOne + StatHeight + StatGap;

        this.Stat("StatSteps", left, rowOne, "STEPS SIGNED",
            IsyText.OutOf(app.LastSteps, IsyConfig.StepCount), IsyPalette.SafeText);
        this.Stat("StatTests", right, rowOne, "CELLS TESTED",
            app.LastProbes.ToString(), IsyPalette.Navy);
        this.Stat("StatMarks", left, rowTwo, "MARKERS SET",
            app.LastMarkers.ToString(), IsyPalette.Navy);
        this.Stat("StatIce", right, rowTwo, "BEST READING",
            app.LastBestReading > 0 ? IsySafety.Measure(app.LastBestReading, IsyStore.Unit) : "NONE",
            app.LastBestReading > 0 ? IsyPalette.CautionText : IsyPalette.SealedText);
    }

    private void Stat(string name, float centreX, float centreY, string caption, string value, Color accent)
    {
        RectTransform rect = IsyUi.At(this._frame, name, centreX, centreY, StatWidth, StatHeight);
        IsyWidgets.StatCard(rect, caption, value, accent);
    }

    /// <summary>The six steps as they stood when the session ended, each with a drawn tick
    /// or a drawn cross. It is the one place the whole job is listed in words, which is what
    /// makes a loss readable as "two of these were still open" rather than as a number.</summary>
    private void BuildChecklist(IsyApp app)
    {
        string[] lines = app.LastStepLines;
        bool[] done = app.LastStepDone;
        if (lines == null || done == null || lines.Length == 0)
        {
            return;
        }

        RectTransform heading = IsyUi.At(this._frame, "ListHeading", IsyConfig.CanvasHalf, ListTop - 56f,
            IsyConfig.ContentWidth, 50f);
        IsyUi.Label(heading, this.Font(), "THE SAFETY CHECKLIST", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        for (int i = 0; i < lines.Length; i++)
        {
            this.BuildStepRow(lines[i], done[i], i);
        }
    }

    /// <summary>
    /// One checklist row. The glyph sits in its own gutter on the left and the sentence
    /// starts past it: the two never share an x-band, so a long line cannot run under the
    /// tick, and the text is POINT-anchored with an explicit width rather than stretched -
    /// adding a TMP component to a stretched rect re-derives its offsets and the leading
    /// characters fall off the screen on device while the editor shows them fine.
    /// </summary>
    private void BuildStepRow(string sentence, bool done, int index)
    {
        float y = ListTop + RowHeight * 0.5f + (RowHeight + RowGap) * index;
        RectTransform row = IsyUi.At(this._frame, "Step" + index.ToString(), IsyConfig.CanvasHalf, y,
            IsyConfig.ContentWidth - 40f, RowHeight);
        IsyUi.Plate(row, IsyUi.EnginePlate(), done ? IsyPalette.WithAlpha(IsyPalette.Safe, 0.26f) : IsyPalette.Surface,
            IsyWidgets.ChipRadius);

        RectTransform glyph = IsyUi.LeftOf(row, "StepGlyph", 22f, 50f, 50f);
        IsyWidgets.DrawGlyph(glyph, done ? IsyWidgets.GlyphTick : IsyWidgets.GlyphCross,
            done ? IsyPalette.SafeText : IsyPalette.SealedText);

        RectTransform text = IsyUi.Node(row, "StepText");
        text.anchorMin = new Vector2(0f, 0.5f);
        text.anchorMax = new Vector2(0f, 0.5f);
        text.pivot = new Vector2(0f, 0.5f);
        text.sizeDelta = new Vector2(IsyConfig.ContentWidth - 170f, RowHeight - 20f);
        text.anchoredPosition = new Vector2(100f, 0f);
        TextMeshProUGUI label = IsyUi.Label(text, this.Font(), sentence,
            IsyConfig.BodySize - 2f, done ? IsyPalette.Ink : IsyPalette.InkSoft);
        IsyText.Align(label, TMPro.TextAlignmentOptions.Left);
    }

    private void BuildKeys(IsyApp app)
    {
        RectTransform again = IsyUi.At(this._frame, "AgainKey", IsyConfig.CanvasHalf, AgainY, KeyWidth, KeyHeight);
        IsyWidgets.Primary(again, IsyConfig.Again, IsyConfig.CtaSize, 0, () => this.GoAgain());

        RectTransform menu = IsyUi.At(this._frame, "MenuKey", IsyConfig.CanvasHalf, MenuY, KeyWidth, SecondaryHeight);
        IsyWidgets.Secondary(menu, IsyConfig.MenuWord, IsyConfig.CtaSize - 6f, 0, () => this.GoMenu());
    }

    private void GoAgain()
    {
        IsyApp app = IsyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenExpedition(app.NextPin());
    }

    private void GoMenu()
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
