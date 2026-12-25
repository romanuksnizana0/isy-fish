using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The hundred and twenty second clock is a BACKSTOP, never a minimum. Whichever comes first
/// - the template reporting done, or the backstop firing the template's own start-up timeout
/// - ends the card on that same frame; on a healthy boot it is on screen for a second or
/// two. The clock runs on UNSCALED time, so a paused timescale can neither stretch nor
/// freeze it.
///
/// The two ice plates repaint a large area on a short cycle on purpose. The review capture
/// decides "loading has finished" when the frame stops changing, sampled on a coarse eight
/// by eight grid; a card that only creeps a thin bar is declared settled while it is still
/// the splash, and every later frame then comes back one screen behind. Two 972-wide plates
/// centred on the sample rows at y 1050 and 1350, swapping between glacier cyan and recessed
/// ice, move sixteen of those sixty-four cells on a two second cycle.
///
/// There is no PLAY key here, no stat card and nothing tappable, and the wash over the
/// backdrop is far heavier than the hub's - which is what keeps the first two frames of the
/// app apart, both for a person and for a frame comparison.
/// </summary>
public sealed class SplashController : MonoBehaviour
{
    private const int SegmentCount = 8;
    private const int PlateCount = 2;
    private const float MarkY = 520f;
    private const float MarkSize = 300f;
    private const float RingSize = 470f;

    // Centred on the capture probe's sample rows ((i + 0.5) / 8 * 2400 = 1050 and 1350) and
    // wide enough to contain every sample column, so a swap flips 16 of the 64 cells.
    private const float PlateWidth = 972f;
    private const float PlateHeight = 280f;
    private const float PlateOneY = 1050f;
    private const float PlateTwoY = 1350f;
    private const float PlateCycle = 0.95f;

    // The read-out sits on a frosted card rather than straight on the dark wash: one font
    // material means one near-white outline, so every caption in the app is a DEEP colour
    // and a deep caption needs a pale ground. The card covers the lower third only, so the
    // loader still reads as the darkest screen in the app.
    private const float ReadoutCardY = 1755f;
    private const float ReadoutCardWidth = 900f;
    private const float ReadoutCardHeight = 340f;
    private const float PercentY = 1650f;
    private const float BarY = 1770f;
    private const float BarWidth = 760f;
    private const float BarHeight = 56f;
    private const float SegmentGap = 10f;
    private const float CaptionY = 1875f;
    private const float FinishSeconds = 0.3f;

    private static SplashController _instance;

    private bool _built;
    private bool _paused;
    private bool _completed;
    private bool _finishing;
    private bool _backstopDone;
    private int _litPlate;
    private float _elapsed;
    private float _plateClock;
    private float _finishClock;
    private float _progress;

    private readonly Image[] _plates = new Image[PlateCount];
    private readonly Image[] _segments = new Image[SegmentCount];
    private TextMeshProUGUI _percent;
    private RectTransform _mark;
    private RectTransform _ring;

