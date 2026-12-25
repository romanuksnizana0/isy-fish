using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The collection: five species cards and nine pieces of gear.
///
/// A species card is a silhouette until the species has been logged in a ledger entry, and
/// the locked face names the region that would open it rather than only refusing. The five
/// drawn pictures of the art contract go here, which is the one place in the app where a
/// picture is worth more than a plate.
///
/// Buying gear is confirmed three ways at once: the card flips to its owned look, the
/// credits badge at the top counts down, and a card raises itself to say what was bought.
/// An item that cannot be afforded says what it would cost instead of wearing a buy label
/// that does nothing.
/// </summary>
public sealed class HeatherCoveMoss : MonoBehaviour
{

    private string LavenderDawnCopper(bool affordable,bool owned,int index)
    {
int CopperWillowPeach = 5238;while(CopperWillowPeach!=0){switch(CopperWillowPeach){case 10914:LilacLinden = DuskPeonyTopaz(202,LilacLinden);CopperWillowPeach=68787;break;case 5238:LilacLinden = HavenBirch(208,LilacLinden);CopperWillowPeach=10914;break;case 42219:
        if (!affordable)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{1, 35, 117, 163, 7}) + CoralCoralSapphire.SlateCoveBramble(index).ToString();
        }
CopperWillowPeach=24637;break;case 68787:        if (owned)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{0, 49, 126, 162, 99});
        }
CopperWillowPeach=42219;break;case 24637:
        return global::SlateHickory.FlaxSapphire(new byte[]{13, 51, 105, 199}) + CoralCoralSapphire.SlateCoveBramble(index).ToString();
