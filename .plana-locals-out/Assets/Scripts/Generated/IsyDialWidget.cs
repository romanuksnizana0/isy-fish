using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// The auger dial: a 270 degree gauge the player drags to set the ice thickness, with the
/// reading in its middle and the safety band painted into its arc.
///
/// A drag is the one gesture in this app that is not a tap, so it is named on screen under
/// the card with the result it produces - and the two stepper keys beside it do the same job
/// a unit at a time, because a drag is awkward for a precise value and impossible for a
/// blind capture script.
///
/// The arc is twenty-four tick plates rather than a radial fill. A radial fill needs a
/// sprite drawn for it, and the art budget is five pictures; twenty-four plates cut from the
/// engine 9-slice cost nothing and let each tick carry the colour of the band it falls in,
/// so the gauge says SAFE, CAUTION and UNSAFE by shape as well as by the word beneath.
/// </summary>
public sealed class VastGlimpse
{
    private const float MyrtleOrchid = 34f;
    private RectTransform VioletAzureButter;
private static int UmberHollow(int b,int a)
{
var EbonyMeadowBramble = unchecked((a * 87) ^ (b * 42)); SummitMapleCardinal = (SummitMapleCardinal + (EbonyMeadowBramble >> 3)) & 1073741823; return SummitMapleCardinal;
}    private const int SageRapidCardinal = 24;
private static int JadePineVesper(int b,int a)
{
var WavyCrimson = (a % 17) + (b % 19) + 83; var HavenKestrelCardinal = (WavyCrimson * 44) ^ SummitMapleCardinal; SummitMapleCardinal = HavenKestrelCardinal + WavyCrimson; return HavenKestrelCardinal;
}
    private Camera DialCamera()
    {
int AshLagoonValley = 56186;global::UnityEngine.Canvas MossRidge = default;while(AshLagoonValley!=0){switch(AshLagoonValley){case 81435:MossRidge=this.BellShoreDusk == null ? null : this.BellShoreDusk.GetComponentInParent<Canvas>();AshLagoonValley=27079;break;case 56186:SummitMapleCardinal = UmberHollow(213,SummitMapleCardinal);AshLagoonValley=81435;break;default:AshLagoonValley=0;break;case 74539:
        return MossRidge.renderMode == RenderMode.ScreenSpaceOverlay ? null : MossRidge.worldCamera;
case 27079:        if (MossRidge == null)
        {
            return null;
        }
AshLagoonValley=74539;break;}}return default;    }
    private const float SilverFrostHickory = 13f;
private static int AspenBriar(int b,int a)
{
var DaisyIris = unchecked((a * 5) ^ (b * 32)); SummitMapleCardinal = (SummitMapleCardinal + (DaisyIris >> 3)) & 1073741823; return SummitMapleCardinal;
}    private const float SageDuskIvy = 225f;

    private RectTransform BellShoreDusk;

