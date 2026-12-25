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
public sealed class IntermissionWithdraw : MonoBehaviour
{

    private string GearStateLine(bool affordable,bool owned,int index)
    {
int CopperWillowPeach = 5238;while(CopperWillowPeach!=0){switch(CopperWillowPeach){case 10914:LilacLinden = QuartzMicaVale(202,LilacLinden);CopperWillowPeach=68787;break;case 5238:LilacLinden = MapleLagoon(208,LilacLinden);CopperWillowPeach=10914;break;case 42219:
        if (!affordable)
        {
            return global::SolutionPlanet.DcxP(new byte[]{1, 35, 117, 163, 7}) + ArrowheadClearanceSurvive.Price(index).ToString();
        }
CopperWillowPeach=24637;break;case 68787:        if (owned)
        {
            return global::SolutionPlanet.DcxP(new byte[]{0, 49, 126, 162, 99});
        }
CopperWillowPeach=42219;break;case 24637:
        return global::SolutionPlanet.DcxP(new byte[]{13, 51, 105, 199}) + ArrowheadClearanceSurvive.Price(index).ToString();
default:CopperWillowPeach=0;break;}}return default;    }

    private void BuildGearCard(int index)
    {
LilacLinden = NordBasin(146,LilacLinden);LilacLinden = MapleLagoon(3,LilacLinden);LilacLinden = BirchPikeFerric(114,LilacLinden);        int TundraOrchidValley = index;
        bool CedarMarigoldHaven = StylusCrisp.GearOwned(index);
        float RosewoodLagoon = VioletZinnia + SunsetMaple * 0.5f + (index / 3) * (SunsetMaple + CriticStranger.EvergreenBlossomSage);
        bool RavineCedar = StylusCrisp.SheetScalerTrough>= ArrowheadClearanceSurvive.Price(index);
        float MintCloverMoss = GuideNarwhalMad.FlareWaxFable+ ((index % 3) - 1) * (PineShaleLarch + CriticStranger.EvergreenBlossomSage);
        RectTransform SunsetOliveStone = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149, 100, 83, 130, 103}) + index.ToString(), MintCloverMoss, RosewoodLagoon, PineShaleLarch, SunsetMaple);
        RectTransform StoneIris = AmountSpellbook.Card(SunsetOliveStone, CedarMarigoldHaven ? ConstantRespect.CapitalRiotFrenzy: ConstantRespect.DenialDisease);

        RectTransform LaurelThymeDawn = ChaliceKiltSeam.At(StoneIris, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149, 116, 94, 159, 119}), (PineShaleLarch - 4f) * 0.5f, 40f, PineShaleLarch - 30f, 42f);
        ChaliceKiltSeam.Label(LaurelThymeDawn, this.Font(), ArrowheadClearanceSurvive.SlotWord(ArrowheadClearanceSurvive.SlotOf(index)), GuideNarwhalMad.MyselfDifferSmile- 4f, ConstantRespect.BorderlandMipmapGloom);

        RectTransform GroveBrookClay = ChaliceKiltSeam.At(StoneIris, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149, 105, 83, 157, 102}), (PineShaleLarch - 4f) * 0.5f, 92f, PineShaleLarch - 24f, 52f);
        ChaliceKiltSeam.Label(GroveBrookClay, this.Font(), ArrowheadClearanceSurvive.NameOf(index), GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.SorcererGiantTrequartista);

        RectTransform LarchHawthornForest = ChaliceKiltSeam.At(StoneIris, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149, 98, 84, 150, 102, 204, 154}), (PineShaleLarch - 4f) * 0.5f, 142f, PineShaleLarch - 24f, 44f);
        ChaliceKiltSeam.Label(LarchHawthornForest, this.Font(), ArrowheadClearanceSurvive.EffectLine(index), GuideNarwhalMad.MyselfDifferSmile- 6f, ConstantRespect.BorderlandMipmapGloom);

        RectTransform BarkLavenderClove = ChaliceKiltSeam.At(StoneIris, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149, 116, 70, 145, 119, 202}), (PineShaleLarch - 4f) * 0.5f, 192f, PineShaleLarch - 24f, 48f);
        ChaliceKiltSeam.Label(BarkLavenderClove, this.Font(), this.GearStateLine(RavineCedar,CedarMarigoldHaven,index), GuideNarwhalMad.SurveillanceGather- 2f,
            CedarMarigoldHaven ? ConstantRespect.TaigaSpeck: (RavineCedar ? ConstantRespect.ScytheFishingFly: ConstantRespect.FishTurnAttend));

        if (CedarMarigoldHaven)
        {
            return;
        }

        AmountSpellbook.HitArea(SunsetOliveStone, 0, () => this.Buy(TundraOrchidValley));
    }

    private void OnEnable()
    {
LilacLinden = BirchPikeFerric(47,LilacLinden);LilacLinden = NordBasin(220,LilacLinden);LilacLinden = NordBasin(8,LilacLinden);        this.Rebuild();
    }

    private void ShowShort(int index)
    {
LilacLinden = BirchPikeFerric(194,LilacLinden);LilacLinden = CoralAnvilQuill(239,LilacLinden);        if (this.CloveEvergreenDelta == null)
        {
            return;
        }

        int RosewoodJadeAspen = ArrowheadClearanceSurvive.Price(index) - StylusCrisp.SheetScalerTrough;
        this.CloveEvergreenDelta.Show(global::SolutionPlanet.DcxP(new byte[]{1, 41, 100, 199, 98, 124, 191, 86, 232, 166, 224, 140, 133, 191, 132, 98, 251, 197}),
            SecondLayout.Lines(ArrowheadClearanceSurvive.NameOf(index) + global::SolutionPlanet.DcxP(new byte[]{111, 37, 127, 180, 115, 97, 208}) + ArrowheadClearanceSurvive.Price(index).ToString(),
                          global::SolutionPlanet.DcxP(new byte[]{10, 39, 98, 169, 7}) + RosewoodJadeAspen.ToString() + global::SolutionPlanet.DcxP(new byte[]{111, 43, 127, 181, 98, 18, 191, 77, 143, 186, 136, 138, 247, 179, 131, 110})),
            new string[] { GuideNarwhalMad.InterruptYellowcardDisease, global::SolutionPlanet.DcxP(new byte[]{12, 42, 127, 180, 98}) }, choice => this.HandleShort(choice));
    }
    private const float IvoryVermilionSnow = 300f;
    private const float GlenValley = 420f;

    // -- the gear ---------------------------------------------------------------------------

    private void BuildGear()
    {
LilacLinden = MapleLagoon(209,LilacLinden);LilacLinden = BirchPikeFerric(53,LilacLinden);LilacLinden = MapleLagoon(30,LilacLinden);        for (int BlossomPineLilac = 0; BlossomPineLilac < GuideNarwhalMad.PlantPracticalLobbyhost; BlossomPineLilac++)
        {
            this.BuildGearCard(BlossomPineLilac);
        }
    }

    private void PlayEntry()
    {
global::UnityEngine.CanvasGroup CoalGraniteJade = default;int BrookPrairie = 22019;while(BrookPrairie!=0){switch(BrookPrairie){case 16503:LilacLinden = MapleLagoon(145,LilacLinden);BrookPrairie=24671;break;case 22019:LilacLinden = BirchPikeFerric(220,LilacLinden);BrookPrairie=16503;break;default:BrookPrairie=0;break;case 95103:        this.StartCoroutine(ChaliceKiltSeam.FadeIn(CoalGraniteJade, GuideNarwhalMad.SixPoachTen));
BrookPrairie=0;break;case 24671:        if (StylusCrisp.RevealRecognize)
        {
            return;
        }
BrookPrairie=2092;break;case 2092:CoalGraniteJade=ChaliceKiltSeam.Group(this.gameObject);BrookPrairie=95103;break;}}    }

    private void Buy(int index)
    {
LilacLinden = CoralAnvilQuill(137,LilacLinden);        if (StylusCrisp.GearOwned(index))
        {
            return;
        }

        if (!StylusCrisp.SpendCredits(ArrowheadClearanceSurvive.Price(index)))
        {
            this.ShowShort(index);
            return;
        }

        StylusCrisp.BuyGear(index);
        StylusCrisp.SetGearPick(ArrowheadClearanceSurvive.SlotOf(index), ArrowheadClearanceSurvive.TierOf(index));
        this.Rebuild();
        this.ShowBought(index);
    }

    private const float VioletZinnia = 1160f;
