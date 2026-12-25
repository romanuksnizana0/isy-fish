using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The hub: a bento board of cold glass tiles over the frozen lake, and the one screen every
/// other screen comes back to.
///
/// It is rebuilt from the store on every activation rather than patched in place, because
/// almost everything on it can have changed while another panel was open - credits spent on
/// gear, a pin opened by an expedition, an entry filed. A screen assembled from the record
/// each time it is shown cannot drift out of step with it.
///
/// The three summary cards at the bottom carry the empty states. A fresh install has no
/// entries, no open pins and nothing logged, and each of those says so in words rather than
/// leaving a blank area that reads as a broken screen.
///
/// Nothing on this screen animates after its entry fade. The review capture decides a screen
/// has settled when the frame stops changing, so a decorative loop here would make every
/// step of the walk burn its whole settle budget.
/// </summary>
public sealed class IsyMenuView : MonoBehaviour
{
    private const float TileRadius = 26f;
    private const float BannerY = 300f;
    private const float BannerHeight = 120f;

    private RectTransform _frame;
    private RectTransform _banner;
    private float _bannerClock;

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
        this.TickBanner();
    }

    private void Release()
    {
        this._banner = null;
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
        this._frame = IsyWidgets.Backdrop(root, art.BgMain, 0.34f);
        this.BuildHeader();
        this.BuildRoutes();
        this.BuildWatchCard();
        this.BuildEntryCard();
        this.BuildPinCard();
        IsyWidgets.Note(this._frame, IsyConfig.Disclaimer, IsyConfig.FooterY);
        this.BuildBanner();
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

    // -- header -------------------------------------------------------------------------

    private void BuildHeader()
    {
        IsyArt art = IsyArt.Instance;
        RectTransform mark = IsyUi.At(this._frame, "Mark", IsyConfig.HubMarkX, IsyConfig.HeaderY,
            IsyConfig.HubMarkSize, IsyConfig.HubMarkSize);
        Image picture = IsyUi.Picture(mark, art == null ? null : art.Logo, Color.white);
        if (art == null || art.Logo == null)
        {
            picture.enabled = false;
            IsyWidgets.DrawRing(mark, IsyConfig.HubMarkSize * 0.8f, IsyPalette.Accent);
        }

        RectTransform badge = IsyUi.At(this._frame, "CreditsBadge", IsyConfig.HubCreditsX, IsyConfig.HeaderY,
            IsyConfig.HubCreditsWidth, IsyConfig.HubCreditsHeight);
        RectTransform body = IsyWidgets.Card(badge, IsyPalette.Raised);
        IsyWidgets.Readout(body, badge.sizeDelta - new Vector2(4f, 4f),
            IsyConfig.Credits, IsyStore.Credits.ToString(), IsyPalette.Navy);
    }

    // -- the six routes -------------------------------------------------------------------

    private void BuildRoutes()
    {
        this.BuildPrimaryTile();
        this.BuildRouteTile("ProgressTile", IsyConfig.HubSideX, IsyConfig.HubProgressY,
            IsyConfig.HubSideWidth, IsyConfig.HubSideHeight, "PROGRESS",
            IsyText.OutOf(IsyStore.PinsOpen, IsyConfig.PinCount) + " PINS", () => this.GoProgress());
        this.BuildRouteTile("CollectionTile", IsyConfig.HubSideX, IsyConfig.HubCollectionY,
            IsyConfig.HubSideWidth, IsyConfig.HubSideHeight, "COLLECTION",
            IsyText.OutOf(IsyStore.SpeciesLoggedCount(), IsyConfig.SpeciesCount) + " SPECIES", () => this.GoCollection());
        this.BuildRouteTile("LedgerTile", IsyConfig.CanvasHalf, IsyConfig.HubLedgerY,
            IsyConfig.HubWideWidth, IsyConfig.HubSideHeight, "LEDGER",
            "RECORD ICE, WEATHER, GEAR AND CATCH", () => this.GoLedger());
        this.BuildRouteTile("DailyTile", IsyConfig.HubTrioX(0), IsyConfig.HubTrioY,
            IsyConfig.HubTrioWidth, IsyConfig.HubSideHeight, "DAILY MODE",
            this.DailyLine(), () => this.GoDaily());
        this.BuildRouteTile("SettingsTile", IsyConfig.HubTrioX(1), IsyConfig.HubTrioY,
            IsyConfig.HubTrioWidth, IsyConfig.HubSideHeight, "SETTINGS",
            IsySafety.UnitWord(IsyStore.Unit), () => this.GoSettings());
        this.BuildRouteTile("HowToTile", IsyConfig.HubTrioX(2), IsyConfig.HubTrioY,
            IsyConfig.HubTrioWidth, IsyConfig.HubSideHeight, "HOW TO PLAY",
            "THE SIX STEPS", () => this.GoHowTo());
    }

    private string DailyLine()
    {
        if (IsyStore.DrillDoneToday())
        {
            return "FILED TODAY";
        }

        return "STREAK " + IsyStore.Streak.ToString();
    }

    /// <summary>
    /// The primary call to action, built out rather than taken from the key factory: it
    /// carries a drilled ring above its caption and the name of the pin it opens below, and
    /// a key whose caption is centred in the whole tile could hold none of that.
    /// </summary>
    private void BuildPrimaryTile()
    {
        IsyArt art = IsyArt.Instance;
        RectTransform rect = IsyUi.At(this._frame, "StartTile", IsyConfig.HubCtaX, IsyConfig.HubCtaY,
            IsyConfig.HubCtaWidth, IsyConfig.HubCtaHeight);
        IsyWidgets.Shadow(rect);
        IsyUi.Plate(rect, IsyUi.EnginePlate(), IsyPalette.WithAlpha(IsyPalette.Navy, 0.45f), TileRadius);
        RectTransform body = IsyUi.Stretch(rect, "Body", 3f, 3f, 3f, 3f);
        IsyUi.Plate(body, IsyUi.EnginePlate(), IsyPalette.Accent, TileRadius - 2f);
        RectTransform frost = IsyUi.Stretch(body, "Frost", 0f, 0f, 0f, 0f);
        Image grain = IsyUi.Backdrop(frost, art == null ? null : art.ButtonRect, IsyPalette.WithAlpha(Color.white, 0.14f));
        grain.enabled = art != null && art.ButtonRect != null;
        IsyUi.TopWash(body, IsyPalette.Plate, IsyConfig.HubCtaHeight * 0.4f, 0.45f);

        RectTransform ring = IsyUi.At(body, "StartRing", IsyConfig.HubCtaWidth * 0.5f - 3f, 108f, 120f, 120f);
        IsyWidgets.DrawRing(ring, 112f, IsyPalette.Ink);

        RectTransform label = IsyUi.At(body, "StartLabel", IsyConfig.HubCtaWidth * 0.5f - 3f, 236f, IsyConfig.HubCtaWidth - 60f, 104f);
        IsyUi.Label(label, this.Font(), IsyText.Lines("START", "EXPEDITION"), IsyConfig.CtaSize, IsyPalette.Ink);

        RectTransform sub = IsyUi.At(body, "StartSub", IsyConfig.HubCtaWidth * 0.5f - 3f, 330f, IsyConfig.HubCtaWidth - 60f, 52f);
        IsyUi.Label(sub, this.Font(), IsyConfig.Pin(this.NextPin()), IsyConfig.CaptionSize, IsyPalette.Ink);

        IsyWidgets.HitArea(rect, 0, () => this.GoExpedition());
    }

    private void BuildRouteTile(string name, float centreX, float centreY, float width, float height,
                                string title, string value, System.Action handler)
    {
        RectTransform rect = IsyUi.At(this._frame, name, centreX, centreY, width, height);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        IsyUi.Cracks(body, width * 0.3f, IsyPalette.WithAlpha(IsyPalette.Navy, 0.12f));

        RectTransform titleRect = IsyUi.At(body, "RouteTitle", width * 0.5f - 2f, 56f, width - 44f, 54f);
        IsyUi.Label(titleRect, this.Font(), title, IsyConfig.BodySize + 6f, IsyPalette.Ink);

        RectTransform valueRect = IsyUi.At(body, "RouteValue", width * 0.5f - 2f, 124f, width - 44f, 50f);
        IsyUi.Label(valueRect, this.Font(), value, IsyConfig.CaptionSize, IsyPalette.InkSoft);

        IsyWidgets.HitArea(rect, 0, handler);
    }

    // -- the three summary cards ------------------------------------------------------------

    /// <summary>The ice watch: the last thickness filed, the band it falls in under the
    /// standard in force, and which standard that is. A fresh install says so instead of
    /// showing a zero.</summary>
    private void BuildWatchCard()
    {
        RectTransform rect = IsyUi.At(this._frame, "WatchCard", IsyConfig.CanvasHalf, IsyConfig.HubWatchY,
            IsyConfig.HubWideWidth, IsyConfig.HubWatchHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        float centre = IsyConfig.HubWideWidth * 0.5f - 2f;

        RectTransform heading = IsyUi.At(body, "WatchHeading", centre, 48f, IsyConfig.HubWideWidth - 60f, 48f);
        IsyUi.Label(heading, this.Font(), "ICE WATCH", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        IsyEntry latest = IsyStore.Entry(0);
        if (latest == null)
        {
            RectTransform empty = IsyUi.At(body, "WatchEmpty", centre, 170f, IsyConfig.HubWideWidth - 80f, 110f);
            IsyUi.Label(empty, this.Font(), IsyConfig.EmptyEntries, IsyConfig.BodySize, IsyPalette.InkSoft);
            return;
        }

        int unit = IsyStore.Unit;
        int standard = IsyStore.Standard;
        int band = IsySafety.Band(latest.ThicknessCm, standard);

        RectTransform value = IsyUi.At(body, "WatchValue", 250f, 150f, 420f, 110f);
        IsyUi.Label(value, this.Font(), IsySafety.Measure(latest.ThicknessCm, unit), IsyConfig.HeroSize, IsyPalette.Ink);

        RectTransform chip = IsyUi.At(body, "WatchBand", 720f, 140f, 300f, 86f);
        IsyUi.Plate(chip, IsyUi.EnginePlate(), IsyPalette.WithAlpha(IsyPalette.Band(band), 0.3f), IsyWidgets.ChipRadius);
        IsyUi.Caption(chip, this.Font(), IsySafety.BandWord(band), IsyConfig.BodySize, IsyPalette.BandText(band), 18f);

        RectTransform standardLine = IsyUi.At(body, "WatchStandard", centre, 226f, IsyConfig.HubWideWidth - 60f, 46f);
        IsyUi.Label(standardLine, this.Font(), IsySafety.StandardWord(standard) + " STANDARD   " + IsySafety.Legend(standard, unit),
            IsyConfig.CaptionSize, IsyPalette.InkSoft);
    }

    private void BuildEntryCard()
    {
        RectTransform rect = IsyUi.At(this._frame, "EntryCard", IsyConfig.CanvasHalf, IsyConfig.HubEntryY,
            IsyConfig.HubWideWidth, IsyConfig.HubEntryHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        float centre = IsyConfig.HubWideWidth * 0.5f - 2f;

        RectTransform heading = IsyUi.At(body, "EntryHeading", centre, 48f, IsyConfig.HubWideWidth - 60f, 48f);
        IsyUi.Label(heading, this.Font(), "LAST ENTRY", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        IsyEntry latest = IsyStore.Entry(0);
        if (latest == null)
        {
            RectTransform empty = IsyUi.At(body, "EntryEmpty", centre, 190f, IsyConfig.HubWideWidth - 80f, 120f);
            IsyUi.Label(empty, this.Font(), IsyConfig.EmptyEntries, IsyConfig.BodySize, IsyPalette.InkSoft);
            return;
        }

        RectTransform where = IsyUi.At(body, "EntryWhere", centre, 118f, IsyConfig.HubWideWidth - 60f, 60f);
        IsyUi.Label(where, this.Font(), IsyText.DayStamp(latest.Day) + "   " + IsyConfig.Pin(latest.Pin) +
            "   " + IsyConfig.Weather(latest.Weather), IsyConfig.BodySize, IsyPalette.Ink);

        RectTransform gear = IsyUi.At(body, "EntryGear", centre, 184f, IsyConfig.HubWideWidth - 60f, 54f);
        IsyUi.Label(gear, this.Font(), latest.GearLine(), IsyConfig.CaptionSize, IsyPalette.InkSoft);

        RectTransform catchLine = IsyUi.At(body, "EntryCatch", centre, 250f, IsyConfig.HubWideWidth - 60f, 58f);
        IsyUi.Label(catchLine, this.Font(), latest.CatchLine(IsyStore.Unit), IsyConfig.BodySize, IsyPalette.Navy);
    }

    /// <summary>The pin the next expedition opens, with the six checklist chips of the field
    /// that is waiting. The strip is drawn from the layout the generator would hand out, so
    /// the hub is telling the truth about the job rather than showing a decoration.</summary>
    private void BuildPinCard()
    {
        RectTransform rect = IsyUi.At(this._frame, "PinCard", IsyConfig.CanvasHalf, IsyConfig.HubPinY,
            IsyConfig.HubWideWidth, IsyConfig.HubPinHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Surface);
        float centre = IsyConfig.HubWideWidth * 0.5f - 2f;

        RectTransform heading = IsyUi.At(body, "PinHeading", centre, 48f, IsyConfig.HubWideWidth - 60f, 48f);
        IsyUi.Label(heading, this.Font(), "NEXT PIN", IsyConfig.CaptionSize, IsyPalette.InkSoft);

        int pin = this.NextPin();
        RectTransform name = IsyUi.At(body, "PinName", centre, 116f, IsyConfig.HubWideWidth - 60f, 64f);
        IsyUi.Label(name, this.Font(), IsyConfig.Pin(pin) + "   -   " + IsyPin.RegionLine(pin), IsyConfig.BodySize + 6f, IsyPalette.Ink);

        RectTransform strip = IsyUi.At(body, "PinStrip", centre, 200f, IsyConfig.HubWideWidth - 80f, 86f);
        IsyLayout preview = IsyGenerator.Build(pin, this.PreviewAttempt());
        for (int i = 0; i < preview.Steps.Length; i++)
        {
            float pitch = (IsyConfig.HubWideWidth - 110f) / IsyConfig.StepCount;
            float x = (IsyConfig.HubWideWidth - 80f) * 0.5f + (i - (IsyConfig.StepCount - 1) * 0.5f) * pitch;
            RectTransform chip = IsyUi.At(strip, "PinChip" + i.ToString(), x, 43f, pitch - 12f, 76f);
            IsyUi.Plate(chip, IsyUi.EnginePlate(), IsyPalette.Raised, IsyWidgets.ChipRadius);
            IsyUi.Caption(chip, this.Font(), preview.Steps[i].Caption(), IsyConfig.MicroSize - 4f, IsyPalette.InkSoft, 8f);
        }

        RectTransform note = IsyUi.At(body, "PinNote", centre, 272f, IsyConfig.HubWideWidth - 60f, 48f);
        IsyUi.Label(note, this.Font(), IsyPin.AllWorked(IsyStore.PinsOpen) ? "EVERY PIN IS OPEN - WORK ANY OF THEM AGAIN" : IsyConfig.EmptyPins,
            IsyConfig.CaptionSize, IsyPalette.InkSoft);
    }

    /// <summary>The attempt the preview is drawn with: the one the expedition would really
    /// open on, so the chips on the hub are the chips the player meets.</summary>
    private int PreviewAttempt()
    {
        IsyApp app = IsyApp.Instance;
        return app == null ? 1 : app.Attempt + 1;
    }

    private int NextPin()
    {
        IsyApp app = IsyApp.Instance;
        return app == null ? IsyPin.NextPin(IsyStore.PinsOpen - 1) : app.NextPin();
    }

    // -- the confirmation banner --------------------------------------------------------------

    /// <summary>A one-shot banner the ledger leaves behind when an entry is filed. It is the
    /// LAST child of the frame, so it is drawn over the tiles it briefly covers, and it is
    /// gone again before the screen is next read.</summary>
    private void BuildBanner()
    {
        IsyApp app = IsyApp.Instance;
        if (app == null)
        {
            return;
        }

        string line = app.TakeBanner();
        if (line == null || line.Length == 0)
        {
            return;
        }

        this._banner = IsyUi.At(this._frame, "Banner", IsyConfig.CanvasHalf, BannerY, IsyConfig.HubWideWidth, BannerHeight);
        RectTransform body = IsyWidgets.Card(this._banner, IsyPalette.WithAlpha(IsyPalette.Safe, 0.9f));
        IsyUi.Caption(body, this.Font(), line, IsyConfig.BodySize + 4f, IsyPalette.Ink, 28f);
        this._bannerClock = IsyConfig.BannerSeconds;
        this._banner.SetAsLastSibling();
    }

    private void TickBanner()
    {
        if (this._banner == null)
        {
            return;
        }

        this._bannerClock -= Time.unscaledDeltaTime;
        if (this._bannerClock > 0f)
        {
            return;
        }

        this.DropBanner();
    }

    private void DropBanner()
    {
        GameObject host = this._banner.gameObject;
        this._banner = null;
        host.SetActive(false);
        Object.Destroy(host);
    }

    // -- routes ------------------------------------------------------------------------------

    private TMP_FontAsset Font()
    {
        IsyArt art = IsyArt.Instance;
        return art == null ? null : art.Font;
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

    private void GoLedger()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenLedger();
        }
    }

    private void GoProgress()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenProgress();
        }
    }

    private void GoCollection()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenCollection();
        }
    }

    private void GoDaily()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenDaily();
        }
    }

    private void GoSettings()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenSettings();
        }
    }

    private void GoHowTo()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenHowTo();
        }
    }
}
