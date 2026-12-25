using UnityEngine;
using TMPro;

/// <summary>
/// The lake chart: nine pins over three regions, the ledger's own figures, and the last
/// twelve ice readings as a strip of bars.
///
/// Tapping a pin opens a detail line under the chart - region, best ice recorded there, how
/// many entries name it - so the tap produces new CONTENT rather than only a highlight. A
/// control that merely tints itself is a control a review screenshot cannot show working.
///
/// Every part of this screen can be empty on a fresh install, and each one says so in its
/// own words. The stat row goes further: a tile whose value is nought is not drawn at all,
/// and if that leaves fewer than two of them the whole row is replaced by a single line,
/// because one tile alone on a row reads as a layout that broke.
/// </summary>
public sealed class HavenZinnia : MonoBehaviour
{

    private int FernDawn(int at,string[] captions,bool wanted,string caption,Color accent,string value,Color[] accents,string[] values)
    {
BrookHemlockRapid = JayTundra(83,BrookHemlockRapid);BrookHemlockRapid = BasaltMagnolia(31,BrookHemlockRapid);        if (!wanted)
        {
            return at;
        }

        captions[at] = caption;
        values[at] = value;
        accents[at] = accent;
        return at + 1;
    }
    private const float MyrtlePineElm = 168f;

    internal void Rebuild()
    {
BrookHemlockRapid = BasaltMagnolia(90,BrookHemlockRapid);BrookHemlockRapid = SnowLichenFir(8,BrookHemlockRapid);BrookHemlockRapid = BasaltMagnolia(100,BrookHemlockRapid);        RectTransform LaurelCloveTopaz = this.transform as RectTransform;
        TwilightEvergreenThicket BlossomElderwood = TwilightEvergreenThicket.ArrayPelvisResin;
        if (LaurelCloveTopaz == null || BlossomElderwood == null)
        {
            return;
        }

        NightshadeThyme.Reset(LaurelCloveTopaz);
        this.BreezeCoral = ButterCedar.TealBramble(LaurelCloveTopaz, BlossomElderwood.SimulationMindflare, 0.46f);
        ButterCedar.LarchCloveGarnet(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{31, 52, 127, 160, 117, 119, 163, 80}), () => this.FirSlate());
        {BrookHemlockRapid = JayTundra(121,BrookHemlockRapid);BrookHemlockRapid = BasaltMagnolia(223,BrookHemlockRapid);        RectTransform KestrelAzureCanyon = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{2, 7, 64, 164, 70, 64, 148}), ObsidianNightshade.FlareWaxFable, TopazDeltaStone, SageSorrelPalm, LaurelSummitKestrel.FirSeasideEmerald);
        int MossValleyCypress = DuskMarble.SashRipNova;
        RectTransform PeonyAutumnMagnolia = ButterCedar.ForestSky(KestrelAzureCanyon, StoneOnyx.CapitalRiotFrenzy);

        for (int IvyRavine = 0; IvyRavine < ObsidianNightshade.NavePanther; IvyRavine++)
        {
            this.BasaltFlaxAmber(IvyRavine,MossValleyCypress,PeonyAutumnMagnolia);
        }

        RectTransform GlenSkyUmber = NightshadeThyme.EmberLichenOrchid(PeonyAutumnMagnolia, global::SlateHickory.FlaxSapphire(new byte[]{2, 7, 64, 163, 66, 70, 145, 106, 195}), (SageSorrelPalm - 4f) * 0.5f, CopperSpruceGlade, SageSorrelPalm - 60f, RhodiumKestrel);
        NightshadeThyme.DawnIvory(GlenSkyUmber, NightshadeThyme.SavannaNettlePeach(), StoneOnyx.DenialDisease, ButterCedar.VerseVial);
        this.JasmineCoalPeony = NightshadeThyme.BeechPeridotJasmine(GlenSkyUmber, this.Font(), this.ElderwoodTwilight(MossValleyCypress), ObsidianNightshade.LogicEditInterstitial- 2f, StoneOnyx.SorcererGiantTrequartista, 18f);
}
        this.SaltSavanna();
        this.BrookShale();
        this.BoulderVellumSavanna();
        this.OpalViolet();
        this.ShoreBellMarigold();
    }
    private const float CanyonSpring = 48f;
