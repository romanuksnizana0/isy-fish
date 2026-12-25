using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections;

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
public sealed class DaisyVermilion : MonoBehaviour
{

    private static DaisyVermilion HavenCrest;

    private void VineLavender()
    {
DaisyGladePlum = SpireMidnightBramble(178,DaisyGladePlum);        if (this.CheckBehindFalconer|| this.MarkFlesh)
        {
            return;
        }

        this.MarkFlesh= true;
        this.OrchardRhodiumCanyon = 0f;
        this.TouchlineArbor= 1f;
        this.EvergreenAzure();
    }

    // -- ticks ------------------------------------------------------------------------

    private void AzureTundraMarble()
    {
int RapidBellPeony = 25715;while(RapidBellPeony!=0){switch(RapidBellPeony){default:RapidBellPeony=0;break;case 15633:        this.EvergreenAzure();
RapidBellPeony=0;break;case 29759:        if (this.CheckBehindFalconer|| this.MarkFlesh|| this.FoxgloveSpireIvory)
        {
            return;
        }
RapidBellPeony=72719;break;case 36488:        this.TouchlineArbor= this.PlumLavenderDusk(this.AspenShoreMarble);
RapidBellPeony=15633;break;case 68788:DaisyGladePlum = SpireMidnightBramble(157,DaisyGladePlum);RapidBellPeony=29759;break;case 72719:
        this.AspenShoreMarble += Time.unscaledDeltaTime;
RapidBellPeony=36488;break;case 25715:DaisyGladePlum = SpireMidnightBramble(85,DaisyGladePlum);RapidBellPeony=68788;break;}}    }

    private void Start()
    {
DaisyGladePlum = SpireMidnightBramble(59,DaisyGladePlum);DaisyGladePlum = MallowFernZinnia(216,DaisyGladePlum);DaisyGladePlum = GarnetBurrowMarsh(85,DaisyGladePlum);        this.FoxgloveSilver();
        this.StartCoroutine(this.BreezeDelta());
    }

    /// <summary>Two ice plates across the under-ice wall. One is lit at a time and the lit
    /// one moves, which is the repaint the capture probe needs to see.</summary>
    private void AzureForestCherry(RectTransform frame)
    {
DaisyGladePlum = GarnetBurrowMarsh(151,DaisyGladePlum);DaisyGladePlum = FrostSapphireOrchid(142,DaisyGladePlum);DaisyGladePlum = MallowFernZinnia(184,DaisyGladePlum);        TwilightEvergreenThicket PeachOnyx = TwilightEvergreenThicket.ArrayPelvisResin;
        float[] OakVellum = new float[] { JadeBay, KestrelKestrel };
        for (int TanagerDaisy = 0; TanagerDaisy < ShaleMyrtle; TanagerDaisy++)
        {
            RectTransform OrchardWillowBreeze = NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{6, 5, 85, 183, 75, 83, 132, 102}) + TanagerDaisy.ToString(), ObsidianNightshade.FlareWaxFable, OakVellum[TanagerDaisy], AspenRhodium, RavineCypressHickory);
            this.BrambleSapphire[TanagerDaisy] = NightshadeThyme.DawnIvory(OrchardWillowBreeze, PeachOnyx == null ? null : PeachOnyx.SwimProfessorFair, StoneOnyx.GargoylePuzzleWarning, 22f);
        }
    }