    private void PaintCore(int band,float share)
    {
SummitMapleCardinal = JadePineVesper(183,SummitMapleCardinal);SummitMapleCardinal = UmberHollow(153,SummitMapleCardinal);SummitMapleCardinal = ShaleSableRowan(53,SummitMapleCardinal);        if (this.EmberVellumWavy == null)
        {
            return;
        }

        Image CanyonHarbor = this.EmberVellumWavy.GetComponent<Image>();
        this.EmberVellumWavy.anchorMax = new Vector2(1f, Mathf.Max(0.04f, share));
        if (CanyonHarbor != null)
        {
            CanyonHarbor.color = ConstantRespect.Band(band);
        }
    }
    private RectTransform EmberVellumWavy;
private static int ShaleSableRowan(int b,int a)
{
var OliveValleySpire = b ^ 35; var TealFoxglove = a ^ 90; var SilverOasisHemlock = (TealFoxglove + OliveValleySpire) ^ (TealFoxglove - OliveValleySpire); SummitMapleCardinal ^= SilverOasisHemlock; return SilverOasisHemlock + SummitMapleCardinal;
}
    public VastGlimpse Init(RectTransform host, float centreX, float centreY, float size, int value, System.Action<int> onChange)
    {
global::UnityEngine.RectTransform CoveSpirePine = default;int PrairieCherry = 94300;while(PrairieCherry!=0){switch(PrairieCherry){case 97072:        AmountSpellbook.DragArea(this.BellShoreDusk, 0, position => this.Drag(position));
PrairieCherry=16165;break;case 16165:        return this;
case 84199:        {var RidgePineCove = size;var RidgeOrchid = CoveSpirePine;SummitMapleCardinal = AspenBriar(80,SummitMapleCardinal);        OarHighground BrambleSkyLaurel = OarHighground.ArrayPelvisResin;
        this.OrchidIris = ChaliceKiltSeam.Local(RidgeOrchid, global::SolutionPlanet.DcxP(new byte[]{4, 8, 95, 133}), 0f, 0f, RosewoodLichenBirch, RosewoodLichenBirch);
        Image ShoreSavanna = ChaliceKiltSeam.Picture(this.OrchidIris, BrambleSkyLaurel == null ? null : BrambleSkyLaurel.GuardPoach, Color.white);
        if (BrambleSkyLaurel == null || BrambleSkyLaurel.GuardPoach== null)
        {
            ShoreSavanna.enabled = false;
            ChaliceKiltSeam.Plate(this.OrchidIris, ChaliceKiltSeam.EnginePlate(), ConstantRespect.ScytheFishingFly, RosewoodLichenBirch * 0.5f);
        }
}
PrairieCherry=55749;break;case 65826:        this.CanyonHeatherDune = GuideNarwhalMad.ClampInt(value, 0, GuideNarwhalMad.ServeDownlink);
PrairieCherry=36249;break;case 56023:        ChaliceKiltSeam.Plate(this.BellShoreDusk, ChaliceKiltSeam.EnginePlate(), ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.2f), size * 0.5f);
PrairieCherry=80721;break;case 49875:
        {var AutumnSpringSapphire = CoveSpirePine;var SnowCrimson = size;SummitMapleCardinal = ShaleSableRowan(232,SummitMapleCardinal);SummitMapleCardinal = AspenBriar(127,SummitMapleCardinal);SummitMapleCardinal = JadePineVesper(104,SummitMapleCardinal);        float TwilightLinden = SnowCrimson * 0.5f - 42f;
        for (int BlossomJasmine = 0; BlossomJasmine < SageRapidCardinal; BlossomJasmine++)
        {
            float LagoonPalmAzure = SageDuskIvy - CriticStranger.DuneOnyx * BlossomJasmine / (SageRapidCardinal - 1);
            float RidgeRapid = LagoonPalmAzure * Mathf.Deg2Rad;
            float AzureSlateAspen = Mathf.Cos(RidgeRapid) * TwilightLinden;
            float KestrelSaltBrook = Mathf.Sin(RidgeRapid) * TwilightLinden;
            RectTransform BlossomOasisMagnolia = ChaliceKiltSeam.Local(AutumnSpringSapphire, global::SolutionPlanet.DcxP(new byte[]{27, 15, 83, 140}) + BlossomJasmine.ToString(), AzureSlateAspen, -KestrelSaltBrook, MyrtleOrchid, SilverFrostHickory);
            this.GarnetEmberSapphire[BlossomJasmine] = ChaliceKiltSeam.Plate(BlossomOasisMagnolia, ChaliceKiltSeam.EnginePlate(), ConstantRespect.RoadShipSqueeze, SilverFrostHickory * 0.5f);
            ChaliceKiltSeam.SetAngle(BlossomOasisMagnolia, LagoonPalmAzure);
        }
}
PrairieCherry=84199;break;case 36249:        this.CobaltElderwoodForest = onChange;
PrairieCherry=22727;break;default:PrairieCherry=0;break;case 9877:        ChaliceKiltSeam.Plate(CoveSpirePine, ChaliceKiltSeam.EnginePlate(), ConstantRespect.AegisFeel, size * 0.5f);
PrairieCherry=49875;break;case 22727:        this.BellShoreDusk = ChaliceKiltSeam.At(host, global::SolutionPlanet.DcxP(new byte[]{11, 15, 81, 139}), centreX, centreY, size, size);
PrairieCherry=56023;break;case 55749:        {var OysterOysterHarbor = CoveSpirePine;var TidalRosewood = size;SummitMapleCardinal = LarchHollow(35,SummitMapleCardinal);SummitMapleCardinal = AspenBriar(132,SummitMapleCardinal);SummitMapleCardinal = AspenBriar(152,SummitMapleCardinal);        RectTransform SnowWalnutButter = ChaliceKiltSeam.Local(OysterOysterHarbor, global::SolutionPlanet.DcxP(new byte[]{11, 15, 81, 139, 113, 83, 156, 118, 202}), 0f, -14f, TidalRosewood * 0.62f, TidalRosewood * 0.3f);
        this.DawnSummit = ChaliceKiltSeam.Label(SnowWalnutButter, this.Font(), "", GuideNarwhalMad.RushMedkit, ConstantRespect.SorcererGiantTrequartista);
        RectTransform BeechBurrow = ChaliceKiltSeam.Local(OysterOysterHarbor, global::SolutionPlanet.DcxP(new byte[]{11, 15, 81, 139, 114, 92, 153, 119}), 0f, TidalRosewood * 0.17f, TidalRosewood * 0.5f, 48f);
        this.FirEbony = ChaliceKiltSeam.Label(BeechBurrow, this.Font(), "", GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
}
PrairieCherry=97072;break;case 94300:SummitMapleCardinal = UmberHollow(239,SummitMapleCardinal);PrairieCherry=65826;break;case 80721:CoveSpirePine=ChaliceKiltSeam.Stretch(this.BellShoreDusk, global::SolutionPlanet.DcxP(new byte[]{11, 15, 81, 139, 97, 83, 147, 102}), 10f, 10f, 10f, 10f);PrairieCherry=9877;break;}}return default;    }

