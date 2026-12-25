using UnityEngine;
using TMPro;

/// <summary>
/// How an expedition works, in the order a player meets it: what a tap on a cell does, what
/// the three keys in the bar are for, what the five kinds of cell mean, and what the
/// daylight meter is counting.
///
/// Controls that are not a drawn button have to be explained where they are used, so the
/// expedition carries its own hint line permanently; this screen is the longer version, and
/// it ends with the key that starts a session so reading it leads somewhere.
/// </summary>
public sealed class AttractStar : MonoBehaviour
{

    private void ArmHooks()
    {
SeasideSpireCardinal = PineClover(96,SeasideSpireCardinal);SeasideSpireCardinal = KelpBasin(147,SeasideSpireCardinal);        this.BurrowWalnutTwilight = () => this.GoBack();
        ToneStamina PineShoreLagoon = ToneStamina.PrizeHalfspace;
        if (PineShoreLagoon != null)
        {
            PineShoreLagoon.SetBackHook(this.BurrowWalnutTwilight);
        }
    }
    private const float PeachLilac = 330f;
private void _yz7yiwgvtu(global::UnityEngine.RectTransform lineRect)
{
int GraniteHarbor = 9144;while(GraniteHarbor!=0){switch(GraniteHarbor){default:GraniteHarbor=0;break;case 87588:    lineRect.anchorMax = new Vector2(0f, 0.5f);
GraniteHarbor=6093;break;case 60368:    lineRect.sizeDelta = new Vector2(IvoryZinnia - SunsetLavender - 40f, 46f);
GraniteHarbor=0;break;case 9144:    lineRect.anchorMin = new Vector2(0f, 0.5f);
GraniteHarbor=87588;break;case 6093:    lineRect.pivot = new Vector2(0f, 0.5f);
GraniteHarbor=60368;break;}}}    private const float PineTwilightMarsh = 64f;
    private const float ClayOrchardCharcoal = 104f;

    private void BuildLink()
    {
SeasideSpireCardinal = KelpBasin(148,SeasideSpireCardinal);        RectTransform BellSpring = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{28, 18, 81, 149, 83, 126, 153, 109, 196}), GuideNarwhalMad.FlareWaxFable, NettleLilac, CoveCoalQuartz, HoneyClaySalt);
        AmountSpellbook.Primary(BellSpring, GuideNarwhalMad.InterruptYellowcardDisease, GuideNarwhalMad.PrimaryOneOpal- 4f, 0, () => this.GoExpedition());
    }

    private void GoBack()
    {
SeasideSpireCardinal = KelpBasin(20,SeasideSpireCardinal);SeasideSpireCardinal = KelpBasin(75,SeasideSpireCardinal);SeasideSpireCardinal = SableEmberFerric(245,SeasideSpireCardinal);        ToneStamina GroveMallowLarch = ToneStamina.PrizeHalfspace;
        if (GroveMallowLarch != null)
        {
            GroveMallowLarch.OpenMenu();
        }
    }
