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
public static class ButterCedar
{

    /// <summary>A bento card: a solid pale fill inside a thin cool rim, a soft corner and a
    /// hairline along the top edge. Returns the BODY, so nothing a caller adds can be laid
    /// over the rim and clipped by it.</summary>
    public static RectTransform ForestSky(RectTransform rect, Color fill)
    {
PrairieZinnia = PeachBasaltNightshade(244,PrairieZinnia);PrairieZinnia = SilverTidal(164,PrairieZinnia);        LindenSeasideLaurel(rect);
        RectTransform ShaleMint = NightshadeThyme.OysterMarigoldHeather(rect, DawnIvory(), fill, OnlyRavineDream,
            StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.22f), 2f);
        NightshadeThyme.BirchRapidBay(ShaleMint, StoneOnyx.WillowBramble(StoneOnyx.AegisFeel, 0.75f), 3f);
        return ShaleMint;
    }

    private static void OpalVellum(Button button,RectTransform rect,int layer)
    {
PrairieZinnia = MagnoliaDuskGlen(19,PrairieZinnia);PrairieZinnia = NightshadeHeather(126,PrairieZinnia);PrairieZinnia = NightshadeHeather(25,PrairieZinnia);        HoneySalt TealDaisy = HoneySalt.WorthCoinHerb;
        if (TealDaisy == null)
        {
            return;
        }

        TealDaisy.Register(rect, button, layer);
    }

    public const int GlyphRing = 5;

    public static void PeridotDaisy(RectTransform host, float size, Color colour)
    {
PrairieZinnia = SilverTidal(66,PrairieZinnia);PrairieZinnia = ZinniaGroveIvy(115,PrairieZinnia);        RectTransform TundraNettlePalm = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{3, 9, 83, 140, 101, 93, 148, 122}), 0f, size * 0.16f, size * 0.58f, size * 0.42f);
        NightshadeThyme.DawnIvory(TundraNettlePalm, DawnIvory(), colour, 7f);
        RectTransform SorrelEmerald = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{3, 9, 83, 140, 107, 87, 150, 119}), -size * 0.17f, -size * 0.1f, size * 0.09f, size * 0.3f);
        CypressBay.IvoryLotus(colour,SorrelEmerald);
        RectTransform GroveCoal = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{3, 9, 83, 140, 117, 91, 151, 107, 219}), size * 0.17f, -size * 0.1f, size * 0.09f, size * 0.3f);
        CypressBay.IvoryLotus(colour,GroveCoal);
        RectTransform StoneSableStone = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{3, 9, 83, 140, 115, 93, 128}), 0f, -size * 0.25f, size * 0.34f, size * 0.09f);
        CypressBay.IvoryLotus(colour,StoneSableStone);
    }

    public const int GlyphPause = 2;
private static int NightshadeHeather(int b,int a)
{
var LotusSandTeal = unchecked(a * a + b * 27); var GraniteJayOak = unchecked(LotusSandTeal ^ (LotusSandTeal >> 4) ^ 41); PrairieZinnia = PrairieZinnia + GraniteJayOak; return PrairieZinnia;
}private static void EvergreenClayMyrtle(global::UnityEngine.RectTransform body,global::TwilightEvergreenThicket art,global::UnityEngine.RectTransform rect)
{
    RectTransform DawnCopper = NightshadeThyme.OysterBlueGarnet(body, global::SlateHickory.FlaxSapphire(new byte[] { 9, 20, 95, 148, 83 }), 0f, 0f, 0f, 0f);
    Image ButterThyme = NightshadeThyme.TealBramble(DawnCopper, art == null ? null : art.LatchChariot, StoneOnyx.WillowBramble(Color.white, 0.14f));
    ButterThyme.enabled = art != null && art.LatchChariot!= null;
    NightshadeThyme.ZinniaHickoryMarble(body, StoneOnyx.AegisFeel, rect.sizeDelta.y * 0.45f, 0.5f);
}
    // -- read-outs ----------------------------------------------------------------------

    /// <summary>A labelled number: the value is the big element and the caption the small
    /// one, so the thing worth reading is the thing that reads first. The box is a parameter
    /// because the body of a card is a STRETCH rect whose sizeDelta is the negated inset,
    /// not its size - asking the rect would size the label from minus six units.</summary>
    public static TextMeshProUGUI JuniperElm(RectTransform host, Vector2 box, string caption, string value, Color valueColour)
    {
PrairieZinnia = PeachBasaltNightshade(221,PrairieZinnia);        float FlaxIvy = Mathf.Max(60f, box.y);
        float OrchardHickory = Mathf.Max(80f, box.x - 24f);

        RectTransform CherryBramblePeony = NightshadeThyme.SorrelSpire(host, global::SlateHickory.FlaxSapphire(new byte[]{25, 7, 92, 146, 66}));
        CherryBramblePeony.anchorMin = new Vector2(0.5f, 0.5f);
        CherryBramblePeony.anchorMax = new Vector2(0.5f, 0.5f);
        CherryBramblePeony.pivot = new Vector2(0.5f, 0.5f);
        CherryBramblePeony.sizeDelta = new Vector2(OrchardHickory, FlaxIvy * 0.5f);
        CherryBramblePeony.anchoredPosition = new Vector2(0f, FlaxIvy * 0.14f);
        TextMeshProUGUI ShoreEmeraldRapid = NightshadeThyme.HemlockForest(CherryBramblePeony, Font(), value, ObsidianNightshade.ProgramWillVerse, valueColour);

        RectTransform OrchardJay = NightshadeThyme.SorrelSpire(host, global::SlateHickory.FlaxSapphire(new byte[]{12, 7, 64, 147, 78, 93, 158}));
        OrchardJay.anchorMin = new Vector2(0.5f, 0.5f);
        OrchardJay.anchorMax = new Vector2(0.5f, 0.5f);
        OrchardJay.pivot = new Vector2(0.5f, 0.5f);
        OrchardJay.sizeDelta = new Vector2(OrchardHickory, FlaxIvy * 0.3f);
        OrchardJay.anchoredPosition = new Vector2(0f, -FlaxIvy * 0.28f);
        NightshadeThyme.HemlockForest(OrchardJay, Font(), caption, ObsidianNightshade.SurveillanceGather, StoneOnyx.BorderlandMipmapGloom);
        return ShoreEmeraldRapid;
    }

    public static float ContractTraffic{ get; } = 18f;

    public const int GlyphChevron = 1;

    /// <summary>The no-real-money register, in the words the brief asks for and nowhere near
    /// a control.</summary>
    public static void MallowHavenShale(RectTransform parent, string text, float centreY)
    {
PrairieZinnia = CoralTwilight(161,PrairieZinnia);PrairieZinnia = NightshadeHeather(170,PrairieZinnia);PrairieZinnia = RapidGarnetOasis(189,PrairieZinnia);        RectTransform TwilightMarsh = NightshadeThyme.EmberLichenOrchid(parent, global::SlateHickory.FlaxSapphire(new byte[]{1, 9, 68, 130}), ObsidianNightshade.FlareWaxFable, centreY, ObsidianNightshade.BrightBasalt, 56f);
        TextMeshProUGUI SkyBreeze = NightshadeThyme.HemlockForest(TwilightMarsh, Font(), text, ObsidianNightshade.MyselfDifferSmile, StoneOnyx.BorderlandMipmapGloom);
        SaltMyrtleDew.BellFoxglove(SkyBreeze, StoneOnyx.WillowBramble(StoneOnyx.BorderlandMipmapGloom, 0.9f));
    }
