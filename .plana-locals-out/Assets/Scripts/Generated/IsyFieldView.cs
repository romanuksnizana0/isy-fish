using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// The thirty ice cells, drawn in uGUI like everything else in this app.
///
/// A board of world sprites would have to be sized from the camera, ordered below the
/// popups and matched to the aspect of whatever the art stage drew; a board of Images takes
/// its geometry from the same canvas units the rest of the layout is written in, and the
/// numbers it uses are the ones in IsyConfig that the capture scenario is also solved from.
/// Two copies of a cell pitch is how a tap starts landing in the gap between cells.
///
/// Every cell keeps its own handles - rim, body, the two labels, the marker pip and the
/// drilled disc - so a repaint is a colour and a string rather than a rebuild. Rebuilding
/// thirty cells on every tap would throw away the very rects the router is holding.
/// </summary>
public sealed class CardinalDrink
{
private static int MesaPine(int b,int a)
{
var TwilightBoulder = a; TwilightBoulder = (TwilightBoulder << 5) - TwilightBoulder + b + 93; BoulderMarigoldTidal = BoulderMarigoldTidal ^ (TwilightBoulder * 52); return BoulderMarigoldTidal + (TwilightBoulder & 4095);
}
    private void BuildCell(System.Action<int> onTap,int index)
    {
BoulderMarigoldTidal = MesaPine(104,BoulderMarigoldTidal);BoulderMarigoldTidal = OnyxLarch(154,BoulderMarigoldTidal);BoulderMarigoldTidal = FerricClover(174,BoulderMarigoldTidal);        float HickoryKestrel = GuideNarwhalMad.ProfitEnchanter* (GuideNarwhalMad.ColOf(index) + 0.5f);
        int SpireTundra = index;
        float CloverCharcoalPine = GuideNarwhalMad.ProfitEnchanter* (GuideNarwhalMad.RowOf(index) + 0.5f);
        RectTransform SorrelEmber = ChaliceKiltSeam.At(this.BeechFoxglove, global::SolutionPlanet.DcxP(new byte[]{12, 3, 92, 139}) + index.ToString(), HickoryKestrel, CloverCharcoalPine, GuideNarwhalMad.SinglefireTiredInvite, GuideNarwhalMad.SinglefireTiredInvite);
        this.ElmBasaltClay[index] = SorrelEmber;

        this.MallowMaple[index] = ChaliceKiltSeam.Plate(SorrelEmber, ChaliceKiltSeam.EnginePlate(), ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.25f), 16f);
        RectTransform HollyPineRidge = ChaliceKiltSeam.Stretch(SorrelEmber, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), 4f, 4f, 4f, 4f);
        this.ObsidianBirch[index] = ChaliceKiltSeam.Plate(HollyPineRidge, ChaliceKiltSeam.EnginePlate(), ConstantRespect.AegisFeel, 13f);

        RectTransform StoneCedarPeridot = ChaliceKiltSeam.Local(HollyPineRidge, global::SolutionPlanet.DcxP(new byte[]{7, 9, 92, 130}), 0f, 0f, GuideNarwhalMad.SinglefireTiredInvite* 0.52f, GuideNarwhalMad.SinglefireTiredInvite* 0.52f);
        this.ElmAmberHawthorn[index] = ChaliceKiltSeam.Plate(StoneCedarPeridot, ChaliceKiltSeam.EnginePlate(), ConstantRespect.SorcererGiantTrequartista, GuideNarwhalMad.SinglefireTiredInvite* 0.26f);
        StoneCedarPeridot.gameObject.SetActive(false);

        RectTransform NettleGrove = ChaliceKiltSeam.At(HollyPineRidge, global::SolutionPlanet.DcxP(new byte[]{29, 3, 81, 131, 78, 92, 151}), (GuideNarwhalMad.SinglefireTiredInvite- 8f) * 0.5f, VioletValleyCove, GuideNarwhalMad.SinglefireTiredInvite- 28f, 62f);
        this.VermilionTidal[index] = ChaliceKiltSeam.Label(NettleGrove, this.Font(), "", GuideNarwhalMad.LogicEditInterstitial+ 12f, ConstantRespect.SorcererGiantTrequartista);

        RectTransform CharcoalOak = ChaliceKiltSeam.At(HollyPineRidge, global::SolutionPlanet.DcxP(new byte[]{24, 9, 66, 131}), (GuideNarwhalMad.SinglefireTiredInvite- 8f) * 0.5f, OliveLichen, GuideNarwhalMad.SinglefireTiredInvite- 28f, 44f);
        this.CopperRapidSorrel[index] = ChaliceKiltSeam.Label(CharcoalOak, this.Font(), "", GuideNarwhalMad.MyselfDifferSmile- 2f, ConstantRespect.BorderlandMipmapGloom);

        RectTransform MyrtleBrookDawn = ChaliceKiltSeam.Node(HollyPineRidge, global::SolutionPlanet.DcxP(new byte[]{2, 7, 66, 140, 66, 64}));
        MyrtleBrookDawn.anchorMin = new Vector2(1f, 1f);
        MyrtleBrookDawn.anchorMax = new Vector2(1f, 1f);
        _sthjxon63z(MyrtleBrookDawn);
        this.ElderwoodShoreSky[index] = MyrtleBrookDawn;
        MyrtleBrookDawn.gameObject.SetActive(false);

        AmountSpellbook.HitArea(SorrelEmber, 0, () => onTap(SpireTundra));
    }

    /// <summary>Repaint every cell from the run. A tested cell wears the colour of what was
    /// found and prints its reading; an untested one stays blank snow, because the whole
    /// decision of the game is which blank cell is worth two units of daylight.</summary>
    public void Repaint(BackfireMammoth run)
    {
BoulderMarigoldTidal = AnvilDuneZephyr(78,BoulderMarigoldTidal);        if (run == null)
        {
            return;
        }

        for (int StoneSilverStone = 0; StoneSilverStone < GuideNarwhalMad.BracerOreIgnore; StoneSilverStone++)
        {
            this.PaintCell(StoneSilverStone,run);
        }
    }
    private readonly Image[] ObsidianBirch = new Image[GuideNarwhalMad.BracerOreIgnore];
    private readonly Image[] ElmAmberHawthorn = new Image[GuideNarwhalMad.BracerOreIgnore];