private static int PineClover(int b,int a)
{
var CrestMintBrook = a + b; var SpringLavender = CrestMintBrook ^ 84; var VellumBell = SpringLavender * 56; SeasideSpireCardinal = (SeasideSpireCardinal ^ VellumBell) - (CrestMintBrook & 31); return SeasideSpireCardinal & 536870911;
}    private const float SnowPrairie = 150f;
private static int SeasideSpireCardinal;private static int KelpBasin(int b,int a)
{
var SeasideVine = b == 0 ? a + 62 : a % b; SeasideSpireCardinal ^= SeasideVine + 38; return SeasideSpireCardinal + SeasideVine;
}
    private void BuildRules()
    {
SeasideSpireCardinal = PineClover(195,SeasideSpireCardinal);SeasideSpireCardinal = AnvilOpal(81,SeasideSpireCardinal);        this.Rule(global::SolutionPlanet.DcxP(new byte[]{27, 39, 96, 199, 102, 18, 179, 70, 227, 162}),0,AmountSpellbook.GlyphRing,global::SolutionPlanet.DcxP(new byte[]{27, 35, 99, 179, 116, 18, 185, 87, 143, 168, 143, 157, 247, 200, 224, 111, 238, 207, 220, 94, 0, 234, 4, 19, 142, 208, 196, 95, 195, 43, 75, 158, 28, 70, 121, 179, 7, 103, 190, 71, 234, 188, 224, 155, 159, 191, 224, 120, 255, 195, 212, 55, 5, 227, 2}));
        this.Rule(global::SolutionPlanet.DcxP(new byte[]{11, 52, 121, 171, 107}),1,AmountSpellbook.GlyphTick,global::SolutionPlanet.DcxP(new byte[]{0, 54, 117, 169, 116, 18, 177, 35, 231, 161, 140, 138, 247, 181, 142, 11, 238, 182, 196, 82, 20, 246, 21, 119, 239, 218, 197, 58, 199, 74, 67, 158, 3, 42, 16, 202, 7, 4, 208, 71, 238, 183, 140, 134, 144, 178, 148}));
        this.Rule(global::SolutionPlanet.DcxP(new byte[]{2, 39, 98, 172}),2,AmountSpellbook.GlyphTick,global::SolutionPlanet.DcxP(new byte[]{3, 35, 113, 177, 98, 97, 208, 66, 143, 163, 129, 157, 156, 191, 146, 11, 130, 182, 162, 55, 3, 227, 9, 127, 134, 217, 200, 43, 185, 74, 79, 149, 111, 50, 120, 162, 7, 96, 185, 78, 143, 167, 148, 239, 132, 191, 148, 120, 143, 194, 216, 82, 103, 231, 8, 122, 155, 190, 204, 54, 217, 47}));
        this.Rule(global::SolutionPlanet.DcxP(new byte[]{3, 41, 119, 199, 112, 123, 190, 71}),3,AmountSpellbook.GlyphTick,global::SolutionPlanet.DcxP(new byte[]{29, 35, 115, 168, 117, 118, 163, 35, 251, 166, 133, 239, 128, 179, 142, 111, 129, 182, 217, 67, 103, 225, 31, 96, 155, 205, 160, 49, 216, 62, 72, 146, 1, 33, 16, 166, 105, 118, 208, 74, 252, 206, 129, 131, 128, 187, 153, 120, 143, 215, 198, 86, 14, 238, 17, 113, 131, 219}));
        this.Rule(global::SolutionPlanet.DcxP(new byte[]{27, 46, 117, 199, 117, 123, 180, 68, 234}),4,AmountSpellbook.GlyphCross,global::SolutionPlanet.DcxP(new byte[]{14, 70, 96, 181, 98, 97, 163, 86, 253, 171, 224, 157, 158, 190, 135, 110, 143, 213, 223, 68, 19, 241, 112, 1, 250, 190, 196, 62, 206, 38, 73, 156, 7, 50, 16, 166, 105, 118, 208, 79, 224, 173, 139, 156, 247, 174, 136, 106, 251, 182, 211, 82, 11, 238, 112, 124, 154, 202}));
        this.Rule(global::SolutionPlanet.DcxP(new byte[]{10, 48, 117, 181, 126, 18, 163, 87, 234, 190, 224, 159, 150, 163, 147}),5,AmountSpellbook.GlyphRing,global::SolutionPlanet.DcxP(new byte[]{28, 47, 119, 169, 110, 124, 183, 35, 224, 160, 133, 239, 152, 188, 134, 11, 253, 211, 196, 66, 21, 236, 3, 19, 253, 174, 160, 59, 214, 51, 76, 146, 8, 46, 100, 199, 115, 125, 208, 87, 231, 171, 224, 130, 146, 174, 133, 121}));
        this.Rule(global::SolutionPlanet.DcxP(new byte[]{27, 46, 117, 199, 119, 123, 190, 35, 224, 190, 133, 129, 132}),6,AmountSpellbook.GlyphLock,global::SolutionPlanet.DcxP(new byte[]{14, 42, 124, 199, 116, 123, 168, 35, 252, 186, 133, 159, 132, 218, 147, 98, 232, 216, 213, 83, 103, 237, 0, 118, 129, 205, 160, 43, 223, 47, 32, 139, 6, 40, 16, 166, 105, 118, 208, 74, 251, 189, 224, 156, 135, 191, 131, 98, 234, 197}));
    }

    private const float TundraGarnet = 1470f;
    private System.Action BurrowWalnutTwilight;

    private void OnEnable()
    {
SeasideSpireCardinal = PineClover(67,SeasideSpireCardinal);SeasideSpireCardinal = SableEmberFerric(71,SeasideSpireCardinal);SeasideSpireCardinal = DeltaBirch(69,SeasideSpireCardinal);        this.Rebuild();
    }