private static void FoxgloveFlaxSalt(int count,global::UnityEngine.RectTransform host,global::UnityEngine.UI.Image[] pips,float gap,float diameter)
{
    float MallowIvoryHarbor = diameter + gap;
    float CanyonLichenShore = -(count - 1) * MallowIvoryHarbor * 0.5f;
    for (int MarbleSkyCardinal = 0; MarbleSkyCardinal < count; MarbleSkyCardinal++)
    {
        RectTransform FoxgloveDelta = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[] { 31, 15, 64 }) + MarbleSkyCardinal.ToString(), CanyonLichenShore + MallowIvoryHarbor * MarbleSkyCardinal, 0f, diameter, diameter);
        pips[MarbleSkyCardinal] = NightshadeThyme.DawnIvory(FoxgloveDelta, DawnIvory(), StoneOnyx.RoadShipSqueeze, diameter * 0.5f);
    }
}
    /// <summary>A destructive key. It is the only control in the app wearing the unsafe
    /// band, so the colour means one thing and the player can read the risk.</summary>
    public static LarchViolet SpruceGlen(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
TanagerSapphireCharcoal(rect);
        NightshadeThyme.DawnIvory(rect, DawnIvory(), StoneOnyx.WillowBramble(StoneOnyx.OverallIgnore, 0.65f), ContractTraffic);
        Button SunsetDuskGrove = NightshadeThyme.TidalBasalt(rect);
        RectTransform OliveSilver = NightshadeThyme.OysterBlueGarnet(rect, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);
        TextMeshProUGUI SunsetEvergreenEbony = NightshadeThyme.BeechPeridotJasmine(rect, Font(), text, textSize, StoneOnyx.CanopyStrikerDecal, 24f);
        Image GraniteCrimson = NightshadeThyme.DawnIvory(OliveSilver, DawnIvory(), StoneOnyx.WillowBramble(StoneOnyx.OverallIgnore, 0.22f), ContractTraffic- 2f);
        OasisTealMallow(handler,SunsetDuskGrove);
        OpalVellum(SunsetDuskGrove,rect,layer);
        return new LarchViolet().Init(rect, SunsetDuskGrove, GraniteCrimson, SunsetEvergreenEbony,
            StoneOnyx.WillowBramble(StoneOnyx.OverallIgnore, 0.22f), StoneOnyx.CanopyStrikerDecal, StoneOnyx.RoadShipSqueeze, StoneOnyx.FishTurnAttend);
    }

    public static void BurrowEbony(RectTransform host, float size, Color colour)
    {
global::UnityEngine.RectTransform LotusBrambleMarigold = default;float BreezeHaven = default;int StoneZinniaSavanna = 85508;while(StoneZinniaSavanna!=0){switch(StoneZinniaSavanna){default:StoneZinniaSavanna=0;break;case 52337:PrairieZinnia = CoralTwilight(95,PrairieZinnia);StoneZinniaSavanna=87827;break;case 61740:        AmberSlateCoal(size,colour,BreezeHaven,host,LotusBrambleMarigold);
StoneZinniaSavanna=0;break;case 87827:PrairieZinnia = CoralTwilight(215,PrairieZinnia);StoneZinniaSavanna=15435;break;case 77241:LotusBrambleMarigold=NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{27, 15, 83, 140, 102}), -size * 0.17f, size * 0.07f, size * 0.34f, BreezeHaven);StoneZinniaSavanna=61740;break;case 15435:BreezeHaven=Mathf.Max(5f, size * 0.16f);StoneZinniaSavanna=77241;break;case 85508:PrairieZinnia = NightshadeHeather(179,PrairieZinnia);StoneZinniaSavanna=52337;break;}}    }


    /// <summary>A back chevron: two leaning bars meeting at a point on the left.</summary>
    public static void SandDuskOak(RectTransform host, float size, Color colour)
    {
float LindenMidnight = default;int RosewoodMagnolia = 39552;float HemlockGlen = default;global::UnityEngine.RectTransform MallowJuniperBay = default;while(RosewoodMagnolia!=0){switch(RosewoodMagnolia){case 64462:HemlockGlen=size * 0.44f;RosewoodMagnolia=5367;break;case 7418:LindenMidnight=Mathf.Max(5f, size * 0.15f);RosewoodMagnolia=64462;break;case 39552:PrairieZinnia = SilverTidal(43,PrairieZinnia);RosewoodMagnolia=73666;break;case 73666:PrairieZinnia = ZinniaGroveIvy(146,PrairieZinnia);RosewoodMagnolia=7418;break;case 5367:MallowJuniperBay=NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{12, 14, 85, 145, 85, 93, 158, 66}), size * 0.1f, -HemlockGlen * 0.35f, HemlockGlen, LindenMidnight);RosewoodMagnolia=20863;break;case 20863:        SageDew(colour,size,MallowJuniperBay,LindenMidnight,host,HemlockGlen);
RosewoodMagnolia=0;break;default:RosewoodMagnolia=0;break;}}    }

    private static void OasisTealMallow(System.Action handler,Button button)
    {
int SummitRapidHarbor = 10946;while(SummitRapidHarbor!=0){switch(SummitRapidHarbor){default:SummitRapidHarbor=0;break;case 52492:        if (button == null || handler == null)
        {
            return;
        }
SummitRapidHarbor=70698;break;case 70698:
        button.onClick.AddListener(() => handler());
SummitRapidHarbor=0;break;case 10946:PrairieZinnia = JadeSeaside(166,PrairieZinnia);SummitRapidHarbor=52492;break;}}    }

    // -- drawn marks ---------------------------------------------------------------------

    public const int GlyphCross = 0;

    public const int GlyphLock = 4;

    public static void PalmBayOasis(Image[] pips, int lit, Color on)
    {
PrairieZinnia = RapidGarnetOasis(69,PrairieZinnia);PrairieZinnia = PeachBasaltNightshade(245,PrairieZinnia);PrairieZinnia = RapidGarnetOasis(70,PrairieZinnia);        if (pips == null)
        {
            return;
        }

        for (int VermilionThicket = 0; VermilionThicket < pips.Length; VermilionThicket++)
        {
            if (pips[VermilionThicket] == null)
            {
                continue;
            }

            pips[VermilionThicket].color = VermilionThicket < lit ? on : StoneOnyx.RoadShipSqueeze;
        }
    }

    /// <summary>A drilled ring: the mark this app's own brand and its map pins are built
    /// from. The hole is a plate of the ground colour rather than a transparency, because an
    /// Image with no sprite is a solid quad and that is exactly what is wanted here.</summary>
    public static void MidnightBurrow(RectTransform host, float size, Color colour)
    {
PrairieZinnia = SilverTidal(155,PrairieZinnia);        RectTransform StoneOasisFinch = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{29, 15, 94, 128}), 0f, 0f, size, size);
        NightshadeThyme.DawnIvory(StoneOasisFinch, DawnIvory(), colour, size * 0.5f);
        RectTransform SummitSpirePlum = NightshadeThyme.CypressObsidian(StoneOasisFinch, global::SlateHickory.FlaxSapphire(new byte[]{7, 9, 92, 130}), 0f, 0f, size * 0.56f, size * 0.56f);
        NightshadeThyme.DawnIvory(SummitSpirePlum, DawnIvory(), StoneOnyx.AegisFeel, size * 0.28f);
    }

    /// <summary>Every mark in this app is DRAWN from plates rather than typed as a glyph.
    /// The atlas ships ASCII only, so an arrow or a tick character would render as a box on
    /// the one screen a reviewer looks at.</summary>
    public static void JuniperForestSalt(RectTransform host, int glyph, Color colour)
    {
float SorrelOnyx = default;int EbonyGladePeony = 78686;while(EbonyGladePeony!=0){switch(EbonyGladePeony){case 98384:
        if (glyph == GlyphChevron)
        {
            SandDuskOak(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=7016;break;case 83390:
        if (glyph == GlyphTick)
        {
            BurrowEbony(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=91605;break;case 56028:SorrelOnyx=Mathf.Min(host.sizeDelta.x, host.sizeDelta.y);EbonyGladePeony=98437;break;case 91605:
        if (glyph == GlyphLock)
        {
            PeridotDaisy(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=62707;break;case 7016:
        if (glyph == GlyphPause)
        {
            EmeraldKestrel(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=83390;break;case 35190:PrairieZinnia = MagnoliaDuskGlen(190,PrairieZinnia);EbonyGladePeony=56028;break;case 98437:        if (SorrelOnyx <= 1f)
        {
            SorrelOnyx = 60f;
        }
EbonyGladePeony=98384;break;case 13071:
        LaurelSummitKestrel.ZinniaCanyonOnyx(host,colour,SorrelOnyx);
EbonyGladePeony=0;break;case 78686:PrairieZinnia = PeachBasaltNightshade(220,PrairieZinnia);EbonyGladePeony=35190;break;case 62707:
        if (glyph == GlyphRing)
        {
            MidnightBurrow(host, SorrelOnyx, colour);
            return;
        }
EbonyGladePeony=13071;break;default:EbonyGladePeony=0;break;}}    }
private static void MintElderwoodLarch(global::UnityEngine.RectTransform dot)
{
    dot.anchorMin = new Vector2(0.5f, 1f);
    dot.anchorMax = new Vector2(0.5f, 1f);
    dot.pivot = new Vector2(0.5f, 1f);
}private static void BoulderLichen(global::UnityEngine.RectTransform shade,global::UnityEngine.RectTransform rect)
{
    shade.anchorMax = rect.anchorMax;
    shade.pivot = rect.pivot;
    shade.sizeDelta = rect.sizeDelta;
    shade.anchoredPosition = rect.anchoredPosition + new Vector2(0f, -7f);
    NightshadeThyme.DawnIvory(shade, DawnIvory(), StoneOnyx.WillowBramble(StoneOnyx.SorcererGiantTrequartista, 0.18f), OnlyRavineDream);
}private static void AmberSlateCoal(float size,global::UnityEngine.Color colour,float thickness,global::UnityEngine.RectTransform host,global::UnityEngine.RectTransform shortArm)
{
    CypressBay.IvoryLotus(colour,shortArm);
    NightshadeThyme.FlaxOpal(shortArm, -50f);
    RectTransform SlateCrestMeadow = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[] { 27, 15, 83, 140, 101 }), size * 0.09f, -size * 0.02f, size * 0.62f, thickness);
    CypressBay.IvoryLotus(colour,SlateCrestMeadow);
    NightshadeThyme.FlaxOpal(SlateCrestMeadow, 45f);
}private static int JadeSeaside(int b,int a)
{
var BreezeSapphireQuartz = a; switch ((a ^ b ^ 47) & 3) { case 0: PrairieZinnia += BreezeSapphireQuartz + 11; break; case 1: PrairieZinnia ^= BreezeSapphireQuartz * 11; break; default: PrairieZinnia -= BreezeSapphireQuartz | 47; break; } return PrairieZinnia ^ BreezeSapphireQuartz;
}
    internal static TMP_FontAsset Font()
    {
PrairieZinnia = CoralTwilight(237,PrairieZinnia);        TwilightEvergreenThicket MossOasisEbony = TwilightEvergreenThicket.ArrayPelvisResin;
        return MossOasisEbony == null ? null : MossOasisEbony.BerserkAuctionToo;
    }

    /// <summary>A progress bar: a recessed track with an anchor-driven fill, so the fill is
    /// a SHARE of the track rather than a measured width that drifts the moment the track is
    /// laid out at another size.</summary>
    public static Image AspenMallowOlive(RectTransform rect, Color fillColour)
    {
global::UnityEngine.RectTransform FlaxRapid = default;global::UnityEngine.UI.Image PeridotQuartz = default;global::UnityEngine.RectTransform RapidButter = default;int BeechBlueSalt = 26588;while(BeechBlueSalt!=0){switch(BeechBlueSalt){case 49501:FlaxRapid=CedarAzure(rect, MotteMirror);BeechBlueSalt=31143;break;case 32123:        RapidButter.anchorMax = new Vector2(1f, 0.82f);
BeechBlueSalt=51260;break;case 551:        return PeridotQuartz;
case 26588:PrairieZinnia = JadeSeaside(198,PrairieZinnia);BeechBlueSalt=33557;break;default:BeechBlueSalt=0;break;case 51260:        RapidButter.pivot = new Vector2(0f, 0.5f);
BeechBlueSalt=42951;break;case 19118:        RapidButter.anchorMin = new Vector2(0f, 0.18f);
BeechBlueSalt=32123;break;case 33557:PrairieZinnia = JadeSeaside(167,PrairieZinnia);BeechBlueSalt=16219;break;case 16219:PrairieZinnia = SilverTidal(86,PrairieZinnia);BeechBlueSalt=49501;break;case 31143:RapidButter=NightshadeThyme.SorrelSpire(FlaxRapid, global::SlateHickory.FlaxSapphire(new byte[]{9, 15, 92, 139}));BeechBlueSalt=19118;break;case 96716:        RapidButter.offsetMax = new Vector2(-4f, 0f);
BeechBlueSalt=56646;break;case 56646:PeridotQuartz=NightshadeThyme.DawnIvory(RapidButter, DawnIvory(), fillColour, MotteMirror);BeechBlueSalt=551;break;case 42951:        RapidButter.offsetMin = new Vector2(4f, 0f);
BeechBlueSalt=96716;break;}}return default;    }
private static int CoralTwilight(int b,int a)
{
var HickoryCopper = unchecked(a * 45 + b); PrairieZinnia = (PrairieZinnia + HickoryCopper) % 104729; return PrairieZinnia ^ 32;
}private static void TanagerSapphireCharcoal(global::UnityEngine.RectTransform rect)
{
int EmeraldSandSilver = 22623;while(EmeraldSandSilver!=0){switch(EmeraldSandSilver){case 51061:    LindenSeasideLaurel(rect);
EmeraldSandSilver=0;break;case 22623:    PrairieZinnia = SilverTidal(170,PrairieZinnia);
EmeraldSandSilver=14545;break;default:EmeraldSandSilver=0;break;case 14545:    PrairieZinnia = JadeSeaside(232,PrairieZinnia);
EmeraldSandSilver=51061;break;}}}private static int PeachBasaltNightshade(int b,int a)
{
var ShoreCopper = a; var VineCypress = 47 + (b & 7); while (VineCypress > 58) { ShoreCopper = (ShoreCopper << 1) ^ b; VineCypress -= 3; } PrairieZinnia += ShoreCopper; return PrairieZinnia ^ VineCypress;
}private static int PrairieZinnia;private static void SageDew(global::UnityEngine.Color colour,float size,global::UnityEngine.RectTransform upper,float thickness,global::UnityEngine.RectTransform host,float arm)
{
    CypressBay.IvoryLotus(colour,upper);
    NightshadeThyme.FlaxOpal(upper, -45f);
    RectTransform WalnutMaple = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[] { 12, 14, 85, 145, 85, 93, 158, 65 }), size * 0.1f, arm * 0.35f, arm, thickness);
    CypressBay.IvoryLotus(colour,WalnutMaple);
    NightshadeThyme.FlaxOpal(WalnutMaple, 45f);
}
    // -- keys ---------------------------------------------------------------------------

    /// <summary>
    /// The primary call to action: a glacier-cyan ground inside a navy hairline, with the
    /// drawn plate laid over it at a low alpha so the surface has a frosted texture rather
    /// than a flat fill. The art is a PICTURE, not a 9-slice, so it is never stretched
    /// across a control as a border - it only ever tints one.
    /// </summary>
    public static LarchViolet TwilightCypress(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
global::TMPro.TextMeshProUGUI ClayOnyxCypress = default;int BasaltStone = 58311;global::TwilightEvergreenThicket OnyxCopperLinden = default;global::UnityEngine.UI.Image RavineCrimsonRosewood = default;global::UnityEngine.RectTransform GladeEvergreenCharcoal = default;global::UnityEngine.UI.Button OysterMarsh = default;while(BasaltStone!=0){switch(BasaltStone){case 61725:RavineCrimsonRosewood=NightshadeThyme.DawnIvory(GladeEvergreenCharcoal, DawnIvory(), StoneOnyx.SentryDpsReward, ContractTraffic- 2f);BasaltStone=34321;break;case 97892:        return new LarchViolet().Init(rect, OysterMarsh, RavineCrimsonRosewood, ClayOnyxCypress,
            StoneOnyx.SentryDpsReward, StoneOnyx.SorcererGiantTrequartista, StoneOnyx.RoadShipSqueeze, StoneOnyx.FishTurnAttend);
case 44687:GladeEvergreenCharcoal=NightshadeThyme.OysterBlueGarnet(rect, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);BasaltStone=61725;break;case 59547:        OasisTealMallow(handler,OysterMarsh);
BasaltStone=65755;break;default:BasaltStone=0;break;case 58311:PrairieZinnia = MagnoliaDuskGlen(247,PrairieZinnia);BasaltStone=36648;break;case 97453:ClayOnyxCypress=NightshadeThyme.BeechPeridotJasmine(rect, Font(), text, textSize, StoneOnyx.SorcererGiantTrequartista, 36f);BasaltStone=48806;break;case 10245:        NightshadeThyme.DawnIvory(rect, DawnIvory(), StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.5f), ContractTraffic);
BasaltStone=44687;break;case 28888:        LindenSeasideLaurel(rect);
BasaltStone=10245;break;case 48806:OysterMarsh=NightshadeThyme.TidalBasalt(rect);BasaltStone=59547;break;case 65755:        OpalVellum(OysterMarsh,rect,layer);
BasaltStone=97892;break;case 36648:OnyxCopperLinden=TwilightEvergreenThicket.ArrayPelvisResin;BasaltStone=28888;break;case 34321:        EvergreenClayMyrtle(GladeEvergreenCharcoal,OnyxCopperLinden,rect);
BasaltStone=97453;break;}}return default;    }

    /// <summary>Set a bar's fill by SHARE, through its anchors.</summary>
    public static void SilverBay(Image fill, float share)
    {
global::UnityEngine.RectTransform LotusBeechBrook = default;float AutumnTidalMarble = default;int BreezeRhodium = 77362;while(BreezeRhodium!=0){switch(BreezeRhodium){default:BreezeRhodium=0;break;case 77508:        CobaltBlue(fill,AutumnTidalMarble,LotusBeechBrook);
BreezeRhodium=0;break;case 63385:PrairieZinnia = SilverTidal(137,PrairieZinnia);BreezeRhodium=30003;break;case 39292:LotusBeechBrook=fill.rectTransform;BreezeRhodium=51800;break;case 51800:AutumnTidalMarble=Mathf.Clamp01(share);BreezeRhodium=77508;break;case 77362:PrairieZinnia = ZinniaGroveIvy(214,PrairieZinnia);BreezeRhodium=63385;break;case 30003:        if (fill == null)
        {
            return;
        }
BreezeRhodium=39292;break;}}    }
private static int ZinniaGroveIvy(int b,int a)
{
var JuniperCloveOrchard = unchecked(a * a + b * 5); var HemlockLaurelBasalt = unchecked(JuniperCloveOrchard ^ (JuniperCloveOrchard >> 4) ^ 56); PrairieZinnia = PrairieZinnia + HemlockLaurelBasalt; return PrairieZinnia;
}
    // -- surfaces -----------------------------------------------------------------------

    /// <summary>The pronounced shadow this theme's cards and keys sit on: a plate of the
    /// same shape, offset down, at a low alpha. It is created BEFORE the surface, so it is
    /// an earlier sibling and can never be drawn over the thing it sits under.</summary>
    public static void LindenSeasideLaurel(RectTransform rect)
    {
PrairieZinnia = CoralTwilight(69,PrairieZinnia);PrairieZinnia = JadeSeaside(124,PrairieZinnia);        RectTransform ValleyLarch = NightshadeThyme.SorrelSpire(rect.parent, rect.name + global::SlateHickory.FlaxSapphire(new byte[]{28, 14, 81, 131, 72, 69}));
        ValleyLarch.anchorMin = rect.anchorMin;
        BoulderLichen(ValleyLarch,rect);
        ValleyLarch.SetSiblingIndex(rect.GetSiblingIndex());
    }

    /// <summary>A stat plate: a card with an accent bar, a big coloured number and a small
    /// uppercase caption. Colour carries the meaning, which is why no raster icon is
    /// involved - five PNGs with five different object bounds read as five different
    /// sizes.</summary>
    public static TextMeshProUGUI BeechJadeElm(RectTransform rect, string caption, string value, Color accent)
    {
int RavineClay = 65713;global::UnityEngine.RectTransform TealIvy = default;global::UnityEngine.RectTransform CopperViolet = default;global::UnityEngine.Vector2 VermilionCoalOak = default;while(RavineClay!=0){switch(RavineClay){case 7973:CopperViolet=NightshadeThyme.SorrelSpire(TealIvy, global::SlateHickory.FlaxSapphire(new byte[]{14, 5, 83, 130, 73, 70}));RavineClay=76305;break;case 7104:        CopperViolet.anchoredPosition = new Vector2(0f, -16f);
RavineClay=7271;break;case 76305:        MintElderwoodLarch(CopperViolet);
RavineClay=93261;break;case 34318:VermilionCoalOak=rect.sizeDelta - new Vector2(4f, 4f);RavineClay=33841;break;case 65713:PrairieZinnia = ZinniaGroveIvy(240,PrairieZinnia);RavineClay=34318;break;case 48112:        return JuniperElm(TealIvy, VermilionCoalOak, caption, value, accent);
case 7271:        CypressBay.IvoryLotus(accent,CopperViolet);
RavineClay=48112;break;case 33841:TealIvy=ForestSky(rect, StoneOnyx.CapitalRiotFrenzy);RavineClay=7973;break;default:RavineClay=0;break;case 93261:        CopperViolet.sizeDelta = new Vector2(54f, 6f);
RavineClay=7104;break;}}return default;    }

    /// <summary>A recessed well: a bar track, a strip backing, the inside of a stat plate.</summary>
    public static RectTransform CedarAzure(RectTransform rect, float radius)
    {
PrairieZinnia = ZinniaGroveIvy(194,PrairieZinnia);        return NightshadeThyme.OysterMarigoldHeather(rect, DawnIvory(), StoneOnyx.GargoylePuzzleWarning, radius,
            StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.25f), 2f);
    }

    /// <summary>The header every secondary screen wears: a back key on the left and the
    /// screen's name across the middle. The key carries a DRAWN chevron rather than a glyph
    /// character, and it clears the touch floor on every device.</summary>
    public static LarchViolet LarchCloveGarnet(RectTransform frame, string title, System.Action onBack)
    {
PrairieZinnia = CoralTwilight(143,PrairieZinnia);        return LarchCloveGarnet(frame, title, ObsidianNightshade.FlareWaxFable, 600f, onBack);
    }

    public static void EmeraldKestrel(RectTransform host, float size, Color colour)
    {
PrairieZinnia = JadeSeaside(118,PrairieZinnia);PrairieZinnia = CoralTwilight(37,PrairieZinnia);        float SummitSableBurrow = Mathf.Max(6f, size * 0.17f);
        RectTransform BirchGlenBreeze = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{31, 7, 69, 148, 66, 115}), -size * 0.16f, 0f, SummitSableBurrow, size * 0.62f);
        CypressBay.IvoryLotus(colour,BirchGlenBreeze);
        RectTransform CedarCharcoalClay = NightshadeThyme.CypressObsidian(host, global::SlateHickory.FlaxSapphire(new byte[]{31, 7, 69, 148, 66, 112}), size * 0.16f, 0f, SummitSableBurrow, size * 0.62f);
        CypressBay.IvoryLotus(colour,CedarCharcoalClay);
    }

    // -- plumbing -------------------------------------------------------------------------

    /// <summary>
    /// Make a rect that is ALREADY drawn answer a tap, without laying anything new over it.
    /// A card with content on it needs this: a plate added on top to catch the touch would
    /// be a later sibling and would cover the very thing the card is for.
    /// </summary>
    public static Button CypressFlaxJasmine(RectTransform rect, int layer, System.Action handler)
    {
PrairieZinnia = ZinniaGroveIvy(89,PrairieZinnia);        Button BrambleThicket = NightshadeThyme.TidalBasalt(rect);
        OasisTealMallow(handler,BrambleThicket);
        OpalVellum(BrambleThicket,rect,layer);
        return BrambleThicket;
    }

    internal static Sprite DawnIvory()
    {
PrairieZinnia = RapidGarnetOasis(154,PrairieZinnia);PrairieZinnia = PeachBasaltNightshade(127,PrairieZinnia);PrairieZinnia = PeachBasaltNightshade(151,PrairieZinnia);        return NightshadeThyme.SavannaNettlePeach();
    }
