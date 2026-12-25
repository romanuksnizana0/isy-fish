using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// The hub: a bento board of cold glass tiles over the frozen lake, and the one screen every
/// other screen comes back to.
///
/// It is rebuilt from the store on every activation rather than patched in place, because
/// almost everything on it can have changed while another panel was open - credits spent on
/// gear, a pin opened by an expedition, an entry filed. A screen assembled from the record
/// each time it is shown cannot drift out of step with it.
///
/// The three summary cards at the bottom carry the empty states. A fresh install has no
/// entries, no open pins and nothing logged, and each of those says so in words rather than
/// leaving a blank area that reads as a broken screen.
///
/// Nothing on this screen animates after its entry fade. The review capture decides a screen
/// has settled when the frame stops changing, so a decorative loop here would make every
/// step of the walk burn its whole settle budget.
/// </summary>
public sealed class DialogueFootball : MonoBehaviour
{

    private RectTransform BreezeCoral;

    private void GoExpedition()
    {
JadeOpalShale = SableAnvil(68,JadeOpalShale);JadeOpalShale = ReedWren(214,JadeOpalShale);        ToneStamina HeatherMarsh = ToneStamina.PrizeHalfspace;
        if (HeatherMarsh == null)
        {
            return;
        }

        HeatherMarsh.OpenExpedition(HeatherMarsh.NextPin());
    }
private static int SlateSlate(int b,int a)
{
var IrisBoulderShore = a ^ (b * 83); for (var TanagerBasaltAspen = 0; TanagerBasaltAspen < 3; TanagerBasaltAspen++) IrisBoulderShore = (IrisBoulderShore * 7) ^ JadeOpalShale; JadeOpalShale = IrisBoulderShore; return IrisBoulderShore;
}private static int JadeBasin(int b,int a)
{
var CopperCoral = b; var DuneBark = a; DuneBark += CopperCoral & 63; CopperCoral ^= DuneBark & 54; DuneBark -= CopperCoral >> 2; JadeOpalShale = JadeOpalShale ^ DuneBark ^ CopperCoral; return JadeOpalShale;
}    private void OnEnable()
    {
JadeOpalShale = OakVale(183,JadeOpalShale);JadeOpalShale = ReedWren(60,JadeOpalShale);        this.Rebuild();
    }
private static int ReedWren(int b,int a)
{
var GladeIvyMallow = (a % (90 + 1)) + b; for (var RavineElderwood = 0; RavineElderwood < 2; RavineElderwood++) GladeIvyMallow = (GladeIvyMallow ^ JadeOpalShale) + 11; JadeOpalShale = GladeIvyMallow; return GladeIvyMallow;
}
    private void GoLedger()
    {
JadeOpalShale = SlateSlate(129,JadeOpalShale);JadeOpalShale = NimbusSable(206,JadeOpalShale);JadeOpalShale = ReedWren(11,JadeOpalShale);        ToneStamina MidnightCobaltMallow = ToneStamina.PrizeHalfspace;
        if (MidnightCobaltMallow != null)
        {
            MidnightCobaltMallow.OpenLedger();
        }
    }

    private void GoSettings()
    {
JadeOpalShale = SableAnvil(189,JadeOpalShale);JadeOpalShale = SableAnvil(86,JadeOpalShale);        ToneStamina FernFrost = ToneStamina.PrizeHalfspace;
        if (FernFrost != null)
        {
            FernFrost.OpenSettings();
        }
    }

    private void PlayEntry()
    {
JadeOpalShale = OakVale(150,JadeOpalShale);JadeOpalShale = JadeBasin(82,JadeOpalShale);        if (StylusCrisp.RevealRecognize)
        {
            return;
        }

        CanvasGroup MintOakOpal = ChaliceKiltSeam.Group(this.gameObject);
        this.StartCoroutine(ChaliceKiltSeam.SlideIn(this.BreezeCoral, MintOakOpal, GuideNarwhalMad.TrollThankTurkey, GuideNarwhalMad.SixPoachTen));
    }
private void _hx836j9qcd()
{
int HemlockCypressBlossom = 84177;while(HemlockCypressBlossom!=0){switch(HemlockCypressBlossom){default:HemlockCypressBlossom=0;break;case 90106:    JadeOpalShale = ReedWren(9,JadeOpalShale);
HemlockCypressBlossom=0;break;case 84177:    JadeOpalShale = SlateSlate(223,JadeOpalShale);
HemlockCypressBlossom=98667;break;case 98667:    JadeOpalShale = ReedWren(109,JadeOpalShale);
HemlockCypressBlossom=90106;break;}}}
    /// <summary>The attempt the preview is drawn with: the one the expedition would really
    /// open on, so the chips on the hub are the chips the player meets.</summary>
    private int PreviewAttempt()
    {
JadeOpalShale = ReedWren(224,JadeOpalShale);        ToneStamina BirchJasmine = ToneStamina.PrizeHalfspace;
        return BirchJasmine == null ? 1 : BirchJasmine.MentionMagmaChalk+ 1;
    }

    private void OnDisable()
    {
JadeOpalShale = ReedWren(171,JadeOpalShale);        {JadeOpalShale = JadeBasin(233,JadeOpalShale);JadeOpalShale = ReedWren(76,JadeOpalShale);        this.CloveAutumn = null;
}
    }