    /// <summary>The ice-core column beside the dial. It grows with the value, so the drag is
    /// confirmed by a picture as well as by a number - a control that only changes a numeral
    /// is a control a review screenshot cannot show working.</summary>
    public VastGlimpse WithCore(RectTransform host, float centreX, float centreY, float width, float height)
    {
global::UnityEngine.RectTransform SpringJasmine = default;int SkyBasalt = 37089;while(SkyBasalt!=0){switch(SkyBasalt){case 41534:        this.EmberVellumWavy.pivot = new Vector2(0.5f, 0f);
SkyBasalt=90234;break;case 67448:        return this;
default:SkyBasalt=0;break;case 19223:        this.EmberVellumWavy.anchorMin = new Vector2(0f, 0f);
SkyBasalt=70245;break;case 37089:SummitMapleCardinal = LarchHollow(166,SummitMapleCardinal);SkyBasalt=6224;break;case 90234:        this.EmberVellumWavy.offsetMin = new Vector2(5f, 4f);
SkyBasalt=69746;break;case 69746:        this.EmberVellumWavy.offsetMax = new Vector2(-5f, 0f);
SkyBasalt=59431;break;case 58050:        this.EmberVellumWavy = ChaliceKiltSeam.Node(SpringJasmine, global::SolutionPlanet.DcxP(new byte[]{12, 9, 66, 130, 97, 91, 156, 111}));
SkyBasalt=19223;break;case 50775:        ChaliceKiltSeam.Cracks(SpringJasmine, width * 0.6f, ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.18f));
SkyBasalt=67448;break;case 70245:        this.EmberVellumWavy.anchorMax = new Vector2(1f, 0.1f);
SkyBasalt=41534;break;case 59431:        ChaliceKiltSeam.Plate(this.EmberVellumWavy, ChaliceKiltSeam.EnginePlate(), ConstantRespect.SentryDpsReward, 12f);
SkyBasalt=50775;break;case 96773:SpringJasmine=AmountSpellbook.Well(this.VioletAzureButter, 14f);SkyBasalt=58050;break;case 6224:        this.VioletAzureButter = ChaliceKiltSeam.At(host, global::SolutionPlanet.DcxP(new byte[]{12, 9, 66, 130, 116, 70, 130, 106, 223}), centreX, centreY, width, height);
SkyBasalt=96773;break;}}return default;    }
    private TextMeshProUGUI DawnSummit;

    private int CanyonHeatherDune;
    private readonly Image[] GarnetEmberSapphire = new Image[SageRapidCardinal];