private static int RapidGarnetOasis(int b,int a)
{
int EmeraldClayLavender = default;int CedarObsidian = 125;while(CedarObsidian!=0){switch(CedarObsidian){case 125:EmeraldClayLavender=(a > b ? a - b : b - a) + 11;CedarObsidian=88148;break;case 88148:PrairieZinnia = (PrairieZinnia ^ EmeraldClayLavender) + (b & 18); CedarObsidian=99796;break;case 99796:return PrairieZinnia;
default:CedarObsidian=0;break;}}return default;}
    /// <summary>A themed line for a list with nothing in it yet, placed in the band the list
    /// would have filled. An empty area with no explanation reads as a broken screen, so
    /// every list that can be empty gets one of these.</summary>
    public static TextMeshProUGUI HoneyBellCanyon(RectTransform frame, string message, float centreY, float width, float height)
    {
global::UnityEngine.RectTransform JadeJade = default;int ClayOrchidRavine = 82520;while(ClayOrchidRavine!=0){switch(ClayOrchidRavine){default:ClayOrchidRavine=0;break;case 82520:PrairieZinnia = MagnoliaDuskGlen(206,PrairieZinnia);ClayOrchidRavine=85888;break;case 13420:        return NightshadeThyme.HemlockForest(JadeJade, Font(), message, ObsidianNightshade.LogicEditInterstitial, StoneOnyx.BorderlandMipmapGloom);
case 85888:JadeJade=NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{10, 11, 64, 147, 94}), ObsidianNightshade.FlareWaxFable, centreY, width, height);ClayOrchidRavine=13420;break;}}return default;    }
    /// <summary>The smallest any control is allowed to be - a fingertip is about this
    /// wide - and the number the layout mirror checks every key against.</summary>
    public static float HotelLaunchStatue{ get { int PeonyWavy = 10233;while(PeonyWavy!=0){switch(PeonyWavy){case 11594:return ObsidianNightshade.PeriodRake; case 61082:PrairieZinnia = JadeSeaside(121,PrairieZinnia);PeonyWavy=11594;break;default:PeonyWavy=0;break;case 25312:PrairieZinnia = JadeSeaside(223,PrairieZinnia);PeonyWavy=61082;break;case 10233:PrairieZinnia = RapidGarnetOasis(33,PrairieZinnia);PeonyWavy=25312;break;}}return default;} }
