using TMPro;
using UnityEngine;

/// <summary>
/// How an expedition works, in the order a player meets it: what a tap on a cell does, what
/// the three keys in the bar are for, what the five kinds of cell mean, and what the
/// daylight meter is counting.
///
/// Controls that are not a drawn button have to be explained where they are used, so the
/// expedition carries its own hint line permanently; this screen is the longer version, and
/// it ends with the key that starts a session so reading it leads somewhere.
/// </summary>
public sealed class IsyHowToView : MonoBehaviour
{
    private const float IntroY = 330f;
    private const float RowTop = 400f;
    private const float RowHeight = 136f;
    private const float RowGap = 14f;
    private const float RowWidth = 1000f;
    private const float GlyphGutter = 26f;
    private const float GlyphSize = 64f;
    private const float TextLeft = 130f;

    private const float CellTop = 1470f;
    private const float CellRowHeight = 104f;
    private const float CellRowGap = 12f;
    private const float SwatchWidth = 150f;

    private const float LinkY = 2140f;
    private const float LinkWidth = 760f;
    private const float LinkHeight = 140f;

    private RectTransform _frame;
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
        this._frame = IsyWidgets.Backdrop(root, art.BgGame, 0.5f);
        IsyWidgets.Header(this._frame, "HOW TO PLAY", () => this.GoBack());
        this.BuildIntro();
        this.BuildRules();
        this.BuildCellKey();
        this.BuildLink();
        this.ArmHooks();
        this.PlayEntry();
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

    private void BuildIntro()
    {
        RectTransform rect = IsyUi.At(this._frame, "Intro", IsyConfig.CanvasHalf, IntroY, IsyConfig.ContentWidth, 64f);
        IsyUi.Label(rect, this.Font(), "SIGN OFF SIX SAFETY STEPS BEFORE THE DAYLIGHT RUNS OUT",
            IsyConfig.BodySize, IsyPalette.Ink);
    }

    private void BuildRules()
    {
        this.Rule(0, IsyWidgets.GlyphRing, "TAP A CELL", "TESTS IT FOR 2 DAYLIGHT AND TAKES IT UNDER THE SPUD BAR");
        this.Rule(1, IsyWidgets.GlyphTick, "DRILL", "OPENS A HOLE ON A TESTED DEEP CELL - 6 DAYLIGHT");
        this.Rule(2, IsyWidgets.GlyphTick, "MARK", "LEAVES A MARKER - 2 DAYLIGHT. ON THE RIM IT SETS THE EXIT LINE");
        this.Rule(3, IsyWidgets.GlyphTick, "LOG WIND", "RECORDS THE WIND. IT COSTS NOTHING AND IS ALWAYS AVAILABLE");
        this.Rule(4, IsyWidgets.GlyphCross, "THE RIDGE", "A PRESSURE RIDGE COSTS 25 DAYLIGHT AND LOCKS THAT CELL OUT");
        this.Rule(5, IsyWidgets.GlyphRing, "EVERY STEP PAYS", "SIGNING ONE OFF RETURNS 20 DAYLIGHT TO THE METER");
        this.Rule(6, IsyWidgets.GlyphLock, "THE PIN OPENS", "ALL SIX STEPS SIGNED OPENS THE PIN AND ITS SPECIES");
    }