    private void GoDaily()
    {
JadeOpalShale = SableAnvil(238,JadeOpalShale);JadeOpalShale = OakVale(86,JadeOpalShale);JadeOpalShale = OakVale(10,JadeOpalShale);        ToneStamina TwilightSilver = ToneStamina.PrizeHalfspace;
        if (TwilightSilver != null)
        {
            TwilightSilver.OpenDaily();
        }
    }

    private void GoCollection()
    {
JadeOpalShale = OakVale(181,JadeOpalShale);JadeOpalShale = OakVale(3,JadeOpalShale);        ToneStamina FinchTopazRapid = ToneStamina.PrizeHalfspace;
        if (FinchTopazRapid != null)
        {
            FinchTopazRapid.OpenCollection();
        }
    }

    // -- routes ------------------------------------------------------------------------------

    private TMP_FontAsset Font()
    {
JadeOpalShale = ReedWren(89,JadeOpalShale);JadeOpalShale = SlateSlate(42,JadeOpalShale);JadeOpalShale = OakVale(31,JadeOpalShale);        OarHighground PeonyRavine = OarHighground.ArrayPelvisResin;
        return PeonyRavine == null ? null : PeonyRavine.BerserkAuctionToo;
    }

    // -- the confirmation banner --------------------------------------------------------------