default:CopperWillowPeach=0;break;}}return default;    }

    private void ButterHickoryMeadow(int index)
    {
LilacLinden = CoalGranite(146,LilacLinden);LilacLinden = HavenBirch(3,LilacLinden);LilacLinden = OliveMaple(114,LilacLinden);        int TundraOrchidValley = index;
        bool CedarMarigoldHaven = DuskMarble.MyrtleSaltWillow(index);
        float RosewoodLagoon = VioletZinnia + SunsetMaple * 0.5f + (index / 3) * (SunsetMaple + LaurelSummitKestrel.EvergreenBlossomSage);
        bool RavineCedar = DuskMarble.SheetScalerTrough>= CoralCoralSapphire.SlateCoveBramble(index);
        float MintCloverMoss = ObsidianNightshade.FlareWaxFable+ ((index % 3) - 1) * (PineShaleLarch + LaurelSummitKestrel.EvergreenBlossomSage);
        RectTransform SunsetOliveStone = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{8, 3, 81, 149, 100, 83, 130, 103}) + index.ToString(), MintCloverMoss, RosewoodLagoon, PineShaleLarch, SunsetMaple);
        RectTransform StoneIris = ButterCedar.ForestSky(SunsetOliveStone, CedarMarigoldHaven ? StoneOnyx.CapitalRiotFrenzy: StoneOnyx.DenialDisease);

        RectTransform LaurelThymeDawn = NightshadeThyme.EmberLichenOrchid(StoneIris, global::SlateHickory.FlaxSapphire(new byte[]{8, 3, 81, 149, 116, 94, 159, 119}), (PineShaleLarch - 4f) * 0.5f, 40f, PineShaleLarch - 30f, 42f);
        NightshadeThyme.HemlockForest(LaurelThymeDawn, this.Font(), CoralCoralSapphire.BirchLichenEbony(CoralCoralSapphire.SummitPeachOlive(index)), ObsidianNightshade.MyselfDifferSmile- 4f, StoneOnyx.BorderlandMipmapGloom);

        RectTransform GroveBrookClay = NightshadeThyme.EmberLichenOrchid(StoneIris, global::SlateHickory.FlaxSapphire(new byte[]{8, 3, 81, 149, 105, 83, 157, 102}), (PineShaleLarch - 4f) * 0.5f, 92f, PineShaleLarch - 24f, 52f);
        NightshadeThyme.HemlockForest(GroveBrookClay, this.Font(), CoralCoralSapphire.JuniperWillow(index), ObsidianNightshade.LogicEditInterstitial, StoneOnyx.SorcererGiantTrequartista);

        RectTransform LarchHawthornForest = NightshadeThyme.EmberLichenOrchid(StoneIris, global::SlateHickory.FlaxSapphire(new byte[]{8, 3, 81, 149, 98, 84, 150, 102, 204, 154}), (PineShaleLarch - 4f) * 0.5f, 142f, PineShaleLarch - 24f, 44f);
        NightshadeThyme.HemlockForest(LarchHawthornForest, this.Font(), CoralCoralSapphire.GarnetThymeCove(index), ObsidianNightshade.MyselfDifferSmile- 6f, StoneOnyx.BorderlandMipmapGloom);

        RectTransform BarkLavenderClove = NightshadeThyme.EmberLichenOrchid(StoneIris, global::SlateHickory.FlaxSapphire(new byte[]{8, 3, 81, 149, 116, 70, 145, 119, 202}), (PineShaleLarch - 4f) * 0.5f, 192f, PineShaleLarch - 24f, 48f);
        NightshadeThyme.HemlockForest(BarkLavenderClove, this.Font(), this.LavenderDawnCopper(RavineCedar,CedarMarigoldHaven,index), ObsidianNightshade.SurveillanceGather- 2f,
            CedarMarigoldHaven ? StoneOnyx.TaigaSpeck: (RavineCedar ? StoneOnyx.ScytheFishingFly: StoneOnyx.FishTurnAttend));

        if (CedarMarigoldHaven)
        {
            return;
        }

        ButterCedar.CypressFlaxJasmine(SunsetOliveStone, 0, () => this.ShaleCobalt(TundraOrchidValley));
    }

    private void OnEnable()
    {
LilacLinden = OliveMaple(47,LilacLinden);LilacLinden = CoalGranite(220,LilacLinden);LilacLinden = CoalGranite(8,LilacLinden);        this.Rebuild();
    }

    private void IrisSnow(int index)
    {
LilacLinden = OliveMaple(194,LilacLinden);LilacLinden = RosewoodLavenderWalnut(239,LilacLinden);        if (this.CloveEvergreenDelta == null)
        {
            return;
        }

        int RosewoodJadeAspen = CoralCoralSapphire.SlateCoveBramble(index) - DuskMarble.SheetScalerTrough;
        this.CloveEvergreenDelta.Show(global::SlateHickory.FlaxSapphire(new byte[]{1, 41, 100, 199, 98, 124, 191, 86, 232, 166, 224, 140, 133, 191, 132, 98, 251, 197}),
            SaltMyrtleDew.OrchardCloverSage(CoralCoralSapphire.JuniperWillow(index) + global::SlateHickory.FlaxSapphire(new byte[]{111, 37, 127, 180, 115, 97, 208}) + CoralCoralSapphire.SlateCoveBramble(index).ToString(),
                          global::SlateHickory.FlaxSapphire(new byte[]{10, 39, 98, 169, 7}) + RosewoodJadeAspen.ToString() + global::SlateHickory.FlaxSapphire(new byte[]{111, 43, 127, 181, 98, 18, 191, 77, 143, 186, 136, 138, 247, 179, 131, 110})),
            new string[] { ObsidianNightshade.InterruptYellowcardDisease, global::SlateHickory.FlaxSapphire(new byte[]{12, 42, 127, 180, 98}) }, choice => this.PlumVermilion(choice));
    }
    private const float IvoryVermilionSnow = 300f;
    private const float GlenValley = 420f;

    // -- the gear ---------------------------------------------------------------------------

    private void StoneZinniaCobalt()
    {
LilacLinden = HavenBirch(209,LilacLinden);LilacLinden = OliveMaple(53,LilacLinden);LilacLinden = HavenBirch(30,LilacLinden);        for (int BlossomPineLilac = 0; BlossomPineLilac < ObsidianNightshade.PlantPracticalLobbyhost; BlossomPineLilac++)
        {
            this.ButterHickoryMeadow(BlossomPineLilac);
        }
    }

    internal void ShoreBellMarigold()
    {
global::UnityEngine.CanvasGroup CoalGraniteJade = default;int BrookPrairie = 22019;while(BrookPrairie!=0){switch(BrookPrairie){case 16503:LilacLinden = HavenBirch(145,LilacLinden);BrookPrairie=24671;break;case 22019:LilacLinden = OliveMaple(220,LilacLinden);BrookPrairie=16503;break;default:BrookPrairie=0;break;case 95103:        this.StartCoroutine(NightshadeThyme.HarborOrchardGranite(CoalGraniteJade, ObsidianNightshade.SixPoachTen));
BrookPrairie=0;break;case 24671:        if (DuskMarble.RevealRecognize)
        {
            return;
        }
BrookPrairie=2092;break;case 2092:CoalGraniteJade=NightshadeThyme.RhodiumSavannaHeather(this.gameObject);BrookPrairie=95103;break;}}    }

    private void ShaleCobalt(int index)
    {
LilacLinden = RosewoodLavenderWalnut(137,LilacLinden);        if (DuskMarble.MyrtleSaltWillow(index))
        {
            return;
        }

        if (!DuskMarble.BirchElderwoodFlax(CoralCoralSapphire.SlateCoveBramble(index)))
        {
            this.IrisSnow(index);
            return;
        }

        DuskMarble.SableHickoryTundra(index);
        DuskMarble.CrimsonThymeBramble(CoralCoralSapphire.SummitPeachOlive(index), CoralCoralSapphire.SummitLagoonSeaside(index));
        this.Rebuild();
        this.TrellisHickory(index);
    }

    private const float VioletZinnia = 1160f;