    private void Rule(int index, int glyph, string title, string line)
    {
        float y = RowTop + RowHeight * 0.5f + (RowHeight + RowGap) * index;
        RectTransform rect = IsyUi.At(this._frame, "Rule" + index.ToString(), IsyConfig.CanvasHalf, y, RowWidth, RowHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);

        RectTransform glyphRect = IsyUi.LeftOf(body, "RuleGlyph", GlyphGutter, GlyphSize, GlyphSize);
        IsyWidgets.DrawGlyph(glyphRect, glyph, IsyPalette.Accent);

        RectTransform titleRect = IsyUi.Node(body, "RuleTitle");
        titleRect.anchorMin = new Vector2(0f, 0.5f);
        titleRect.anchorMax = new Vector2(0f, 0.5f);
        titleRect.pivot = new Vector2(0f, 0.5f);
        titleRect.sizeDelta = new Vector2(RowWidth - TextLeft - 40f, 50f);
        titleRect.anchoredPosition = new Vector2(TextLeft, 28f);
        TextMeshProUGUI titleLabel = IsyUi.Label(titleRect, this.Font(), title, IsyConfig.BodySize, IsyPalette.Ink);
        IsyText.Align(titleLabel, TMPro.TextAlignmentOptions.Left);

        RectTransform lineRect = IsyUi.Node(body, "RuleLine");
        lineRect.anchorMin = new Vector2(0f, 0.5f);
        lineRect.anchorMax = new Vector2(0f, 0.5f);
        lineRect.pivot = new Vector2(0f, 0.5f);
        lineRect.sizeDelta = new Vector2(RowWidth - TextLeft - 40f, 46f);
        lineRect.anchoredPosition = new Vector2(TextLeft, -26f);
        TextMeshProUGUI lineLabel = IsyUi.Label(lineRect, this.Font(), line, IsyConfig.MicroSize - 4f, IsyPalette.InkSoft);
        IsyText.Align(lineLabel, TMPro.TextAlignmentOptions.Left);
    }

    /// <summary>The five kinds of cell with the colour each one wears on the board, so the
    /// field can be read before it is learned by losing daylight to it.</summary>
    private void BuildCellKey()
    {
        this.CellRow(0, IsyCell.Solid, "SOLID", "COUNTS TOWARD THE SOLID READINGS STEP");
        this.CellRow(1, IsyCell.Thin, "THIN", "MARK IT - THIN ICE IS WHAT THE SURVEY IS FOR");
        this.CellRow(2, IsyCell.Slush, "SLUSH", "A SPRING UNDERNEATH. READ IT AND MOVE ON");
        this.CellRow(3, IsyCell.Deep, "DEEP", "THE ONLY CELL AN AUGER WILL OPEN");
        this.CellRow(4, IsyCell.Ridge, "RIDGE", "BROKEN ICE. IT BITES ONCE AND LOCKS OUT");
    }

    private void CellRow(int index, int state, string name, string line)
    {
        float y = CellTop + CellRowHeight * 0.5f + (CellRowHeight + CellRowGap) * index;
        RectTransform rect = IsyUi.At(this._frame, "CellRow" + index.ToString(), IsyConfig.CanvasHalf, y, RowWidth, CellRowHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);

        RectTransform swatch = IsyUi.LeftOf(body, "CellSwatch", GlyphGutter, SwatchWidth, CellRowHeight - 32f);
        IsyUi.Plate(swatch, IsyUi.EnginePlate(), IsyPalette.CellFill(state), IsyWidgets.ChipRadius);
        IsyUi.Caption(swatch, this.Font(), name, IsyConfig.MicroSize - 4f, IsyPalette.CellInk(state), 10f);

        RectTransform lineRect = IsyUi.Node(body, "CellLine");
        lineRect.anchorMin = new Vector2(0f, 0.5f);
        lineRect.anchorMax = new Vector2(0f, 0.5f);
        lineRect.pivot = new Vector2(0f, 0.5f);
        lineRect.sizeDelta = new Vector2(RowWidth - SwatchWidth - GlyphGutter - 70f, 50f);
        lineRect.anchoredPosition = new Vector2(SwatchWidth + GlyphGutter + 24f, 0f);
        TextMeshProUGUI label = IsyUi.Label(lineRect, this.Font(), line, IsyConfig.MicroSize - 4f, IsyPalette.InkSoft);
        IsyText.Align(label, TMPro.TextAlignmentOptions.Left);
    }

    private void BuildLink()
    {
        RectTransform rect = IsyUi.At(this._frame, "StartLink", IsyConfig.CanvasHalf, LinkY, LinkWidth, LinkHeight);
        IsyWidgets.Primary(rect, IsyConfig.Play, IsyConfig.CtaSize - 4f, 0, () => this.GoExpedition());
    }

    private void GoExpedition()
    {
        IsyApp app = IsyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenExpedition(app.NextPin());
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