private void _sthjxon63z(global::UnityEngine.RectTransform marker)
{
    marker.pivot = new Vector2(1f, 1f);
    marker.sizeDelta = new Vector2(HarborFirSalt, HarborFirSalt);
    marker.anchoredPosition = new Vector2(-10f, -10f);
    ChaliceKiltSeam.Plate(marker, ChaliceKiltSeam.EnginePlate(), ConstantRespect.HumerusRetire, HarborFirSalt * 0.5f);
}
    public RectTransform LiquidSeatHunt    {
        get { BoulderMarigoldTidal = AnvilDuneZephyr(193,BoulderMarigoldTidal);BoulderMarigoldTidal = BirchOnyx(152,BoulderMarigoldTidal);BoulderMarigoldTidal = AnvilDuneZephyr(157,BoulderMarigoldTidal);return this.BeechFoxglove; }
    }
    private const float HarborFirSalt = 44f;

    public CardinalDrink Init(RectTransform frame, System.Action<int> onTap)
    {
BoulderMarigoldTidal = MesaPine(211,BoulderMarigoldTidal);        this.BeechFoxglove = ChaliceKiltSeam.At(frame, global::SolutionPlanet.DcxP(new byte[]{13, 9, 81, 149, 67}), GuideNarwhalMad.FlareWaxFable, GuideNarwhalMad.SycamoreHotKeep,
            GuideNarwhalMad.KioskRadio, GuideNarwhalMad.DareVision);
        for (int RavineLavenderMarigold = 0; RavineLavenderMarigold < GuideNarwhalMad.BracerOreIgnore; RavineLavenderMarigold++)
        {
            this.BuildCell(onTap,RavineLavenderMarigold);
        }

        return this;
    }

    private void PaintCell(int index,BackfireMammoth run)
    {
BoulderMarigoldTidal = AnvilDuneZephyr(194,BoulderMarigoldTidal);BoulderMarigoldTidal = AnvilDuneZephyr(145,BoulderMarigoldTidal);        EpisodeNodeEscape LavenderClove = run.BladeVigil.Cell(index);
        if (LavenderClove == null || this.ObsidianBirch[index] == null)
        {
            return;
        }

        bool BellFlax = run.FarrierMaximumElastico== index;
        this.MallowMaple[index].color = BellFlax
            ? ConstantRespect.SentryDpsReward            : ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.25f);

        if (!LavenderClove.LuteIgnore)
        {
            this.ObsidianBirch[index].color = ConstantRespect.AegisFeel;
            SecondLayout.SetText(this.VermilionTidal[index], "");
            SecondLayout.SetText(this.CopperRapidSorrel[index], "");
            this.ElderwoodShoreSky[index].gameObject.SetActive(false);
            this.ElmAmberHawthorn[index].gameObject.SetActive(false);
            return;
        }

        Color CloveHollyBreeze = ConstantRespect.CellFill(LavenderClove.HornpipeSpecialStamp);
        this.ObsidianBirch[index].color = LavenderClove.CountryTransparentVictim? ConstantRespect.Drained(CloveHollyBreeze, 0.35f) : CloveHollyBreeze;

        bool SunsetMarigold = !LavenderClove.HalfspaceGunslinger;
        SecondLayout.SetText(this.VermilionTidal[index], SunsetMarigold ? LavenderClove.LiverScythe.ToString() : "");
        SecondLayout.SetColour(this.VermilionTidal[index], ConstantRespect.CellInk(LavenderClove.HornpipeSpecialStamp));
        SecondLayout.SetText(this.CopperRapidSorrel[index], LavenderClove.StateWord());
        SecondLayout.SetColour(this.CopperRapidSorrel[index], ConstantRespect.CellInk(LavenderClove.HornpipeSpecialStamp));

        this.ElderwoodShoreSky[index].gameObject.SetActive(LavenderClove.EpitaphSymbolFetter);
        this.ElmAmberHawthorn[index].gameObject.SetActive(LavenderClove.InstantDock);
    }
