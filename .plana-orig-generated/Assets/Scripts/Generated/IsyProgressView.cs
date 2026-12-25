using TMPro;
using UnityEngine;

/// <summary>
/// The lake chart: nine pins over three regions, the ledger's own figures, and the last
/// twelve ice readings as a strip of bars.
///
/// Tapping a pin opens a detail line under the chart - region, best ice recorded there, how
/// many entries name it - so the tap produces new CONTENT rather than only a highlight. A
/// control that merely tints itself is a control a review screenshot cannot show working.
///
/// Every part of this screen can be empty on a fresh install, and each one says so in its
/// own words. The stat row goes further: a tile whose value is nought is not drawn at all,
/// and if that leaves fewer than two of them the whole row is replaced by a single line,
/// because one tile alone on a row reads as a layout that broke.
/// </summary>
public sealed class IsyProgressView : MonoBehaviour
{
    private const float MapCardY = 765f;
    private const float MapCardHeight = 950f;
    private const float RegionLabelOneY = 48f;
    private const float RegionPitch = 290f;
    private const float NodeRowOneY = 168f;
    private const float NodeWidth = 230f;
    private const float NodeHeight = 170f;
    private const float NodePitch = 300f;
    private const float NodeFirstX = 198f;
    private const float DetailY = 890f;
    private const float DetailHeight = 90f;

    private const float StatTop = 1260f;
    private const float StatWidth = 490f;
    private const float StatHeight = 200f;
    private const float StatGap = 20f;

    private const float HistoryY = 1855f;
    private const float HistoryHeight = 310f;
    private const float BarMaxHeight = 150f;

    private const float LinkY = 2140f;
    private const float LinkWidth = 760f;
    private const float LinkHeight = 140f;

    private const float CardWidth = 1000f;

    private RectTransform _frame;
    private TextMeshProUGUI _detail;
    private System.Action _backHook;
    private int _selected = -1;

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
        this._frame = IsyWidgets.Backdrop(root, art.BgMain, 0.46f);
        IsyWidgets.Header(this._frame, "PROGRESS", () => this.GoBack());
        this.BuildMap();
        this.BuildStats();
        this.BuildHistory();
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

    // -- the chart ------------------------------------------------------------------------