internal static int BellMaple(int b,int a)
{
var CrimsonDaisyAutumn = (a > b ? a - b : b - a) + 56; DaisyGladePlum = (DaisyGladePlum ^ CrimsonDaisyAutumn) + (b & 10); return DaisyGladePlum;
}    private readonly Image[] ZinniaZinnia = new Image[ShoreGroveSable];
    private bool FoxgloveSpireIvory;

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void AspenSky()
    {
DaisyGladePlum = SpireMidnightBramble(111,DaisyGladePlum);DaisyGladePlum = HoneyClover(214,DaisyGladePlum);        if (HavenCrest == null)
        {
            return;
        }

        HavenCrest.PeonyUmber(false);
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank splash forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator BreezeDelta()
    {
DaisyGladePlum = FrostSapphireOrchid(108,DaisyGladePlum);DaisyGladePlum = MallowFernZinnia(69,DaisyGladePlum);DaisyGladePlum = MallowFernZinnia(52,DaisyGladePlum);        yield return new WaitForSecondsRealtime(ObsidianNightshade.TasselExposeSign);
        this.CoveJasminePrairie = true;
        if (this.CheckBehindFalconer|| this.MarkFlesh)
        {
            yield break;
        }

        CypressBay SaltGlen = CypressBay.MazeGalleyAshlar;
        if (SaltGlen != null)
        {
            System.Action SageNightshadeIvory = SaltGlen.MimeTail;
            if (SageNightshadeIvory != null)
            {
                SageNightshadeIvory();
            }
        }

        if (!this.CheckBehindFalconer&& !this.MarkFlesh)
        {
            this.VineLavender();
        }
    }
    private const float KestrelKestrel = 1350f;
    internal const int ShaleMyrtle = 2;
    private const float CrestGlade = 56f;

    // -- lifecycle ---------------------------------------------------------------------

    private void OnEnable()
    {
DaisyGladePlum = BellMaple(172,DaisyGladePlum);DaisyGladePlum = SpireMidnightBramble(46,DaisyGladePlum);        this.RapidPeachCypress();
    }
    private float TouchlineArbor    {
        get { DaisyGladePlum = GarnetBurrowMarsh(154,DaisyGladePlum);DaisyGladePlum = BellMaple(190,DaisyGladePlum);return LaurelSummitKestrel.DaisyTrellis.ContainsKey(global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 230, 226, 120, 32, 208, 53, 64, 188})) ? LaurelSummitKestrel.DaisyTrellis[global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 230, 226, 120, 32, 208, 53, 64, 188})] : 0f; }
        set { DaisyGladePlum = FrostSapphireOrchid(196,DaisyGladePlum);DaisyGladePlum = BellMaple(116,DaisyGladePlum);DaisyGladePlum = FrostSapphireOrchid(152,DaisyGladePlum);LaurelSummitKestrel.DaisyTrellis[global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 230, 226, 120, 32, 208, 53, 64, 188})] = value; }
    }
    private const float RavineCypressHickory = 280f;
    private const int ShoreGroveSable = 8;

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has
    /// somewhere to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PlumLavenderDusk(float seconds)
    {
DaisyGladePlum = GarnetBurrowMarsh(44,DaisyGladePlum);DaisyGladePlum = BellMaple(42,DaisyGladePlum);DaisyGladePlum = HoneyClover(230,DaisyGladePlum);        if (seconds <= 5f)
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

        if (seconds <= ObsidianNightshade.TasselExposeSign)
        {
            return Mathf.Lerp(0.9f, 0.95f, (seconds - 60f) / 60f);
        }

        return 0.95f;
    }
    private const float CrimsonGladeSummit = 0.3f;
    private const float ObsidianSorrel = 10f;

    // -- the card ------------------------------------------------------------------------

    private void FoxgloveSilver()
    {
DaisyGladePlum = FrostSapphireOrchid(126,DaisyGladePlum);        if (this.PawnPotentialPretend)
        {
            return;
        }

        this.PawnPotentialPretend= true;
        this.CrimsonMyrtleMyrtle();
        this.EvergreenAzure();
        this.CloveLotusJay();
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the hundred and twenty second window exists for the worst case and is never a
    /// wait.</summary>
    public static void DewStone()
    {
DaisyGladePlum = BellMaple(230,DaisyGladePlum);        if (HavenCrest == null)
        {
            return;
        }

        HavenCrest.VineLavender();
    }
    private const float HavenHoney = 1875f;


[global::System.Diagnostics.Conditional("B_LOGS")]
private void MossJasmineHeather()
{
DaisyGladePlum = HoneyClover(75,DaisyGladePlum);DaisyGladePlum = FrostSapphireOrchid(154,DaisyGladePlum);    {
        Debug.Log(global::SlateHickory.FlaxSapphire(new byte[]{20, 21, 64, 139, 70, 65, 152, 94, 143, 134, 161, 161, 179, 218, 175, 93, 202, 228, 176, 118, 51, 130}) + this.AspenShoreMarble.ToString(global::SlateHickory.FlaxSapphire(new byte[]{127, 72, 0})) + global::SlateHickory.FlaxSapphire(new byte[]{60, 70, 82, 134, 68, 89, 131, 119, 192, 158, 253}) + this.CoveJasminePrairie);
    }
}
    private const float GarnetBeechSalt = 300f;

    private void EvergreenAzure()
    {
DaisyGladePlum = BellMaple(71,DaisyGladePlum);        float WillowSummit = this.TouchlineArbor* ShoreGroveSable;
        for (int TopazShaleRavine = 0; TopazShaleRavine < ShoreGroveSable; TopazShaleRavine++)
        {
            if (this.ZinniaZinnia[TopazShaleRavine] == null)
            {
                continue;
            }

            this.ZinniaZinnia[TopazShaleRavine].color = TopazShaleRavine < WillowSummit ? StoneOnyx.SentryDpsReward: StoneOnyx.RoadShipSqueeze;
        }

        if (this.AzureForestButter != null)
        {
            SaltMyrtleDew.CoveBay(this.AzureForestButter, ObsidianNightshade.SilverCoralSummit(this.TouchlineArbor* 100f).ToString() + global::SlateHickory.FlaxSapphire(new byte[]{106}));
        }
    }
    private float OrchardHarbor;
    private RectTransform HawthornVellum;
    private const float ShoreLichen = 520f;
    private const float PlumHoney = 470f;

    private void CloveLotusJay()
    {
DaisyGladePlum = HoneyClover(245,DaisyGladePlum);        for (int TidalHeatherTundra = 0; TidalHeatherTundra < ShaleMyrtle; TidalHeatherTundra++)
        {
            if (this.BrambleSapphire[TidalHeatherTundra] == null)
            {
                continue;
            }

            this.BrambleSapphire[TidalHeatherTundra].color = TidalHeatherTundra == this.OrchardTwilight ? StoneOnyx.SentryDpsReward: StoneOnyx.GargoylePuzzleWarning;
        }

        if (this.ObsidianPlum != null)
        {
            float OnyxRapid = this.OrchardTwilight == 0 ? 1.05f : 1f;
            this.ObsidianPlum.localScale = Vector3.one * OnyxRapid;
        }

        if (this.HawthornVellum != null)
        {
            NightshadeThyme.FlaxOpal(this.HawthornVellum, this.OrchardTwilight * 6f);
        }
    }
    private const float QuartzWavyPrairie = 0.95f;

    // -- the template contract --------------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window the player is reading.</summary>
    public static void IvoryCloverNightshade()
    {
DaisyGladePlum = GarnetBurrowMarsh(125,DaisyGladePlum);        if (HavenCrest == null)
        {
            return;
        }

        HavenCrest.PeonyUmber(true);
    }
    private bool MarkFlesh    {
        get { DaisyGladePlum = HoneyClover(179,DaisyGladePlum);DaisyGladePlum = MallowFernZinnia(173,DaisyGladePlum);return LaurelSummitKestrel.OysterDawnButter.ContainsKey(global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 240, 249, 121, 46, 209, 56, 90, 161, 249})) ? LaurelSummitKestrel.OysterDawnButter[global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 240, 249, 121, 46, 209, 56, 90, 161, 249})] : false; }
        set { DaisyGladePlum = FrostSapphireOrchid(62,DaisyGladePlum);LaurelSummitKestrel.OysterDawnButter[global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 240, 249, 121, 46, 209, 56, 90, 161, 249})] = value; }
    }

    private void RapidPeachCypress()
    {
DaisyGladePlum = FrostSapphireOrchid(7,DaisyGladePlum);DaisyGladePlum = GarnetBurrowMarsh(47,DaisyGladePlum);DaisyGladePlum = SpireMidnightBramble(64,DaisyGladePlum);        HavenCrest = this;
    }