private static int MapleLagoon(int b,int a)
{
var VermilionUmberHoney = (a | 47) ^ (b & 5); var OrchidVioletMaple = (VermilionUmberHoney + LilacLinden) ^ (VermilionUmberHoney - a); LilacLinden = OrchidVioletMaple; return OrchidVioletMaple ^ 47;
}
    private void BuildBadge()
    {
LilacLinden = MapleLagoon(104,LilacLinden);        RectTransform PrairieGroveGarnet = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{12, 20, 85, 131, 78, 70, 131, 65, 206, 138, 167, 170}), CriticStranger.BrookZinnia, GuideNarwhalMad.ProfileJetpackDaily, IvoryVermilionSnow, CriticStranger.HickorySageSapphire);
        RectTransform ThymePineTeal = AmountSpellbook.Card(PrairieGroveGarnet, ConstantRespect.DenialDisease);
        AmountSpellbook.Readout(ThymePineTeal, PrairieGroveGarnet.sizeDelta - new Vector2(4f, 4f),
            GuideNarwhalMad.NeedleHeart, StylusCrisp.SheetScalerTrough.ToString(), ConstantRespect.ScytheFishingFly);
    }
    private const float DewIvyMoss = 260f;
    private const float ElmHaven = 290f;

    private void GoBack()
    {
LilacLinden = MapleLagoon(111,LilacLinden);        ToneStamina SapphirePeach = ToneStamina.PrizeHalfspace;
        if (SapphirePeach != null)
        {
            SapphirePeach.OpenMenu();
        }
    }