    private void BuildMap()
    {
        RectTransform rect = IsyUi.At(this._frame, "MapCard", IsyConfig.CanvasHalf, MapCardY, CardWidth, MapCardHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        int open = IsyStore.PinsOpen;

        for (int region = 0; region < IsyConfig.RegionCount; region++)
        {
            this.BuildRegionRow(body, region, open);
        }

        RectTransform detail = IsyUi.At(body, "MapDetail", (CardWidth - 4f) * 0.5f, DetailY, CardWidth - 60f, DetailHeight);
        IsyUi.Plate(detail, IsyUi.EnginePlate(), IsyPalette.Raised, IsyWidgets.ChipRadius);
        this._detail = IsyUi.Caption(detail, this.Font(), this.DetailLine(open), IsyConfig.BodySize - 2f, IsyPalette.Ink, 18f);
    }

    private void BuildRegionRow(RectTransform body, int region, int open)
    {
        RectTransform label = IsyUi.At(body, "Region" + region.ToString(), (CardWidth - 4f) * 0.5f,
            RegionLabelOneY + RegionPitch * region, CardWidth - 60f, 44f);
        IsyUi.Label(label, this.Font(), IsyConfig.Region(region) + "   -   " +
            (IsyPin.RegionOpen(region, open) ? "OPEN" : "SEALED"), IsyConfig.CaptionSize,
            IsyPin.RegionOpen(region, open) ? IsyPalette.SafeText : IsyPalette.SealedText);

        for (int slot = 0; slot < 3; slot++)
        {
            int pin = region * 3 + slot;
            int captured = pin;
            float x = NodeFirstX + NodePitch * slot;
            float y = NodeRowOneY + RegionPitch * region;
            RectTransform node = IsyUi.At(body, "Pin" + pin.ToString(), x, y, NodeWidth, NodeHeight);
            bool unlocked = IsyPin.IsOpen(pin, open);
            RectTransform nodeBody = IsyWidgets.Card(node,
                unlocked ? IsyPalette.Raised : IsyPalette.WithAlpha(IsyPalette.Sealed, 0.75f));

            RectTransform mark = IsyUi.At(nodeBody, "PinMark", (NodeWidth - 4f) * 0.5f, 54f, 62f, 62f);
            IsyWidgets.DrawGlyph(mark, unlocked ? IsyWidgets.GlyphRing : IsyWidgets.GlyphLock,
                unlocked ? IsyPalette.Accent : IsyPalette.SealedText);

            RectTransform name = IsyUi.At(nodeBody, "PinName", (NodeWidth - 4f) * 0.5f, 126f, NodeWidth - 24f, 56f);
            IsyUi.Label(name, this.Font(), IsyConfig.Pin(pin), IsyConfig.MicroSize - 2f,
                unlocked ? IsyPalette.Ink : IsyPalette.SealedText);

            IsyWidgets.HitArea(node, 0, () => this.PickPin(captured));
        }
    }

    private void PickPin(int pin)
    {
        this._selected = pin;
        IsyText.SetText(this._detail, this.DetailLine(IsyStore.PinsOpen));
    }

    /// <summary>What the detail strip says. With nothing selected it names the pin the next
    /// expedition opens, so the strip is never an empty plate.</summary>
    private string DetailLine(int open)
    {
        if (this._selected < 0)
        {
            return "TAP A PIN   -   NEXT IS " + IsyConfig.Pin(IsyPin.NextPin(open - 1));
        }

        int pin = this._selected;
        if (!IsyPin.IsOpen(pin, open))
        {
            return IsyConfig.Pin(pin) + "   -   " + IsyPin.LockLine(pin);
        }

        return IsyConfig.Pin(pin) + "   -   " + IsyPin.RegionLine(pin) +
               "   -   " + this.EntriesAt(pin).ToString() + " ENTRIES   -   BEST " + this.BestAt(pin);
    }

    private int EntriesAt(int pin)
    {
        int total = 0;
        int count = IsyStore.EntryCount;
        for (int i = 0; i < count; i++)
        {
            IsyEntry entry = IsyStore.Entry(i);
            if (entry != null && entry.Pin == pin)
            {
                total = total + 1;
            }
        }

        return total;
    }

    private string BestAt(int pin)
    {
        int best = 0;
        int count = IsyStore.EntryCount;
        for (int i = 0; i < count; i++)
        {
            IsyEntry entry = IsyStore.Entry(i);
            if (entry != null && entry.Pin == pin && entry.ThicknessCm > best)
            {
                best = entry.ThicknessCm;
            }
        }

        return best > 0 ? IsySafety.Measure(best, IsyStore.Unit) : "NO READING";
    }

    // -- the figures -----------------------------------------------------------------------

    /// <summary>
    /// Four figures, but only the ones that have something to say. A tile reading nought is
    /// not information, so it is left out; and a row left with a single tile is replaced by
    /// a line of words, because one plate alone reads as a layout that broke rather than as
    /// a deliberate choice.
    /// </summary>
    private void BuildStats()
    {
        int entries = IsyStore.EntryCount;
        int pins = IsyStore.PinsOpen - 1;
        int best = IsyStore.BestIceCm();
        int streak = IsyStore.Streak;

        string[] captions = new string[4];
        string[] values = new string[4];
        Color[] accents = new Color[4];
        int kept = 0;
        kept = this.Keep(captions, values, accents, kept, entries > 0, "ENTRIES FILED", entries.ToString(), IsyPalette.Navy);
        kept = this.Keep(captions, values, accents, kept, pins > 0, "PINS SIGNED OFF", IsyText.OutOf(pins, IsyConfig.PinCount), IsyPalette.SafeText);
        kept = this.Keep(captions, values, accents, kept, best > 0, "BEST ICE", IsySafety.Measure(best, IsyStore.Unit), IsyPalette.CautionText);
        kept = this.Keep(captions, values, accents, kept, streak > 0, "DAY STREAK", streak.ToString(), IsyPalette.Navy);

        if (kept < 2)
        {
            IsyWidgets.EmptyNote(this._frame, IsyConfig.EmptyEntries, StatTop + StatHeight, CardWidth, 120f);
            return;
        }

        for (int i = 0; i < kept; i++)
        {
            float x = IsyConfig.CanvasHalf + ((i % 2) == 0 ? -1f : 1f) * (StatGap * 0.5f + StatWidth * 0.5f);
            float y = StatTop + StatHeight * 0.5f + (i / 2) * (StatHeight + StatGap);
            RectTransform rect = IsyUi.At(this._frame, "Stat" + i.ToString(), x, y, StatWidth, StatHeight);
            IsyWidgets.StatCard(rect, captions[i], values[i], accents[i]);
        }
    }

    private int Keep(string[] captions, string[] values, Color[] accents, int at, bool wanted, string caption, string value, Color accent)
    {
        if (!wanted)
        {
            return at;
        }

        captions[at] = caption;
        values[at] = value;
        accents[at] = accent;
        return at + 1;
    }

    // -- the history strip -------------------------------------------------------------------

    private void BuildHistory()
    {
        RectTransform rect = IsyUi.At(this._frame, "HistoryCard", IsyConfig.CanvasHalf, HistoryY, CardWidth, HistoryHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        RectTransform heading = IsyUi.At(body, "HistoryHeading", (CardWidth - 4f) * 0.5f, 38f, CardWidth - 60f, 46f);
        IsyUi.Label(heading, this.Font(), "LAST READINGS", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        int count = IsyStore.EntryCount;
        if (count == 0)
        {
            RectTransform empty = IsyUi.At(body, "HistoryEmpty", (CardWidth - 4f) * 0.5f, 180f, CardWidth - 80f, 100f);
            IsyUi.Label(empty, this.Font(), IsyConfig.EmptyHistory, IsyConfig.BodySize, IsyPalette.InkSoft);
            return;
        }

        int shown = count < IsyConfig.HistoryLength ? count : IsyConfig.HistoryLength;
        float pitch = (CardWidth - 90f) / IsyConfig.HistoryLength;
        int standard = IsyStore.Standard;
        for (int i = 0; i < shown; i++)
        {
            IsyEntry entry = IsyStore.Entry(shown - 1 - i);
            if (entry == null)
            {
                continue;
            }

            float share = Mathf.Clamp01((float)entry.ThicknessCm / IsyConfig.ThicknessMaxCm);
            float height = Mathf.Max(14f, BarMaxHeight * share);
            float x = 45f + pitch * (i + 0.5f);
            RectTransform bar = IsyUi.At(body, "Bar" + i.ToString(), x, 240f - height * 0.5f, pitch - 10f, height);
            IsyUi.Plate(bar, IsyUi.EnginePlate(), IsyPalette.Band(IsySafety.Band(entry.ThicknessCm, standard)), 8f);
            RectTransform stamp = IsyUi.At(body, "BarDay" + i.ToString(), x, 272f, pitch - 4f, 36f);
            IsyUi.Label(stamp, this.Font(), entry.ThicknessCm.ToString(), IsyConfig.MicroSize - 6f, IsyPalette.InkSoft);
        }
    }

    private void BuildLink()
    {
        RectTransform rect = IsyUi.At(this._frame, "CollectionLink", IsyConfig.CanvasHalf, LinkY, LinkWidth, LinkHeight);
        IsyWidgets.Primary(rect, "COLLECTION", IsyConfig.CtaSize, 0, () => this.GoCollection());
    }

    private void GoCollection()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenCollection();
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