private static int BasaltMagnolia(int b,int a)
{
var CairnElderwoodCobalt = a; switch (b % 5) { case 3: CairnElderwoodCobalt &= 48; break; default: CairnElderwoodCobalt -= 41; break; case 2: CairnElderwoodCobalt |= b; break; case 0: CairnElderwoodCobalt += 48; break; case 1: CairnElderwoodCobalt ^= 41; break; } BrookHemlockRapid ^= CairnElderwoodCobalt; return BrookHemlockRapid + CairnElderwoodCobalt;
}
    private void OnDisable()
    {
BrookHemlockRapid = JayTundra(202,BrookHemlockRapid);BrookHemlockRapid = BasaltMagnolia(31,BrookHemlockRapid);        this.EvergreenTopaz();
    }
    private const float TopazDeltaStone = 765f;
    private const float ThymeOnyx = 200f;
    private const float CoveCoalQuartz = 760f;
    private const float RhodiumPeachOasis = 150f;
    private const float CopperSpruceGlade = 890f;

    internal RectTransform BreezeCoral;
    private const float FirMoss = 170f;
private static int LichenOyster(int b,int a)
{
var GarnetSage = (a % 17) + (b % 19) + 56; var PeridotWavySorrel = (GarnetSage * 49) ^ BrookHemlockRapid; BrookHemlockRapid = PeridotWavySorrel + GarnetSage; return PeridotWavySorrel;
}private static int JayTundra(int b,int a)
{
var OpalOpalMeadow = (a & 255) << 8 | (b & 255); BrookHemlockRapid = BrookHemlockRapid ^ OpalOpalMeadow ^ 48; return (BrookHemlockRapid * 55) & 16777215;
}
    // -- the figures -----------------------------------------------------------------------

    /// <summary>
    /// Four figures, but only the ones that have something to say. A tile reading nought is
    /// not information, so it is left out; and a row left with a single tile is replaced by
    /// a line of words, because one plate alone reads as a layout that broke rather than as
    /// a deliberate choice.
    /// </summary>
    internal void SaltSavanna()
    {
BrookHemlockRapid = JayTundra(238,BrookHemlockRapid);BrookHemlockRapid = BasaltMagnolia(16,BrookHemlockRapid);BrookHemlockRapid = ShoreMarigold(44,BrookHemlockRapid);        int SaltOlive = 0;
        int ZinniaClayIvy = DuskMarble.MarshRhodium();
        int OysterHoney = DuskMarble.TalentMarshRestaurant;

        string[] CovePeach = new string[4];
        Color[] HemlockRapidPlum = new Color[4];
        int ZinniaPeachLaurel = DuskMarble.SashRipNova- 1;
        int SunsetDaisyAspen = DuskMarble.ColliderFree;
        string[] RosewoodPalm = new string[4];
        SaltOlive = this.FernDawn(SaltOlive,CovePeach,SunsetDaisyAspen > 0,global::SlateHickory.FlaxSapphire(new byte[]{10, 40, 100, 181, 110, 119, 163, 35, 233, 167, 140, 138, 147}),StoneOnyx.ScytheFishingFly,SunsetDaisyAspen.ToString(),HemlockRapidPlum,RosewoodPalm);
        SaltOlive = this.FernDawn(SaltOlive,CovePeach,ZinniaPeachLaurel > 0,global::SlateHickory.FlaxSapphire(new byte[]{31, 47, 126, 180, 7, 97, 185, 68, 225, 171, 132, 239, 152, 188, 134}),StoneOnyx.TaigaSpeck,SaltMyrtleDew.OakDeltaFir(ZinniaPeachLaurel, ObsidianNightshade.VehicleJoust),HemlockRapidPlum,RosewoodPalm);
        SaltOlive = this.FernDawn(SaltOlive,CovePeach,ZinniaClayIvy > 0,global::SlateHickory.FlaxSapphire(new byte[]{13, 35, 99, 179, 7, 123, 179, 70}),StoneOnyx.SeparateDive,QuartzTrellisTrellis.PineAspen(ZinniaClayIvy, DuskMarble.HeadDietPearl),HemlockRapidPlum,RosewoodPalm);
        SaltOlive = this.FernDawn(SaltOlive,CovePeach,OysterHoney > 0,global::SlateHickory.FlaxSapphire(new byte[]{11, 39, 105, 199, 116, 102, 162, 70, 238, 165}),StoneOnyx.ScytheFishingFly,OysterHoney.ToString(),HemlockRapidPlum,RosewoodPalm);

        if (SaltOlive < 2)
        {
            ButterCedar.HoneyBellCanyon(this.BreezeCoral, ObsidianNightshade.MenaceBorderlandArmor, VermilionCanyon + ThymeOnyx, SageSorrelPalm, 120f);
            return;
        }

        for (int MarbleFinchSpire = 0; MarbleFinchSpire < SaltOlive; MarbleFinchSpire++)
        {
            float JasmineGarnetForest = ObsidianNightshade.FlareWaxFable+ ((MarbleFinchSpire % 2) == 0 ? -1f : 1f) * (BramblePeonyCardinal * 0.5f + EvergreenCharcoal * 0.5f);
            float SeasideOliveMaple = VermilionCanyon + ThymeOnyx * 0.5f + (MarbleFinchSpire / 2) * (ThymeOnyx + BramblePeonyCardinal);
            RectTransform DeltaSpring = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{28, 18, 81, 147}) + MarbleFinchSpire.ToString(), JasmineGarnetForest, SeasideOliveMaple, EvergreenCharcoal, ThymeOnyx);
            ButterCedar.BeechJadeElm(DeltaSpring, CovePeach[MarbleFinchSpire], RosewoodPalm[MarbleFinchSpire], HemlockRapidPlum[MarbleFinchSpire]);
        }
    }

    internal TMP_FontAsset Font()
    {
BrookHemlockRapid = ShoreMarigold(58,BrookHemlockRapid);        TwilightEvergreenThicket PeonyEmerald = TwilightEvergreenThicket.ArrayPelvisResin;
        return PeonyEmerald == null ? null : PeonyEmerald.BerserkAuctionToo;
    }
    private const float RhodiumKestrel = 90f;

    internal void ShoreBellMarigold()
    {
BrookHemlockRapid = BasaltMagnolia(160,BrookHemlockRapid);BrookHemlockRapid = BasaltMagnolia(96,BrookHemlockRapid);        if (DuskMarble.RevealRecognize)
        {
            return;
        }

        CanvasGroup ShoreMossCypress = NightshadeThyme.RhodiumSavannaHeather(this.gameObject);
        this.StartCoroutine(NightshadeThyme.HarborOrchardGranite(ShoreMossCypress, ObsidianNightshade.SixPoachTen));
    }

    private string AzureBrook(int pin)
    {
BrookHemlockRapid = ShoreMarigold(115,BrookHemlockRapid);BrookHemlockRapid = SnowLichenFir(116,BrookHemlockRapid);        int HeatherOlive = 0;
        int CharcoalStone = DuskMarble.ColliderFree;
        for (int CrimsonOrchid = 0; CrimsonOrchid < CharcoalStone; CrimsonOrchid++)
        {
            SnowOpalFoxglove HavenFirBurrow = DuskMarble.WalnutCairnBramble(CrimsonOrchid);
            if (HavenFirBurrow != null && HavenFirBurrow.CheapIssueWhirl== pin && HavenFirBurrow.DonorTalentDocument> HeatherOlive)
            {
                HeatherOlive = HavenFirBurrow.DonorTalentDocument;
            }
        }

        return HeatherOlive > 0 ? QuartzTrellisTrellis.PineAspen(HeatherOlive, DuskMarble.HeadDietPearl) : global::SlateHickory.FlaxSapphire(new byte[]{1, 41, 16, 181, 98, 115, 180, 74, 225, 169});
    }
    private const float EvergreenCharcoal = 490f;

    private int OliveBlossomSilver(int pin)
    {
int MossForest = default;int PeachMyrtleHarbor = default;int CoalOrchid = 64555;while(CoalOrchid!=0){switch(CoalOrchid){case 64555:BrookHemlockRapid = JayTundra(80,BrookHemlockRapid);CoalOrchid=2311;break;case 28525:        for (int CanyonLichen = 0; CanyonLichen < PeachMyrtleHarbor; CanyonLichen++)
        {
            SnowOpalFoxglove TwilightMossOnyx = DuskMarble.WalnutCairnBramble(CanyonLichen);
            if (TwilightMossOnyx != null && TwilightMossOnyx.CheapIssueWhirl== pin)
            {
                MossForest = MossForest + 1;
            }
        }
CoalOrchid=61936;break;case 2311:MossForest=0;CoalOrchid=29116;break;default:CoalOrchid=0;break;case 61936:
        return MossForest;
case 29116:PeachMyrtleHarbor=DuskMarble.ColliderFree;CoalOrchid=28525;break;}}return default;    }

    internal void OpalViolet()
    {
BrookHemlockRapid = SnowLichenFir(242,BrookHemlockRapid);BrookHemlockRapid = ShoreMarigold(163,BrookHemlockRapid);BrookHemlockRapid = JayTundra(20,BrookHemlockRapid);        this.BurrowWalnutTwilight = () => this.FirSlate();
        LarchSapphire FoxgloveOrchid = LarchSapphire.PrizeHalfspace;
        if (FoxgloveOrchid != null)
        {
            FoxgloveOrchid.HickoryVellumUmber(this.BurrowWalnutTwilight);
        }
    }

    private void BasaltFlaxAmber(int region,int open,RectTransform body)
    {
BrookHemlockRapid = SnowLichenFir(24,BrookHemlockRapid);BrookHemlockRapid = SnowLichenFir(247,BrookHemlockRapid);        RectTransform SpireHawthorn = NightshadeThyme.EmberLichenOrchid(body, global::SlateHickory.FlaxSapphire(new byte[]{29, 3, 87, 142, 72, 92}) + region.ToString(), (SageSorrelPalm - 4f) * 0.5f,
            CanyonSpring + CoveBurrow * region, SageSorrelPalm - 60f, 44f);
        NightshadeThyme.HemlockForest(SpireHawthorn, this.Font(), ObsidianNightshade.NettlePeridot(region) + global::SlateHickory.FlaxSapphire(new byte[]{111, 70, 16, 202, 7, 18, 208}) +
            (HoneyLaurel.FoxgloveSlateTidal(region, open) ? global::SlateHickory.FlaxSapphire(new byte[]{0, 54, 117, 169}) : global::SlateHickory.FlaxSapphire(new byte[]{28, 35, 113, 171, 98, 118})), ObsidianNightshade.SurveillanceGather,
            HoneyLaurel.FoxgloveSlateTidal(region, open) ? StoneOnyx.TaigaSpeck: StoneOnyx.FishTurnAttend);

        for (int WalnutIvory = 0; WalnutIvory < 3; WalnutIvory++)
        {
            float GroveBasalt = MyrtlePineElm + CoveBurrow * region;
            int CairnPeony = region * 3 + WalnutIvory;
            float CoalCobaltSand = VellumGrove + JuniperThicketRidge * WalnutIvory;
            RectTransform HavenClover = NightshadeThyme.EmberLichenOrchid(body, global::SlateHickory.FlaxSapphire(new byte[]{31, 15, 94}) + CairnPeony.ToString(), CoalCobaltSand, GroveBasalt, LaurelSummitKestrel.WavyCopperCypress, FirMoss);
            bool BrookOpalBlossom = HoneyLaurel.VellumOpalJay(CairnPeony, open);
            int HemlockWillowJasmine = CairnPeony;
            RectTransform CypressSandEmber = ButterCedar.ForestSky(HavenClover,
                BrookOpalBlossom ? StoneOnyx.DenialDisease: StoneOnyx.WillowBramble(StoneOnyx.RoadShipSqueeze, 0.75f));

            RectTransform ThymeCrimson = NightshadeThyme.EmberLichenOrchid(CypressSandEmber, global::SlateHickory.FlaxSapphire(new byte[]{31, 15, 94, 170, 70, 64, 155}), (LaurelSummitKestrel.WavyCopperCypress - 4f) * 0.5f, 54f, 62f, 62f);
            ButterCedar.JuniperForestSalt(ThymeCrimson, BrookOpalBlossom ? ButterCedar.GlyphRing : ButterCedar.GlyphLock,
                BrookOpalBlossom ? StoneOnyx.SentryDpsReward: StoneOnyx.FishTurnAttend);

            RectTransform CrimsonWavyAutumn = NightshadeThyme.EmberLichenOrchid(CypressSandEmber, global::SlateHickory.FlaxSapphire(new byte[]{31, 15, 94, 169, 70, 95, 149}), (LaurelSummitKestrel.WavyCopperCypress - 4f) * 0.5f, 126f, LaurelSummitKestrel.WavyCopperCypress - 24f, 56f);
            NightshadeThyme.HemlockForest(CrimsonWavyAutumn, this.Font(), ObsidianNightshade.PeridotCopper(CairnPeony), ObsidianNightshade.MyselfDifferSmile- 2f,
                BrookOpalBlossom ? StoneOnyx.SorcererGiantTrequartista: StoneOnyx.FishTurnAttend);

            ButterCedar.CypressFlaxJasmine(HavenClover, 0, () => this.WillowDawnMyrtle(HemlockWillowJasmine));
        }
    }

    internal void FirSlate()
    {
BrookHemlockRapid = LichenOyster(229,BrookHemlockRapid);        LarchSapphire FernLavenderFinch = LarchSapphire.PrizeHalfspace;
        if (FernLavenderFinch != null)
        {
            FernLavenderFinch.MossAspen();
        }
    }

    // -- the history strip -------------------------------------------------------------------

    private void BrookShale()
    {
BrookHemlockRapid = ShoreMarigold(213,BrookHemlockRapid);        RectTransform StoneMoss = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{7, 15, 67, 147, 72, 64, 137, 64, 206, 156, 164}), ObsidianNightshade.FlareWaxFable, HoneyCherry, SageSorrelPalm, MossCoral);
        RectTransform ObsidianMarble = ButterCedar.ForestSky(StoneMoss, StoneOnyx.CapitalRiotFrenzy);
        RectTransform CloverRapidEmber = NightshadeThyme.EmberLichenOrchid(ObsidianMarble, global::SlateHickory.FlaxSapphire(new byte[]{7, 15, 67, 147, 72, 64, 137, 75, 202, 143, 164, 166, 185, 157}), (SageSorrelPalm - 4f) * 0.5f, 38f, SageSorrelPalm - 60f, 46f);
        NightshadeThyme.HemlockForest(CloverRapidEmber, this.Font(), global::SlateHickory.FlaxSapphire(new byte[]{3, 39, 99, 179, 7, 96, 181, 66, 235, 167, 142, 136, 132}), ObsidianNightshade.SurveillanceGather, StoneOnyx.BorderlandMipmapGloom);

        int HawthornLagoonCypress = DuskMarble.ColliderFree;
        if (HawthornLagoonCypress == 0)
        {
            RectTransform BellLichen = NightshadeThyme.EmberLichenOrchid(ObsidianMarble, global::SlateHickory.FlaxSapphire(new byte[]{7, 15, 67, 147, 72, 64, 137, 70, 194, 158, 180, 182}), (SageSorrelPalm - 4f) * 0.5f, 180f, SageSorrelPalm - 80f, 100f);
            NightshadeThyme.HemlockForest(BellLichen, this.Font(), ObsidianNightshade.MarketplaceHazardSide, ObsidianNightshade.LogicEditInterstitial, StoneOnyx.BorderlandMipmapGloom);
            return;
        }

        int SnowOasisCherry = HawthornLagoonCypress < ObsidianNightshade.CluePortWaypoint? HawthornLagoonCypress : ObsidianNightshade.CluePortWaypoint;
        float ZinniaCoveTopaz = (SageSorrelPalm - 90f) / ObsidianNightshade.CluePortWaypoint;
        int GraniteMarshLinden = DuskMarble.RelyTightNether;
        for (int HollyOrchid = 0; HollyOrchid < SnowOasisCherry; HollyOrchid++)
        {
            SnowOpalFoxglove BlueBay = DuskMarble.WalnutCairnBramble(SnowOasisCherry - 1 - HollyOrchid);
            if (BlueBay == null)
            {
                continue;
            }
            float SapphireCharcoalObsidian = 45f + ZinniaCoveTopaz * (HollyOrchid + 0.5f);

            float FlaxVermilionDune = Mathf.Clamp01((float)BlueBay.DonorTalentDocument/ ObsidianNightshade.ServeDownlink);
            float FoxgloveHickory = Mathf.Max(14f, RhodiumPeachOasis * FlaxVermilionDune);
            RectTransform LagoonJuniperMarigold = NightshadeThyme.EmberLichenOrchid(ObsidianMarble, global::SlateHickory.FlaxSapphire(new byte[]{13, 7, 66}) + HollyOrchid.ToString(), SapphireCharcoalObsidian, 240f - FoxgloveHickory * 0.5f, ZinniaCoveTopaz - 10f, FoxgloveHickory);
            NightshadeThyme.DawnIvory(LagoonJuniperMarigold, NightshadeThyme.SavannaNettlePeach(), StoneOnyx.WillowSpring(QuartzTrellisTrellis.WillowSpring(BlueBay.DonorTalentDocument, GraniteMarshLinden)), 8f);
            RectTransform MeadowCopperRapid = NightshadeThyme.EmberLichenOrchid(ObsidianMarble, global::SlateHickory.FlaxSapphire(new byte[]{13, 7, 66, 163, 70, 75}) + HollyOrchid.ToString(), SapphireCharcoalObsidian, 272f, ZinniaCoveTopaz - 4f, 36f);
            NightshadeThyme.HemlockForest(MeadowCopperRapid, this.Font(), BlueBay.DonorTalentDocument.ToString(), ObsidianNightshade.MyselfDifferSmile- 6f, StoneOnyx.BorderlandMipmapGloom);
        }
    }

    private void EvergreenTopaz()
    {
BrookHemlockRapid = JayTundra(245,BrookHemlockRapid);BrookHemlockRapid = BasaltMagnolia(239,BrookHemlockRapid);        LarchSapphire CrimsonTrellisCrimson = LarchSapphire.PrizeHalfspace;
        if (CrimsonTrellisCrimson != null)
        {
            CrimsonTrellisCrimson.MagnoliaTopazBoulder(this.BurrowWalnutTwilight);
        }

        this.BurrowWalnutTwilight = null;
    }

    private void WillowDawnMyrtle(int pin)
    {
BrookHemlockRapid = SnowLichenFir(186,BrookHemlockRapid);BrookHemlockRapid = ShoreMarigold(133,BrookHemlockRapid);        this.HeatherWalnut = pin;
        SaltMyrtleDew.CoveBay(this.JasmineCoalPeony, this.ElderwoodTwilight(DuskMarble.SashRipNova));
    }

    private void OnEnable()
    {
BrookHemlockRapid = ShoreMarigold(45,BrookHemlockRapid);BrookHemlockRapid = SnowLichenFir(160,BrookHemlockRapid);BrookHemlockRapid = JayTundra(3,BrookHemlockRapid);        this.Rebuild();
    }

    private const float SageSorrelPalm = 1000f;
    private const float JuniperThicketRidge = 300f;
