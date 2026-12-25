using UnityEngine.UI;
using TMPro;
using UnityEngine;

/// <summary>
/// The controls and read-outs every screen is assembled from, so a tile on the hub and a key
/// in the expedition bar are the same object with the same height, the same hairline and the
/// same press feedback.
///
/// The surfaces are CARDS in the bento sense: a solid pale fill inside a thin cool rim, a
/// soft corner, a pronounced shadow plate beneath. The corner radius is the one lever the
/// engine 9-slice gives, and the four values below are the whole visual grammar - card 26,
/// key 18, chip 12, track 30.
///
/// Every key registers itself with IsyRouter as it is built. Registration is not something a
/// view can forget: a key that was never registered would look perfect in a screenshot and
/// do nothing at all.
///
/// Captions are DARK everywhere. One font material means one shared outline, and this
/// theme's outline is plate white, so a pale caption would be painted over by its own
/// outline. The primary call to action is therefore a bright cyan plate with an INK caption
/// rather than the other way round.
/// </summary>
public static class AmountSpellbook
{

    /// <summary>A bento card: a solid pale fill inside a thin cool rim, a soft corner and a
    /// hairline along the top edge. Returns the BODY, so nothing a caller adds can be laid
    /// over the rim and clipped by it.</summary>
    public static RectTransform Card(RectTransform rect, Color fill)
    {
PrairieZinnia = ThornAmber(244,PrairieZinnia);PrairieZinnia = EmberFern(164,PrairieZinnia);        Shadow(rect);
        RectTransform ShaleMint = ChaliceKiltSeam.Surface(rect, Plate(), fill, OnlyRavineDream,
            ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.22f), 2f);
        ChaliceKiltSeam.TopRule(ShaleMint, ConstantRespect.WithAlpha(ConstantRespect.AegisFeel, 0.75f), 3f);
        return ShaleMint;
    }

    private static void Listen(Button button,RectTransform rect,int layer)
    {
PrairieZinnia = LarchLumen(19,PrairieZinnia);PrairieZinnia = OpalVale(126,PrairieZinnia);PrairieZinnia = OpalVale(25,PrairieZinnia);        TopicMerchantGlaze TealDaisy = TopicMerchantGlaze.WorthCoinHerb;
        if (TealDaisy == null)
        {
            return;
        }

        TealDaisy.Register(rect, button, layer);
    }

    public const int GlyphRing = 5;

    public static void DrawLock(RectTransform host, float size, Color colour)
    {
PrairieZinnia = EmberFern(66,PrairieZinnia);PrairieZinnia = EmberNord(115,PrairieZinnia);        RectTransform TundraNettlePalm = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{3, 9, 83, 140, 101, 93, 148, 122}), 0f, size * 0.16f, size * 0.58f, size * 0.42f);
        ChaliceKiltSeam.Plate(TundraNettlePalm, Plate(), colour, 7f);
        RectTransform SorrelEmerald = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{3, 9, 83, 140, 107, 87, 150, 119}), -size * 0.17f, -size * 0.1f, size * 0.09f, size * 0.3f);
        CoastTarJackal._mum_Fill(colour,SorrelEmerald);
        RectTransform GroveCoal = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{3, 9, 83, 140, 117, 91, 151, 107, 219}), size * 0.17f, -size * 0.1f, size * 0.09f, size * 0.3f);
        CoastTarJackal._mum_Fill(colour,GroveCoal);
        RectTransform StoneSableStone = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{3, 9, 83, 140, 115, 93, 128}), 0f, -size * 0.25f, size * 0.34f, size * 0.09f);
        CoastTarJackal._mum_Fill(colour,StoneSableStone);
    }

    public const int GlyphPause = 2;