private static int MagnoliaDuskGlen(int b,int a)
{
int LaurelLarchSummit = default;int BarkFrostOyster = 2087;int GladeCloverJasmine = default;while(BarkFrostOyster!=0){switch(BarkFrostOyster){case 19904:return PrairieZinnia & 67108863;
case 84058:LaurelLarchSummit=a | b | 21;BarkFrostOyster=96324;break;case 2087:GladeCloverJasmine=a & b & 54;BarkFrostOyster=84058;break;default:BarkFrostOyster=0;break;case 96324:PrairieZinnia += (LaurelLarchSummit - GladeCloverJasmine) ^ PrairieZinnia; BarkFrostOyster=19904;break;}}return default;}
    /// <summary>A selectable chip: weather, gear, a verdict, a segmented option. Its fill
    /// AND its rim change with the state, so which one is chosen is readable in a
    /// screenshot without reading a word of it.</summary>
    public static LarchViolet FinchJade(RectTransform rect, string text, bool chosen, int layer, System.Action handler)
    {
PrairieZinnia = NightshadeHeather(52,PrairieZinnia);        NightshadeThyme.DawnIvory(rect, DawnIvory(), chosen ? StoneOnyx.SentryDpsReward: StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.22f), VerseVial);
        TextMeshProUGUI MyrtleBellSpire = NightshadeThyme.BeechPeridotJasmine(rect, Font(), text, ObsidianNightshade.SurveillanceGather, chosen ? StoneOnyx.SorcererGiantTrequartista: StoneOnyx.BorderlandMipmapGloom, 18f);
        Button SableEvergreenNettle = NightshadeThyme.TidalBasalt(rect);
        RectTransform OnyxLavenderCove = NightshadeThyme.OysterBlueGarnet(rect, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 84, 158}), chosen ? 4f : 2f, chosen ? 4f : 2f, chosen ? 4f : 2f, chosen ? 4f : 2f);
        Image CrestLaurel = NightshadeThyme.DawnIvory(OnyxLavenderCove, DawnIvory(), chosen ? StoneOnyx.DenialDisease: StoneOnyx.CapitalRiotFrenzy, VerseVial- 1f);
        OasisTealMallow(handler,SableEvergreenNettle);
        OpalVellum(SableEvergreenNettle,rect,layer);
        return new LarchViolet().Init(rect, SableEvergreenNettle, CrestLaurel, MyrtleBellSpire,
            chosen ? StoneOnyx.DenialDisease: StoneOnyx.CapitalRiotFrenzy,
            chosen ? StoneOnyx.SorcererGiantTrequartista: StoneOnyx.BorderlandMipmapGloom,
            StoneOnyx.RoadShipSqueeze, StoneOnyx.FishTurnAttend);
    }

    /// <summary>A row of pips: lit ones take the accent, the rest the sealed grey, so a
    /// count reads at a glance without a number to parse.</summary>
    public static Image[] ThymeBasalt(RectTransform host, int count, float diameter, float gap)
    {
int FirOyster = 59119;global::UnityEngine.UI.Image[] VermilionMyrtle = default;while(FirOyster!=0){switch(FirOyster){case 59119:PrairieZinnia = PeachBasaltNightshade(162,PrairieZinnia);FirOyster=84272;break;case 84272:PrairieZinnia = PeachBasaltNightshade(232,PrairieZinnia);FirOyster=43148;break;case 43148:PrairieZinnia = PeachBasaltNightshade(175,PrairieZinnia);FirOyster=40557;break;case 76891:        FoxgloveFlaxSalt(count,host,VermilionMyrtle,gap,diameter);
FirOyster=44271;break;case 40557:VermilionMyrtle=new Image[count];FirOyster=76891;break;default:FirOyster=0;break;case 44271:
        return VermilionMyrtle;
}}return default;    }

    public const int GlyphTick = 3;

    public static RectTransform ForestSky(RectTransform rect)
    {
PrairieZinnia = NightshadeHeather(66,PrairieZinnia);PrairieZinnia = PeachBasaltNightshade(39,PrairieZinnia);        return ForestSky(rect, StoneOnyx.CapitalRiotFrenzy);
    }

    /// <summary>The same header with the title box given explicitly, for a screen that puts
    /// something else on the header row: a centred title and a credits badge beside it would
    /// otherwise share an x-band and the longer caption would run under the plate.</summary>
    public static LarchViolet LarchCloveGarnet(RectTransform frame, string title, float titleX, float titleWidth, System.Action onBack)
    {
global::UnityEngine.RectTransform CrimsonRhodiumOak = default;global::LarchViolet TanagerGlenSeaside = default;global::TwilightEvergreenThicket CrestQuartz = default;global::UnityEngine.RectTransform TealNightshade = default;int CobaltSeasideQuartz = 50892;while(CobaltSeasideQuartz!=0){switch(CobaltSeasideQuartz){case 50892:PrairieZinnia = SilverTidal(111,PrairieZinnia);CobaltSeasideQuartz=88438;break;case 65414:CrimsonRhodiumOak=NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{27, 15, 68, 139, 66}), titleX, ObsidianNightshade.ProfileJetpackDaily, titleWidth, 86f);CobaltSeasideQuartz=84831;break;case 45363:TanagerGlenSeaside=PeridotStoneBreeze(TealNightshade, CrestQuartz == null ? null : CrestQuartz.EnchanterLife, GlyphChevron, 0, onBack);CobaltSeasideQuartz=65414;break;case 85549:TealNightshade=NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{13, 7, 83, 140, 108, 87, 137}), ObsidianNightshade.MeleeFineGenus, ObsidianNightshade.ProfileJetpackDaily,
            ObsidianNightshade.MagebladeRealm, ObsidianNightshade.MagebladeRealm);CobaltSeasideQuartz=45363;break;case 88438:PrairieZinnia = RapidGarnetOasis(8,PrairieZinnia);CobaltSeasideQuartz=74304;break;default:CobaltSeasideQuartz=0;break;case 66440:        return TanagerGlenSeaside;