    /// <summary>A one-shot banner the ledger leaves behind when an entry is filed. It is the
    /// LAST child of the frame, so it is drawn over the tiles it briefly covers, and it is
    /// gone again before the screen is next read.</summary>
    private void BuildBanner()
    {
int CardinalSummit = 33798;string BeechRavine = default;global::ToneStamina TundraObsidianJade = default;global::UnityEngine.RectTransform NettleBrambleOyster = default;while(CardinalSummit!=0){switch(CardinalSummit){case 39363:NettleBrambleOyster=AmountSpellbook.Card(this.CloveAutumn, ConstantRespect.WithAlpha(ConstantRespect.HumerusRetire, 0.9f));CardinalSummit=11930;break;case 42732:        if (BeechRavine == null || BeechRavine.Length == 0)
        {
            return;
        }
CardinalSummit=59852;break;case 32085:        this.CloveAutumn.SetAsLastSibling();
CardinalSummit=0;break;case 47815:        if (TundraObsidianJade == null)
        {
            return;
        }
CardinalSummit=75050;break;case 71032:JadeOpalShale = OakVale(105,JadeOpalShale);CardinalSummit=34537;break;case 59852:
        this.CloveAutumn = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{13, 7, 94, 137, 66, 64}), GuideNarwhalMad.FlareWaxFable, MarshGladeOrchid, GuideNarwhalMad.EnrageBehind, LindenBreeze);
CardinalSummit=39363;break;case 33798:JadeOpalShale = SableAnvil(130,JadeOpalShale);CardinalSummit=71032;break;default:CardinalSummit=0;break;case 75050:BeechRavine=TundraObsidianJade.TakeBanner();CardinalSummit=42732;break;case 76456:        this.BrigActionbar= GuideNarwhalMad.ReactProfessional;
CardinalSummit=32085;break;case 34537:TundraObsidianJade=ToneStamina.PrizeHalfspace;CardinalSummit=47815;break;case 11930:        ChaliceKiltSeam.Caption(NettleBrambleOyster, this.Font(), BeechRavine, GuideNarwhalMad.LogicEditInterstitial+ 4f, ConstantRespect.SorcererGiantTrequartista, 28f);
CardinalSummit=76456;break;}}    }
    private const float MarshGladeOrchid = 300f;

    private void GoHowTo()
    {
int ObsidianMaple = 99438;global::ToneStamina SableQuartzDaisy = default;while(ObsidianMaple!=0){switch(ObsidianMaple){case 70577:SableQuartzDaisy=ToneStamina.PrizeHalfspace;ObsidianMaple=15834;break;default:ObsidianMaple=0;break;case 15834:        if (SableQuartzDaisy != null)
        {
            SableQuartzDaisy.OpenHowTo();
        }
ObsidianMaple=0;break;case 99438:JadeOpalShale = SableAnvil(25,JadeOpalShale);ObsidianMaple=70577;break;}}    }
    private float BrigActionbar    {
        get { JadeOpalShale = ReedWren(71,JadeOpalShale);JadeOpalShale = NimbusSable(109,JadeOpalShale);return CriticStranger.DaisyTrellis.ContainsKey(global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 170, 66, 92, 133, 85, 198, 139, 183, 225, 181, 155, 174, 69, 202, 228, 211, 123, 40, 193, 59})) ? CriticStranger.DaisyTrellis[global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 170, 66, 92, 133, 85, 198, 139, 183, 225, 181, 155, 174, 69, 202, 228, 211, 123, 40, 193, 59})] : 0f; }
        set { JadeOpalShale = NimbusSable(207,JadeOpalShale);JadeOpalShale = NimbusSable(232,JadeOpalShale);JadeOpalShale = JadeBasin(188,JadeOpalShale);CriticStranger.DaisyTrellis[global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 170, 66, 92, 133, 85, 198, 139, 183, 225, 181, 155, 174, 69, 202, 228, 211, 123, 40, 193, 59})] = value; }
    }
    private const float DuskSable = 26f;

    // -- the six routes -------------------------------------------------------------------

    private void BuildRoutes()
    {
JadeOpalShale = ReedWren(105,JadeOpalShale);        this.BuildPrimaryTile();
        this.BuildRouteTile(global::SolutionPlanet.DcxP(new byte[]{31, 52, 127, 160, 117, 119, 163, 80}),GuideNarwhalMad.ToneClipshare,() => this.GoProgress(),global::SolutionPlanet.DcxP(new byte[]{31, 20, 95, 128, 85, 87, 131, 112, 251, 135, 172, 170}),            GuideNarwhalMad.ShroudLedgeElder,GuideNarwhalMad.GeneVelvetNotch,GuideNarwhalMad.BridgeSole,            SecondLayout.OutOf(StylusCrisp.SashRipNova, GuideNarwhalMad.VehicleJoust) + global::SolutionPlanet.DcxP(new byte[]{111, 54, 121, 169, 116}));
        this.BuildRouteTile(global::SolutionPlanet.DcxP(new byte[]{12, 41, 124, 171, 98, 113, 164, 74, 224, 160}),GuideNarwhalMad.TieEnoughCache,() => this.GoCollection(),global::SolutionPlanet.DcxP(new byte[]{12, 9, 92, 139, 66, 81, 132, 106, 192, 128, 148, 166, 187, 159}),            GuideNarwhalMad.ShroudLedgeElder,GuideNarwhalMad.GeneVelvetNotch,GuideNarwhalMad.BridgeSole,            SecondLayout.OutOf(StylusCrisp.SpeciesLoggedCount(), GuideNarwhalMad.BallastAddedtime) + global::SolutionPlanet.DcxP(new byte[]{111, 53, 96, 162, 100, 123, 181, 80}));
        this.BuildRouteTile(global::SolutionPlanet.DcxP(new byte[]{3, 35, 116, 160, 98, 96}),GuideNarwhalMad.PrimeAffixSad,() => this.GoLedger(),global::SolutionPlanet.DcxP(new byte[]{3, 3, 84, 128, 66, 64, 164, 106, 195, 139}),            GuideNarwhalMad.EnrageBehind,GuideNarwhalMad.GeneVelvetNotch,GuideNarwhalMad.FlareWaxFable,            global::SolutionPlanet.DcxP(new byte[]{29, 35, 115, 168, 117, 118, 208, 74, 236, 171, 236, 239, 128, 191, 129, 127, 231, 211, 194, 59, 103, 229, 21, 114, 157, 190, 193, 49, 211, 74, 67, 154, 27, 37, 120}));
        this.BuildRouteTile(global::SolutionPlanet.DcxP(new byte[]{11, 39, 121, 171, 126, 18, 189, 76, 235, 171}),GuideNarwhalMad.ConcernDefense,() => this.GoDaily(),global::SolutionPlanet.DcxP(new byte[]{11, 7, 89, 139, 94, 102, 153, 111, 202}),            GuideNarwhalMad.GrowthAlloyFen,GuideNarwhalMad.GeneVelvetNotch,CriticStranger._lkm_HubTrioX(0),            this.DailyLine());
        this.BuildRouteTile(global::SolutionPlanet.DcxP(new byte[]{28, 35, 100, 179, 110, 124, 183, 80}),GuideNarwhalMad.ConcernDefense,() => this.GoSettings(),global::SolutionPlanet.DcxP(new byte[]{28, 3, 68, 147, 78, 92, 151, 112, 251, 135, 172, 170}),            GuideNarwhalMad.GrowthAlloyFen,GuideNarwhalMad.GeneVelvetNotch,CriticStranger._lkm_HubTrioX(1),            InjureRiteBattle.UnitWord(StylusCrisp.HeadDietPearl));
        this.BuildRouteTile(global::SolutionPlanet.DcxP(new byte[]{7, 41, 103, 199, 115, 125, 208, 83, 227, 175, 153}),GuideNarwhalMad.ConcernDefense,() => this.GoHowTo(),global::SolutionPlanet.DcxP(new byte[]{7, 9, 71, 179, 72, 102, 153, 111, 202}),            GuideNarwhalMad.GrowthAlloyFen,GuideNarwhalMad.GeneVelvetNotch,CriticStranger._lkm_HubTrioX(2),            global::SolutionPlanet.DcxP(new byte[]{27, 46, 117, 199, 116, 123, 168, 35, 252, 186, 133, 159, 132}));
    }

    private int NextPin()
    {
int PeridotCairnSavanna = 22403;global::ToneStamina VermilionLotusBramble = default;while(PeridotCairnSavanna!=0){switch(PeridotCairnSavanna){case 38079:        return VermilionLotusBramble == null ? ModernSoccerWithout.NextPin(StylusCrisp.SashRipNova- 1) : VermilionLotusBramble.NextPin();
default:PeridotCairnSavanna=0;break;case 22403:JadeOpalShale = ReedWren(60,JadeOpalShale);PeridotCairnSavanna=71656;break;case 71656:VermilionLotusBramble=ToneStamina.PrizeHalfspace;PeridotCairnSavanna=38079;break;}}return default;    }
private static int SableAnvil(int b,int a)
{
var TwilightOysterHarbor = b + 30; var AshCobalt = a - 46; var IvyFinchOlive = (TwilightOysterHarbor ^ AshCobalt) + (TwilightOysterHarbor & AshCobalt); JadeOpalShale = (JadeOpalShale ^ IvyFinchOlive) + (IvyFinchOlive & 255); return JadeOpalShale;
}
    private void Update()
    {
int CrestBrookThicket = 72556;while(CrestBrookThicket!=0){switch(CrestBrookThicket){case 72556:JadeOpalShale = ReedWren(197,JadeOpalShale);CrestBrookThicket=66478;break;case 66478:        this.TickBanner();
CrestBrookThicket=0;break;default:CrestBrookThicket=0;break;}}    }

    // -- header -------------------------------------------------------------------------

    private void BuildHeader()
    {
JadeOpalShale = SableAnvil(226,JadeOpalShale);        RectTransform ButterSableCherry = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{2, 7, 66, 140}), GuideNarwhalMad.AdventOutputSignal, GuideNarwhalMad.ProfileJetpackDaily,
            GuideNarwhalMad.SeerApricot, GuideNarwhalMad.SeerApricot);
        OarHighground DuneHawthornSeaside = OarHighground.ArrayPelvisResin;
        Image PeonyZinnia = ChaliceKiltSeam.Picture(ButterSableCherry, DuneHawthornSeaside == null ? null : DuneHawthornSeaside.StonePrimary, Color.white);
        if (DuneHawthornSeaside == null || DuneHawthornSeaside.StonePrimary== null)
        {
int MeadowDewButter = 66362;while(MeadowDewButter!=0){switch(MeadowDewButter){default:MeadowDewButter=0;break;case 66362:            PeonyZinnia.enabled = false;
MeadowDewButter=81133;break;case 81133:            AmountSpellbook.DrawRing(ButterSableCherry, GuideNarwhalMad.SeerApricot* 0.8f, ConstantRespect.SentryDpsReward);
MeadowDewButter=0;break;}}        }

        RectTransform SpringUmberCypress = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{12, 20, 85, 131, 78, 70, 131, 65, 206, 138, 167, 170}), GuideNarwhalMad.FungusVial, GuideNarwhalMad.ProfileJetpackDaily,
            GuideNarwhalMad.SakeTradeDismiss, GuideNarwhalMad.LigamentRhinoAngel);
        RectTransform DeltaOpalBell = AmountSpellbook.Card(SpringUmberCypress, ConstantRespect.DenialDisease);
        AmountSpellbook.Readout(DeltaOpalBell, SpringUmberCypress.sizeDelta - new Vector2(4f, 4f),
            GuideNarwhalMad.NeedleHeart, StylusCrisp.SheetScalerTrough.ToString(), ConstantRespect.ScytheFishingFly);
    }

    private string DailyLine()
    {
int HemlockBasalt = 75722;while(HemlockBasalt!=0){switch(HemlockBasalt){case 582:JadeOpalShale = OakVale(67,JadeOpalShale);HemlockBasalt=36793;break;case 92869:JadeOpalShale = SableAnvil(7,JadeOpalShale);HemlockBasalt=582;break;case 87003:
        return global::SolutionPlanet.DcxP(new byte[]{28, 50, 98, 162, 102, 121, 208}) + StylusCrisp.TalentMarshRestaurant.ToString();
case 36793:        if (StylusCrisp.DrillDoneToday())
        {
            return global::SolutionPlanet.DcxP(new byte[]{9, 47, 124, 162, 99, 18, 164, 76, 235, 175, 153});
        }
HemlockBasalt=87003;break;default:HemlockBasalt=0;break;case 75722:JadeOpalShale = JadeBasin(72,JadeOpalShale);HemlockBasalt=92869;break;}}return default;    }

    private void TickBanner()
    {
int ThymeHawthorn = 17740;while(ThymeHawthorn!=0){switch(ThymeHawthorn){case 69688:
        this.BrigActionbar-= Time.unscaledDeltaTime;
ThymeHawthorn=35302;break;case 35302:        if (this.BrigActionbar> 0f)
        {
            return;
        }
ThymeHawthorn=47353;break;case 16548:JadeOpalShale = SlateSlate(239,JadeOpalShale);ThymeHawthorn=94179;break;case 17740:JadeOpalShale = SableAnvil(16,JadeOpalShale);ThymeHawthorn=16548;break;case 94179:        if (this.CloveAutumn == null)
        {
            return;
        }
ThymeHawthorn=69688;break;case 47353:
        {JadeOpalShale = ReedWren(4,JadeOpalShale);JadeOpalShale = JadeBasin(206,JadeOpalShale);        GameObject EvergreenNightshadeFir = this.CloveAutumn.gameObject;
        this.CloveAutumn = null;
        EvergreenNightshadeFir.SetActive(false);
        Object.Destroy(EvergreenNightshadeFir);
}
ThymeHawthorn=0;break;default:ThymeHawthorn=0;break;}}    }

    private void BuildEntryCard()
    {
JadeOpalShale = JadeBasin(195,JadeOpalShale);        RectTransform LindenVineBell = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{10, 8, 68, 149, 94, 113, 145, 113, 203}), GuideNarwhalMad.FlareWaxFable, GuideNarwhalMad.FederalCrownfireSweet,
            GuideNarwhalMad.EnrageBehind, GuideNarwhalMad.BalanceMaltRock);
        float BeechTanager = GuideNarwhalMad.EnrageBehind* 0.5f - 2f;
        RectTransform SpruceTrellisSorrel = AmountSpellbook.Card(LindenVineBell, ConstantRespect.CapitalRiotFrenzy);

        RectTransform VineFir = ChaliceKiltSeam.At(SpruceTrellisSorrel, global::SolutionPlanet.DcxP(new byte[]{10, 8, 68, 149, 94, 122, 149, 98, 203, 135, 174, 168}), BeechTanager, 48f, GuideNarwhalMad.EnrageBehind- 60f, 48f);
        ChaliceKiltSeam.Label(VineFir, this.Font(), global::SolutionPlanet.DcxP(new byte[]{3, 39, 99, 179, 7, 119, 190, 87, 253, 183}), GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);

        ShelfSinglefire CoralGroveVine = StylusCrisp.Entry(0);
        if (CoralGroveVine == null)
        {
            RectTransform OasisCherryTrellis = ChaliceKiltSeam.At(SpruceTrellisSorrel, global::SolutionPlanet.DcxP(new byte[]{10, 8, 68, 149, 94, 119, 157, 115, 219, 151}), BeechTanager, 190f, GuideNarwhalMad.EnrageBehind- 80f, 120f);
            ChaliceKiltSeam.Label(OasisCherryTrellis, this.Font(), GuideNarwhalMad.MenaceBorderlandArmor, GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.BorderlandMipmapGloom);
            return;
        }

        RectTransform JuniperJuniperValley = ChaliceKiltSeam.At(SpruceTrellisSorrel, global::SolutionPlanet.DcxP(new byte[]{10, 8, 68, 149, 94, 101, 152, 102, 221, 139}), BeechTanager, 118f, GuideNarwhalMad.EnrageBehind- 60f, 60f);
        ChaliceKiltSeam.Label(JuniperJuniperValley, this.Font(), SecondLayout.DayStamp(CoralGroveVine.FlintFloorSpoke) + global::SolutionPlanet.DcxP(new byte[]{111, 70, 16}) + GuideNarwhalMad.Pin(CoralGroveVine.CheapIssueWhirl) +
            global::SolutionPlanet.DcxP(new byte[]{111, 70, 16}) + GuideNarwhalMad.Weather(CoralGroveVine.HereMonkCheese), GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.SorcererGiantTrequartista);

        RectTransform RapidGlade = ChaliceKiltSeam.At(SpruceTrellisSorrel, global::SolutionPlanet.DcxP(new byte[]{10, 8, 68, 149, 94, 117, 149, 98, 221}), BeechTanager, 184f, GuideNarwhalMad.EnrageBehind- 60f, 54f);
        ChaliceKiltSeam.Label(RapidGlade, this.Font(), CoralGroveVine.GearLine(), GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);

        RectTransform CedarLavenderOrchid = ChaliceKiltSeam.At(SpruceTrellisSorrel, global::SolutionPlanet.DcxP(new byte[]{10, 8, 68, 149, 94, 113, 145, 119, 204, 134}), BeechTanager, 250f, GuideNarwhalMad.EnrageBehind- 60f, 58f);
        ChaliceKiltSeam.Label(CedarLavenderOrchid, this.Font(), CoralGroveVine.CatchLine(StylusCrisp.HeadDietPearl), GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.ScytheFishingFly);
    }
    private RectTransform CloveAutumn;