private static int BoulderMarigoldTidal;    private const float OliveLichen = 118f;
private static int FerricNimbus(int b,int a)
{
var BayTopaz = a; var HoneyOpal = b; BayTopaz += HoneyOpal & 24; HoneyOpal ^= BayTopaz & 53; BayTopaz -= HoneyOpal >> 2; BoulderMarigoldTidal = BoulderMarigoldTidal ^ BayTopaz ^ HoneyOpal; return BoulderMarigoldTidal;
}private static int OnyxLarch(int b,int a)
{
var VineTanager = (a > b ? a - b : b - a) + 73; BoulderMarigoldTidal = (BoulderMarigoldTidal ^ VineTanager) + (b & 52); return BoulderMarigoldTidal;
}
    private TMP_FontAsset Font()
    {
BoulderMarigoldTidal = FerricNimbus(51,BoulderMarigoldTidal);        OarHighground OakDaisy = OarHighground.ArrayPelvisResin;
        return OakDaisy == null ? null : OakDaisy.BerserkAuctionToo;
    }
    private readonly Image[] MallowMaple = new Image[GuideNarwhalMad.BracerOreIgnore];
    private readonly TextMeshProUGUI[] CopperRapidSorrel = new TextMeshProUGUI[GuideNarwhalMad.BracerOreIgnore];
    private readonly RectTransform[] ElmBasaltClay = new RectTransform[GuideNarwhalMad.BracerOreIgnore];
    private const float VioletValleyCove = 66f;
    private readonly RectTransform[] ElderwoodShoreSky = new RectTransform[GuideNarwhalMad.BracerOreIgnore];
private static int WrenIvory(int b,int a)
{
var EbonyJade = a; for (var CopperDawn = 0; CopperDawn < 2; CopperDawn++) { var SeasideRapidGlade = EbonyJade; EbonyJade = b ^ 20 ^ BoulderMarigoldTidal; b = SeasideRapidGlade + 38; } BoulderMarigoldTidal = EbonyJade + b; return BoulderMarigoldTidal;
}private static int BirchOnyx(int b,int a)
{
var MyrtleOnyxThyme = a ^ (b << 3) ^ 79; if (MyrtleOnyxThyme < 0) MyrtleOnyxThyme = -MyrtleOnyxThyme + 31; BoulderMarigoldTidal = (BoulderMarigoldTidal * 5 + MyrtleOnyxThyme) ^ 31; return BoulderMarigoldTidal;
}
    public RectTransform Cell(int index)
    {
BoulderMarigoldTidal = WrenIvory(234,BoulderMarigoldTidal);        if (index < 0 || index >= this.ElmBasaltClay.Length)
        {
            return null;
        }

        return this.ElmBasaltClay[index];
    }
    private readonly TextMeshProUGUI[] VermilionTidal = new TextMeshProUGUI[GuideNarwhalMad.BracerOreIgnore];
private static int AnvilDuneZephyr(int b,int a)
{
var JasmineEvergreenBlossom = (a & 255) << 8 | (b & 255); BoulderMarigoldTidal = BoulderMarigoldTidal ^ JasmineEvergreenBlossom ^ 56; return (BoulderMarigoldTidal * 14) & 16777215;
}
    public RectTransform Hole(int index)
    {
BoulderMarigoldTidal = WrenIvory(105,BoulderMarigoldTidal);        if (index < 0 || index >= this.ElmAmberHawthorn.Length || this.ElmAmberHawthorn[index] == null)
        {
            return null;
        }

        return this.ElmAmberHawthorn[index].rectTransform;
    }

    private RectTransform BeechFoxglove;
private static int FerricClover(int b,int a)
{
var LindenFernMaple = (a & 78) ^ (b | 46); var StoneNettle = LindenFernMaple ^ (BoulderMarigoldTidal >> 1); BoulderMarigoldTidal = StoneNettle + LindenFernMaple; return BoulderMarigoldTidal;
}}