private void _lazfkgkxzx(global::UnityEngine.RectTransform lineRect)
{
    lineRect.anchorMin = new Vector2(0f, 0.5f);
    lineRect.anchorMax = new Vector2(0f, 0.5f);
    lineRect.pivot = new Vector2(0f, 0.5f);
    lineRect.sizeDelta = new Vector2(IvoryZinnia - SnowPrairie - CanyonAspen - 70f, 50f);
}    private const float SnowOlive = 14f;
private static int DeltaBirch(int b,int a)
{
var DawnObsidian = 27; var VioletMagnoliaLotus = a; while (DawnObsidian > 0) { VioletMagnoliaLotus ^= b + DawnObsidian; DawnObsidian--; } SeasideSpireCardinal ^= VioletMagnoliaLotus + 15; return SeasideSpireCardinal;
}    private const float BoulderShore = 136f;

    private void GoExpedition()
    {
SeasideSpireCardinal = DeltaBirch(94,SeasideSpireCardinal);SeasideSpireCardinal = PineClover(203,SeasideSpireCardinal);        ToneStamina AzureTealGranite = ToneStamina.PrizeHalfspace;
        if (AzureTealGranite == null)
        {
            return;
        }

        AzureTealGranite.OpenExpedition(AzureTealGranite.NextPin());
    }

    private void Rule(string title,int index,int glyph,string line)
    {
SeasideSpireCardinal = AnvilOpal(193,SeasideSpireCardinal);SeasideSpireCardinal = KelpBasin(43,SeasideSpireCardinal);SeasideSpireCardinal = PineClover(121,SeasideSpireCardinal);        float JadeBeech = BoulderGlenOasis + BoulderShore * 0.5f + (BoulderShore + SnowOlive) * index;
        RectTransform CherryThicket = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{29, 19, 92, 130}) + index.ToString(), GuideNarwhalMad.FlareWaxFable, JadeBeech, IvoryZinnia, BoulderShore);
        RectTransform OliveGlade = AmountSpellbook.Card(CherryThicket, ConstantRespect.CapitalRiotFrenzy);

        RectTransform BoulderAutumnWalnut = ChaliceKiltSeam.LeftOf(OliveGlade, global::SolutionPlanet.DcxP(new byte[]{29, 19, 92, 130, 96, 94, 137, 115, 199}), CanyonAspen, PineTwilightMarsh, PineTwilightMarsh);
        AmountSpellbook.DrawGlyph(BoulderAutumnWalnut, glyph, ConstantRespect.SentryDpsReward);

        RectTransform CardinalSunset = ChaliceKiltSeam.Node(OliveGlade, global::SolutionPlanet.DcxP(new byte[]{29, 19, 92, 130, 115, 91, 132, 111, 202}));
        CardinalSunset.anchorMin = new Vector2(0f, 0.5f);
        CardinalSunset.anchorMax = new Vector2(0f, 0.5f);
        CardinalSunset.pivot = new Vector2(0f, 0.5f);
        CardinalSunset.sizeDelta = new Vector2(IvoryZinnia - SunsetLavender - 40f, 50f);
        CardinalSunset.anchoredPosition = new Vector2(SunsetLavender, 28f);
        TextMeshProUGUI LilacCharcoal = ChaliceKiltSeam.Label(CardinalSunset, this.Font(), title, GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.SorcererGiantTrequartista);
        SecondLayout.Align(LilacCharcoal, TMPro.TextAlignmentOptions.Left);

        RectTransform BeechDaisy = ChaliceKiltSeam.Node(OliveGlade, global::SolutionPlanet.DcxP(new byte[]{29, 19, 92, 130, 107, 91, 158, 102}));
        _yz7yiwgvtu(BeechDaisy);
        BeechDaisy.anchoredPosition = new Vector2(SunsetLavender, -26f);
        TextMeshProUGUI KestrelEbonyFrost = ChaliceKiltSeam.Label(BeechDaisy, this.Font(), line, GuideNarwhalMad.MyselfDifferSmile- 4f, ConstantRespect.BorderlandMipmapGloom);
        SecondLayout.Align(KestrelEbonyFrost, TMPro.TextAlignmentOptions.Left);
    }
    private const float SunsetLavender = 130f;

    private const float NettleLilac = 2140f;
    private const float HoneyClaySalt = 140f;

    private RectTransform BreezeCoral;

    private TMP_FontAsset Font()
    {
SeasideSpireCardinal = SableEmberFerric(24,SeasideSpireCardinal);        OarHighground DuskTundra = OarHighground.ArrayPelvisResin;
        return DuskTundra == null ? null : DuskTundra.BerserkAuctionToo;
    }
    private const float CoveCoalQuartz = 760f;