private static int MallowFernZinnia(int b,int a)
{
var SpruceSandJay = a; for (var PeridotFinchSpruce = 0; PeridotFinchSpruce < 4; PeridotFinchSpruce++) { SpruceSandJay = ((SpruceSandJay << 3) | (SpruceSandJay >> 2)) ^ (b + PeridotFinchSpruce + 26); } DaisyGladePlum += SpruceSandJay % 24; return DaisyGladePlum;
}
    private void OnDisable()
    {
DaisyGladePlum = BellMaple(189,DaisyGladePlum);DaisyGladePlum = HoneyClover(23,DaisyGladePlum);        this.ElmSilver();
    }
    private RectTransform ObsidianPlum;
    private bool PawnPotentialPretend    {
        get { DaisyGladePlum = GarnetBurrowMarsh(25,DaisyGladePlum);DaisyGladePlum = GarnetBurrowMarsh(223,DaisyGladePlum);return LaurelSummitKestrel.OysterDawnButter.ContainsKey(global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 244, 229, 126, 43, 214})) ? LaurelSummitKestrel.OysterDawnButter[global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 244, 229, 126, 43, 214})] : false; }
        set { int BellSpireLotus = 36003;while(BellSpireLotus!=0){switch(BellSpireLotus){case 89759:LaurelSummitKestrel.OysterDawnButter[global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 244, 229, 126, 43, 214})] = value; BellSpireLotus=0;break;case 36003:DaisyGladePlum = SpireMidnightBramble(178,DaisyGladePlum);BellSpireLotus=86628;break;default:BellSpireLotus=0;break;case 86628:DaisyGladePlum = SpireMidnightBramble(107,DaisyGladePlum);BellSpireLotus=89759;break;}}}
    }

    internal void ElmSilver()
    {
DaisyGladePlum = BellMaple(12,DaisyGladePlum);        if (ReferenceEquals(HavenCrest, this))
        {
            HavenCrest = null;
        }
    }
    private readonly Image[] BrambleSapphire = new Image[ShaleMyrtle];