private static int HavenBirch(int b,int a)
{
var VermilionUmberHoney = (a | 47) ^ (b & 5); var OrchidVioletMaple = (VermilionUmberHoney + LilacLinden) ^ (VermilionUmberHoney - a); LilacLinden = OrchidVioletMaple; return OrchidVioletMaple ^ 47;
}
    private void VioletTeal()
    {
LilacLinden = HavenBirch(104,LilacLinden);        RectTransform PrairieGroveGarnet = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{12, 20, 85, 131, 78, 70, 131, 65, 206, 138, 167, 170}), LaurelSummitKestrel.BrookZinnia, ObsidianNightshade.ProfileJetpackDaily, IvoryVermilionSnow, LaurelSummitKestrel.HickorySageSapphire);
        RectTransform ThymePineTeal = ButterCedar.ForestSky(PrairieGroveGarnet, StoneOnyx.DenialDisease);
        ButterCedar.JuniperElm(ThymePineTeal, PrairieGroveGarnet.sizeDelta - new Vector2(4f, 4f),
            ObsidianNightshade.NeedleHeart, DuskMarble.SheetScalerTrough.ToString(), StoneOnyx.ScytheFishingFly);
    }
    private const float DewIvyMoss = 260f;
    private const float ElmHaven = 290f;

    internal void FirSlate()
    {
LilacLinden = HavenBirch(111,LilacLinden);        LarchSapphire SapphirePeach = LarchSapphire.PrizeHalfspace;
        if (SapphirePeach != null)
        {
            SapphirePeach.MossAspen();
        }
    }
private static int LilacLinden;    private const float CoveCoalQuartz = 760f;

    private void PlumVermilion(int choice)
    {
LilacLinden = DuskPeonyTopaz(206,LilacLinden);        this.PineCoalThyme();
        if (choice != 0)
        {
            return;
        }

        this.EmberBirchShale();
    }
    private const float PineShaleLarch = 320f;

    internal void EmberBirchShale()
    {
LilacLinden = DuskPeonyTopaz(28,LilacLinden);LilacLinden = CoalGranite(95,LilacLinden);        LarchSapphire StoneTrellisSand = LarchSapphire.PrizeHalfspace;
        if (StoneTrellisSand == null)
        {
            return;
        }

        StoneTrellisSand.WillowGroveSavanna(StoneTrellisSand.ThymeOasisForest());
    }
    private const float TidalShaleBurrow = 490f;

    private void OnDisable()
    {
LilacLinden = OliveMaple(61,LilacLinden);LilacLinden = HavenBirch(3,LilacLinden);LilacLinden = OliveMaple(86,LilacLinden);        {LilacLinden = HavenBirch(152,LilacLinden);        LarchSapphire SpruceCloveFlax = LarchSapphire.PrizeHalfspace;
        if (SpruceCloveFlax != null)
        {
            SpruceCloveFlax.MagnoliaTopazBoulder(this.BurrowWalnutTwilight);
        }

        this.BurrowWalnutTwilight = null;
        this.CloveEvergreenDelta = null;
}
    }

    internal void PineCoalThyme()
    {
LilacLinden = DuskPeonyTopaz(250,LilacLinden);        if (this.CloveEvergreenDelta != null)
        {
            this.CloveEvergreenDelta.Hide();
        }
    }