private static int AnvilOpal(int b,int a)
{
var JayDewSpruce = a & b & 78; var MarbleSeasideMallow = a | b | 7; SeasideSpireCardinal += (MarbleSeasideMallow - JayDewSpruce) ^ SeasideSpireCardinal; return SeasideSpireCardinal & 67108863;
}
    private void Rebuild()
    {
SeasideSpireCardinal = AnvilOpal(234,SeasideSpireCardinal);SeasideSpireCardinal = KelpBasin(32,SeasideSpireCardinal);        OarHighground FernMarbleFir = OarHighground.ArrayPelvisResin;
        RectTransform ClayHaven = this.transform as RectTransform;
        if (ClayHaven == null || FernMarbleFir == null)
        {
            return;
        }

        ChaliceKiltSeam.Reset(ClayHaven);
        this.BreezeCoral = AmountSpellbook.Backdrop(ClayHaven, FernMarbleFir.HumorBarPropose, 0.5f);
        AmountSpellbook.Header(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{7, 41, 103, 199, 115, 125, 208, 83, 227, 175, 153}), () => this.GoBack());
        {SeasideSpireCardinal = DeltaBirch(201,SeasideSpireCardinal);        RectTransform RidgeDusk = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{6, 8, 68, 149, 72}), GuideNarwhalMad.FlareWaxFable, PeachLilac, GuideNarwhalMad.BrightBasalt, 64f);
        ChaliceKiltSeam.Label(RidgeDusk, this.Font(), global::SolutionPlanet.DcxP(new byte[]{28, 47, 119, 169, 7, 125, 182, 69, 143, 189, 137, 151, 247, 169, 129, 109, 234, 194, 201, 55, 20, 246, 21, 99, 156, 190, 194, 58, 209, 37, 82, 158, 111, 50, 120, 162, 7, 118, 177, 90, 227, 167, 135, 135, 131, 218, 146, 126, 225, 197, 176, 88, 18, 246}),
            GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.SorcererGiantTrequartista);
}
        this.BuildRules();
        {SeasideSpireCardinal = KelpBasin(103,SeasideSpireCardinal);SeasideSpireCardinal = KelpBasin(73,SeasideSpireCardinal);SeasideSpireCardinal = DeltaBirch(184,SeasideSpireCardinal);        this.CellRow(EpisodeNodeEscape.Solid,global::SolutionPlanet.DcxP(new byte[]{28, 41, 124, 174, 99}),0,global::SolutionPlanet.DcxP(new byte[]{12, 41, 101, 169, 115, 97, 208, 87, 224, 185, 129, 157, 147, 218, 148, 99, 234, 182, 195, 88, 11, 235, 20, 19, 157, 219, 193, 59, 222, 36, 71, 136, 111, 53, 100, 162, 119}));
        this.CellRow(CriticStranger.AshEmber,global::SolutionPlanet.DcxP(new byte[]{27, 46, 121, 169}),1,global::SolutionPlanet.DcxP(new byte[]{2, 39, 98, 172, 7, 123, 164, 35, 130, 206, 148, 135, 158, 180, 224, 98, 236, 211, 176, 94, 20, 130, 7, 123, 142, 202, 160, 43, 223, 47, 32, 136, 26, 52, 102, 162, 126, 18, 185, 80, 143, 168, 143, 157}));
        this.CellRow(EpisodeNodeEscape.Slush,global::SolutionPlanet.DcxP(new byte[]{28, 42, 101, 180, 111}),2,global::SolutionPlanet.DcxP(new byte[]{14, 70, 99, 183, 117, 123, 190, 68, 143, 187, 142, 139, 146, 168, 142, 110, 238, 194, 216, 57, 103, 240, 21, 114, 139, 190, 201, 43, 183, 43, 78, 159, 111, 43, 127, 177, 98, 18, 191, 77}));
        this.CellRow(EpisodeNodeEscape.Deep,global::SolutionPlanet.DcxP(new byte[]{11, 35, 117, 183}),3,global::SolutionPlanet.DcxP(new byte[]{27, 46, 117, 199, 104, 124, 188, 90, 143, 173, 133, 131, 155, 218, 129, 101, 143, 215, 197, 80, 2, 240, 112, 100, 134, 210, 204, 95, 216, 58, 69, 149}));
        this.CellRow(EpisodeNodeEscape.Ridge,global::SolutionPlanet.DcxP(new byte[]{29, 47, 116, 160, 98}),4,global::SolutionPlanet.DcxP(new byte[]{13, 52, 127, 172, 98, 124, 208, 74, 236, 171, 238, 239, 158, 174, 224, 105, 230, 194, 213, 68, 103, 237, 30, 112, 138, 190, 193, 49, 211, 74, 76, 148, 12, 45, 99, 199, 104, 103, 164}));
}
        this.BuildLink();
        this.ArmHooks();
        this.PlayEntry();
    }
    private const float CypressHickoryGlen = 12f;
    private const float CanyonAspen = 26f;

    private void OnDisable()
    {
SeasideSpireCardinal = PineClover(5,SeasideSpireCardinal);        {SeasideSpireCardinal = DeltaBirch(232,SeasideSpireCardinal);SeasideSpireCardinal = PineClover(182,SeasideSpireCardinal);SeasideSpireCardinal = DeltaBirch(106,SeasideSpireCardinal);        ToneStamina TwilightPineLotus = ToneStamina.PrizeHalfspace;
        if (TwilightPineLotus != null)
        {
            TwilightPineLotus.ClearBackHook(this.BurrowWalnutTwilight);
        }

        this.BurrowWalnutTwilight = null;
}
    }
    private const float BoulderGlenOasis = 400f;