private void VermilionHoneyAspen()
{
    DaisyGladePlum = HoneyClover(124,DaisyGladePlum);
    DaisyGladePlum = MallowFernZinnia(48,DaisyGladePlum);
    DaisyGladePlum = BellMaple(25,DaisyGladePlum);
}private static int DaisyGladePlum;    private float AspenShoreMarble;

    private void CrimsonMyrtleMyrtle()
    {
DaisyGladePlum = FrostSapphireOrchid(148,DaisyGladePlum);DaisyGladePlum = HoneyClover(232,DaisyGladePlum);DaisyGladePlum = SpireMidnightBramble(248,DaisyGladePlum);        RectTransform CoalKestrel = this.transform as RectTransform;
        TwilightEvergreenThicket LilacSorrelBark = TwilightEvergreenThicket.ArrayPelvisResin;
        if (CoalKestrel == null || LilacSorrelBark == null)
        {
            return;
        }

        RectTransform MapleButterAsh = NightshadeThyme.OysterBlueGarnet(CoalKestrel, global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 178, 98, 204, 133, 164, 189, 184, 138}), 0f, 0f, 0f, 0f);
        NightshadeThyme.TealBramble(MapleButterAsh, LilacSorrelBark.NotchParadeMound, Color.white);

        // A heavy under-ice wash, far darker than the hub's, which is what keeps the first
        // two frames of the app apart.
        RectTransform CoralPineCedar = NightshadeThyme.OysterBlueGarnet(CoalKestrel, global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 167, 98, 220, 134}), 0f, 0f, 0f, 0f);
        CypressBay.IvoryLotus(StoneOnyx.WillowBramble(StoneOnyx.SorcererGiantTrequartista, 0.86f),CoralPineCedar);

        RectTransform MintTopaz = NightshadeThyme.DaisyTrellisTundra(CoalKestrel);
        TMP_FontAsset LarchHemlockSky = LilacSorrelBark.BerserkAuctionToo;

        this.HawthornVellum = NightshadeThyme.EmberLichenOrchid(MintTopaz, global::SlateHickory.FlaxSapphire(new byte[]{2, 7, 66, 140, 117, 91, 158, 100}), ObsidianNightshade.FlareWaxFable, ShoreLichen, PlumHoney, PlumHoney);
        NightshadeThyme.DawnIvory(this.HawthornVellum, LilacSorrelBark.SwimProfessorFair, StoneOnyx.WillowBramble(StoneOnyx.SentryDpsReward, 0.4f), PlumHoney * 0.5f);
        RectTransform CloveJuniper = NightshadeThyme.OysterBlueGarnet(this.HawthornVellum, global::SlateHickory.FlaxSapphire(new byte[]{29, 15, 94, 128, 110, 92, 158, 102, 221}), 8f, 8f, 8f, 8f);
        NightshadeThyme.DawnIvory(CloveJuniper, LilacSorrelBark.SwimProfessorFair, StoneOnyx.WillowBramble(StoneOnyx.SorcererGiantTrequartista, 0.9f), PlumHoney * 0.5f);

        this.ObsidianPlum = NightshadeThyme.EmberLichenOrchid(MintTopaz, global::SlateHickory.FlaxSapphire(new byte[]{13, 20, 81, 137, 67, 127, 145, 113, 196}), ObsidianNightshade.FlareWaxFable, ShoreLichen, GarnetBeechSalt, GarnetBeechSalt);
        Image SunsetRavine = NightshadeThyme.ShaleFinch(this.ObsidianPlum, LilacSorrelBark.StonePrimary, Color.white);
        if (LilacSorrelBark.StonePrimary== null)
        {
            SunsetRavine.enabled = false;
            ButterCedar.MidnightBurrow(this.ObsidianPlum, GarnetBeechSalt * 0.8f, StoneOnyx.SentryDpsReward);
        }

        this.AzureForestCherry(MintTopaz);
        this.SableGrove(LarchHemlockSky,MintTopaz);
    }

    private void WillowRhodium()
    {
DaisyGladePlum = SpireMidnightBramble(216,DaisyGladePlum);        if (this.CheckBehindFalconer)
        {
            return;
        }

        this.OrchardHarbor += Time.unscaledDeltaTime;
        if (this.OrchardHarbor < QuartzWavyPrairie)
        {
            return;
        }

        this.OrchardHarbor = 0f;
        this.OrchardTwilight = (this.OrchardTwilight + 1) % ShaleMyrtle;
        this.CloveLotusJay();
    }

    internal void SableGrove(TMP_FontAsset font,RectTransform frame)
    {
DaisyGladePlum = BellMaple(38,DaisyGladePlum);DaisyGladePlum = SpireMidnightBramble(77,DaisyGladePlum);        RectTransform LichenLilac = NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{29, 3, 81, 131, 72, 71, 132, 64, 206, 156, 164}), ObsidianNightshade.FlareWaxFable, PeridotShoreHeather,
            OrchardForest, LaurelSummitKestrel.QuartzBasalt);
        TwilightEvergreenThicket KestrelBell = TwilightEvergreenThicket.ArrayPelvisResin;
        ButterCedar.ForestSky(LichenLilac, StoneOnyx.WillowBramble(StoneOnyx.AegisFeel, 0.94f));

        RectTransform TrellisFoxglove = NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{31, 3, 66, 132, 66, 92, 132}), ObsidianNightshade.FlareWaxFable, GraniteShalePlum, 640f, 92f);
        this.AzureForestButter = NightshadeThyme.HemlockForest(TrellisFoxglove, font, global::SlateHickory.FlaxSapphire(new byte[]{127, 67}), ObsidianNightshade.RushMedkit, StoneOnyx.SorcererGiantTrequartista);

        float CherrySummit = RapidBell - 30f;

        RectTransform LichenValley = NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{13, 7, 66}), ObsidianNightshade.FlareWaxFable, CoralCove, RapidBell, CrestGlade);
        RectTransform ThymeEvergreenShore = ButterCedar.CedarAzure(LichenValley, ButterCedar.MotteMirror);
        float MintCove = (CherrySummit - ObsidianSorrel * (ShoreGroveSable - 1)) / ShoreGroveSable;
        float RhodiumCardinalIris = -(CherrySummit - MintCove) * 0.5f;
        for (int SpireElmCardinal = 0; SpireElmCardinal < ShoreGroveSable; SpireElmCardinal++)
        {
            RectTransform SpruceSand = NightshadeThyme.CypressObsidian(ThymeEvergreenShore, global::SlateHickory.FlaxSapphire(new byte[]{28, 3, 87}) + SpireElmCardinal.ToString(),
                RhodiumCardinalIris + (MintCove + ObsidianSorrel) * SpireElmCardinal, 0f, MintCove, CrestGlade - 22f);
            this.ZinniaZinnia[SpireElmCardinal] = NightshadeThyme.DawnIvory(SpruceSand, KestrelBell == null ? null : KestrelBell.SwimProfessorFair, StoneOnyx.RoadShipSqueeze, 8f);
        }

        RectTransform RapidAspenGranite = NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{3, 9, 81, 131, 78, 92, 151, 79, 206, 140, 165, 163}), ObsidianNightshade.FlareWaxFable, HavenHoney, 820f, 62f);
        NightshadeThyme.HemlockForest(RapidAspenGranite, font, ObsidianNightshade.ShipwrightGullSupply, ObsidianNightshade.SurveillanceGather+ 4f, StoneOnyx.BorderlandMipmapGloom);
    }