private static int OpalVale(int b,int a)
{
var LotusSandTeal = unchecked(a * a + b * 27); var GraniteJayOak = unchecked(LotusSandTeal ^ (LotusSandTeal >> 4) ^ 41); PrairieZinnia = PrairieZinnia + GraniteJayOak; return PrairieZinnia;
}private static void _mbg9jwkuzk(global::UnityEngine.RectTransform body,global::OarHighground art,global::UnityEngine.RectTransform rect)
{
    RectTransform DawnCopper = ChaliceKiltSeam.Stretch(body, global::SolutionPlanet.DcxP(new byte[] { 9, 20, 95, 148, 83 }), 0f, 0f, 0f, 0f);
    Image ButterThyme = ChaliceKiltSeam.Backdrop(DawnCopper, art == null ? null : art.LatchChariot, ConstantRespect.WithAlpha(Color.white, 0.14f));
    ButterThyme.enabled = art != null && art.LatchChariot!= null;
    ChaliceKiltSeam.TopWash(body, ConstantRespect.AegisFeel, rect.sizeDelta.y * 0.45f, 0.5f);
}
    // -- read-outs ----------------------------------------------------------------------

    /// <summary>A labelled number: the value is the big element and the caption the small
    /// one, so the thing worth reading is the thing that reads first. The box is a parameter
    /// because the body of a card is a STRETCH rect whose sizeDelta is the negated inset,
    /// not its size - asking the rect would size the label from minus six units.</summary>
    public static TextMeshProUGUI Readout(RectTransform host, Vector2 box, string caption, string value, Color valueColour)
    {
PrairieZinnia = ThornAmber(221,PrairieZinnia);        float FlaxIvy = Mathf.Max(60f, box.y);
        float OrchardHickory = Mathf.Max(80f, box.x - 24f);

        RectTransform CherryBramblePeony = ChaliceKiltSeam.Node(host, global::SolutionPlanet.DcxP(new byte[]{25, 7, 92, 146, 66}));
        CherryBramblePeony.anchorMin = new Vector2(0.5f, 0.5f);
        CherryBramblePeony.anchorMax = new Vector2(0.5f, 0.5f);
        CherryBramblePeony.pivot = new Vector2(0.5f, 0.5f);
        CherryBramblePeony.sizeDelta = new Vector2(OrchardHickory, FlaxIvy * 0.5f);
        CherryBramblePeony.anchoredPosition = new Vector2(0f, FlaxIvy * 0.14f);
        TextMeshProUGUI ShoreEmeraldRapid = ChaliceKiltSeam.Label(CherryBramblePeony, Font(), value, GuideNarwhalMad.ProgramWillVerse, valueColour);

        RectTransform OrchardJay = ChaliceKiltSeam.Node(host, global::SolutionPlanet.DcxP(new byte[]{12, 7, 64, 147, 78, 93, 158}));
        OrchardJay.anchorMin = new Vector2(0.5f, 0.5f);
        OrchardJay.anchorMax = new Vector2(0.5f, 0.5f);
        OrchardJay.pivot = new Vector2(0.5f, 0.5f);
        OrchardJay.sizeDelta = new Vector2(OrchardHickory, FlaxIvy * 0.3f);
        OrchardJay.anchoredPosition = new Vector2(0f, -FlaxIvy * 0.28f);
        ChaliceKiltSeam.Label(OrchardJay, Font(), caption, GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
        return ShoreEmeraldRapid;
    }

    public static float ContractTraffic{ get; } = 18f;

    public const int GlyphChevron = 1;

    /// <summary>The no-real-money register, in the words the brief asks for and nowhere near
    /// a control.</summary>
    public static void Note(RectTransform parent, string text, float centreY)
    {
PrairieZinnia = TamarBasin(161,PrairieZinnia);PrairieZinnia = OpalVale(170,PrairieZinnia);PrairieZinnia = ValeReedYarn(189,PrairieZinnia);        RectTransform TwilightMarsh = ChaliceKiltSeam.At(parent, global::SolutionPlanet.DcxP(new byte[]{1, 9, 68, 130}), GuideNarwhalMad.FlareWaxFable, centreY, GuideNarwhalMad.BrightBasalt, 56f);
        TextMeshProUGUI SkyBreeze = ChaliceKiltSeam.Label(TwilightMarsh, Font(), text, GuideNarwhalMad.MyselfDifferSmile, ConstantRespect.BorderlandMipmapGloom);
        SecondLayout.SetColour(SkyBreeze, ConstantRespect.WithAlpha(ConstantRespect.BorderlandMipmapGloom, 0.9f));
    }
private static void _nhhfaio3f0(int count,global::UnityEngine.RectTransform host,global::UnityEngine.UI.Image[] pips,float gap,float diameter)
{
    float MallowIvoryHarbor = diameter + gap;
    float CanyonLichenShore = -(count - 1) * MallowIvoryHarbor * 0.5f;
    for (int MarbleSkyCardinal = 0; MarbleSkyCardinal < count; MarbleSkyCardinal++)
    {
        RectTransform FoxgloveDelta = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[] { 31, 15, 64 }) + MarbleSkyCardinal.ToString(), CanyonLichenShore + MallowIvoryHarbor * MarbleSkyCardinal, 0f, diameter, diameter);
        pips[MarbleSkyCardinal] = ChaliceKiltSeam.Plate(FoxgloveDelta, Plate(), ConstantRespect.RoadShipSqueeze, diameter * 0.5f);
    }
}
    /// <summary>A destructive key. It is the only control in the app wearing the unsafe
    /// band, so the colour means one thing and the player can read the risk.</summary>
    public static FadeSakeUpgrade Danger(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
_ldbzkygpx3(rect);
        ChaliceKiltSeam.Plate(rect, Plate(), ConstantRespect.WithAlpha(ConstantRespect.OverallIgnore, 0.65f), ContractTraffic);
        Button SunsetDuskGrove = ChaliceKiltSeam.Press(rect);
        RectTransform OliveSilver = ChaliceKiltSeam.Stretch(rect, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);
        TextMeshProUGUI SunsetEvergreenEbony = ChaliceKiltSeam.Caption(rect, Font(), text, textSize, ConstantRespect.CanopyStrikerDecal, 24f);
        Image GraniteCrimson = ChaliceKiltSeam.Plate(OliveSilver, Plate(), ConstantRespect.WithAlpha(ConstantRespect.OverallIgnore, 0.22f), ContractTraffic- 2f);
        Bind(handler,SunsetDuskGrove);
        Listen(SunsetDuskGrove,rect,layer);
        return new FadeSakeUpgrade().Init(rect, SunsetDuskGrove, GraniteCrimson, SunsetEvergreenEbony,
            ConstantRespect.WithAlpha(ConstantRespect.OverallIgnore, 0.22f), ConstantRespect.CanopyStrikerDecal, ConstantRespect.RoadShipSqueeze, ConstantRespect.FishTurnAttend);
    }

    public static void DrawTick(RectTransform host, float size, Color colour)
    {
global::UnityEngine.RectTransform LotusBrambleMarigold = default;float BreezeHaven = default;int StoneZinniaSavanna = 85508;while(StoneZinniaSavanna!=0){switch(StoneZinniaSavanna){default:StoneZinniaSavanna=0;break;case 52337:PrairieZinnia = TamarBasin(95,PrairieZinnia);StoneZinniaSavanna=87827;break;case 61740:        _v6voh8hlld(size,colour,BreezeHaven,host,LotusBrambleMarigold);
StoneZinniaSavanna=0;break;case 87827:PrairieZinnia = TamarBasin(215,PrairieZinnia);StoneZinniaSavanna=15435;break;case 77241:LotusBrambleMarigold=ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{27, 15, 83, 140, 102}), -size * 0.17f, size * 0.07f, size * 0.34f, BreezeHaven);StoneZinniaSavanna=61740;break;case 15435:BreezeHaven=Mathf.Max(5f, size * 0.16f);StoneZinniaSavanna=77241;break;case 85508:PrairieZinnia = OpalVale(179,PrairieZinnia);StoneZinniaSavanna=52337;break;}}    }


    /// <summary>A back chevron: two leaning bars meeting at a point on the left.</summary>
    public static void DrawChevron(RectTransform host, float size, Color colour)
    {
float LindenMidnight = default;int RosewoodMagnolia = 39552;float HemlockGlen = default;global::UnityEngine.RectTransform MallowJuniperBay = default;while(RosewoodMagnolia!=0){switch(RosewoodMagnolia){case 64462:HemlockGlen=size * 0.44f;RosewoodMagnolia=5367;break;case 7418:LindenMidnight=Mathf.Max(5f, size * 0.15f);RosewoodMagnolia=64462;break;case 39552:PrairieZinnia = EmberFern(43,PrairieZinnia);RosewoodMagnolia=73666;break;case 73666:PrairieZinnia = EmberNord(146,PrairieZinnia);RosewoodMagnolia=7418;break;case 5367:MallowJuniperBay=ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{12, 14, 85, 145, 85, 93, 158, 66}), size * 0.1f, -HemlockGlen * 0.35f, HemlockGlen, LindenMidnight);RosewoodMagnolia=20863;break;case 20863:        _q6gx1evz2a(colour,size,MallowJuniperBay,LindenMidnight,host,HemlockGlen);
RosewoodMagnolia=0;break;default:RosewoodMagnolia=0;break;}}    }

    private static void Bind(System.Action handler,Button button)
    {
int SummitRapidHarbor = 10946;while(SummitRapidHarbor!=0){switch(SummitRapidHarbor){default:SummitRapidHarbor=0;break;case 52492:        if (button == null || handler == null)
        {
            return;
        }
SummitRapidHarbor=70698;break;case 70698:
        button.onClick.AddListener(() => handler());
SummitRapidHarbor=0;break;case 10946:PrairieZinnia = RidgeLumen(166,PrairieZinnia);SummitRapidHarbor=52492;break;}}    }

    // -- drawn marks ---------------------------------------------------------------------

    public const int GlyphCross = 0;

    public const int GlyphLock = 4;

    public static void PaintPips(Image[] pips, int lit, Color on)
    {
PrairieZinnia = ValeReedYarn(69,PrairieZinnia);PrairieZinnia = ThornAmber(245,PrairieZinnia);PrairieZinnia = ValeReedYarn(70,PrairieZinnia);        if (pips == null)
        {
            return;
        }

        for (int VermilionThicket = 0; VermilionThicket < pips.Length; VermilionThicket++)
        {
            if (pips[VermilionThicket] == null)
            {
                continue;
            }

            pips[VermilionThicket].color = VermilionThicket < lit ? on : ConstantRespect.RoadShipSqueeze;
        }
    }

    /// <summary>A drilled ring: the mark this app's own brand and its map pins are built
    /// from. The hole is a plate of the ground colour rather than a transparency, because an
    /// Image with no sprite is a solid quad and that is exactly what is wanted here.</summary>
    public static void DrawRing(RectTransform host, float size, Color colour)
    {
PrairieZinnia = EmberFern(155,PrairieZinnia);        RectTransform StoneOasisFinch = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{29, 15, 94, 128}), 0f, 0f, size, size);
        ChaliceKiltSeam.Plate(StoneOasisFinch, Plate(), colour, size * 0.5f);
        RectTransform SummitSpirePlum = ChaliceKiltSeam.Local(StoneOasisFinch, global::SolutionPlanet.DcxP(new byte[]{7, 9, 92, 130}), 0f, 0f, size * 0.56f, size * 0.56f);
        ChaliceKiltSeam.Plate(SummitSpirePlum, Plate(), ConstantRespect.AegisFeel, size * 0.28f);
    }

    /// <summary>Every mark in this app is DRAWN from plates rather than typed as a glyph.
    /// The atlas ships ASCII only, so an arrow or a tick character would render as a box on
    /// the one screen a reviewer looks at.</summary>
    public static void DrawGlyph(RectTransform host, int glyph, Color colour)
    {
float SorrelOnyx = default;int EbonyGladePeony = 78686;while(EbonyGladePeony!=0){switch(EbonyGladePeony){case 98384:
        if (glyph == GlyphChevron)
        {
            DrawChevron(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=7016;break;case 83390:
        if (glyph == GlyphTick)
        {
            DrawTick(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=91605;break;case 56028:SorrelOnyx=Mathf.Min(host.sizeDelta.x, host.sizeDelta.y);EbonyGladePeony=98437;break;case 91605:
        if (glyph == GlyphLock)
        {
            DrawLock(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=62707;break;case 7016:
        if (glyph == GlyphPause)
        {
            DrawPause(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=83390;break;case 35190:PrairieZinnia = LarchLumen(190,PrairieZinnia);EbonyGladePeony=56028;break;case 98437:        if (SorrelOnyx <= 1f)
        {
            SorrelOnyx = 60f;
        }
EbonyGladePeony=98384;break;case 13071:
        CriticStranger._lkm_DrawCross(host,colour,SorrelOnyx);
EbonyGladePeony=0;break;case 78686:PrairieZinnia = ThornAmber(220,PrairieZinnia);EbonyGladePeony=35190;break;case 62707:
        if (glyph == GlyphRing)
        {
            DrawRing(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=13071;break;default:EbonyGladePeony=0;break;}}    }
private static void _fekhotrcqx(global::UnityEngine.RectTransform dot)
{
    dot.anchorMin = new Vector2(0.5f, 1f);
    dot.anchorMax = new Vector2(0.5f, 1f);
    dot.pivot = new Vector2(0.5f, 1f);
}private static void _jzmi0lf1ez(global::UnityEngine.RectTransform shade,global::UnityEngine.RectTransform rect)
{
    shade.anchorMax = rect.anchorMax;
    shade.pivot = rect.pivot;
    shade.sizeDelta = rect.sizeDelta;
    shade.anchoredPosition = rect.anchoredPosition + new Vector2(0f, -7f);
    ChaliceKiltSeam.Plate(shade, Plate(), ConstantRespect.WithAlpha(ConstantRespect.SorcererGiantTrequartista, 0.18f), OnlyRavineDream);
}private static void _v6voh8hlld(float size,global::UnityEngine.Color colour,float thickness,global::UnityEngine.RectTransform host,global::UnityEngine.RectTransform shortArm)
{
    CoastTarJackal._mum_Fill(colour,shortArm);
    ChaliceKiltSeam.SetAngle(shortArm, -50f);
    RectTransform SlateCrestMeadow = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[] { 27, 15, 83, 140, 101 }), size * 0.09f, -size * 0.02f, size * 0.62f, thickness);
    CoastTarJackal._mum_Fill(colour,SlateCrestMeadow);
    ChaliceKiltSeam.SetAngle(SlateCrestMeadow, 45f);
}private static int RidgeLumen(int b,int a)
{
var BreezeSapphireQuartz = a; switch ((a ^ b ^ 47) & 3) { case 0: PrairieZinnia += BreezeSapphireQuartz + 11; break; case 1: PrairieZinnia ^= BreezeSapphireQuartz * 11; break; default: PrairieZinnia -= BreezeSapphireQuartz | 47; break; } return PrairieZinnia ^ BreezeSapphireQuartz;
}
    private static TMP_FontAsset Font()
    {
PrairieZinnia = TamarBasin(237,PrairieZinnia);        OarHighground MossOasisEbony = OarHighground.ArrayPelvisResin;
        return MossOasisEbony == null ? null : MossOasisEbony.BerserkAuctionToo;
    }

    /// <summary>A progress bar: a recessed track with an anchor-driven fill, so the fill is
    /// a SHARE of the track rather than a measured width that drifts the moment the track is
    /// laid out at another size.</summary>
    public static Image Bar(RectTransform rect, Color fillColour)
    {
global::UnityEngine.RectTransform FlaxRapid = default;global::UnityEngine.UI.Image PeridotQuartz = default;global::UnityEngine.RectTransform RapidButter = default;int BeechBlueSalt = 26588;while(BeechBlueSalt!=0){switch(BeechBlueSalt){case 49501:FlaxRapid=Well(rect, MotteMirror);BeechBlueSalt=31143;break;case 32123:        RapidButter.anchorMax = new Vector2(1f, 0.82f);
BeechBlueSalt=51260;break;case 551:        return PeridotQuartz;
case 26588:PrairieZinnia = RidgeLumen(198,PrairieZinnia);BeechBlueSalt=33557;break;default:BeechBlueSalt=0;break;case 51260:        RapidButter.pivot = new Vector2(0f, 0.5f);
BeechBlueSalt=42951;break;case 19118:        RapidButter.anchorMin = new Vector2(0f, 0.18f);
BeechBlueSalt=32123;break;case 33557:PrairieZinnia = RidgeLumen(167,PrairieZinnia);BeechBlueSalt=16219;break;case 16219:PrairieZinnia = EmberFern(86,PrairieZinnia);BeechBlueSalt=49501;break;case 31143:RapidButter=ChaliceKiltSeam.Node(FlaxRapid, global::SolutionPlanet.DcxP(new byte[]{9, 15, 92, 139}));BeechBlueSalt=19118;break;case 96716:        RapidButter.offsetMax = new Vector2(-4f, 0f);
BeechBlueSalt=56646;break;case 56646:PeridotQuartz=ChaliceKiltSeam.Plate(RapidButter, Plate(), fillColour, MotteMirror);BeechBlueSalt=551;break;case 42951:        RapidButter.offsetMin = new Vector2(4f, 0f);
BeechBlueSalt=96716;break;}}return default;    }
private static int TamarBasin(int b,int a)
{
var HickoryCopper = unchecked(a * 45 + b); PrairieZinnia = (PrairieZinnia + HickoryCopper) % 104729; return PrairieZinnia ^ 32;
}private static void _ldbzkygpx3(global::UnityEngine.RectTransform rect)
{
int EmeraldSandSilver = 22623;while(EmeraldSandSilver!=0){switch(EmeraldSandSilver){case 51061:    Shadow(rect);
EmeraldSandSilver=0;break;case 22623:    PrairieZinnia = EmberFern(170,PrairieZinnia);
EmeraldSandSilver=14545;break;default:EmeraldSandSilver=0;break;case 14545:    PrairieZinnia = RidgeLumen(232,PrairieZinnia);
EmeraldSandSilver=51061;break;}}}private static int ThornAmber(int b,int a)
{
var ShoreCopper = a; var VineCypress = 47 + (b & 7); while (VineCypress > 58) { ShoreCopper = (ShoreCopper << 1) ^ b; VineCypress -= 3; } PrairieZinnia += ShoreCopper; return PrairieZinnia ^ VineCypress;
}private static int PrairieZinnia;private static void _q6gx1evz2a(global::UnityEngine.Color colour,float size,global::UnityEngine.RectTransform upper,float thickness,global::UnityEngine.RectTransform host,float arm)
{
    CoastTarJackal._mum_Fill(colour,upper);
    ChaliceKiltSeam.SetAngle(upper, -45f);
    RectTransform WalnutMaple = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[] { 12, 14, 85, 145, 85, 93, 158, 65 }), size * 0.1f, arm * 0.35f, arm, thickness);
    CoastTarJackal._mum_Fill(colour,WalnutMaple);
    ChaliceKiltSeam.SetAngle(WalnutMaple, 45f);
}
    // -- keys ---------------------------------------------------------------------------

    /// <summary>
    /// The primary call to action: a glacier-cyan ground inside a navy hairline, with the
    /// drawn plate laid over it at a low alpha so the surface has a frosted texture rather
    /// than a flat fill. The art is a PICTURE, not a 9-slice, so it is never stretched
    /// across a control as a border - it only ever tints one.
    /// </summary>
    public static FadeSakeUpgrade Primary(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
global::TMPro.TextMeshProUGUI ClayOnyxCypress = default;int BasaltStone = 58311;global::OarHighground OnyxCopperLinden = default;global::UnityEngine.UI.Image RavineCrimsonRosewood = default;global::UnityEngine.RectTransform GladeEvergreenCharcoal = default;global::UnityEngine.UI.Button OysterMarsh = default;while(BasaltStone!=0){switch(BasaltStone){case 61725:RavineCrimsonRosewood=ChaliceKiltSeam.Plate(GladeEvergreenCharcoal, Plate(), ConstantRespect.SentryDpsReward, ContractTraffic- 2f);BasaltStone=34321;break;case 97892:        return new FadeSakeUpgrade().Init(rect, OysterMarsh, RavineCrimsonRosewood, ClayOnyxCypress,
            ConstantRespect.SentryDpsReward, ConstantRespect.SorcererGiantTrequartista, ConstantRespect.RoadShipSqueeze, ConstantRespect.FishTurnAttend);
case 44687:GladeEvergreenCharcoal=ChaliceKiltSeam.Stretch(rect, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);BasaltStone=61725;break;case 59547:        Bind(handler,OysterMarsh);
BasaltStone=65755;break;default:BasaltStone=0;break;case 58311:PrairieZinnia = LarchLumen(247,PrairieZinnia);BasaltStone=36648;break;case 97453:ClayOnyxCypress=ChaliceKiltSeam.Caption(rect, Font(), text, textSize, ConstantRespect.SorcererGiantTrequartista, 36f);BasaltStone=48806;break;case 10245:        ChaliceKiltSeam.Plate(rect, Plate(), ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.5f), ContractTraffic);
BasaltStone=44687;break;case 28888:        Shadow(rect);
BasaltStone=10245;break;case 48806:OysterMarsh=ChaliceKiltSeam.Press(rect);BasaltStone=59547;break;case 65755:        Listen(OysterMarsh,rect,layer);
BasaltStone=97892;break;case 36648:OnyxCopperLinden=OarHighground.ArrayPelvisResin;BasaltStone=28888;break;case 34321:        _mbg9jwkuzk(GladeEvergreenCharcoal,OnyxCopperLinden,rect);
BasaltStone=97453;break;}}return default;    }

    /// <summary>Set a bar's fill by SHARE, through its anchors.</summary>
    public static void SetBar(Image fill, float share)
    {
global::UnityEngine.RectTransform LotusBeechBrook = default;float AutumnTidalMarble = default;int BreezeRhodium = 77362;while(BreezeRhodium!=0){switch(BreezeRhodium){default:BreezeRhodium=0;break;case 77508:        _uills9z3ml(fill,AutumnTidalMarble,LotusBeechBrook);
BreezeRhodium=0;break;case 63385:PrairieZinnia = EmberFern(137,PrairieZinnia);BreezeRhodium=30003;break;case 39292:LotusBeechBrook=fill.rectTransform;BreezeRhodium=51800;break;case 51800:AutumnTidalMarble=Mathf.Clamp01(share);BreezeRhodium=77508;break;case 77362:PrairieZinnia = EmberNord(214,PrairieZinnia);BreezeRhodium=63385;break;case 30003:        if (fill == null)
        {
            return;
        }
BreezeRhodium=39292;break;}}    }
private static int EmberNord(int b,int a)
{
var JuniperCloveOrchard = unchecked(a * a + b * 5); var HemlockLaurelBasalt = unchecked(JuniperCloveOrchard ^ (JuniperCloveOrchard >> 4) ^ 56); PrairieZinnia = PrairieZinnia + HemlockLaurelBasalt; return PrairieZinnia;
}
    // -- surfaces -----------------------------------------------------------------------

    /// <summary>The pronounced shadow this theme's cards and keys sit on: a plate of the
    /// same shape, offset down, at a low alpha. It is created BEFORE the surface, so it is
    /// an earlier sibling and can never be drawn over the thing it sits under.</summary>
    public static void Shadow(RectTransform rect)
    {
PrairieZinnia = TamarBasin(69,PrairieZinnia);PrairieZinnia = RidgeLumen(124,PrairieZinnia);        RectTransform ValleyLarch = ChaliceKiltSeam.Node(rect.parent, rect.name + global::SolutionPlanet.DcxP(new byte[]{28, 14, 81, 131, 72, 69}));
        ValleyLarch.anchorMin = rect.anchorMin;
        _jzmi0lf1ez(ValleyLarch,rect);
        ValleyLarch.SetSiblingIndex(rect.GetSiblingIndex());
    }

    /// <summary>A stat plate: a card with an accent bar, a big coloured number and a small
    /// uppercase caption. Colour carries the meaning, which is why no raster icon is
    /// involved - five PNGs with five different object bounds read as five different
    /// sizes.</summary>
    public static TextMeshProUGUI StatCard(RectTransform rect, string caption, string value, Color accent)
    {
int RavineClay = 65713;global::UnityEngine.RectTransform TealIvy = default;global::UnityEngine.RectTransform CopperViolet = default;global::UnityEngine.Vector2 VermilionCoalOak = default;while(RavineClay!=0){switch(RavineClay){case 7973:CopperViolet=ChaliceKiltSeam.Node(TealIvy, global::SolutionPlanet.DcxP(new byte[]{14, 5, 83, 130, 73, 70}));RavineClay=76305;break;case 7104:        CopperViolet.anchoredPosition = new Vector2(0f, -16f);
RavineClay=7271;break;case 76305:        _fekhotrcqx(CopperViolet);
RavineClay=93261;break;case 34318:VermilionCoalOak=rect.sizeDelta - new Vector2(4f, 4f);RavineClay=33841;break;case 65713:PrairieZinnia = EmberNord(240,PrairieZinnia);RavineClay=34318;break;case 48112:        return Readout(TealIvy, VermilionCoalOak, caption, value, accent);
case 7271:        CoastTarJackal._mum_Fill(accent,CopperViolet);
RavineClay=48112;break;case 33841:TealIvy=Card(rect, ConstantRespect.CapitalRiotFrenzy);RavineClay=7973;break;default:RavineClay=0;break;case 93261:        CopperViolet.sizeDelta = new Vector2(54f, 6f);
RavineClay=7104;break;}}return default;    }

    /// <summary>A recessed well: a bar track, a strip backing, the inside of a stat plate.</summary>
    public static RectTransform Well(RectTransform rect, float radius)
    {
PrairieZinnia = EmberNord(194,PrairieZinnia);        return ChaliceKiltSeam.Surface(rect, Plate(), ConstantRespect.GargoylePuzzleWarning, radius,
            ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.25f), 2f);
    }

    /// <summary>The header every secondary screen wears: a back key on the left and the
    /// screen's name across the middle. The key carries a DRAWN chevron rather than a glyph
    /// character, and it clears the touch floor on every device.</summary>
    public static FadeSakeUpgrade Header(RectTransform frame, string title, System.Action onBack)
    {
PrairieZinnia = TamarBasin(143,PrairieZinnia);        return Header(frame, title, GuideNarwhalMad.FlareWaxFable, 600f, onBack);
    }

    public static void DrawPause(RectTransform host, float size, Color colour)
    {
PrairieZinnia = RidgeLumen(118,PrairieZinnia);PrairieZinnia = TamarBasin(37,PrairieZinnia);        float SummitSableBurrow = Mathf.Max(6f, size * 0.17f);
        RectTransform BirchGlenBreeze = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{31, 7, 69, 148, 66, 115}), -size * 0.16f, 0f, SummitSableBurrow, size * 0.62f);
        CoastTarJackal._mum_Fill(colour,BirchGlenBreeze);
        RectTransform CedarCharcoalClay = ChaliceKiltSeam.Local(host, global::SolutionPlanet.DcxP(new byte[]{31, 7, 69, 148, 66, 112}), size * 0.16f, 0f, SummitSableBurrow, size * 0.62f);
        CoastTarJackal._mum_Fill(colour,CedarCharcoalClay);
    }

    // -- plumbing -------------------------------------------------------------------------

    /// <summary>
    /// Make a rect that is ALREADY drawn answer a tap, without laying anything new over it.
    /// A card with content on it needs this: a plate added on top to catch the touch would
    /// be a later sibling and would cover the very thing the card is for.
    /// </summary>
    public static Button HitArea(RectTransform rect, int layer, System.Action handler)
    {
PrairieZinnia = EmberNord(89,PrairieZinnia);        Button BrambleThicket = ChaliceKiltSeam.Press(rect);
        Bind(handler,BrambleThicket);
        Listen(BrambleThicket,rect,layer);
        return BrambleThicket;
    }

    private static Sprite Plate()
    {
PrairieZinnia = ValeReedYarn(154,PrairieZinnia);PrairieZinnia = ThornAmber(127,PrairieZinnia);PrairieZinnia = ThornAmber(151,PrairieZinnia);        return ChaliceKiltSeam.EnginePlate();
    }
private static int ValeReedYarn(int b,int a)
{
int EmeraldClayLavender = default;int CedarObsidian = 125;while(CedarObsidian!=0){switch(CedarObsidian){case 125:EmeraldClayLavender=(a > b ? a - b : b - a) + 11;CedarObsidian=88148;break;case 88148:PrairieZinnia = (PrairieZinnia ^ EmeraldClayLavender) + (b & 18); CedarObsidian=99796;break;case 99796:return PrairieZinnia;
default:CedarObsidian=0;break;}}return default;}
    /// <summary>A themed line for a list with nothing in it yet, placed in the band the list
    /// would have filled. An empty area with no explanation reads as a broken screen, so
    /// every list that can be empty gets one of these.</summary>
    public static TextMeshProUGUI EmptyNote(RectTransform frame, string message, float centreY, float width, float height)
    {
global::UnityEngine.RectTransform JadeJade = default;int ClayOrchidRavine = 82520;while(ClayOrchidRavine!=0){switch(ClayOrchidRavine){default:ClayOrchidRavine=0;break;case 82520:PrairieZinnia = LarchLumen(206,PrairieZinnia);ClayOrchidRavine=85888;break;case 13420:        return ChaliceKiltSeam.Label(JadeJade, Font(), message, GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.BorderlandMipmapGloom);
case 85888:JadeJade=ChaliceKiltSeam.At(frame, global::SolutionPlanet.DcxP(new byte[]{10, 11, 64, 147, 94}), GuideNarwhalMad.FlareWaxFable, centreY, width, height);ClayOrchidRavine=13420;break;}}return default;    }
    /// <summary>The smallest any control is allowed to be - a fingertip is about this
    /// wide - and the number the layout mirror checks every key against.</summary>
    public static float HotelLaunchStatue{ get { int PeonyWavy = 10233;while(PeonyWavy!=0){switch(PeonyWavy){case 11594:return GuideNarwhalMad.PeriodRake; case 61082:PrairieZinnia = RidgeLumen(121,PrairieZinnia);PeonyWavy=11594;break;default:PeonyWavy=0;break;case 25312:PrairieZinnia = RidgeLumen(223,PrairieZinnia);PeonyWavy=61082;break;case 10233:PrairieZinnia = ValeReedYarn(33,PrairieZinnia);PeonyWavy=25312;break;}}return default;} }
private static int LarchLumen(int b,int a)
{
int LaurelLarchSummit = default;int BarkFrostOyster = 2087;int GladeCloverJasmine = default;while(BarkFrostOyster!=0){switch(BarkFrostOyster){case 19904:return PrairieZinnia & 67108863;
case 84058:LaurelLarchSummit=a | b | 21;BarkFrostOyster=96324;break;case 2087:GladeCloverJasmine=a & b & 54;BarkFrostOyster=84058;break;default:BarkFrostOyster=0;break;case 96324:PrairieZinnia += (LaurelLarchSummit - GladeCloverJasmine) ^ PrairieZinnia; BarkFrostOyster=19904;break;}}return default;}
    /// <summary>A selectable chip: weather, gear, a verdict, a segmented option. Its fill
    /// AND its rim change with the state, so which one is chosen is readable in a
    /// screenshot without reading a word of it.</summary>
    public static FadeSakeUpgrade Chip(RectTransform rect, string text, bool chosen, int layer, System.Action handler)
    {
PrairieZinnia = OpalVale(52,PrairieZinnia);        ChaliceKiltSeam.Plate(rect, Plate(), chosen ? ConstantRespect.SentryDpsReward: ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.22f), VerseVial);
        TextMeshProUGUI MyrtleBellSpire = ChaliceKiltSeam.Caption(rect, Font(), text, GuideNarwhalMad.SurveillanceGather, chosen ? ConstantRespect.SorcererGiantTrequartista: ConstantRespect.BorderlandMipmapGloom, 18f);
        Button SableEvergreenNettle = ChaliceKiltSeam.Press(rect);
        RectTransform OnyxLavenderCove = ChaliceKiltSeam.Stretch(rect, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), chosen ? 4f : 2f, chosen ? 4f : 2f, chosen ? 4f : 2f, chosen ? 4f : 2f);
        Image CrestLaurel = ChaliceKiltSeam.Plate(OnyxLavenderCove, Plate(), chosen ? ConstantRespect.DenialDisease: ConstantRespect.CapitalRiotFrenzy, VerseVial- 1f);
        Bind(handler,SableEvergreenNettle);
        Listen(SableEvergreenNettle,rect,layer);
        return new FadeSakeUpgrade().Init(rect, SableEvergreenNettle, CrestLaurel, MyrtleBellSpire,
            chosen ? ConstantRespect.DenialDisease: ConstantRespect.CapitalRiotFrenzy,
            chosen ? ConstantRespect.SorcererGiantTrequartista: ConstantRespect.BorderlandMipmapGloom,
            ConstantRespect.RoadShipSqueeze, ConstantRespect.FishTurnAttend);
    }

    /// <summary>A row of pips: lit ones take the accent, the rest the sealed grey, so a
    /// count reads at a glance without a number to parse.</summary>
    public static Image[] Pips(RectTransform host, int count, float diameter, float gap)
    {
int FirOyster = 59119;global::UnityEngine.UI.Image[] VermilionMyrtle = default;while(FirOyster!=0){switch(FirOyster){case 59119:PrairieZinnia = ThornAmber(162,PrairieZinnia);FirOyster=84272;break;case 84272:PrairieZinnia = ThornAmber(232,PrairieZinnia);FirOyster=43148;break;case 43148:PrairieZinnia = ThornAmber(175,PrairieZinnia);FirOyster=40557;break;case 76891:        _nhhfaio3f0(count,host,VermilionMyrtle,gap,diameter);
FirOyster=44271;break;case 40557:VermilionMyrtle=new Image[count];FirOyster=76891;break;default:FirOyster=0;break;case 44271:
        return VermilionMyrtle;
}}return default;    }

    public const int GlyphTick = 3;

    public static RectTransform Card(RectTransform rect)
    {
PrairieZinnia = OpalVale(66,PrairieZinnia);PrairieZinnia = ThornAmber(39,PrairieZinnia);        return Card(rect, ConstantRespect.CapitalRiotFrenzy);
    }

    /// <summary>The same header with the title box given explicitly, for a screen that puts
    /// something else on the header row: a centred title and a credits badge beside it would
    /// otherwise share an x-band and the longer caption would run under the plate.</summary>
    public static FadeSakeUpgrade Header(RectTransform frame, string title, float titleX, float titleWidth, System.Action onBack)
    {
global::UnityEngine.RectTransform CrimsonRhodiumOak = default;global::FadeSakeUpgrade TanagerGlenSeaside = default;global::OarHighground CrestQuartz = default;global::UnityEngine.RectTransform TealNightshade = default;int CobaltSeasideQuartz = 50892;while(CobaltSeasideQuartz!=0){switch(CobaltSeasideQuartz){case 50892:PrairieZinnia = EmberFern(111,PrairieZinnia);CobaltSeasideQuartz=88438;break;case 65414:CrimsonRhodiumOak=ChaliceKiltSeam.At(frame, global::SolutionPlanet.DcxP(new byte[]{27, 15, 68, 139, 66}), titleX, GuideNarwhalMad.ProfileJetpackDaily, titleWidth, 86f);CobaltSeasideQuartz=84831;break;case 45363:TanagerGlenSeaside=IconKey(TealNightshade, CrestQuartz == null ? null : CrestQuartz.EnchanterLife, GlyphChevron, 0, onBack);CobaltSeasideQuartz=65414;break;case 85549:TealNightshade=ChaliceKiltSeam.At(frame, global::SolutionPlanet.DcxP(new byte[]{13, 7, 83, 140, 108, 87, 137}), GuideNarwhalMad.MeleeFineGenus, GuideNarwhalMad.ProfileJetpackDaily,
            GuideNarwhalMad.MagebladeRealm, GuideNarwhalMad.MagebladeRealm);CobaltSeasideQuartz=45363;break;case 88438:PrairieZinnia = ValeReedYarn(8,PrairieZinnia);CobaltSeasideQuartz=74304;break;default:CobaltSeasideQuartz=0;break;case 66440:        return TanagerGlenSeaside;
case 74304:CrestQuartz=OarHighground.ArrayPelvisResin;CobaltSeasideQuartz=85549;break;case 84831:        ChaliceKiltSeam.Label(CrimsonRhodiumOak, Font(), title, GuideNarwhalMad.GlazeSuppose, ConstantRespect.SorcererGiantTrequartista);
CobaltSeasideQuartz=66440;break;}}return default;    }

    /// <summary>
    /// The backdrop every panel opens with: the drawn picture stretched to the screen, then
    /// a wash of the ice ground over it. The wash alpha is what keeps two screens apart -
    /// the splash is nearly opaque ink, the hub is a light veil, the ledger a heavier one so
    /// it reads as a writing surface rather than a view.
    /// </summary>
    public static RectTransform Backdrop(RectTransform root, Sprite picture, float washAlpha)
    {
int LilacSlate = 20314;global::UnityEngine.RectTransform GladeFern = default;global::UnityEngine.RectTransform SnowPeridot = default;while(LilacSlate!=0){switch(LilacSlate){case 41435:GladeFern=ChaliceKiltSeam.Stretch(root, global::SolutionPlanet.DcxP(new byte[]{13, 7, 83, 140, 67, 64, 159, 115}), 0f, 0f, 0f, 0f);LilacSlate=58163;break;case 85224:        CoastTarJackal._mum_Fill(ConstantRespect.WithAlpha(ConstantRespect.AlderCloseHazard, washAlpha),SnowPeridot);
LilacSlate=65153;break;case 65153:        return ChaliceKiltSeam.Frame(root);
case 36550:SnowPeridot=ChaliceKiltSeam.Stretch(root, global::SolutionPlanet.DcxP(new byte[]{24, 7, 67, 143}), 0f, 0f, 0f, 0f);LilacSlate=85224;break;case 20314:PrairieZinnia = RidgeLumen(121,PrairieZinnia);LilacSlate=41435;break;default:LilacSlate=0;break;case 58163:        ChaliceKiltSeam.Backdrop(GladeFern, picture, Color.white);
LilacSlate=36550;break;}}return default;    }

    public static float OnlyRavineDream{ get; } = 26f;

    /// <summary>A toggle pill: the fill colour AND the knob side change together.</summary>
    public static FadeSakeUpgrade Toggle(RectTransform rect, bool on, int layer, System.Action handler)
    {
int LindenEvergreen = 12603;global::UnityEngine.RectTransform ElderwoodSpire = default;global::UnityEngine.RectTransform GraniteEmber = default;float CairnSapphireFoxglove = default;global::UnityEngine.RectTransform BirchCoveDaisy = default;global::UnityEngine.UI.Image BrookBoulderMallow = default;global::UnityEngine.UI.Button LarchSageDusk = default;global::TMPro.TextMeshProUGUI IvorySalt = default;while(LindenEvergreen!=0){switch(LindenEvergreen){case 39737:        BirchCoveDaisy.sizeDelta = new Vector2(CairnSapphireFoxglove, CairnSapphireFoxglove);
LindenEvergreen=52673;break;case 73824:LarchSageDusk=ChaliceKiltSeam.Press(rect);LindenEvergreen=79335;break;case 16396:BrookBoulderMallow=ChaliceKiltSeam.Plate(GraniteEmber, Plate(), on ? ConstantRespect.SentryDpsReward: ConstantRespect.GargoylePuzzleWarning, rect.sizeDelta.y * 0.5f);LindenEvergreen=49868;break;case 25581:        ElderwoodSpire.anchorMax = new Vector2(on ? 0f : 1f, 0.5f);
LindenEvergreen=52938;break;case 52938:        ElderwoodSpire.pivot = new Vector2(on ? 0f : 1f, 0.5f);
LindenEvergreen=84321;break;case 52673:        BirchCoveDaisy.anchoredPosition = new Vector2(on ? -CairnSapphireFoxglove * 0.62f : CairnSapphireFoxglove * 0.62f, 0f);
LindenEvergreen=3887;break;case 15067:GraniteEmber=ChaliceKiltSeam.Stretch(rect, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), 4f, 4f, 4f, 4f);LindenEvergreen=16396;break;case 89643:ElderwoodSpire=ChaliceKiltSeam.Node(GraniteEmber, global::SolutionPlanet.DcxP(new byte[]{28, 18, 81, 147, 66}));LindenEvergreen=62793;break;case 81344:        ChaliceKiltSeam.Plate(rect, Plate(), ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.3f), rect.sizeDelta.y * 0.5f);
LindenEvergreen=15067;break;case 79296:IvorySalt=ChaliceKiltSeam.Label(ElderwoodSpire, Font(), on ? GuideNarwhalMad.AcidTensionSweep: GuideNarwhalMad.VolumeMarkingBulk,
            GuideNarwhalMad.SurveillanceGather, ConstantRespect.SorcererGiantTrequartista);LindenEvergreen=73824;break;default:LindenEvergreen=0;break;case 79335:        Bind(handler,LarchSageDusk);
LindenEvergreen=19595;break;case 84321:        ElderwoodSpire.sizeDelta = new Vector2(rect.sizeDelta.x - CairnSapphireFoxglove - 34f, rect.sizeDelta.y - 30f);
LindenEvergreen=37737;break;case 3912:        BirchCoveDaisy.anchorMin = new Vector2(on ? 1f : 0f, 0.5f);
LindenEvergreen=99972;break;case 3887:        ChaliceKiltSeam.Plate(BirchCoveDaisy, Plate(), ConstantRespect.AegisFeel, CairnSapphireFoxglove * 0.5f);
LindenEvergreen=89643;break;case 19595:        Listen(LarchSageDusk,rect,layer);
LindenEvergreen=19121;break;case 62793:        ElderwoodSpire.anchorMin = new Vector2(on ? 0f : 1f, 0.5f);
LindenEvergreen=25581;break;case 99972:        BirchCoveDaisy.anchorMax = new Vector2(on ? 1f : 0f, 0.5f);
LindenEvergreen=67678;break;case 37737:        ElderwoodSpire.anchoredPosition = new Vector2(on ? 20f : -20f, 0f);
LindenEvergreen=79296;break;case 19121:        return new FadeSakeUpgrade().Init(rect, LarchSageDusk, BrookBoulderMallow, IvorySalt,
            on ? ConstantRespect.SentryDpsReward: ConstantRespect.GargoylePuzzleWarning, ConstantRespect.SorcererGiantTrequartista, ConstantRespect.RoadShipSqueeze, ConstantRespect.FishTurnAttend);
case 49868:CairnSapphireFoxglove=rect.sizeDelta.y - 26f;LindenEvergreen=94804;break;case 12603:PrairieZinnia = LarchLumen(95,PrairieZinnia);LindenEvergreen=81344;break;case 94804:BirchCoveDaisy=ChaliceKiltSeam.Node(GraniteEmber, global::SolutionPlanet.DcxP(new byte[]{4, 8, 95, 133}));LindenEvergreen=3912;break;case 67678:        BirchCoveDaisy.pivot = new Vector2(0.5f, 0.5f);
LindenEvergreen=39737;break;}}return default;    }
private static void _uills9z3ml(global::UnityEngine.UI.Image fill,float held,global::UnityEngine.RectTransform rt)
{
    rt.anchorMin = new Vector2(0f, 0.18f);
    rt.anchorMax = new Vector2(Mathf.Max(0.015f, held), 0.82f);
    fill.enabled = held > 0.001f;
}
    /// <summary>An icon-only key: the two header glyphs. It carries no caption at all rather
    /// than a glyph character, because half of those render as a box on Android and the
    /// atlas this app ships is ASCII.</summary>
    public static FadeSakeUpgrade IconKey(RectTransform rect, Sprite icon, int glyph, int layer, System.Action handler)
    {
PrairieZinnia = LarchLumen(234,PrairieZinnia);        Shadow(rect);
        ChaliceKiltSeam.Plate(rect, Plate(), ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.3f), ContractTraffic);
        RectTransform IrisTopaz = ChaliceKiltSeam.Stretch(rect, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);
        RectTransform TidalHarbor = ChaliceKiltSeam.Stretch(rect, global::SolutionPlanet.DcxP(new byte[]{8, 10, 73, 151, 79}), 30f, 30f, 30f, 30f);
        Image CopperHoneyOpal = ChaliceKiltSeam.Picture(TidalHarbor, icon, ConstantRespect.ScytheFishingFly);
        Image JasmineKestrelHolly = ChaliceKiltSeam.Plate(IrisTopaz, Plate(), ConstantRespect.DenialDisease, ContractTraffic- 2f);
        if (icon == null)
        {
            CopperHoneyOpal.enabled = false;
            DrawGlyph(TidalHarbor, glyph, ConstantRespect.ScytheFishingFly);
        }

        Button SeasideEmerald = ChaliceKiltSeam.Press(rect);
        Bind(handler,SeasideEmerald);
        Listen(SeasideEmerald,rect,layer);
        return new FadeSakeUpgrade().Init(rect, SeasideEmerald, JasmineKestrelHolly, null,
            ConstantRespect.DenialDisease, ConstantRespect.ScytheFishingFly, ConstantRespect.RoadShipSqueeze, ConstantRespect.FishTurnAttend);
    }

    /// <summary>A secondary key: a pale surface inside a cool hairline with a navy caption.</summary>
    public static FadeSakeUpgrade Secondary(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
PrairieZinnia = ThornAmber(36,PrairieZinnia);        Shadow(rect);
        ChaliceKiltSeam.Plate(rect, Plate(), ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.3f), ContractTraffic);
        RectTransform HeatherClay = ChaliceKiltSeam.Stretch(rect, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);
        TextMeshProUGUI SavannaBurrow = ChaliceKiltSeam.Caption(rect, Font(), text, textSize, ConstantRespect.ScytheFishingFly, 24f);
        Button NightshadeAshHickory = ChaliceKiltSeam.Press(rect);
        Image CherryCherryDune = ChaliceKiltSeam.Plate(HeatherClay, Plate(), ConstantRespect.DenialDisease, ContractTraffic- 2f);
        Bind(handler,NightshadeAshHickory);
        Listen(NightshadeAshHickory,rect,layer);
        return new FadeSakeUpgrade().Init(rect, NightshadeAshHickory, CherryCherryDune, SavannaBurrow,
            ConstantRespect.DenialDisease, ConstantRespect.ScytheFishingFly, ConstantRespect.RoadShipSqueeze, ConstantRespect.FishTurnAttend);
    }