private void _ns3167sbei()
{
    SummitMapleCardinal = GroveGrovePike(22,SummitMapleCardinal);
    SummitMapleCardinal = LarchHollow(102,SummitMapleCardinal);
    SummitMapleCardinal = LarchHollow(98,SummitMapleCardinal);
}
    public int LessonApple    {
        get { SummitMapleCardinal = GroveGrovePike(159,SummitMapleCardinal);return this.CanyonHeatherDune; }
    }
    private TextMeshProUGUI FirEbony;
private static int LarchHollow(int b,int a)
{
var HavenUmber = a - b; if (HavenUmber < 0) HavenUmber = -HavenUmber; HavenUmber += 50; SummitMapleCardinal = (SummitMapleCardinal * 3 + HavenUmber) ^ 41; return SummitMapleCardinal & 268435455;
}private static int SummitMapleCardinal;
    private TMP_FontAsset Font()
    {
SummitMapleCardinal = LarchHollow(201,SummitMapleCardinal);SummitMapleCardinal = GroveGrovePike(169,SummitMapleCardinal);SummitMapleCardinal = ShaleSableRowan(116,SummitMapleCardinal);        OarHighground SavannaVellum = OarHighground.ArrayPelvisResin;
        return SavannaVellum == null ? null : SavannaVellum.BerserkAuctionToo;
    }