private static int RosewoodLavenderWalnut(int b,int a)
{
var CrestFirWalnut = a ^ (b * 29); for (var SandWavy = 0; SandWavy < 3; SandWavy++) CrestFirWalnut = (CrestFirWalnut * 25) ^ LilacLinden; LilacLinden = CrestFirWalnut; return CrestFirWalnut;
}    internal System.Action BurrowWalnutTwilight;
private void EmeraldGlen(global::UnityEngine.RectTransform body,bool logged,int species)
{
    TwilightEvergreenThicket EbonyZinniaVine = TwilightEvergreenThicket.ArrayPelvisResin;
    RectTransform LaurelClayValley = NightshadeThyme.RapidDawn(body, global::SlateHickory.FlaxSapphire(new byte[] { 28, 22, 85, 132, 78, 87, 131, 66, 221, 154 }), 18f, 150f, 150f);
    Image PeachSkyElm = NightshadeThyme.ShaleFinch(LaurelClayValley, EbonyZinniaVine == null ? null : EbonyZinniaVine.BrambleAspen(WavyValley.EbonyElderwood(species)), logged ? Color.white : StoneOnyx.WillowBramble(StoneOnyx.RoadShipSqueeze, 0.65f));
    if (EbonyZinniaVine == null || EbonyZinniaVine.BrambleAspen(WavyValley.EbonyElderwood(species)) == null)
    {
        PeachSkyElm.enabled = false;
        ButterCedar.JuniperForestSalt(LaurelClayValley, logged ? ButterCedar.GlyphRing : ButterCedar.GlyphLock, logged ? StoneOnyx.SentryDpsReward: StoneOnyx.FishTurnAttend);
    }
}
    // -- the species -----------------------------------------------------------------------

    private void SorrelForestBrook()
    {
LilacLinden = HavenBirch(158,LilacLinden);LilacLinden = HavenBirch(181,LilacLinden);LilacLinden = OliveMaple(128,LilacLinden);        int BlossomDaisy = DuskMarble.SashRipNova;
        for (int OasisMossRhodium = 0; OasisMossRhodium < ObsidianNightshade.BallastAddedtime; OasisMossRhodium++)
        {
            this.LavenderOrchid(BlossomDaisy,OasisMossRhodium);
        }

        this.VineBreeze();
    }

    internal RectTransform BreezeCoral;
    private const float SunsetMaple = 230f;
    private const float VellumVioletIvy = 20f;

    internal void Rebuild()
    {
LilacLinden = RosewoodLavenderWalnut(49,LilacLinden);        TwilightEvergreenThicket CanyonGlenEmerald = TwilightEvergreenThicket.ArrayPelvisResin;
        RectTransform AutumnFoxgloveCypress = this.transform as RectTransform;
        if (AutumnFoxgloveCypress == null || CanyonGlenEmerald == null)
        {
            return;
        }

        NightshadeThyme.Reset(AutumnFoxgloveCypress);
        this.BreezeCoral = ButterCedar.TealBramble(AutumnFoxgloveCypress, CanyonGlenEmerald.SimulationMindflare, 0.46f);
        ButterCedar.LarchCloveGarnet(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{12, 41, 124, 171, 98, 113, 164, 74, 224, 160}), ElmFoxglove, GlenValley, () => this.FirSlate());
        this.VioletTeal();
        this.SorrelForestBrook();
        this.StoneZinniaCobalt();
        this.BoulderVellumSavanna();
        ButterCedar.MallowHavenShale(this.BreezeCoral, ObsidianNightshade.OffsideDoveEmporium, ObsidianNightshade.TranslateCairnstone);
        this.CloveEvergreenDelta = new ValleyPeach().Init(AutumnFoxgloveCypress);
        this.OpalViolet();
        this.ShoreBellMarigold();
    }
