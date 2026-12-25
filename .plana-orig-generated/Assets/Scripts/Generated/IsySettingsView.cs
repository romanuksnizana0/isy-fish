using TMPro;
using UnityEngine;

/// <summary>
/// Five options, each one a real change to how the app behaves, and each one confirming
/// itself on the screen the player is already looking at: the unit row relabels every number
/// in the app, the standard row rewrites the band legend printed in the row below it, high
/// contrast and reduced motion repaint this screen as they are pressed, and the reset asks a
/// question before it does anything.
///
/// There is no sound or music control of any kind, because this app has no audio - a speaker
/// icon here would be a key that changes nothing, and a dead control is worse than an empty
/// row.
/// </summary>
public sealed class IsySettingsView : MonoBehaviour
{
    private const float RowTop = 300f;
    private const float RowHeight = 170f;
    private const float RowGap = 20f;
    private const float RowWidth = 1000f;
    private const float LabelX = 300f;
    private const float LabelWidth = 520f;
    private const float SegmentWidth = 190f;
    private const float SegmentHeight = 132f;
    private const float SegmentGap = 14f;
    private const float SegmentRightPad = 40f;
    private const float ToggleWidth = 220f;
    private const float ToggleHeight = 132f;

    private const float AboutY = 1670f;
    private const float AboutHeight = 820f;
    private const float AboutCardWidth = 1000f;