private static int GroveGrovePike(int b,int a)
{
var CanyonVermilionAspen = a; switch ((a ^ b ^ 47) & 3) { case 1: SummitMapleCardinal ^= CanyonVermilionAspen * 23; break; case 0: SummitMapleCardinal += CanyonVermilionAspen + 23; break; default: SummitMapleCardinal -= CanyonVermilionAspen | 47; break; } return SummitMapleCardinal ^ CanyonVermilionAspen;
}    private RectTransform OrchidIris;

    public void Step(int delta)
    {
SummitMapleCardinal = JadePineVesper(197,SummitMapleCardinal);SummitMapleCardinal = ShaleSableRowan(75,SummitMapleCardinal);        this.Set(this.CanyonHeatherDune + delta * GuideNarwhalMad.WormholeSpit);
    }

    // -- paint ----------------------------------------------------------------------------

    public void Repaint()
    {
SummitMapleCardinal = JadePineVesper(29,SummitMapleCardinal);        int QuartzElm = StylusCrisp.HeadDietPearl;
        int BoulderMeadowAspen = StylusCrisp.RelyTightNether;
        float RhodiumSunset = (float)this.CanyonHeatherDune / GuideNarwhalMad.ServeDownlink;
        int FoxgloveMeadow = InjureRiteBattle.Band(this.CanyonHeatherDune, BoulderMeadowAspen);

        SecondLayout.SetText(this.DawnSummit, InjureRiteBattle.Amount(this.CanyonHeatherDune, QuartzElm));
        SecondLayout.SetColour(this.DawnSummit, ConstantRespect.BandText(FoxgloveMeadow));
        SecondLayout.SetText(this.FirEbony, InjureRiteBattle.UnitWord(QuartzElm) + global::SolutionPlanet.DcxP(new byte[]{111, 70, 16}) + InjureRiteBattle.BandWord(FoxgloveMeadow));
        SecondLayout.SetColour(this.FirEbony, ConstantRespect.BandText(FoxgloveMeadow));

        float LavenderFrost = RhodiumSunset * (SageRapidCardinal - 1);
        for (int LindenJayTopaz = 0; LindenJayTopaz < SageRapidCardinal; LindenJayTopaz++)
        {
            if (this.GarnetEmberSapphire[LindenJayTopaz] == null)
            {
                continue;
            }

            int AzureSkyCharcoal = GuideNarwhalMad.RoundToInt((float)LindenJayTopaz / (SageRapidCardinal - 1) * GuideNarwhalMad.ServeDownlink);
            this.GarnetEmberSapphire[LindenJayTopaz].color = LindenJayTopaz <= LavenderFrost ? ConstantRespect.Band(InjureRiteBattle.Band(AzureSkyCharcoal, BoulderMeadowAspen)) : ConstantRespect.RoadShipSqueeze;
        }

        this.PlaceKnob(RhodiumSunset);
        this.PaintCore(FoxgloveMeadow,RhodiumSunset);
    }

    // -- input --------------------------------------------------------------------------

    /// <summary>
    /// Turn a pointer position into a value. The gauge runs clockwise over the top from the
    /// lower left to the lower right, so the angle is shifted into a single sweep first:
    /// without that, a point just past the start reads as the far end of the scale and the
    /// dial jumps from empty to full under the finger.
    /// </summary>
    private void Drag(Vector2 screenPosition)
    {
_ns3167sbei();        Vector2 BreezeStone = Vector2.zero;
        Camera CoalDuskDune = this.DialCamera();
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.BellShoreDusk, screenPosition, CoalDuskDune, out BreezeStone))
        {
            return;
        }

        if (BreezeStone.sqrMagnitude < 400f)
        {
            return;
        }

        float PeonyGlenHemlock = Mathf.Atan2(BreezeStone.y, BreezeStone.x) * Mathf.Rad2Deg;
        float VioletVioletEbony = Mathf.Repeat(SageDuskIvy - PeonyGlenHemlock, 360f);
        float WavyJasmineFlax = VioletVioletEbony > CriticStranger.DuneOnyx + 45f ? 0f : Mathf.Clamp01(VioletVioletEbony / CriticStranger.DuneOnyx);
        this.Set(GuideNarwhalMad.RoundToInt(WavyJasmineFlax * GuideNarwhalMad.ServeDownlink));
    }

    private void PlaceKnob(float share)
    {
SummitMapleCardinal = LarchHollow(134,SummitMapleCardinal);        if (this.OrchidIris == null || this.BellShoreDusk == null)
        {
            return;
        }

        float CoralJuniper = this.BellShoreDusk.sizeDelta.x * 0.5f - 42f;
        float PeridotMapleCoral = SageDuskIvy - CriticStranger.DuneOnyx * share;
        float OnyxSapphireLavender = PeridotMapleCoral * Mathf.Deg2Rad;
        this.OrchidIris.anchoredPosition = new Vector2(Mathf.Cos(OnyxSapphireLavender) * CoralJuniper, Mathf.Sin(OnyxSapphireLavender) * CoralJuniper);
    }

    public void Set(int centimetres)
    {
int HawthornOpalCoral = default;int CharcoalPalm = 14403;while(CharcoalPalm!=0){switch(CharcoalPalm){case 40503:        this.Repaint();
CharcoalPalm=19154;break;case 27606:        if (HawthornOpalCoral == this.CanyonHeatherDune)
        {
            return;
        }
CharcoalPalm=39638;break;case 68022:SummitMapleCardinal = ShaleSableRowan(132,SummitMapleCardinal);CharcoalPalm=81104;break;default:CharcoalPalm=0;break;case 39638:
        this.CanyonHeatherDune = HawthornOpalCoral;
CharcoalPalm=40503;break;case 81104:HawthornOpalCoral=GuideNarwhalMad.ClampInt(centimetres, 0, GuideNarwhalMad.ServeDownlink);CharcoalPalm=27606;break;case 24762:SummitMapleCardinal = UmberHollow(212,SummitMapleCardinal);CharcoalPalm=68022;break;case 14403:SummitMapleCardinal = LarchHollow(171,SummitMapleCardinal);CharcoalPalm=24762;break;case 19154:        if (this.CobaltElderwoodForest != null)
        {
            this.CobaltElderwoodForest(HawthornOpalCoral);
        }
CharcoalPalm=0;break;}}    }
    private const float RosewoodLichenBirch = 54f;
    private System.Action<int> CobaltElderwoodForest;
}
