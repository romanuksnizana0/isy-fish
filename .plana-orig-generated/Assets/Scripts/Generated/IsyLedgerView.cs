using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The ledger entry: the screen this whole app exists for. Four slots - the ice, the
/// weather, the gear and the catch - and one key that files them.
///
/// Every control confirms itself where the player is looking. The dial recolours its arc and
/// grows the ice core beside it, a weather chip takes the accent while the one before it
/// lets go in the same frame, a locked gear item shakes and says what would open it, and
/// FILE ENTRY is visibly dark until the three required slots are set rather than simply
/// refusing to work.
///
/// The catch picker only offers the species whose region has been opened by an expedition,
/// which is the join between the two halves of the app: the work on the ice decides what the
/// notebook is allowed to carry. With nothing open yet it says so rather than showing an
/// empty row.
/// </summary>
public sealed class IsyLedgerView : MonoBehaviour
{
    private const float IceCardY = 538f;
    private const float IceCardHeight = 500f;
    private const float DialX = 268f;
    private const float DialY = 268f;
    private const float DialSize = 340f;
    private const float BandChipX = 690f;
    private const float BandChipY = 140f;
    private const float BandChipWidth = 300f;
    private const float BandChipHeight = 86f;
    private const float StepperY = 282f;
    private const float StepperSize = 140f;
    private const float MinusX = 620f;
    private const float PlusX = 790f;
    private const float CoreX = 930f;
    private const float CoreY = 268f;
    private const float CoreWidth = 86f;
    private const float CoreHeight = 320f;
    private const float LegendY = 466f;
    private const float HintY = 818f;

    private const float WeatherCardY = 1038f;
    private const float WeatherCardHeight = 360f;
    private const float WeatherChipWidth = 300f;
    private const float WeatherChipHeight = 132f;
    private const float WeatherRowOneY = 146f;
    private const float WeatherRowTwoY = 284f;

    private const float GearCardY = 1493f;
    private const float GearCardHeight = 510f;
    private const float GearRowOneY = 134f;
    private const float GearRowPitch = 146f;
    private const float GearChipWidth = 230f;
    private const float GearChipHeight = 132f;
    private const float GearChipPitch = 246f;
    private const float GearChipFirstX = 385f;
    private const float GearLabelX = 135f;
    private const float GearLabelWidth = 230f;

    private const float CatchCardY = 1918f;
    private const float CatchCardHeight = 300f;
    private const float SpeciesRowY = 78f;
    private const float SpeciesChipWidth = 186f;
    private const float SpeciesChipHeight = 132f;
    private const float SpeciesChipPitch = 196f;
    private const float LengthRowY = 222f;
    private const float LengthKeySize = 132f;
    private const float LengthMinusX = 86f;
    private const float LengthValueX = 260f;
    private const float LengthValueWidth = 200f;
    private const float LengthPlusX = 434f;
    private const float NoCatchX = 700f;
    private const float NoCatchWidth = 280f;

    private const float FileKeyY = 2160f;
    private const float FileKeyWidth = 760f;
    private const float FileKeyHeight = 140f;

    private const float CardWidth = 1000f;
    private const float SlotHeadingY = 36f;

    private RectTransform _frame;
    private IsyDialWidget _dial;
    private IsyModal _card;
    private IsyKey _fileKey;
    private TextMeshProUGUI _legend;
    private TextMeshProUGUI _lengthValue;
    private TextMeshProUGUI _speciesNote;

    private readonly IsyKey[] _weatherChips = new IsyKey[IsyConfig.WeatherCount];
    private readonly IsyKey[] _gearChips = new IsyKey[IsyConfig.GearCount];
    private readonly IsyKey[] _speciesChips = new IsyKey[IsyConfig.SpeciesCount];
    private IsyKey _noCatchKey;