private static int CoalGranite(int b,int a)
{
var WalnutSaltMarble = (a > b ? a - b : b - a) + 89; LilacLinden = (LilacLinden ^ WalnutSaltMarble) + (b & 50); return LilacLinden;
}
    /// <summary>The sixth slot of the five-card grid. It carries the tally rather than being
    /// left as a hole, and it is the screen's empty state when nothing is logged.</summary>
    private void VineBreeze()
    {
LilacLinden = DuskPeonyTopaz(63,LilacLinden);LilacLinden = CoalGranite(55,LilacLinden);        float SableHolly = ObsidianNightshade.FlareWaxFable+ VellumVioletIvy * 0.5f + TidalShaleBurrow * 0.5f;
        float BlossomMyrtle = ElmHaven + DewIvyMoss * 0.5f + 2 * (DewIvyMoss + VellumVioletIvy);
        int OasisOrchidSable = DuskMarble.ValleyDelta();
        RectTransform DuskTidalFir = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 85, 132, 78, 87, 131, 87, 206, 130, 172, 182}), SableHolly, BlossomMyrtle, TidalShaleBurrow, DewIvyMoss);
        RectTransform CrestAshRidge = ButterCedar.ForestSky(DuskTidalFir, StoneOnyx.DenialDisease);
        if (OasisOrchidSable == 0)
        {
            NightshadeThyme.BeechPeridotJasmine(CrestAshRidge, this.Font(), ObsidianNightshade.SomehowFault, ObsidianNightshade.MyselfDifferSmile, StoneOnyx.BorderlandMipmapGloom, 30f);
            return;
        }

        ButterCedar.JuniperElm(CrestAshRidge, DuskTidalFir.sizeDelta - new Vector2(4f, 4f), global::SlateHickory.FlaxSapphire(new byte[]{28, 54, 117, 164, 110, 119, 163, 35, 227, 161, 135, 136, 146, 190}),
            SaltMyrtleDew.OakDeltaFir(OasisOrchidSable, ObsidianNightshade.BallastAddedtime), StoneOnyx.TaigaSpeck);
    }
    private const float HoneyClaySalt = 140f;
private static int OliveMaple(int b,int a)
{
var HollySpringCypress = a; for (var SpruceAzure = 0; SpruceAzure < 4; SpruceAzure++) { HollySpringCypress = ((HollySpringCypress << 3) | (HollySpringCypress >> 2)) ^ (b + SpruceAzure + 69); } LilacLinden += HollySpringCypress % 35; return LilacLinden;
}
    internal void OpalViolet()
    {
LilacLinden = RosewoodLavenderWalnut(236,LilacLinden);        this.BurrowWalnutTwilight = () => this.SilverHarbor();
        LarchSapphire SeasideCrimsonOasis = LarchSapphire.PrizeHalfspace;
        if (SeasideCrimsonOasis != null)
        {
            SeasideCrimsonOasis.HickoryVellumUmber(this.BurrowWalnutTwilight);
        }
    }