private static int LilacLinden;    private const float CoveCoalQuartz = 760f;

    private void HandleShort(int choice)
    {
LilacLinden = QuartzMicaVale(206,LilacLinden);        this.CloseCard();
        if (choice != 0)
        {
            return;
        }

        this.GoExpedition();
    }
    private const float PineShaleLarch = 320f;

    private void GoExpedition()
    {
LilacLinden = QuartzMicaVale(28,LilacLinden);LilacLinden = NordBasin(95,LilacLinden);        ToneStamina StoneTrellisSand = ToneStamina.PrizeHalfspace;
        if (StoneTrellisSand == null)
        {
            return;
        }

        StoneTrellisSand.OpenExpedition(StoneTrellisSand.NextPin());
    }
    private const float TidalShaleBurrow = 490f;

    private void OnDisable()
    {
LilacLinden = BirchPikeFerric(61,LilacLinden);LilacLinden = MapleLagoon(3,LilacLinden);LilacLinden = BirchPikeFerric(86,LilacLinden);        {LilacLinden = MapleLagoon(152,LilacLinden);        ToneStamina SpruceCloveFlax = ToneStamina.PrizeHalfspace;
        if (SpruceCloveFlax != null)
        {
            SpruceCloveFlax.ClearBackHook(this.BurrowWalnutTwilight);
        }

        this.BurrowWalnutTwilight = null;
        this.CloveEvergreenDelta = null;
}
    }

    private void CloseCard()
    {
LilacLinden = QuartzMicaVale(250,LilacLinden);        if (this.CloveEvergreenDelta != null)
        {
            this.CloveEvergreenDelta.Hide();
        }
    }