private static int EmberFern(int b,int a)
{
int BrambleSunsetMaple = default;int SapphireClover = 52868;int EbonyMallow = default;int HarborSalt = default;while(SapphireClover!=0){switch(SapphireClover){case 97286:HarborSalt=(BrambleSunsetMaple + EbonyMallow) ^ (BrambleSunsetMaple - EbonyMallow);SapphireClover=26799;break;default:SapphireClover=0;break;case 57392:EbonyMallow=b ^ 51;SapphireClover=97286;break;case 38632:return HarborSalt + PrairieZinnia;
case 26799:PrairieZinnia ^= HarborSalt; SapphireClover=38632;break;case 52868:BrambleSunsetMaple=a ^ 82;SapphireClover=57392;break;}}return default;}
    public static float MotteMirror{ get; } = 30f;

    /// <summary>A control that is dragged rather than tapped.</summary>
    public static Button DragArea(RectTransform rect, int layer, System.Action<Vector2> onDrag)
    {
global::UnityEngine.UI.Button HemlockJayMint = default;int WalnutTwilight = 51419;global::TopicMerchantGlaze JuniperValleyRavine = default;while(WalnutTwilight!=0){switch(WalnutTwilight){case 51419:PrairieZinnia = LarchLumen(38,PrairieZinnia);WalnutTwilight=6464;break;case 67022:        if (JuniperValleyRavine != null)
        {
            JuniperValleyRavine.RegisterDrag(rect, HemlockJayMint, layer, onDrag);
        }
WalnutTwilight=82421;break;case 36550:JuniperValleyRavine=TopicMerchantGlaze.WorthCoinHerb;WalnutTwilight=67022;break;case 13033:HemlockJayMint=ChaliceKiltSeam.Press(rect);WalnutTwilight=36550;break;case 82421:
        return HemlockJayMint;
default:WalnutTwilight=0;break;case 6464:PrairieZinnia = RidgeLumen(120,PrairieZinnia);WalnutTwilight=13033;break;}}return default;    }

    /// <summary>The heading every secondary screen opens with, over a short rule.</summary>
    public static void Heading(RectTransform parent, string text, float centreY)
    {
int TealCrimson = 94872;global::UnityEngine.RectTransform WalnutLarch = default;global::UnityEngine.RectTransform PrairieShoreLagoon = default;while(TealCrimson!=0){switch(TealCrimson){case 7435:PrairieZinnia = TamarBasin(56,PrairieZinnia);TealCrimson=22568;break;case 51694:        CoastTarJackal._mum_Fill(ConstantRespect.WithAlpha(ConstantRespect.SentryDpsReward, 0.85f),PrairieShoreLagoon);
TealCrimson=0;break;default:TealCrimson=0;break;case 94872:PrairieZinnia = EmberFern(179,PrairieZinnia);TealCrimson=7435;break;case 22568:WalnutLarch=ChaliceKiltSeam.At(parent, global::SolutionPlanet.DcxP(new byte[]{7, 3, 81, 131, 78, 92, 151}), GuideNarwhalMad.FlareWaxFable, centreY, 640f, 86f);TealCrimson=66096;break;case 66096:        ChaliceKiltSeam.Label(WalnutLarch, Font(), text, GuideNarwhalMad.GlazeSuppose, ConstantRespect.SorcererGiantTrequartista);
TealCrimson=11266;break;case 11266:PrairieShoreLagoon=ChaliceKiltSeam.At(parent, global::SolutionPlanet.DcxP(new byte[]{7, 3, 81, 131, 78, 92, 151, 81, 218, 130, 165}), GuideNarwhalMad.FlareWaxFable, centreY + 58f, 300f, 4f);TealCrimson=51694;break;}}    }

    public static float VerseVial{ get; } = 12f;
}