private static int SableEmberFerric(int b,int a)
{
var RidgeThicket = a; var MarshAutumnLinden = 52; RidgeThicket = (RidgeThicket + b) * MarshAutumnLinden + 56; MarshAutumnLinden = (MarshAutumnLinden ^ RidgeThicket) & 255; SeasideSpireCardinal ^= RidgeThicket + MarshAutumnLinden; return SeasideSpireCardinal;
}
    private void CellRow(int state,string name,int index,string line)
    {
SeasideSpireCardinal = AnvilOpal(174,SeasideSpireCardinal);        float GladeNettleBlossom = TundraGarnet + ClayOrchardCharcoal * 0.5f + (ClayOrchardCharcoal + CypressHickoryGlen) * index;
        RectTransform ClayLilacSpring = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{12, 3, 92, 139, 117, 93, 135}) + index.ToString(), GuideNarwhalMad.FlareWaxFable, GladeNettleBlossom, IvoryZinnia, ClayOrchardCharcoal);
        RectTransform FlaxAutumnPalm = AmountSpellbook.Card(ClayLilacSpring, ConstantRespect.CapitalRiotFrenzy);

        RectTransform MintButterPeach = ChaliceKiltSeam.LeftOf(FlaxAutumnPalm, global::SolutionPlanet.DcxP(new byte[]{12, 3, 92, 139, 116, 69, 145, 119, 204, 134}), CanyonAspen, SnowPrairie, ClayOrchardCharcoal - 32f);
        ChaliceKiltSeam.Plate(MintButterPeach, ChaliceKiltSeam.EnginePlate(), ConstantRespect.CellFill(state), AmountSpellbook.VerseVial);
        ChaliceKiltSeam.Caption(MintButterPeach, this.Font(), name, GuideNarwhalMad.MyselfDifferSmile- 4f, ConstantRespect.CellInk(state), 10f);

        RectTransform StoneSpire = ChaliceKiltSeam.Node(FlaxAutumnPalm, global::SolutionPlanet.DcxP(new byte[]{12, 3, 92, 139, 107, 91, 158, 102}));
        _lazfkgkxzx(StoneSpire);
        StoneSpire.anchoredPosition = new Vector2(SnowPrairie + CanyonAspen + 24f, 0f);
        TextMeshProUGUI TidalSilverBlue = ChaliceKiltSeam.Label(StoneSpire, this.Font(), line, GuideNarwhalMad.MyselfDifferSmile- 4f, ConstantRespect.BorderlandMipmapGloom);
        SecondLayout.Align(TidalSilverBlue, TMPro.TextAlignmentOptions.Left);
    }

    private void PlayEntry()
    {
SeasideSpireCardinal = KelpBasin(183,SeasideSpireCardinal);SeasideSpireCardinal = KelpBasin(134,SeasideSpireCardinal);SeasideSpireCardinal = SableEmberFerric(18,SeasideSpireCardinal);        if (StylusCrisp.RevealRecognize)
        {
            return;
        }

        CanvasGroup SunsetRapid = ChaliceKiltSeam.Group(this.gameObject);
        this.StartCoroutine(ChaliceKiltSeam.FadeIn(SunsetRapid, GuideNarwhalMad.SixPoachTen));
    }
    private const float IvoryZinnia = 1000f;
}