    private RectTransform _frame;
    private IsyModal _card;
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
        this._frame = IsyWidgets.Backdrop(root, art.BgMain, 0.5f);
        IsyWidgets.Header(this._frame, "SETTINGS", () => this.GoBack());
        this.BuildUnitRow();
        this.BuildStandardRow();
        this.BuildContrastRow();
        this.BuildMotionRow();
        this.BuildResetRow();
        this.BuildAbout();
        this._card = new IsyModal().Init(root);
        this.ArmHooks();
        this.PlayEntry();
    }

    private void ArmHooks()
    {
        this._backHook = () => this.HandleBack();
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
        this._card = null;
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

    private float RowY(int index)
    {
        return RowTop + RowHeight * 0.5f + (RowHeight + RowGap) * index;
    }

    private RectTransform BuildRow(int index, string name, string title, string hint)
    {
        RectTransform rect = IsyUi.At(this._frame, name, IsyConfig.CanvasHalf, this.RowY(index), RowWidth, RowHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        RectTransform label = IsyUi.At(body, "RowTitle", LabelX, 58f, LabelWidth, 52f);
        TextMeshProUGUI titleLabel = IsyUi.Label(label, this.Font(), title, IsyConfig.BodySize + 4f, IsyPalette.Ink);
        IsyText.Align(titleLabel, TMPro.TextAlignmentOptions.Left);
        RectTransform hintRect = IsyUi.At(body, "RowHint", LabelX, 112f, LabelWidth, 46f);
        TextMeshProUGUI hintLabel = IsyUi.Label(hintRect, this.Font(), hint, IsyConfig.MicroSize - 4f, IsyPalette.InkSoft);
        IsyText.Align(hintLabel, TMPro.TextAlignmentOptions.Left);
        return body;
    }

    // -- the rows -------------------------------------------------------------------------

    private void BuildUnitRow()
    {
        RectTransform body = this.BuildRow(0, "UnitRow", "UNITS",
            "EVERY READING IN THE APP RELABELS AT ONCE");
        this.Segment(body, "Unit", IsySafety.UnitWord(IsySafety.UnitCm), IsySafety.UnitWord(IsySafety.UnitInch),
            IsyStore.Unit == IsySafety.UnitInch, () => this.PickUnit(IsySafety.UnitCm), () => this.PickUnit(IsySafety.UnitInch));
    }

    private void BuildStandardRow()
    {
        RectTransform body = this.BuildRow(1, "StandardRow", "ICE STANDARD",
            IsySafety.Legend(IsyStore.Standard, IsyStore.Unit));
        this.Segment(body, "Standard", "FOOT", "VEHICLE",
            IsyStore.Standard == IsySafety.StandardVehicle,
            () => this.PickStandard(IsySafety.StandardFoot), () => this.PickStandard(IsySafety.StandardVehicle));
    }

    private void BuildContrastRow()
    {
        RectTransform body = this.BuildRow(2, "ContrastRow", "HIGH CONTRAST",
            "DEEPER INK AND HEAVIER HAIRLINES");
        RectTransform key = IsyUi.RightOf(body, "ContrastToggle", SegmentRightPad, ToggleWidth, ToggleHeight);
        IsyWidgets.Toggle(key, IsyStore.HighContrast, 0, () => this.ToggleContrast());
    }

    private void BuildMotionRow()
    {
        RectTransform body = this.BuildRow(3, "MotionRow", "REDUCE MOTION",
            "SHAKES AND PUNCHES OFF, FADES KEPT");
        RectTransform key = IsyUi.RightOf(body, "MotionToggle", SegmentRightPad, ToggleWidth, ToggleHeight);
        IsyWidgets.Toggle(key, IsyStore.ReduceMotion, 0, () => this.ToggleMotion());
    }

    private void BuildResetRow()
    {
        RectTransform body = this.BuildRow(4, "ResetRow", "RESET LEDGER",
            "CLEARS EVERY ENTRY, PIN, CARD AND CREDIT");
        RectTransform key = IsyUi.RightOf(body, "ResetKey", SegmentRightPad, ToggleWidth + 60f, ToggleHeight);
        IsyWidgets.Danger(key, "RESET", IsyConfig.CtaSize - 8f, 0, () => this.AskReset());
    }

    /// <summary>A two-choice segmented control. Both halves are always live, so pressing the
    /// one already chosen is harmless rather than confusing.</summary>
    private void Segment(RectTransform body, string name, string left, string right, bool rightChosen,
                         System.Action onLeft, System.Action onRight)
    {
        RectTransform rightKey = IsyUi.RightOf(body, name + "Right", SegmentRightPad, SegmentWidth, SegmentHeight);
        IsyWidgets.Chip(rightKey, right, rightChosen, 0, onRight);
        RectTransform leftKey = IsyUi.RightOf(body, name + "Left", SegmentRightPad + SegmentWidth + SegmentGap,
            SegmentWidth, SegmentHeight);
        IsyWidgets.Chip(leftKey, left, !rightChosen, 0, onLeft);
    }

    // -- the handlers ------------------------------------------------------------------------

    private void PickUnit(int unit)
    {
        IsyStore.SetUnit(unit);
        this.Rebuild();
    }

    private void PickStandard(int standard)
    {
        IsyStore.SetStandard(standard);
        this.Rebuild();
    }

    private void ToggleContrast()
    {
        IsyStore.SetHighContrast(!IsyStore.HighContrast);
        this.Rebuild();
    }

    private void ToggleMotion()
    {
        IsyStore.SetReduceMotion(!IsyStore.ReduceMotion);
        this.Rebuild();
    }

    private void AskReset()
    {
        if (this._card == null)
        {
            return;
        }

        this._card.Show("RESET THE LEDGER?", IsyText.Lines("EVERY ENTRY, PIN, CARD AND CREDIT WILL GO",
            "THIS CANNOT BE UNDONE"), new string[] { "KEEP MY LEDGER", "RESET EVERYTHING" },
            choice => this.HandleReset(choice));
    }

    private void HandleReset(int choice)
    {
        this._card.Hide();
        if (choice == 0)
        {
            return;
        }

        IsyStore.Reset();
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.SetBanner("LEDGER CLEARED");
        }

        this.Rebuild();
    }

    // -- the about card --------------------------------------------------------------------------

    /// <summary>What the app keeps and where, the two standards written out, and the register
    /// that there is no money anywhere in it. It fills the lower half of the screen with
    /// something worth reading rather than leaving it blank.</summary>
    private void BuildAbout()
    {
        RectTransform rect = IsyUi.At(this._frame, "AboutCard", IsyConfig.CanvasHalf, AboutY, AboutCardWidth, AboutHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        float centre = (AboutCardWidth - 4f) * 0.5f;

        RectTransform heading = IsyUi.At(body, "AboutHeading", centre, 50f, AboutCardWidth - 60f, 50f);
        IsyUi.Label(heading, this.Font(), "ABOUT THIS LEDGER", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        this.AboutLine(body, centre, 150f, "ON FOOT", IsySafety.Legend(IsySafety.StandardFoot, IsyStore.Unit));
        this.AboutLine(body, centre, 270f, "UNDER A VEHICLE", IsySafety.Legend(IsySafety.StandardVehicle, IsyStore.Unit));
        this.AboutLine(body, centre, 390f, "STORED HERE", IsyText.OutOf(IsyStore.EntryCount, IsyStore.EntryCap) + " ENTRIES KEPT ON THIS DEVICE");
        this.AboutLine(body, centre, 510f, "GEAR OWNED", IsyText.OutOf(IsyStore.GearOwnedCount(), IsyConfig.GearCount) + " PIECES");

        RectTransform offline = IsyUi.At(body, "AboutOffline", centre, 640f, AboutCardWidth - 70f, 60f);
        IsyUi.Label(offline, this.Font(), IsyConfig.OfflineNote, IsyConfig.MicroSize - 2f, IsyPalette.InkSoft);

        RectTransform money = IsyUi.At(body, "AboutMoney", centre, 720f, AboutCardWidth - 70f, 80f);
        IsyUi.Label(money, this.Font(), IsyConfig.Disclaimer, IsyConfig.MicroSize - 2f, IsyPalette.InkSoft);
    }

    private void AboutLine(RectTransform body, float centre, float y, string caption, string value)
    {
        RectTransform row = IsyUi.At(body, "About" + caption, centre, y, AboutCardWidth - 70f, 92f);
        IsyUi.Plate(row, IsyUi.EnginePlate(), IsyPalette.Raised, IsyWidgets.ChipRadius);
        RectTransform captionRect = IsyUi.LeftOf(row, "AboutCaption", 26f, 340f, 56f);
        TextMeshProUGUI captionLabel = IsyUi.Label(captionRect, this.Font(), caption, IsyConfig.MicroSize - 2f, IsyPalette.InkSoft);
        IsyText.Align(captionLabel, TMPro.TextAlignmentOptions.Left);
        RectTransform valueRect = IsyUi.RightOf(row, "AboutValue", 26f, 520f, 56f);
        TextMeshProUGUI valueLabel = IsyUi.Label(valueRect, this.Font(), value, IsyConfig.MicroSize - 2f, IsyPalette.Ink);
        IsyText.Align(valueLabel, TMPro.TextAlignmentOptions.Right);
    }

    private void HandleBack()
    {
        if (this._card != null && this._card.Open)
        {
            this._card.Hide();
            return;
        }

        this.GoBack();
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