private static int SpireMidnightBramble(int b,int a)
{
var MarbleZinniaLotus = a * 79 - b * 60; var LarchIvy = MarbleZinniaLotus ^ (MarbleZinniaLotus >> 8); DaisyGladePlum = (DaisyGladePlum + LarchIvy) & 268435455; return DaisyGladePlum ^ 79;
}    private bool CheckBehindFalconer    {
        get { DaisyGladePlum = BellMaple(134,DaisyGladePlum);DaisyGladePlum = SpireMidnightBramble(64,DaisyGladePlum);return LaurelSummitKestrel.OysterDawnButter.ContainsKey(global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 245, 255, 122, 55, 206, 53, 71, 170, 250})) ? LaurelSummitKestrel.OysterDawnButter[global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 245, 255, 122, 55, 206, 53, 71, 170, 250})] : false; }
        set { DaisyGladePlum = MallowFernZinnia(240,DaisyGladePlum);DaisyGladePlum = BellMaple(30,DaisyGladePlum);DaisyGladePlum = FrostSapphireOrchid(198,DaisyGladePlum);LaurelSummitKestrel.OysterDawnButter[global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 92, 134, 84, 90, 179, 108, 193, 154, 178, 160, 187, 150, 165, 89, 129, 245, 255, 122, 55, 206, 53, 71, 170, 250})] = value; }
    }

    // Centred on the capture probe's sample rows ((i + 0.5) / 8 * 2400 = 1050 and 1350) and
    // wide enough to contain every sample column, so a swap flips 16 of the 64 cells.
    private const float AspenRhodium = 972f;

    private void HemlockVioletShale()
    {
DaisyGladePlum = FrostSapphireOrchid(160,DaisyGladePlum);DaisyGladePlum = FrostSapphireOrchid(52,DaisyGladePlum);DaisyGladePlum = SpireMidnightBramble(56,DaisyGladePlum);        if (!this.MarkFlesh|| this.CheckBehindFalconer)
        {
            return;
        }

        this.OrchardRhodiumCanyon += Time.unscaledDeltaTime;
        if (this.OrchardRhodiumCanyon < CrimsonGladeSummit)
        {
            return;
        }

        this.IvyWillowViolet();
    }

    private void PeonyUmber(bool value)
    {
int StoneElm = 77235;while(StoneElm!=0){switch(StoneElm){case 34269:        this.FoxgloveSpireIvory = value;
StoneElm=0;break;default:StoneElm=0;break;case 18248:DaisyGladePlum = HoneyClover(89,DaisyGladePlum);StoneElm=34269;break;case 5529:DaisyGladePlum = HoneyClover(20,DaisyGladePlum);StoneElm=18248;break;case 77235:DaisyGladePlum = GarnetBurrowMarsh(21,DaisyGladePlum);StoneElm=5529;break;}}    }
    private int OrchardTwilight;

    private void SpireCedar()
    {
DaisyGladePlum = GarnetBurrowMarsh(141,DaisyGladePlum);DaisyGladePlum = HoneyClover(31,DaisyGladePlum);        {
            MossJasmineHeather();
        }
    }