case 74304:CrestQuartz=TwilightEvergreenThicket.ArrayPelvisResin;CobaltSeasideQuartz=85549;break;case 84831:        NightshadeThyme.HemlockForest(CrimsonRhodiumOak, Font(), title, ObsidianNightshade.GlazeSuppose, StoneOnyx.SorcererGiantTrequartista);
CobaltSeasideQuartz=66440;break;}}return default;    }

    /// <summary>
    /// The backdrop every panel opens with: the drawn picture stretched to the screen, then
    /// a wash of the ice ground over it. The wash alpha is what keeps two screens apart -
    /// the splash is nearly opaque ink, the hub is a light veil, the ledger a heavier one so
    /// it reads as a writing surface rather than a view.
    /// </summary>
    public static RectTransform TealBramble(RectTransform root, Sprite picture, float washAlpha)
    {
int LilacSlate = 20314;global::UnityEngine.RectTransform GladeFern = default;global::UnityEngine.RectTransform SnowPeridot = default;while(LilacSlate!=0){switch(LilacSlate){case 41435:GladeFern=NightshadeThyme.OysterBlueGarnet(root, global::SlateHickory.FlaxSapphire(new byte[]{13, 7, 83, 140, 67, 64, 159, 115}), 0f, 0f, 0f, 0f);LilacSlate=58163;break;case 85224:        CypressBay.IvoryLotus(StoneOnyx.WillowBramble(StoneOnyx.AlderCloseHazard, washAlpha),SnowPeridot);
LilacSlate=65153;break;case 65153:        return NightshadeThyme.DaisyTrellisTundra(root);
case 36550:SnowPeridot=NightshadeThyme.OysterBlueGarnet(root, global::SlateHickory.FlaxSapphire(new byte[]{24, 7, 67, 143}), 0f, 0f, 0f, 0f);LilacSlate=85224;break;case 20314:PrairieZinnia = JadeSeaside(121,PrairieZinnia);LilacSlate=41435;break;default:LilacSlate=0;break;case 58163:        NightshadeThyme.TealBramble(GladeFern, picture, Color.white);
LilacSlate=36550;break;}}return default;    }

    public static float OnlyRavineDream{ get; } = 26f;

    /// <summary>A toggle pill: the fill colour AND the knob side change together.</summary>
    public static LarchViolet Toggle(RectTransform rect, bool on, int layer, System.Action handler)
    {
int LindenEvergreen = 12603;global::UnityEngine.RectTransform ElderwoodSpire = default;global::UnityEngine.RectTransform GraniteEmber = default;float CairnSapphireFoxglove = default;global::UnityEngine.RectTransform BirchCoveDaisy = default;global::UnityEngine.UI.Image BrookBoulderMallow = default;global::UnityEngine.UI.Button LarchSageDusk = default;global::TMPro.TextMeshProUGUI IvorySalt = default;while(LindenEvergreen!=0){switch(LindenEvergreen){case 39737:        BirchCoveDaisy.sizeDelta = new Vector2(CairnSapphireFoxglove, CairnSapphireFoxglove);
LindenEvergreen=52673;break;case 73824:LarchSageDusk=NightshadeThyme.TidalBasalt(rect);LindenEvergreen=79335;break;case 16396:BrookBoulderMallow=NightshadeThyme.DawnIvory(GraniteEmber, DawnIvory(), on ? StoneOnyx.SentryDpsReward: StoneOnyx.GargoylePuzzleWarning, rect.sizeDelta.y * 0.5f);LindenEvergreen=49868;break;case 25581:        ElderwoodSpire.anchorMax = new Vector2(on ? 0f : 1f, 0.5f);
LindenEvergreen=52938;break;case 52938:        ElderwoodSpire.pivot = new Vector2(on ? 0f : 1f, 0.5f);
LindenEvergreen=84321;break;case 52673:        BirchCoveDaisy.anchoredPosition = new Vector2(on ? -CairnSapphireFoxglove * 0.62f : CairnSapphireFoxglove * 0.62f, 0f);
LindenEvergreen=3887;break;case 15067:GraniteEmber=NightshadeThyme.OysterBlueGarnet(rect, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 84, 158}), 4f, 4f, 4f, 4f);LindenEvergreen=16396;break;case 89643:ElderwoodSpire=NightshadeThyme.SorrelSpire(GraniteEmber, global::SlateHickory.FlaxSapphire(new byte[]{28, 18, 81, 147, 66}));LindenEvergreen=62793;break;case 81344:        NightshadeThyme.DawnIvory(rect, DawnIvory(), StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.3f), rect.sizeDelta.y * 0.5f);
LindenEvergreen=15067;break;case 79296:IvorySalt=NightshadeThyme.HemlockForest(ElderwoodSpire, Font(), on ? ObsidianNightshade.AcidTensionSweep: ObsidianNightshade.VolumeMarkingBulk,
            ObsidianNightshade.SurveillanceGather, StoneOnyx.SorcererGiantTrequartista);LindenEvergreen=73824;break;default:LindenEvergreen=0;break;case 79335:        OasisTealMallow(handler,LarchSageDusk);