    private System.Action _backHook;
    private int _thickness;
    private int _weather;
    private int _species;
    private int _length;
    private bool _noCatch;
    private bool _thicknessSet;
    private bool _weatherSet;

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
        this.PrepareDraft();
        this._frame = IsyWidgets.Backdrop(root, art.BgMain, 0.58f);
        IsyWidgets.Header(this._frame, "LEDGER ENTRY", () => this.GoBack());
        this.BuildIceSlot();
        this.BuildWeatherSlot();
        this.BuildGearSlot();
        this.BuildCatchSlot();
        this.BuildFileKey();
        this.BuildCard();
        this.ArmHooks();
        this.Repaint();
        this.PlayEntry();
    }

    /// <summary>A new draft starts from the last entry filed, because a notebook that makes
    /// you re-pick the same rod every trip is a notebook nobody keeps.</summary>
    private void PrepareDraft()
    {
        IsyEntry last = IsyStore.Entry(0);
        this._thickness = last == null ? 0 : last.ThicknessCm;
        this._weather = last == null ? 0 : last.Weather;
        this._thicknessSet = last != null && last.ThicknessCm > 0;
        this._weatherSet = last != null;
        this._species = IsyEntry.NoSpecies;
        this._noCatch = false;
        this._length = 24;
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

    private void BuildCard()
    {
        RectTransform root = this.transform as RectTransform;
        this._card = new IsyModal().Init(root);
    }

    // -- slot one: the ice ------------------------------------------------------------------

    private void BuildIceSlot()
    {
        RectTransform rect = IsyUi.At(this._frame, "IceCard", IsyConfig.CanvasHalf, IceCardY, CardWidth, IceCardHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        this.SlotHeading(body, "ICE THICKNESS");

        this._dial = new IsyDialWidget()
            .Init(body, DialX, DialY, DialSize, this._thickness, value => this.SetThickness(value))
            .WithCore(body, CoreX, CoreY, CoreWidth, CoreHeight);

        RectTransform minus = IsyUi.At(body, "ThickMinus", MinusX, StepperY, StepperSize, StepperSize);
        IsyWidgets.Secondary(minus, "-", IsyConfig.HeroSize, 0, () => this.StepThickness(-1));

        RectTransform plus = IsyUi.At(body, "ThickPlus", PlusX, StepperY, StepperSize, StepperSize);
        IsyWidgets.Secondary(plus, "+", IsyConfig.HeroSize, 0, () => this.StepThickness(1));

        RectTransform band = IsyUi.At(body, "BandChip", BandChipX, BandChipY, BandChipWidth, BandChipHeight);
        IsyUi.Plate(band, IsyUi.EnginePlate(), IsyPalette.Raised, IsyWidgets.ChipRadius);
        IsyUi.Caption(band, this.Font(), "ICE BAND", IsyConfig.CaptionSize, IsyPalette.InkSoft, 16f);

        RectTransform legend = IsyUi.At(body, "BandLegend", DialX, LegendY, 420f, 48f);
        this._legend = IsyUi.Label(legend, this.Font(), "", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        RectTransform hint = IsyUi.At(this._frame, "DialHint", IsyConfig.CanvasHalf, HintY, IsyConfig.ContentWidth, 44f);
        IsyUi.Label(hint, this.Font(), IsyConfig.DialHint, IsyConfig.CaptionSize, IsyPalette.InkSoft);
    }

    private void SetThickness(int value)
    {
        this._thickness = value;
        this._thicknessSet = true;
        this.Repaint();
    }

    private void StepThickness(int delta)
    {
        this._dial.Step(delta);
        this.SetThickness(this._dial.Value);
    }

    // -- slot two: the weather ---------------------------------------------------------------

    private void BuildWeatherSlot()
    {
        RectTransform rect = IsyUi.At(this._frame, "WeatherCard", IsyConfig.CanvasHalf, WeatherCardY, CardWidth, WeatherCardHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        this.SlotHeading(body, "WEATHER");

        for (int i = 0; i < IsyConfig.WeatherCount; i++)
        {
            int captured = i;
            float x = (CardWidth - 4f) * 0.5f + ((i % 3) - 1) * (WeatherChipWidth + 20f);
            float y = i < 3 ? WeatherRowOneY : WeatherRowTwoY;
            RectTransform chip = IsyUi.At(body, "Weather" + i.ToString(), x, y, WeatherChipWidth, WeatherChipHeight);
            this._weatherChips[i] = IsyWidgets.Chip(chip, IsyConfig.Weather(i), this._weatherSet && this._weather == i,
                0, () => this.PickWeather(captured));
        }
    }

    private void PickWeather(int index)
    {
        this._weather = index;
        this._weatherSet = true;
        this.Repaint();
    }

    // -- slot three: the gear ------------------------------------------------------------------

    private void BuildGearSlot()
    {
        RectTransform rect = IsyUi.At(this._frame, "GearCard", IsyConfig.CanvasHalf, GearCardY, CardWidth, GearCardHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        this.SlotHeading(body, "GEAR");

        for (int slot = 0; slot < IsyGear.SlotCount; slot++)
        {
            this.BuildGearRow(body, slot);
        }
    }

    private void BuildGearRow(RectTransform body, int slot)
    {
        float rowY = GearRowOneY + GearRowPitch * slot;
        RectTransform label = IsyUi.At(body, "GearLabel" + slot.ToString(), GearLabelX, rowY, GearLabelWidth, 60f);
        IsyUi.Label(label, this.Font(), IsyGear.SlotWord(slot), IsyConfig.CaptionSize, IsyPalette.Ink);

        for (int tier = 0; tier < IsyGear.TiersPerSlot; tier++)
        {
            int index = IsyGear.Index(slot, tier);
            int capturedSlot = slot;
            int capturedTier = tier;
            float x = GearChipFirstX + GearChipPitch * tier;
            RectTransform chip = IsyUi.At(body, "Gear" + index.ToString(), x, rowY, GearChipWidth, GearChipHeight);
            bool owned = IsyStore.GearOwned(index);
            bool chosen = owned && IsyStore.GearPick(slot) == tier;
            this._gearChips[index] = IsyWidgets.Chip(chip, IsyGear.Name(slot, tier), chosen, 0,
                () => this.PickGear(capturedSlot, capturedTier));
            if (owned)
            {
                continue;
            }

            this._gearChips[index].SetUsable(false);
            RectTransform lockMark = IsyUi.Local(chip, "GearLock", 0f, GearChipHeight * 0.28f, 44f, 44f);
            IsyWidgets.DrawGlyph(lockMark, IsyWidgets.GlyphLock, IsyPalette.SealedText);
        }
    }

    /// <summary>A locked item is not silently inert: the key is dark, it carries a drawn
    /// padlock, and tapping its row surfaces the line that names where it is bought.</summary>
    private void PickGear(int slot, int tier)
    {
        int index = IsyGear.Index(slot, tier);
        if (!IsyStore.GearOwned(index))
        {
            this.ShowLocked();
            return;
        }

        IsyStore.SetGearPick(slot, tier);
        this.Rebuild();
    }

    private void ShowLocked()
    {
        if (this._card == null)
        {
            return;
        }

        this._card.Show("GEAR NOT OWNED", IsyConfig.LockedHint,
            new string[] { "OPEN COLLECTION", "CLOSE" }, choice => this.HandleLocked(choice));
    }

    private void HandleLocked(int choice)
    {
        this._card.Hide();
        if (choice != 0)
        {
            return;
        }

        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenCollection();
        }
    }

    // -- slot four: the catch --------------------------------------------------------------------

    private void BuildCatchSlot()
    {
        RectTransform rect = IsyUi.At(this._frame, "CatchCard", IsyConfig.CanvasHalf, CatchCardY, CardWidth, CatchCardHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);

        int open = IsyStore.PinsOpen;
        bool anyOpen = this.BuildSpeciesRow(body, open);
        if (!anyOpen)
        {
            return;
        }

        this.BuildLengthRow(body);
    }

    private bool BuildSpeciesRow(RectTransform body, int open)
    {
        int offered = 0;
        for (int i = 0; i < IsyConfig.SpeciesCount; i++)
        {
            int captured = i;
            float x = (CardWidth - 4f) * 0.5f + (i - 2) * SpeciesChipPitch;
            RectTransform chip = IsyUi.At(body, "Species" + i.ToString(), x, SpeciesRowY, SpeciesChipWidth, SpeciesChipHeight);
            bool allowed = IsyPin.RegionOpen(IsySpecies.RegionOf(i), open);
            this._speciesChips[i] = IsyWidgets.Chip(chip, IsySpecies.Name(i), this._species == i, 0,
                () => this.PickSpecies(captured));
            if (!allowed)
            {
                this._speciesChips[i].SetUsable(false);
                continue;
            }

            offered = offered + 1;
        }

        if (offered > 0)
        {
            return true;
        }

        RectTransform note = IsyUi.At(body, "SpeciesNote", (CardWidth - 4f) * 0.5f, CatchCardHeight * 0.5f - 20f,
            CardWidth - 80f, 90f);
        this._speciesNote = IsyUi.Label(note, this.Font(), IsyConfig.EmptyRegions, IsyConfig.BodySize, IsyPalette.InkSoft);
        return false;
    }

    private void BuildLengthRow(RectTransform body)
    {
        RectTransform minus = IsyUi.At(body, "LengthMinus", LengthMinusX, LengthRowY, LengthKeySize, LengthKeySize);
        IsyWidgets.Secondary(minus, "-", IsyConfig.HeroSize, 0, () => this.StepLength(-1));

        RectTransform value = IsyUi.At(body, "LengthValue", LengthValueX, LengthRowY, LengthValueWidth, 80f);
        this._lengthValue = IsyUi.Label(value, this.Font(), "", IsyConfig.ValueSize, IsyPalette.Ink);

        RectTransform plus = IsyUi.At(body, "LengthPlus", LengthPlusX, LengthRowY, LengthKeySize, LengthKeySize);
        IsyWidgets.Secondary(plus, "+", IsyConfig.HeroSize, 0, () => this.StepLength(1));

        RectTransform none = IsyUi.At(body, "NoCatchKey", NoCatchX, LengthRowY, NoCatchWidth, LengthKeySize);
        this._noCatchKey = IsyWidgets.Chip(none, IsyText.Lines("NO", "CATCH"), this._noCatch, 0, () => this.ToggleNoCatch());
    }

    private void PickSpecies(int index)
    {
        if (!IsyPin.RegionOpen(IsySpecies.RegionOf(index), IsyStore.PinsOpen))
        {
            return;
        }

        this._species = this._species == index ? IsyEntry.NoSpecies : index;
        this._noCatch = false;
        this.Rebuild();
    }

    private void StepLength(int delta)
    {
        this._length = IsyConfig.ClampInt(this._length + delta * IsyConfig.LengthStepCm,
            IsyConfig.LengthMinCm, IsyConfig.LengthMaxCm);
        this.Repaint();
    }

    private void ToggleNoCatch()
    {
        this._noCatch = !this._noCatch;
        if (this._noCatch)
        {
            this._species = IsyEntry.NoSpecies;
        }

        this.Rebuild();
    }

    // -- filing ---------------------------------------------------------------------------------

    private void BuildFileKey()
    {
        RectTransform rect = IsyUi.At(this._frame, "FileKey", IsyConfig.CanvasHalf, FileKeyY, FileKeyWidth, FileKeyHeight);
        this._fileKey = IsyWidgets.Primary(rect, "FILE ENTRY", IsyConfig.CtaSize, 0, () => this.FileEntry());
    }

    private bool Ready()
    {
        return this._thicknessSet && this._weatherSet;
    }

    private void FileEntry()
    {
        if (!this.Ready())
        {
            return;
        }

        IsyEntry entry = new IsyEntry().Init(IsyStore.Today(), this.CurrentPin(), this._thickness, this._weather,
            IsyStore.GearPick(IsyGear.SlotRod), IsyStore.GearPick(IsyGear.SlotBait), IsyStore.GearPick(IsyGear.SlotHole),
            this._noCatch ? IsyEntry.NoSpecies : this._species, this._length);

        if (!IsyStore.FileEntry(entry))
        {
            this.ShowWriteFailed();
            return;
        }

        IsyStore.AddCredits(IsyConfig.CreditsPerEntry);
        IsyApp app = IsyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.SetBanner("ENTRY FILED   PLUS " + IsyConfig.CreditsPerEntry.ToString() + " CREDITS");
        app.OpenMenu();
    }

    /// <summary>A write that did not land is said out loud. An entry the player believes was
    /// saved and was not is the worst thing a ledger can do.</summary>
    private void ShowWriteFailed()
    {
        if (this._card == null)
        {
            return;
        }

        this._card.Show("LEDGER WRITE FAILED", "THE ENTRY WAS NOT SAVED",
            new string[] { "TRY AGAIN", IsyConfig.MenuWord }, choice => this.HandleWriteFailed(choice));
    }

    private void HandleWriteFailed(int choice)
    {
        this._card.Hide();
        if (choice == 0)
        {
            this.FileEntry();
            return;
        }

        this.GoBack();
    }

    private int CurrentPin()
    {
        IsyApp app = IsyApp.Instance;
        int open = IsyStore.PinsOpen;
        int pin = app == null ? open - 1 : app.NextPin();
        return IsyConfig.ClampInt(pin, 0, IsyConfig.PinCount - 1);
    }

    // -- paint -----------------------------------------------------------------------------------

    private void Repaint()
    {
        this._dial.Repaint();
        int standard = IsyStore.Standard;
        int unit = IsyStore.Unit;
        IsyText.SetText(this._legend, IsySafety.Legend(standard, unit));
        IsyText.SetText(this._lengthValue, IsySafety.Length(this._length, unit));
        this._fileKey.SetUsable(this.Ready());
        this._fileKey.SetText(this.Ready() ? "FILE ENTRY" : "SET ICE AND WEATHER");
    }

    private void SlotHeading(RectTransform body, string text)
    {
        RectTransform rect = IsyUi.At(body, "SlotHeading", (CardWidth - 4f) * 0.5f, SlotHeadingY, CardWidth - 60f, 46f);
        IsyUi.Label(rect, this.Font(), text, IsyConfig.CaptionSize, IsyPalette.InkSoft);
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