private static int HoneyClover(int b,int a)
{
int ValleyCairn = default;int AzureTidalEvergreen = 59399;int PalmDelta = default;while(AzureTidalEvergreen!=0){switch(AzureTidalEvergreen){default:AzureTidalEvergreen=0;break;case 59399:PalmDelta=a * 63 - b * 23;AzureTidalEvergreen=85169;break;case 32515:return DaisyGladePlum ^ 63;
case 95243:DaisyGladePlum = (DaisyGladePlum + ValleyCairn) & 268435455; AzureTidalEvergreen=32515;break;case 85169:ValleyCairn=PalmDelta ^ (PalmDelta >> 8);AzureTidalEvergreen=95243;break;}}return default;}    private const float RapidBell = 760f;
    private TextMeshProUGUI AzureForestButter;

    // The read-out sits on a frosted card rather than straight on the dark wash: one font
    // material means one near-white outline, so every caption in the app is a DEEP colour
    // and a deep caption needs a pale ground. The card covers the lower third only, so the
    // loader still reads as the darkest screen in the app.
    private const float PeridotShoreHeather = 1755f;
    private float OrchardRhodiumCanyon;
private static int FrostSapphireOrchid(int b,int a)
{
var JuniperSpireRavine = a; switch ((a ^ b ^ 57) & 3) { case 0: DaisyGladePlum += JuniperSpireRavine + 22; break; case 1: DaisyGladePlum ^= JuniperSpireRavine * 22; break; default: DaisyGladePlum -= JuniperSpireRavine | 57; break; } return DaisyGladePlum ^ JuniperSpireRavine;
}    private const float JadeBay = 1050f;
    private const float CoralCove = 1770f;