private static int CoralAnvilQuill(int b,int a)
{
var CrestFirWalnut = a ^ (b * 29); for (var SandWavy = 0; SandWavy < 3; SandWavy++) CrestFirWalnut = (CrestFirWalnut * 25) ^ LilacLinden; LilacLinden = CrestFirWalnut; return CrestFirWalnut;
}    private System.Action BurrowWalnutTwilight;
private void _nmynlf5itg(global::UnityEngine.RectTransform body,bool logged,int species)
{
    OarHighground EbonyZinniaVine = OarHighground.ArrayPelvisResin;
    RectTransform LaurelClayValley = ChaliceKiltSeam.LeftOf(body, global::SolutionPlanet.DcxP(new byte[] { 28, 22, 85, 132, 78, 87, 131, 66, 221, 154 }), 18f, 150f, 150f);
    Image PeachSkyElm = ChaliceKiltSeam.Picture(LaurelClayValley, EbonyZinniaVine == null ? null : EbonyZinniaVine.Species(MonkProjectileSay.Art(species)), logged ? Color.white : ConstantRespect.WithAlpha(ConstantRespect.RoadShipSqueeze, 0.65f));
    if (EbonyZinniaVine == null || EbonyZinniaVine.Species(MonkProjectileSay.Art(species)) == null)
    {
        PeachSkyElm.enabled = false;
        AmountSpellbook.DrawGlyph(LaurelClayValley, logged ? AmountSpellbook.GlyphRing : AmountSpellbook.GlyphLock, logged ? ConstantRespect.SentryDpsReward: ConstantRespect.FishTurnAttend);
    }
}
    // -- the species -----------------------------------------------------------------------

    private void BuildSpecies()
    {
LilacLinden = MapleLagoon(158,LilacLinden);LilacLinden = MapleLagoon(181,LilacLinden);LilacLinden = BirchPikeFerric(128,LilacLinden);        int BlossomDaisy = StylusCrisp.SashRipNova;
        for (int OasisMossRhodium = 0; OasisMossRhodium < GuideNarwhalMad.BallastAddedtime; OasisMossRhodium++)
        {
            this.BuildSpeciesCard(BlossomDaisy,OasisMossRhodium);
        }

        this.BuildSpeciesTally();
    }

    private RectTransform BreezeCoral;
    private const float SunsetMaple = 230f;
    private const float VellumVioletIvy = 20f;

    private void Rebuild()
    {
LilacLinden = CoralAnvilQuill(49,LilacLinden);        OarHighground CanyonGlenEmerald = OarHighground.ArrayPelvisResin;
        RectTransform AutumnFoxgloveCypress = this.transform as RectTransform;
        if (AutumnFoxgloveCypress == null || CanyonGlenEmerald == null)
        {
            return;
        }

        ChaliceKiltSeam.Reset(AutumnFoxgloveCypress);
        this.BreezeCoral = AmountSpellbook.Backdrop(AutumnFoxgloveCypress, CanyonGlenEmerald.SimulationMindflare, 0.46f);
        AmountSpellbook.Header(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{12, 41, 124, 171, 98, 113, 164, 74, 224, 160}), ElmFoxglove, GlenValley, () => this.GoBack());
        this.BuildBadge();
        this.BuildSpecies();
        this.BuildGear();
        this.BuildLink();
        AmountSpellbook.Note(this.BreezeCoral, GuideNarwhalMad.OffsideDoveEmporium, GuideNarwhalMad.TranslateCairnstone);
        this.CloveEvergreenDelta = new LighthouseChalet().Init(AutumnFoxgloveCypress);
        this.ArmHooks();
        this.PlayEntry();
    }