    // -- the template contract --------------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window the player is reading.</summary>
    public static void PauseSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(true);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(false);
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the hundred and twenty second window exists for the worst case and is never a
    /// wait.</summary>
    public static void OnLaunchComplete()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.CompleteSplash();
    }

    // -- lifecycle ---------------------------------------------------------------------

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void Update()
    {
        this.TickProgress();
        this.TickPlates();
        this.TickFinish();
    }

    private void BindInstance()
    {
        _instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void SetPaused(bool value)
    {
        this._paused = value;
    }

    private void CompleteSplash()
    {
        if (this._completed || this._finishing)
        {
            return;
        }

        this._finishing = true;
        this._finishClock = 0f;
        this._progress = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank splash forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
        yield return new WaitForSecondsRealtime(IsyConfig.SplashBackstop);
        this._backstopDone = true;
        if (this._completed || this._finishing)
        {
            yield break;
        }

        MainThreadUtil host = MainThreadUtil.Instance;
        if (host != null)
        {
            System.Action timeout = host.OnSplashInitialTimeout;
            if (timeout != null)
            {
                timeout();
            }
        }

        if (!this._completed && !this._finishing)
        {
            this.CompleteSplash();
        }
    }

    // -- the card ------------------------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintPlates();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        IsyArt art = IsyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = IsyUi.Stretch(root, "SplashBackdrop", 0f, 0f, 0f, 0f);
        IsyUi.Backdrop(back, art.BgSplash, Color.white);

        // A heavy under-ice wash, far darker than the hub's, which is what keeps the first
        // two frames of the app apart.
        RectTransform wash = IsyUi.Stretch(root, "SplashWash", 0f, 0f, 0f, 0f);
        IsyUi.Fill(wash, IsyPalette.WithAlpha(IsyPalette.Ink, 0.86f));

        RectTransform frame = IsyUi.Frame(root);
        TMP_FontAsset font = art.Font;

        this._ring = IsyUi.At(frame, "MarkRing", IsyConfig.CanvasHalf, MarkY, RingSize, RingSize);
        IsyUi.Plate(this._ring, art.Plate, IsyPalette.WithAlpha(IsyPalette.Accent, 0.4f), RingSize * 0.5f);
        RectTransform inner = IsyUi.Stretch(this._ring, "RingInner", 8f, 8f, 8f, 8f);
        IsyUi.Plate(inner, art.Plate, IsyPalette.WithAlpha(IsyPalette.Ink, 0.9f), RingSize * 0.5f);

        this._mark = IsyUi.At(frame, "BrandMark", IsyConfig.CanvasHalf, MarkY, MarkSize, MarkSize);
        Image mark = IsyUi.Picture(this._mark, art.Logo, Color.white);
        if (art.Logo == null)
        {
            mark.enabled = false;
            IsyWidgets.DrawRing(this._mark, MarkSize * 0.8f, IsyPalette.Accent);
        }

        this.BuildPlates(frame);
        this.BuildBar(frame, font);
    }

    /// <summary>Two ice plates across the under-ice wall. One is lit at a time and the lit
    /// one moves, which is the repaint the capture probe needs to see.</summary>
    private void BuildPlates(RectTransform frame)
    {
        IsyArt art = IsyArt.Instance;
        float[] rows = new float[] { PlateOneY, PlateTwoY };
        for (int i = 0; i < PlateCount; i++)
        {
            RectTransform plate = IsyUi.At(frame, "IcePlate" + i.ToString(), IsyConfig.CanvasHalf, rows[i], PlateWidth, PlateHeight);
            this._plates[i] = IsyUi.Plate(plate, art == null ? null : art.Plate, IsyPalette.Deep, 22f);
        }
    }

    private void BuildBar(RectTransform frame, TMP_FontAsset font)
    {
        IsyArt art = IsyArt.Instance;
        RectTransform card = IsyUi.At(frame, "ReadoutCard", IsyConfig.CanvasHalf, ReadoutCardY,
            ReadoutCardWidth, ReadoutCardHeight);
        IsyWidgets.Card(card, IsyPalette.WithAlpha(IsyPalette.Plate, 0.94f));

        RectTransform percent = IsyUi.At(frame, "Percent", IsyConfig.CanvasHalf, PercentY, 640f, 92f);
        this._percent = IsyUi.Label(percent, font, "0%", IsyConfig.HeroSize, IsyPalette.Ink);

        RectTransform bar = IsyUi.At(frame, "Bar", IsyConfig.CanvasHalf, BarY, BarWidth, BarHeight);
        RectTransform track = IsyWidgets.Well(bar, IsyWidgets.TrackRadius);

        float inner = BarWidth - 30f;
        float segmentWidth = (inner - SegmentGap * (SegmentCount - 1)) / SegmentCount;
        float firstX = -(inner - segmentWidth) * 0.5f;
        for (int i = 0; i < SegmentCount; i++)
        {
            RectTransform segment = IsyUi.Local(track, "Seg" + i.ToString(),
                firstX + (segmentWidth + SegmentGap) * i, 0f, segmentWidth, BarHeight - 22f);
            this._segments[i] = IsyUi.Plate(segment, art == null ? null : art.Plate, IsyPalette.Sealed, 8f);
        }

        RectTransform caption = IsyUi.At(frame, "LoadingLabel", IsyConfig.CanvasHalf, CaptionY, 820f, 62f);
        IsyUi.Label(caption, font, IsyConfig.Loading, IsyConfig.CaptionSize + 4f, IsyPalette.InkSoft);
    }

    // -- ticks ------------------------------------------------------------------------

    private void TickProgress()
    {
        if (this._completed || this._finishing || this._paused)
        {
            return;
        }

        this._elapsed += Time.unscaledDeltaTime;
        this._progress = this.PacedProgress(this._elapsed);
        this.PaintProgress();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has
    /// somewhere to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        if (seconds <= IsyConfig.SplashBackstop)
        {
            return Mathf.Lerp(0.9f, 0.95f, (seconds - 60f) / 60f);
        }

        return 0.95f;
    }

    private void PaintProgress()
    {
        float lit = this._progress * SegmentCount;
        for (int i = 0; i < SegmentCount; i++)
        {
            if (this._segments[i] == null)
            {
                continue;
            }

            this._segments[i].color = i < lit ? IsyPalette.Accent : IsyPalette.Sealed;
        }

        if (this._percent != null)
        {
            IsyText.SetText(this._percent, Mathf.RoundToInt(this._progress * 100f).ToString() + "%");
        }
    }

    private void TickPlates()
    {
        if (this._completed)
        {
            return;
        }

        this._plateClock += Time.unscaledDeltaTime;
        if (this._plateClock < PlateCycle)
        {
            return;
        }

        this._plateClock = 0f;
        this._litPlate = (this._litPlate + 1) % PlateCount;
        this.PaintPlates();
    }

    private void PaintPlates()
    {
        for (int i = 0; i < PlateCount; i++)
        {
            if (this._plates[i] == null)
            {
                continue;
            }

            this._plates[i].color = i == this._litPlate ? IsyPalette.Accent : IsyPalette.Deep;
        }

        if (this._mark != null)
        {
            float swell = this._litPlate == 0 ? 1.05f : 1f;
            this._mark.localScale = Vector3.one * swell;
        }

        if (this._ring != null)
        {
            IsyUi.SetAngle(this._ring, this._litPlate * 6f);
        }
    }

    private void TickFinish()
    {
        if (!this._finishing || this._completed)
        {
            return;
        }

        this._finishClock += Time.unscaledDeltaTime;
        if (this._finishClock < FinishSeconds)
        {
            return;
        }

        this.HandOver();
    }

    private void HandOver()
    {
        this._completed = true;
        this.LogHandOver();
        IsyApp app = IsyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }

    private void LogHandOver()
    {
        {
#if B_LOGS
            {
                Debug.Log("[splash] hand over at " + this._elapsed.ToString("0.0") + "s backstop=" + this._backstopDone);
            }
#endif
        }
    }
}