LindenEvergreen=19595;break;case 84321:        ElderwoodSpire.sizeDelta = new Vector2(rect.sizeDelta.x - CairnSapphireFoxglove - 34f, rect.sizeDelta.y - 30f);
LindenEvergreen=37737;break;case 3912:        BirchCoveDaisy.anchorMin = new Vector2(on ? 1f : 0f, 0.5f);
LindenEvergreen=99972;break;case 3887:        NightshadeThyme.DawnIvory(BirchCoveDaisy, DawnIvory(), StoneOnyx.AegisFeel, CairnSapphireFoxglove * 0.5f);
LindenEvergreen=89643;break;case 19595:        OpalVellum(LarchSageDusk,rect,layer);
LindenEvergreen=19121;break;case 62793:        ElderwoodSpire.anchorMin = new Vector2(on ? 0f : 1f, 0.5f);
LindenEvergreen=25581;break;case 99972:        BirchCoveDaisy.anchorMax = new Vector2(on ? 1f : 0f, 0.5f);
LindenEvergreen=67678;break;case 37737:        ElderwoodSpire.anchoredPosition = new Vector2(on ? 20f : -20f, 0f);
LindenEvergreen=79296;break;case 19121:        return new LarchViolet().Init(rect, LarchSageDusk, BrookBoulderMallow, IvorySalt,
            on ? StoneOnyx.SentryDpsReward: StoneOnyx.GargoylePuzzleWarning, StoneOnyx.SorcererGiantTrequartista, StoneOnyx.RoadShipSqueeze, StoneOnyx.FishTurnAttend);