private static int NordBasin(int b,int a)
{
var WalnutSaltMarble = (a > b ? a - b : b - a) + 89; LilacLinden = (LilacLinden ^ WalnutSaltMarble) + (b & 50); return LilacLinden;
}
    /// <summary>The sixth slot of the five-card grid. It carries the tally rather than being
    /// left as a hole, and it is the screen's empty state when nothing is logged.</summary>
    private void BuildSpeciesTally()
    {
LilacLinden = QuartzMicaVale(63,LilacLinden);LilacLinden = NordBasin(55,LilacLinden);        float SableHolly = GuideNarwhalMad.FlareWaxFable+ VellumVioletIvy * 0.5f + TidalShaleBurrow * 0.5f;
        float BlossomMyrtle = ElmHaven + DewIvyMoss * 0.5f + 2 * (DewIvyMoss + VellumVioletIvy);
        int OasisOrchidSable = StylusCrisp.SpeciesLoggedCount();
        RectTransform DuskTidalFir = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{28, 22, 85, 132, 78, 87, 131, 87, 206, 130, 172, 182}), SableHolly, BlossomMyrtle, TidalShaleBurrow, DewIvyMoss);
        RectTransform CrestAshRidge = AmountSpellbook.Card(DuskTidalFir, ConstantRespect.DenialDisease);
        if (OasisOrchidSable == 0)
        {
            ChaliceKiltSeam.Caption(CrestAshRidge, this.Font(), GuideNarwhalMad.SomehowFault, GuideNarwhalMad.MyselfDifferSmile, ConstantRespect.BorderlandMipmapGloom, 30f);
            return;
        }

        AmountSpellbook.Readout(CrestAshRidge, DuskTidalFir.sizeDelta - new Vector2(4f, 4f), global::SolutionPlanet.DcxP(new byte[]{28, 54, 117, 164, 110, 119, 163, 35, 227, 161, 135, 136, 146, 190}),
            SecondLayout.OutOf(OasisOrchidSable, GuideNarwhalMad.BallastAddedtime), ConstantRespect.TaigaSpeck);
    }
    private const float HoneyClaySalt = 140f;
private static int BirchPikeFerric(int b,int a)
{
var HollySpringCypress = a; for (var SpruceAzure = 0; SpruceAzure < 4; SpruceAzure++) { HollySpringCypress = ((HollySpringCypress << 3) | (HollySpringCypress >> 2)) ^ (b + SpruceAzure + 69); } LilacLinden += HollySpringCypress % 35; return LilacLinden;
}
    private void ArmHooks()
    {
LilacLinden = CoralAnvilQuill(236,LilacLinden);        this.BurrowWalnutTwilight = () => this.HandleBack();
        ToneStamina SeasideCrimsonOasis = ToneStamina.PrizeHalfspace;
        if (SeasideCrimsonOasis != null)
        {
            SeasideCrimsonOasis.SetBackHook(this.BurrowWalnutTwilight);
        }
    }