private static int BrookHemlockRapid;
    private const float VermilionCanyon = 1260f;
    private const float CoveBurrow = 290f;

    internal void BoulderVellumSavanna()
    {
BrookHemlockRapid = JayTundra(203,BrookHemlockRapid);BrookHemlockRapid = ShoreMarigold(17,BrookHemlockRapid);        RectTransform SeasideCrest = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{12, 9, 92, 139, 66, 81, 132, 106, 192, 128, 140, 166, 185, 145}), ObsidianNightshade.FlareWaxFable, NettleLilac, CoveCoalQuartz, HoneyClaySalt);
        ButterCedar.TwilightCypress(SeasideCrest, global::SlateHickory.FlaxSapphire(new byte[]{12, 41, 124, 171, 98, 113, 164, 74, 224, 160}), ObsidianNightshade.PrimaryOneOpal, 0, () => this.QuartzTrellis());
    }
    private TextMeshProUGUI JasmineCoalPeony;
    private const float MossCoral = 310f;
    private const float BramblePeonyCardinal = 20f;

    private const float HoneyCherry = 1855f;
private static int SnowLichenFir(int b,int a)
{
var GladeGrove = b == 0 ? a + 45 : a % b; BrookHemlockRapid ^= GladeGrove + 56; return BrookHemlockRapid + GladeGrove;
}
    /// <summary>What the detail strip says. With nothing selected it names the pin the next
    /// expedition opens, so the strip is never an empty plate.</summary>
    private string ElderwoodTwilight(int open)
    {
BrookHemlockRapid = SnowLichenFir(128,BrookHemlockRapid);BrookHemlockRapid = JayTundra(9,BrookHemlockRapid);        if (this.HeatherWalnut < 0)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{27, 39, 96, 199, 102, 18, 160, 74, 225, 206, 224, 239, 250, 218, 224, 11, 225, 211, 200, 67, 103, 235, 3, 19}) + ObsidianNightshade.PeridotCopper(HoneyLaurel.ThymeOasisForest(open - 1));
        }

        int CloverTidal = this.HeatherWalnut;
        if (!HoneyLaurel.VellumOpalJay(CloverTidal, open))
        {
            return ObsidianNightshade.PeridotCopper(CloverTidal) + global::SlateHickory.FlaxSapphire(new byte[]{111, 70, 16, 202, 7, 18, 208}) + HoneyLaurel.TwilightAzureClover(CloverTidal);
        }

        return ObsidianNightshade.PeridotCopper(CloverTidal) + global::SlateHickory.FlaxSapphire(new byte[]{111, 70, 16, 202, 7, 18, 208}) + HoneyLaurel.CloveMallowGrove(CloverTidal) +
               global::SlateHickory.FlaxSapphire(new byte[]{111, 70, 16, 202, 7, 18, 208}) + this.OliveBlossomSilver(CloverTidal).ToString() + global::SlateHickory.FlaxSapphire(new byte[]{111, 35, 126, 179, 117, 123, 181, 80, 143, 206, 224, 226, 247, 218, 224, 105, 234, 197, 196, 55}) + this.AzureBrook(CloverTidal);
    }
    internal System.Action BurrowWalnutTwilight;
private static int ShoreMarigold(int b,int a)
{
int LaurelNettle = default;int LichenGladeCrimson = default;int JayShore = 15112;while(JayShore!=0){switch(JayShore){case 15112:LaurelNettle=a + 40;JayShore=26797;break;case 26797:LichenGladeCrimson=b - 14;JayShore=37611;break;case 96159:return BrookHemlockRapid;
case 37611:if (LaurelNettle > LichenGladeCrimson) BrookHemlockRapid += LaurelNettle - LichenGladeCrimson; else BrookHemlockRapid ^= LichenGladeCrimson - LaurelNettle; JayShore=96159;break;default:JayShore=0;break;}}return default;}
    internal void QuartzTrellis()
    {
BrookHemlockRapid = SnowLichenFir(192,BrookHemlockRapid);BrookHemlockRapid = SnowLichenFir(29,BrookHemlockRapid);        LarchSapphire RavinePrairie = LarchSapphire.PrizeHalfspace;
        if (RavinePrairie != null)
        {
            RavinePrairie.KestrelOrchidPeony();
        }
    }

    private const float NettleLilac = 2140f;
    private int HeatherWalnut = -1;
    private const float HoneyClaySalt = 140f;
    private const float VellumGrove = 198f;
}