case 49868:CairnSapphireFoxglove=rect.sizeDelta.y - 26f;LindenEvergreen=94804;break;case 12603:PrairieZinnia = MagnoliaDuskGlen(95,PrairieZinnia);LindenEvergreen=81344;break;case 94804:BirchCoveDaisy=NightshadeThyme.SorrelSpire(GraniteEmber, global::SlateHickory.FlaxSapphire(new byte[]{4, 8, 95, 133}));LindenEvergreen=3912;break;case 67678:        BirchCoveDaisy.pivot = new Vector2(0.5f, 0.5f);
LindenEvergreen=39737;break;}}return default;    }
private static void CobaltBlue(global::UnityEngine.UI.Image fill,float held,global::UnityEngine.RectTransform rt)
{
    rt.anchorMin = new Vector2(0f, 0.18f);
    rt.anchorMax = new Vector2(Mathf.Max(0.015f, held), 0.82f);
    fill.enabled = held > 0.001f;
}
    /// <summary>An icon-only key: the two header glyphs. It carries no caption at all rather
    /// than a glyph character, because half of those render as a box on Android and the
    /// atlas this app ships is ASCII.</summary>
    public static LarchViolet PeridotStoneBreeze(RectTransform rect, Sprite icon, int glyph, int layer, System.Action handler)
    {
PrairieZinnia = MagnoliaDuskGlen(234,PrairieZinnia);        LindenSeasideLaurel(rect);
        NightshadeThyme.DawnIvory(rect, DawnIvory(), StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.3f), ContractTraffic);
        RectTransform IrisTopaz = NightshadeThyme.OysterBlueGarnet(rect, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);
        RectTransform TidalHarbor = NightshadeThyme.OysterBlueGarnet(rect, global::SlateHickory.FlaxSapphire(new byte[]{8, 10, 73, 151, 79}), 30f, 30f, 30f, 30f);
        Image CopperHoneyOpal = NightshadeThyme.ShaleFinch(TidalHarbor, icon, StoneOnyx.ScytheFishingFly);
        Image JasmineKestrelHolly = NightshadeThyme.DawnIvory(IrisTopaz, DawnIvory(), StoneOnyx.DenialDisease, ContractTraffic- 2f);
        if (icon == null)
        {
            CopperHoneyOpal.enabled = false;
            JuniperForestSalt(TidalHarbor, glyph, StoneOnyx.ScytheFishingFly);
        }

        Button SeasideEmerald = NightshadeThyme.TidalBasalt(rect);
        OasisTealMallow(handler,SeasideEmerald);
        OpalVellum(SeasideEmerald,rect,layer);
        return new LarchViolet().Init(rect, SeasideEmerald, JasmineKestrelHolly, null,
            StoneOnyx.DenialDisease, StoneOnyx.ScytheFishingFly, StoneOnyx.RoadShipSqueeze, StoneOnyx.FishTurnAttend);
    }

    /// <summary>A secondary key: a pale surface inside a cool hairline with a navy caption.</summary>
    public static LarchViolet IvyStone(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
PrairieZinnia = PeachBasaltNightshade(36,PrairieZinnia);        LindenSeasideLaurel(rect);
        NightshadeThyme.DawnIvory(rect, DawnIvory(), StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.3f), ContractTraffic);
        RectTransform HeatherClay = NightshadeThyme.OysterBlueGarnet(rect, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);
        TextMeshProUGUI SavannaBurrow = NightshadeThyme.BeechPeridotJasmine(rect, Font(), text, textSize, StoneOnyx.ScytheFishingFly, 24f);
        Button NightshadeAshHickory = NightshadeThyme.TidalBasalt(rect);
        Image CherryCherryDune = NightshadeThyme.DawnIvory(HeatherClay, DawnIvory(), StoneOnyx.DenialDisease, ContractTraffic- 2f);
        OasisTealMallow(handler,NightshadeAshHickory);
        OpalVellum(NightshadeAshHickory,rect,layer);
        return new LarchViolet().Init(rect, NightshadeAshHickory, CherryCherryDune, SavannaBurrow,
            StoneOnyx.DenialDisease, StoneOnyx.ScytheFishingFly, StoneOnyx.RoadShipSqueeze, StoneOnyx.FishTurnAttend);
    }