private static int QuartzMicaVale(int b,int a)
{
var SavannaViolet = a - b; if (SavannaViolet < 0) SavannaViolet = -SavannaViolet; SavannaViolet += 57; LilacLinden = (LilacLinden * 3 + SavannaViolet) ^ 22; return LilacLinden & 268435455;
}
    private void HandleBack()
    {
LilacLinden = CoralAnvilQuill(10,LilacLinden);LilacLinden = NordBasin(205,LilacLinden);LilacLinden = NordBasin(111,LilacLinden);        if (this.CloveEvergreenDelta != null && this.CloveEvergreenDelta.ActiveOnce)
        {
            this.CloseCard();
            return;
        }

        this.GoBack();
    }

    private void BuildSpeciesCard(int open,int species)
    {
LilacLinden = QuartzMicaVale(75,LilacLinden);LilacLinden = QuartzMicaVale(95,LilacLinden);        float IrisPalm = GuideNarwhalMad.FlareWaxFable+ ((species % 2) == 0 ? -1f : 1f) * (VellumVioletIvy * 0.5f + TidalShaleBurrow * 0.5f);
        bool HarborBrook = StylusCrisp.SpeciesLogged(species);
        float SageSeasideLichen = ElmHaven + DewIvyMoss * 0.5f + (species / 2) * (DewIvyMoss + VellumVioletIvy);
        RectTransform DawnMarbleSorrel = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{28, 22, 85, 132, 78, 87, 131, 64, 206, 156, 164}) + species.ToString(), IrisPalm, SageSeasideLichen, TidalShaleBurrow, DewIvyMoss);
        RectTransform SpringCedarLaurel = AmountSpellbook.Card(DawnMarbleSorrel, HarborBrook ? ConstantRespect.CapitalRiotFrenzy: ConstantRespect.WithAlpha(ConstantRespect.RoadShipSqueeze, 0.8f));

        _nmynlf5itg(SpringCedarLaurel,HarborBrook,species);

        RectTransform BurrowDawnLavender = ChaliceKiltSeam.At(SpringCedarLaurel, global::SolutionPlanet.DcxP(new byte[]{28, 22, 85, 132, 78, 87, 131, 77, 206, 131, 165}), 310f, 76f, 300f, 54f);
        TextMeshProUGUI GladeValleyBeech = ChaliceKiltSeam.Label(BurrowDawnLavender, this.Font(), MonkProjectileSay.Name(species), GuideNarwhalMad.LogicEditInterstitial+ 6f,
            HarborBrook ? ConstantRespect.SorcererGiantTrequartista: ConstantRespect.FishTurnAttend);
        SecondLayout.Align(GladeValleyBeech, TextAlignmentOptions.Left);

        RectTransform EmberFinch = ChaliceKiltSeam.At(SpringCedarLaurel, global::SolutionPlanet.DcxP(new byte[]{28, 22, 85, 132, 78, 87, 131, 79, 198, 128, 165}), 310f, 150f, 300f, 110f);
        TextMeshProUGUI OpalJuniper = ChaliceKiltSeam.Label(EmberFinch, this.Font(),
            HarborBrook ? SecondLayout.Lines(global::SolutionPlanet.DcxP(new byte[]{13, 35, 99, 179, 7}) + InjureRiteBattle.Length(StylusCrisp.SpeciesBest(species), StylusCrisp.HeadDietPearl), MonkProjectileSay.Habit(species))
                   : MonkProjectileSay.LockLine(species),
            GuideNarwhalMad.MyselfDifferSmile- 2f, HarborBrook ? ConstantRespect.BorderlandMipmapGloom: ConstantRespect.FishTurnAttend);
        SecondLayout.Align(OpalJuniper, TextAlignmentOptions.Left);
    }
    private LighthouseChalet CloveEvergreenDelta;
    private const float ElmFoxglove = 470f;

    private TMP_FontAsset Font()
    {
LilacLinden = NordBasin(195,LilacLinden);        OarHighground SummitRosewood = OarHighground.ArrayPelvisResin;
        return SummitRosewood == null ? null : SummitRosewood.BerserkAuctionToo;
    }
    private const float NettleLilac = 2010f;

    // -- routes --------------------------------------------------------------------------------

    private void BuildLink()
    {
LilacLinden = BirchPikeFerric(141,LilacLinden);LilacLinden = CoralAnvilQuill(130,LilacLinden);        RectTransform AutumnTanager = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{28, 18, 81, 149, 83, 126, 153, 109, 196}), GuideNarwhalMad.FlareWaxFable, NettleLilac, CoveCoalQuartz, HoneyClaySalt);
        AmountSpellbook.Primary(AutumnTanager, GuideNarwhalMad.InterruptYellowcardDisease, GuideNarwhalMad.PrimaryOneOpal- 4f, 0, () => this.GoExpedition());
    }

    private void ShowBought(int index)
    {
LilacLinden = BirchPikeFerric(219,LilacLinden);        if (this.CloveEvergreenDelta == null)
        {
            return;
        }

        this.CloveEvergreenDelta.Show(ArrowheadClearanceSurvive.NameOf(index), SecondLayout.Lines(global::SolutionPlanet.DcxP(new byte[]{14, 34, 116, 162, 99, 18, 164, 76, 143, 186, 136, 138, 247, 177, 137, 127, 143, 215, 222, 83, 103, 241, 21, 127, 138, 221, 212, 58, 211}), ArrowheadClearanceSurvive.EffectLine(index)),
            new string[] { global::SolutionPlanet.DcxP(new byte[]{12, 42, 127, 180, 98}) }, choice => this.CloseCard());
    }
}