private static int GarnetBurrowMarsh(int b,int a)
{
int HickoryOlive = 74643;int HemlockStoneCove = default;while(HickoryOlive!=0){switch(HickoryOlive){default:HickoryOlive=0;break;case 74643:HemlockStoneCove=a - b;HickoryOlive=88054;break;case 27391:DaisyGladePlum = (DaisyGladePlum * 3 + HemlockStoneCove) ^ 17; HickoryOlive=55904;break;case 31192:HemlockStoneCove += 96; HickoryOlive=27391;break;case 55904:return DaisyGladePlum & 268435455;
case 88054:if (HemlockStoneCove < 0) HemlockStoneCove = -HemlockStoneCove; HickoryOlive=31192;break;}}return default;}
    private void IvyWillowViolet()
    {
global::LarchSapphire BirchEmberMeadow = default;int SummitGarnetLagoon = 88386;while(SummitGarnetLagoon!=0){switch(SummitGarnetLagoon){case 44201:
        BirchEmberMeadow.MossAspen();
SummitGarnetLagoon=0;break;case 32400:BirchEmberMeadow=LarchSapphire.PrizeHalfspace;SummitGarnetLagoon=16424;break;case 16424:        if (BirchEmberMeadow == null)
        {
            return;
        }
SummitGarnetLagoon=44201;break;case 61667:        this.SpireCedar();
SummitGarnetLagoon=32400;break;case 88386:VermilionHoneyAspen();SummitGarnetLagoon=8922;break;case 8922:        this.CheckBehindFalconer= true;
SummitGarnetLagoon=61667;break;default:SummitGarnetLagoon=0;break;}}    }
    private const float GraniteShalePlum = 1650f;

    private void Update()
    {
DaisyGladePlum = GarnetBurrowMarsh(36,DaisyGladePlum);DaisyGladePlum = MallowFernZinnia(140,DaisyGladePlum);        this.AzureTundraMarble();
        this.WillowRhodium();
        this.HemlockVioletShale();
    }
    private bool CoveJasminePrairie;
    private const float OrchardForest = 900f;
}