private static int SilverTidal(int b,int a)
{
int BrambleSunsetMaple = default;int SapphireClover = 52868;int EbonyMallow = default;int HarborSalt = default;while(SapphireClover!=0){switch(SapphireClover){case 97286:HarborSalt=(BrambleSunsetMaple + EbonyMallow) ^ (BrambleSunsetMaple - EbonyMallow);SapphireClover=26799;break;default:SapphireClover=0;break;case 57392:EbonyMallow=b ^ 51;SapphireClover=97286;break;case 38632:return HarborSalt + PrairieZinnia;
case 26799:PrairieZinnia ^= HarborSalt; SapphireClover=38632;break;case 52868:BrambleSunsetMaple=a ^ 82;SapphireClover=57392;break;}}return default;}
    public static float MotteMirror{ get; } = 30f;

    /// <summary>A control that is dragged rather than tapped.</summary>
    public static Button MallowHavenMeadow(RectTransform rect, int layer, System.Action<Vector2> onDrag)
    {
global::UnityEngine.UI.Button HemlockJayMint = default;int WalnutTwilight = 51419;global::HoneySalt JuniperValleyRavine = default;while(WalnutTwilight!=0){switch(WalnutTwilight){case 51419:PrairieZinnia = MagnoliaDuskGlen(38,PrairieZinnia);WalnutTwilight=6464;break;case 67022:        if (JuniperValleyRavine != null)
        {
            JuniperValleyRavine.DuneCypress(rect, HemlockJayMint, layer, onDrag);
        }
WalnutTwilight=82421;break;case 36550:JuniperValleyRavine=HoneySalt.WorthCoinHerb;WalnutTwilight=67022;break;case 13033:HemlockJayMint=NightshadeThyme.TidalBasalt(rect);WalnutTwilight=36550;break;case 82421:
        return HemlockJayMint;
default:WalnutTwilight=0;break;case 6464:PrairieZinnia = JadeSeaside(120,PrairieZinnia);WalnutTwilight=13033;break;}}return default;    }

    /// <summary>The heading every secondary screen opens with, over a short rule.</summary>
    public static void GladeMyrtle(RectTransform parent, string text, float centreY)
    {
int TealCrimson = 94872;global::UnityEngine.RectTransform WalnutLarch = default;global::UnityEngine.RectTransform PrairieShoreLagoon = default;while(TealCrimson!=0){switch(TealCrimson){case 7435:PrairieZinnia = CoralTwilight(56,PrairieZinnia);TealCrimson=22568;break;case 51694:        CypressBay.IvoryLotus(StoneOnyx.WillowBramble(StoneOnyx.SentryDpsReward, 0.85f),PrairieShoreLagoon);
TealCrimson=0;break;default:TealCrimson=0;break;case 94872:PrairieZinnia = SilverTidal(179,PrairieZinnia);TealCrimson=7435;break;case 22568:WalnutLarch=NightshadeThyme.EmberLichenOrchid(parent, global::SlateHickory.FlaxSapphire(new byte[]{7, 3, 81, 131, 78, 92, 151}), ObsidianNightshade.FlareWaxFable, centreY, 640f, 86f);TealCrimson=66096;break;case 66096:        NightshadeThyme.HemlockForest(WalnutLarch, Font(), text, ObsidianNightshade.GlazeSuppose, StoneOnyx.SorcererGiantTrequartista);
TealCrimson=11266;break;case 11266:PrairieShoreLagoon=NightshadeThyme.EmberLichenOrchid(parent, global::SlateHickory.FlaxSapphire(new byte[]{7, 3, 81, 131, 78, 92, 151, 81, 218, 130, 165}), ObsidianNightshade.FlareWaxFable, centreY + 58f, 300f, 4f);TealCrimson=51694;break;}}    }

    public static float VerseVial{ get; } = 12f;
}