private static int OakVale(int b,int a)
{
var FinchCobalt = (a ^ 35) + 1; var ZinniaLavender = (b ^ 46) | 1; JadeOpalShale = JadeOpalShale ^ (FinchCobalt * ZinniaLavender % 100003); return JadeOpalShale + FinchCobalt;
}
    /// <summary>
    /// The primary call to action, built out rather than taken from the key factory: it
    /// carries a drilled ring above its caption and the name of the pin it opens below, and
    /// a key whose caption is centred in the whole tile could hold none of that.
    /// </summary>
    private void BuildPrimaryTile()
    {
JadeOpalShale = OakVale(64,JadeOpalShale);JadeOpalShale = NimbusSable(156,JadeOpalShale);JadeOpalShale = NimbusSable(229,JadeOpalShale);        RectTransform LindenSnow = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{28, 18, 81, 149, 83, 102, 153, 111, 202}), GuideNarwhalMad.FootAwardMule, GuideNarwhalMad.EnhanceMoneyEdge,
            GuideNarwhalMad.MireVoidwalkerRelease, GuideNarwhalMad.NeedGeneSuccess);
        OarHighground MarigoldNightshade = OarHighground.ArrayPelvisResin;
        AmountSpellbook.Shadow(LindenSnow);
        ChaliceKiltSeam.Plate(LindenSnow, ChaliceKiltSeam.EnginePlate(), ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.45f), DuskSable);
        RectTransform NettleMagnoliaMarigold = ChaliceKiltSeam.Stretch(LindenSnow, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), 3f, 3f, 3f, 3f);
        ChaliceKiltSeam.Plate(NettleMagnoliaMarigold, ChaliceKiltSeam.EnginePlate(), ConstantRespect.SentryDpsReward, DuskSable - 2f);
        RectTransform ElmMarshNightshade = ChaliceKiltSeam.Stretch(NettleMagnoliaMarigold, global::SolutionPlanet.DcxP(new byte[]{9, 20, 95, 148, 83}), 0f, 0f, 0f, 0f);
        Image SpireLagoon = ChaliceKiltSeam.Backdrop(ElmMarshNightshade, MarigoldNightshade == null ? null : MarigoldNightshade.LatchChariot, ConstantRespect.WithAlpha(Color.white, 0.14f));
        SpireLagoon.enabled = MarigoldNightshade != null && MarigoldNightshade.LatchChariot!= null;
        ChaliceKiltSeam.TopWash(NettleMagnoliaMarigold, ConstantRespect.AegisFeel, GuideNarwhalMad.NeedGeneSuccess* 0.4f, 0.45f);

        RectTransform TwilightCopperMint = ChaliceKiltSeam.At(NettleMagnoliaMarigold, global::SolutionPlanet.DcxP(new byte[]{28, 18, 81, 149, 83, 96, 153, 109, 200}), GuideNarwhalMad.MireVoidwalkerRelease* 0.5f - 3f, 108f, 120f, 120f);
        AmountSpellbook.DrawRing(TwilightCopperMint, 112f, ConstantRespect.SorcererGiantTrequartista);

        RectTransform HawthornKestrelLaurel = ChaliceKiltSeam.At(NettleMagnoliaMarigold, global::SolutionPlanet.DcxP(new byte[]{28, 18, 81, 149, 83, 126, 145, 97, 202, 130}), GuideNarwhalMad.MireVoidwalkerRelease* 0.5f - 3f, 236f, GuideNarwhalMad.MireVoidwalkerRelease- 60f, 104f);
        ChaliceKiltSeam.Label(HawthornKestrelLaurel, this.Font(), SecondLayout.Lines(global::SolutionPlanet.DcxP(new byte[]{28, 50, 113, 181, 115}), global::SolutionPlanet.DcxP(new byte[]{10, 62, 96, 162, 99, 123, 164, 74, 224, 160})), GuideNarwhalMad.PrimaryOneOpal, ConstantRespect.SorcererGiantTrequartista);

        RectTransform SpringAsh = ChaliceKiltSeam.At(NettleMagnoliaMarigold, global::SolutionPlanet.DcxP(new byte[]{28, 18, 81, 149, 83, 97, 133, 97}), GuideNarwhalMad.MireVoidwalkerRelease* 0.5f - 3f, 330f, GuideNarwhalMad.MireVoidwalkerRelease- 60f, 52f);
        ChaliceKiltSeam.Label(SpringAsh, this.Font(), GuideNarwhalMad.Pin(this.NextPin()), GuideNarwhalMad.SurveillanceGather, ConstantRespect.SorcererGiantTrequartista);

        AmountSpellbook.HitArea(LindenSnow, 0, () => this.GoExpedition());
    }

    private void BuildRouteTile(                                string title,float centreY,System.Action handler,string name,float width,float height,float centreX,string value)
    {
_hx836j9qcd();        RectTransform CopperHeatherSky = ChaliceKiltSeam.At(this.BreezeCoral, name, centreX, centreY, width, height);
        RectTransform OpalCopper = AmountSpellbook.Card(CopperHeatherSky, ConstantRespect.CapitalRiotFrenzy);
        ChaliceKiltSeam.Cracks(OpalCopper, width * 0.3f, ConstantRespect.WithAlpha(ConstantRespect.ScytheFishingFly, 0.12f));

        RectTransform SeasideTanagerPeony = ChaliceKiltSeam.At(OpalCopper, global::SolutionPlanet.DcxP(new byte[]{29, 9, 69, 147, 66, 102, 153, 119, 195, 139}), width * 0.5f - 2f, 56f, width - 44f, 54f);
        ChaliceKiltSeam.Label(SeasideTanagerPeony, this.Font(), title, GuideNarwhalMad.LogicEditInterstitial+ 6f, ConstantRespect.SorcererGiantTrequartista);

        RectTransform SageClay = ChaliceKiltSeam.At(OpalCopper, global::SolutionPlanet.DcxP(new byte[]{29, 9, 69, 147, 66, 100, 145, 111, 218, 139}), width * 0.5f - 2f, 124f, width - 44f, 50f);
        ChaliceKiltSeam.Label(SageClay, this.Font(), value, GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);

        AmountSpellbook.HitArea(CopperHeatherSky, 0, handler);
    }

    // -- the three summary cards ------------------------------------------------------------

    /// <summary>The ice watch: the last thickness filed, the band it falls in under the
    /// standard in force, and which standard that is. A fresh install says so instead of
    /// showing a zero.</summary>
    private void BuildWatchCard()
    {
global::ShelfSinglefire TanagerMagnoliaThyme = default;int GraniteAsh = default;global::UnityEngine.RectTransform BurrowNightshadeMarsh = default;global::UnityEngine.RectTransform ForestJadeHolly = default;int BreezePeridot = 94133;global::UnityEngine.RectTransform MeadowSand = default;global::UnityEngine.RectTransform SaltWillowVellum = default;int SummitDuskSeaside = default;int ShaleBark = default;global::UnityEngine.RectTransform SpireWillow = default;float SlateSand = default;global::UnityEngine.RectTransform CrimsonLilac = default;while(BreezePeridot!=0){switch(BreezePeridot){case 66318:        ChaliceKiltSeam.Caption(BurrowNightshadeMarsh, this.Font(), InjureRiteBattle.BandWord(GraniteAsh), GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.BandText(GraniteAsh), 18f);
BreezePeridot=45042;break;case 95735:CrimsonLilac=AmountSpellbook.Card(ForestJadeHolly, ConstantRespect.CapitalRiotFrenzy);BreezePeridot=47680;break;case 71086:ShaleBark=StylusCrisp.HeadDietPearl;BreezePeridot=13422;break;case 50491:ForestJadeHolly=ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{24, 7, 68, 132, 79, 113, 145, 113, 203}), GuideNarwhalMad.FlareWaxFable, GuideNarwhalMad.SootExistGlen,
            GuideNarwhalMad.EnrageBehind, GuideNarwhalMad.GrapeAutomatonSheep);BreezePeridot=95735;break;case 57748:        ChaliceKiltSeam.Label(SaltWillowVellum, this.Font(), global::SolutionPlanet.DcxP(new byte[]{6, 37, 117, 199, 112, 115, 164, 64, 231}), GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
BreezePeridot=98406;break;case 97724:BurrowNightshadeMarsh=ChaliceKiltSeam.At(CrimsonLilac, global::SolutionPlanet.DcxP(new byte[]{24, 7, 68, 132, 79, 112, 145, 109, 203}), 720f, 140f, 300f, 86f);BreezePeridot=34116;break;default:BreezePeridot=0;break;case 45042:MeadowSand=ChaliceKiltSeam.At(CrimsonLilac, global::SolutionPlanet.DcxP(new byte[]{24, 7, 68, 132, 79, 97, 132, 98, 193, 138, 161, 189, 179}), SlateSand, 226f, GuideNarwhalMad.EnrageBehind- 60f, 46f);BreezePeridot=26895;break;case 47680:SlateSand=GuideNarwhalMad.EnrageBehind* 0.5f - 2f;BreezePeridot=72425;break;case 79823:        if (TanagerMagnoliaThyme == null)
        {
            RectTransform UmberCharcoalSky = ChaliceKiltSeam.At(CrimsonLilac, global::SolutionPlanet.DcxP(new byte[]{24, 7, 68, 132, 79, 119, 157, 115, 219, 151}), SlateSand, 170f, GuideNarwhalMad.EnrageBehind- 80f, 110f);
            ChaliceKiltSeam.Label(UmberCharcoalSky, this.Font(), GuideNarwhalMad.MenaceBorderlandArmor, GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.BorderlandMipmapGloom);
            return;
        }
BreezePeridot=71086;break;case 72425:SaltWillowVellum=ChaliceKiltSeam.At(CrimsonLilac, global::SolutionPlanet.DcxP(new byte[]{24, 7, 68, 132, 79, 122, 149, 98, 203, 135, 174, 168}), SlateSand, 48f, GuideNarwhalMad.EnrageBehind- 60f, 48f);BreezePeridot=57748;break;case 15387:SpireWillow=ChaliceKiltSeam.At(CrimsonLilac, global::SolutionPlanet.DcxP(new byte[]{24, 7, 68, 132, 79, 100, 145, 111, 218, 139}), 250f, 150f, 420f, 110f);BreezePeridot=69858;break;case 26895:        ChaliceKiltSeam.Label(MeadowSand, this.Font(), InjureRiteBattle.StandardWord(SummitDuskSeaside) + global::SolutionPlanet.DcxP(new byte[]{111, 53, 100, 166, 105, 118, 177, 81, 235, 206, 224, 239}) + InjureRiteBattle.Legend(SummitDuskSeaside, ShaleBark),
            GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
BreezePeridot=0;break;case 34116:        ChaliceKiltSeam.Plate(BurrowNightshadeMarsh, ChaliceKiltSeam.EnginePlate(), ConstantRespect.WithAlpha(ConstantRespect.Band(GraniteAsh), 0.3f), AmountSpellbook.VerseVial);
BreezePeridot=66318;break;case 31298:GraniteAsh=InjureRiteBattle.Band(TanagerMagnoliaThyme.DonorTalentDocument, SummitDuskSeaside);BreezePeridot=15387;break;case 94043:JadeOpalShale = NimbusSable(35,JadeOpalShale);BreezePeridot=37395;break;case 98406:TanagerMagnoliaThyme=StylusCrisp.Entry(0);BreezePeridot=79823;break;case 13422:SummitDuskSeaside=StylusCrisp.RelyTightNether;BreezePeridot=31298;break;case 69858:        ChaliceKiltSeam.Label(SpireWillow, this.Font(), InjureRiteBattle.Measure(TanagerMagnoliaThyme.DonorTalentDocument, ShaleBark), GuideNarwhalMad.RushMedkit, ConstantRespect.SorcererGiantTrequartista);
BreezePeridot=97724;break;case 37395:JadeOpalShale = SlateSlate(228,JadeOpalShale);BreezePeridot=50491;break;case 94133:JadeOpalShale = JadeBasin(28,JadeOpalShale);BreezePeridot=94043;break;}}    }

    private void Rebuild()
    {
JadeOpalShale = NimbusSable(225,JadeOpalShale);JadeOpalShale = OakVale(122,JadeOpalShale);        OarHighground LotusWavyGrove = OarHighground.ArrayPelvisResin;
        RectTransform LichenSageTopaz = this.transform as RectTransform;
        if (LichenSageTopaz == null || LotusWavyGrove == null)
        {
            return;
        }

        ChaliceKiltSeam.Reset(LichenSageTopaz);
        this.BreezeCoral = AmountSpellbook.Backdrop(LichenSageTopaz, LotusWavyGrove.SimulationMindflare, 0.34f);
        this.BuildHeader();
        this.BuildRoutes();
        this.BuildWatchCard();
        this.BuildEntryCard();
        {JadeOpalShale = ReedWren(94,JadeOpalShale);JadeOpalShale = SlateSlate(239,JadeOpalShale);JadeOpalShale = SlateSlate(41,JadeOpalShale);        float AspenCypress = GuideNarwhalMad.EnrageBehind* 0.5f - 2f;
        RectTransform CrestAutumnNettle = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{31, 15, 94, 164, 70, 64, 148}), GuideNarwhalMad.FlareWaxFable, GuideNarwhalMad.CursorAvengerNumber,
            GuideNarwhalMad.EnrageBehind, GuideNarwhalMad.FairplayLogbookLink);
        RectTransform VioletCrimsonVellum = AmountSpellbook.Card(CrestAutumnNettle, ConstantRespect.CapitalRiotFrenzy);

        RectTransform ElmSandBramble = ChaliceKiltSeam.At(VioletCrimsonVellum, global::SolutionPlanet.DcxP(new byte[]{31, 15, 94, 175, 66, 83, 148, 106, 193, 137}), AspenCypress, 48f, GuideNarwhalMad.EnrageBehind- 60f, 48f);
        ChaliceKiltSeam.Label(ElmSandBramble, this.Font(), global::SolutionPlanet.DcxP(new byte[]{1, 35, 104, 179, 7, 98, 185, 77}), GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
        RectTransform MintButterObsidian = ChaliceKiltSeam.At(VioletCrimsonVellum, global::SolutionPlanet.DcxP(new byte[]{31, 15, 94, 169, 70, 95, 149}), AspenCypress, 116f, GuideNarwhalMad.EnrageBehind- 60f, 64f);

        int ElderwoodPlumPrairie = this.NextPin();
        ChaliceKiltSeam.Label(MintButterObsidian, this.Font(), GuideNarwhalMad.Pin(ElderwoodPlumPrairie) + global::SolutionPlanet.DcxP(new byte[]{111, 70, 16, 202, 7, 18, 208}) + ModernSoccerWithout.RegionLine(ElderwoodPlumPrairie), GuideNarwhalMad.LogicEditInterstitial+ 6f, ConstantRespect.SorcererGiantTrequartista);

        RectTransform CardinalDawn = ChaliceKiltSeam.At(VioletCrimsonVellum, global::SolutionPlanet.DcxP(new byte[]{31, 15, 94, 180, 83, 64, 153, 115}), AspenCypress, 200f, GuideNarwhalMad.EnrageBehind- 80f, 86f);
        SpoilWoodVellum OakMyrtleMeadow = DissonanceCredentialOught.Build(ElderwoodPlumPrairie, this.PreviewAttempt());
        for (int IrisBirch = 0; IrisBirch < OakMyrtleMeadow.MaskCompound.Length; IrisBirch++)
        {
            float GlenBramble = (GuideNarwhalMad.EnrageBehind- 110f) / GuideNarwhalMad.TreasureKnife;
            float JuniperMyrtle = (GuideNarwhalMad.EnrageBehind- 80f) * 0.5f + (IrisBirch - (GuideNarwhalMad.TreasureKnife- 1) * 0.5f) * GlenBramble;
            RectTransform BlossomElderwoodElderwood = ChaliceKiltSeam.At(CardinalDawn, global::SolutionPlanet.DcxP(new byte[]{31, 15, 94, 164, 79, 91, 128}) + IrisBirch.ToString(), JuniperMyrtle, 43f, GlenBramble - 12f, 76f);
            ChaliceKiltSeam.Plate(BlossomElderwoodElderwood, ChaliceKiltSeam.EnginePlate(), ConstantRespect.DenialDisease, AmountSpellbook.VerseVial);
            ChaliceKiltSeam.Caption(BlossomElderwoodElderwood, this.Font(), OakMyrtleMeadow.MaskCompound[IrisBirch].Caption(), GuideNarwhalMad.MyselfDifferSmile- 4f, ConstantRespect.BorderlandMipmapGloom, 8f);
        }

        RectTransform HavenCoalRosewood = ChaliceKiltSeam.At(VioletCrimsonVellum, global::SolutionPlanet.DcxP(new byte[]{31, 15, 94, 169, 72, 70, 149}), AspenCypress, 272f, GuideNarwhalMad.EnrageBehind- 60f, 48f);
        ChaliceKiltSeam.Label(HavenCoalRosewood, this.Font(), CriticStranger._lkm_AllWorked(StylusCrisp.SashRipNova) ? global::SolutionPlanet.DcxP(new byte[]{10, 48, 117, 181, 126, 18, 160, 74, 225, 206, 137, 156, 247, 181, 144, 110, 225, 182, 189, 55, 16, 237, 2, 120, 239, 223, 206, 38, 183, 37, 70, 251, 27, 46, 117, 170, 7, 115, 183, 66, 230, 160}) : GuideNarwhalMad.SmithSnare,
            GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
}
        AmountSpellbook.Note(this.BreezeCoral, GuideNarwhalMad.OffsideDoveEmporium, GuideNarwhalMad.TranslateCairnstone);
        this.BuildBanner();
        this.PlayEntry();
    }
    private const float LindenBreeze = 120f;

    private void GoProgress()
    {
JadeOpalShale = JadeBasin(156,JadeOpalShale);JadeOpalShale = JadeBasin(126,JadeOpalShale);        ToneStamina FinchSapphireOlive = ToneStamina.PrizeHalfspace;
        if (FinchSapphireOlive != null)
        {
            FinchSapphireOlive.OpenProgress();
        }
    }
private static int JadeOpalShale;private static int NimbusSable(int b,int a)
{
var SandPrairie = (a & 255) << 8 | (b & 255); JadeOpalShale = JadeOpalShale ^ SandPrairie ^ 31; return (JadeOpalShale * 19) & 16777215;
}}