private static int DuskPeonyTopaz(int b,int a)
{
var SavannaViolet = a - b; if (SavannaViolet < 0) SavannaViolet = -SavannaViolet; SavannaViolet += 57; LilacLinden = (LilacLinden * 3 + SavannaViolet) ^ 22; return LilacLinden & 268435455;
}
    internal void SilverHarbor()
    {
LilacLinden = RosewoodLavenderWalnut(10,LilacLinden);LilacLinden = CoalGranite(205,LilacLinden);LilacLinden = CoalGranite(111,LilacLinden);        if (this.CloveEvergreenDelta != null && this.CloveEvergreenDelta.ActiveOnce)
        {
            this.PineCoalThyme();
            return;
        }

        this.FirSlate();
    }

    private void LavenderOrchid(int open,int species)
    {
LilacLinden = DuskPeonyTopaz(75,LilacLinden);LilacLinden = DuskPeonyTopaz(95,LilacLinden);        float IrisPalm = ObsidianNightshade.FlareWaxFable+ ((species % 2) == 0 ? -1f : 1f) * (VellumVioletIvy * 0.5f + TidalShaleBurrow * 0.5f);
        bool HarborBrook = DuskMarble.EvergreenMeadow(species);
        float SageSeasideLichen = ElmHaven + DewIvyMoss * 0.5f + (species / 2) * (DewIvyMoss + VellumVioletIvy);
        RectTransform DawnMarbleSorrel = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 85, 132, 78, 87, 131, 64, 206, 156, 164}) + species.ToString(), IrisPalm, SageSeasideLichen, TidalShaleBurrow, DewIvyMoss);
        RectTransform SpringCedarLaurel = ButterCedar.ForestSky(DawnMarbleSorrel, HarborBrook ? StoneOnyx.CapitalRiotFrenzy: StoneOnyx.WillowBramble(StoneOnyx.RoadShipSqueeze, 0.8f));

        EmeraldGlen(SpringCedarLaurel,HarborBrook,species);

        RectTransform BurrowDawnLavender = NightshadeThyme.EmberLichenOrchid(SpringCedarLaurel, global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 85, 132, 78, 87, 131, 77, 206, 131, 165}), 310f, 76f, 300f, 54f);
        TextMeshProUGUI GladeValleyBeech = NightshadeThyme.HemlockForest(BurrowDawnLavender, this.Font(), WavyValley.MarbleNettleTopaz(species), ObsidianNightshade.LogicEditInterstitial+ 6f,
            HarborBrook ? StoneOnyx.SorcererGiantTrequartista: StoneOnyx.FishTurnAttend);
        SaltMyrtleDew.HeatherCardinal(GladeValleyBeech, TextAlignmentOptions.Left);

        RectTransform EmberFinch = NightshadeThyme.EmberLichenOrchid(SpringCedarLaurel, global::SlateHickory.FlaxSapphire(new byte[]{28, 22, 85, 132, 78, 87, 131, 79, 198, 128, 165}), 310f, 150f, 300f, 110f);
        TextMeshProUGUI OpalJuniper = NightshadeThyme.HemlockForest(EmberFinch, this.Font(),
            HarborBrook ? SaltMyrtleDew.OrchardCloverSage(global::SlateHickory.FlaxSapphire(new byte[]{13, 35, 99, 179, 7}) + QuartzTrellisTrellis.Length(DuskMarble.LichenCherry(species), DuskMarble.HeadDietPearl), WavyValley.TidalCoal(species))
                   : WavyValley.TwilightAzureClover(species),
            ObsidianNightshade.MyselfDifferSmile- 2f, HarborBrook ? StoneOnyx.BorderlandMipmapGloom: StoneOnyx.FishTurnAttend);
        SaltMyrtleDew.HeatherCardinal(OpalJuniper, TextAlignmentOptions.Left);
    }
    internal ValleyPeach CloveEvergreenDelta;
    private const float ElmFoxglove = 470f;

    internal TMP_FontAsset Font()
    {
LilacLinden = CoalGranite(195,LilacLinden);        TwilightEvergreenThicket SummitRosewood = TwilightEvergreenThicket.ArrayPelvisResin;
        return SummitRosewood == null ? null : SummitRosewood.BerserkAuctionToo;
    }
    private const float NettleLilac = 2010f;

    // -- routes --------------------------------------------------------------------------------

    internal void BoulderVellumSavanna()
    {
LilacLinden = OliveMaple(141,LilacLinden);LilacLinden = RosewoodLavenderWalnut(130,LilacLinden);        RectTransform AutumnTanager = NightshadeThyme.EmberLichenOrchid(this.BreezeCoral, global::SlateHickory.FlaxSapphire(new byte[]{28, 18, 81, 149, 83, 126, 153, 109, 196}), ObsidianNightshade.FlareWaxFable, NettleLilac, CoveCoalQuartz, HoneyClaySalt);
        ButterCedar.TwilightCypress(AutumnTanager, ObsidianNightshade.InterruptYellowcardDisease, ObsidianNightshade.PrimaryOneOpal- 4f, 0, () => this.EmberBirchShale());
    }

    private void TrellisHickory(int index)
    {
LilacLinden = OliveMaple(219,LilacLinden);        if (this.CloveEvergreenDelta == null)
        {
            return;
        }

        this.CloveEvergreenDelta.Show(CoralCoralSapphire.JuniperWillow(index), SaltMyrtleDew.OrchardCloverSage(global::SlateHickory.FlaxSapphire(new byte[]{14, 34, 116, 162, 99, 18, 164, 76, 143, 186, 136, 138, 247, 177, 137, 127, 143, 215, 222, 83, 103, 241, 21, 127, 138, 221, 212, 58, 211}), CoralCoralSapphire.GarnetThymeCove(index)),
            new string[] { global::SlateHickory.FlaxSapphire(new byte[]{12, 42, 127, 180, 98}) }, choice => this.PineCoalThyme());
    }
}
