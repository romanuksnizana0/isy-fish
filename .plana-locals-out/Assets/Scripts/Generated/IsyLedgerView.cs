using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// The ledger entry: the screen this whole app exists for. Four slots - the ice, the
/// weather, the gear and the catch - and one key that files them.
///
/// Every control confirms itself where the player is looking. The dial recolours its arc and
/// grows the ice core beside it, a weather chip takes the accent while the one before it
/// lets go in the same frame, a locked gear item shakes and says what would open it, and
/// FILE ENTRY is visibly dark until the three required slots are set rather than simply
/// refusing to work.
///
/// The catch picker only offers the species whose region has been opened by an expedition,
/// which is the join between the two halves of the app: the work on the ice decides what the
/// notebook is allowed to carry. With nothing open yet it says so rather than showing an
/// empty row.
/// </summary>
public sealed class ConductSheep : MonoBehaviour
{

    private void HandleWriteFailed(int choice)
    {
HarborPeridotCrest = UmbraLimeRidge(178,HarborPeridotCrest);HarborPeridotCrest = GlenVesperSable(162,HarborPeridotCrest);HarborPeridotCrest = LagoonCliff(114,HarborPeridotCrest);        this.CloveEvergreenDelta.Hide();
        if (choice == 0)
        {
            this.FileEntry();
            return;
        }

        this.GoBack();
    }

    private void BuildLengthRow(RectTransform body)
    {
HarborPeridotCrest = LagoonCliff(54,HarborPeridotCrest);HarborPeridotCrest = LagoonCliff(147,HarborPeridotCrest);        RectTransform UmberAzure = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{3, 3, 94, 128, 83, 90, 189, 106, 193, 155, 179}), MarshVermilion, CriticStranger.MarshCobalt, NightshadeLinden, NightshadeLinden);
        AmountSpellbook.Secondary(UmberAzure, global::SolutionPlanet.DcxP(new byte[]{98}), GuideNarwhalMad.RushMedkit, 0, () => this.StepLength(-1));

        RectTransform EmeraldCairnHarbor = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{3, 3, 94, 128, 83, 90, 166, 98, 195, 155, 165}), IvorySpireLotus, CriticStranger.MarshCobalt, BellBirchThyme, 80f);
        this.WalnutSorrel = ChaliceKiltSeam.Label(EmeraldCairnHarbor, this.Font(), "", GuideNarwhalMad.ProgramWillVerse, ConstantRespect.SorcererGiantTrequartista);

        RectTransform MarbleMyrtleSorrel = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{3, 3, 94, 128, 83, 90, 160, 111, 218, 157}), WalnutCloveCrest, CriticStranger.MarshCobalt, NightshadeLinden, NightshadeLinden);
        AmountSpellbook.Secondary(MarbleMyrtleSorrel, global::SolutionPlanet.DcxP(new byte[]{100}), GuideNarwhalMad.RushMedkit, 0, () => this.StepLength(1));

        RectTransform MapleAmber = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{1, 9, 115, 134, 83, 81, 152, 72, 202, 151}), TrellisSage, CriticStranger.MarshCobalt, BurrowLinden, NightshadeLinden);
        this.OrchidBlossom = AmountSpellbook.Chip(MapleAmber, SecondLayout.Lines(global::SolutionPlanet.DcxP(new byte[]{1, 41}), global::SolutionPlanet.DcxP(new byte[]{12, 39, 100, 164, 111})), this.TentSufferRagdoll, 0, () => this.ToggleNoCatch());
    }

    private int CurrentPin()
    {
HarborPeridotCrest = KelpCedar(214,HarborPeridotCrest);        ToneStamina TanagerCloverWavy = ToneStamina.PrizeHalfspace;
        int OasisLarch = StylusCrisp.SashRipNova;
        int IrisCypressZinnia = TanagerCloverWavy == null ? OasisLarch - 1 : TanagerCloverWavy.NextPin();
        return GuideNarwhalMad.ClampInt(IrisCypressZinnia, 0, GuideNarwhalMad.VehicleJoust- 1);
    }
    private const float AutumnCoral = 132f;
private static int GlenVesperSable(int b,int a)
{
int BurrowCopperCove = default;int FinchOnyxButter = 93777;while(FinchOnyxButter!=0){switch(FinchOnyxButter){case 49880:return HarborPeridotCrest + BurrowCopperCove;
case 93777:BurrowCopperCove=a;FinchOnyxButter=10526;break;default:FinchOnyxButter=0;break;case 10526:if (((b + 27) & 2) == 0) { BurrowCopperCove ^= HarborPeridotCrest + 35; HarborPeridotCrest += BurrowCopperCove; } else { BurrowCopperCove += HarborPeridotCrest ^ 35; HarborPeridotCrest ^= BurrowCopperCove; } FinchOnyxButter=49880;break;}}return default;}
    private void SetThickness(int value)
    {
HarborPeridotCrest = PineFern(139,HarborPeridotCrest);        this.OysterPlumDusk = value;
        this.NightshadeDawn = true;
        this.Repaint();
    }
private static int HarborPeridotCrest;    private TextMeshProUGUI MarbleEmber;
    private const float PalmTidal = 510f;

    private const float CherryJasmineEmerald = 1038f;

    private void StepLength(int delta)
    {
HarborPeridotCrest = RowanTarnWillow(71,HarborPeridotCrest);        this.FeedGrimoireGame= GuideNarwhalMad.ClampInt(this.FeedGrimoireGame+ delta * GuideNarwhalMad.DikeCrit,
            GuideNarwhalMad.StrawGlen, GuideNarwhalMad.AttachmentPoorFlashbang);
        this.Repaint();
    }

    private void OnDisable()
    {
HarborPeridotCrest = GlenVesperSable(24,HarborPeridotCrest);HarborPeridotCrest = KelpCedar(190,HarborPeridotCrest);        {HarborPeridotCrest = LagoonCliff(75,HarborPeridotCrest);        ToneStamina ZinniaOliveOpal = ToneStamina.PrizeHalfspace;
        if (ZinniaOliveOpal != null)
        {
            ZinniaOliveOpal.ClearBackHook(this.BurrowWalnutTwilight);
        }

        this.BurrowWalnutTwilight = null;
        this.CloveEvergreenDelta = null;
}
    }
private static int KelpCedar(int b,int a)
{
var CopperLarch = unchecked((a * 60) ^ (b * 8)); HarborPeridotCrest = (HarborPeridotCrest + (CopperLarch >> 3)) & 1073741823; return HarborPeridotCrest;
}
    private const float SageSorrelPalm = 1000f;

    private const float CypressSlate = 1493f;

    private void ShowLocked()
    {
HarborPeridotCrest = PineFern(246,HarborPeridotCrest);HarborPeridotCrest = KelpCedar(208,HarborPeridotCrest);HarborPeridotCrest = CloverTideOnyx(117,HarborPeridotCrest);        if (this.CloveEvergreenDelta == null)
        {
            return;
        }

        this.CloveEvergreenDelta.Show(global::SolutionPlanet.DcxP(new byte[]{8, 35, 113, 181, 7, 124, 191, 87, 143, 161, 151, 129, 146, 190}), GuideNarwhalMad.FableEditQuestion,
            new string[] { global::SolutionPlanet.DcxP(new byte[]{0, 54, 117, 169, 7, 113, 191, 79, 227, 171, 131, 155, 158, 181, 142}), global::SolutionPlanet.DcxP(new byte[]{12, 42, 127, 180, 98}) }, choice => this.HandleLocked(choice));
    }
private static int PineFern(int b,int a)
{
var LilacAzure = (a ^ 55) | 1; var GlenHawthornDelta = 0; for (var HollyVellumEbony = 0; HollyVellumEbony < 3; HollyVellumEbony++) GlenHawthornDelta = (GlenHawthornDelta + LilacAzure) ^ (b + HollyVellumEbony * 40); HarborPeridotCrest ^= GlenHawthornDelta; return HarborPeridotCrest;
}private static int RowanTarnWillow(int b,int a)
{
var CoralHarbor = (a | 59) ^ (b & 30); var LotusAmberEmber = (CoralHarbor + HarborPeridotCrest) ^ (CoralHarbor - a); HarborPeridotCrest = LotusAmberEmber; return LotusAmberEmber ^ 59;
}    private FadeSakeUpgrade OrchidBlossom;
    private const float MallowTrellis = 36f;
    private const float WalnutCloveCrest = 434f;

    private bool BuildSpeciesRow(int open,RectTransform body)
    {
_qjn51v5h7f();        int CypressBlossom = 0;
        for (int WalnutBlueCrest = 0; WalnutBlueCrest < GuideNarwhalMad.BallastAddedtime; WalnutBlueCrest++)
        {
            int WillowIvy = WalnutBlueCrest;
            bool CypressEvergreenSpire = ModernSoccerWithout.RegionOpen(MonkProjectileSay.RegionOf(WalnutBlueCrest), open);
            float SorrelObsidianPine = (SageSorrelPalm - 4f) * 0.5f + (WalnutBlueCrest - 2) * AspenMeadowHolly;
            RectTransform SapphireGarnet = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{28, 22, 85, 132, 78, 87, 131}) + WalnutBlueCrest.ToString(), SorrelObsidianPine, TanagerSable, LotusMoss, HoneyRidge);
            this.ThicketValleyDawn[WalnutBlueCrest] = AmountSpellbook.Chip(SapphireGarnet, MonkProjectileSay.Name(WalnutBlueCrest), this.BirchRhodiumRidge == WalnutBlueCrest, 0,
                () => this.PickSpecies(WillowIvy));
            if (!CypressEvergreenSpire)
            {
                this.ThicketValleyDawn[WalnutBlueCrest].SetUsable(false);
                continue;
            }

            CypressBlossom = CypressBlossom + 1;
        }

        if (CypressBlossom > 0)
        {
            return true;
        }

        RectTransform HoneyBurrow = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{28, 22, 85, 132, 78, 87, 131, 77, 192, 154, 165}), (SageSorrelPalm - 4f) * 0.5f, CriticStranger.AshFern * 0.5f - 20f,
            SageSorrelPalm - 80f, 90f);
        this.WavyEbony = ChaliceKiltSeam.Label(HoneyBurrow, this.Font(), GuideNarwhalMad.HelmRiftCup, GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.BorderlandMipmapGloom);
        return false;
    }
    private const float CanyonGrove = 140f;
    private int FeedGrimoireGame    {
        get { HarborPeridotCrest = CloverTideOnyx(103,HarborPeridotCrest);HarborPeridotCrest = UmbraLimeRidge(36,HarborPeridotCrest);HarborPeridotCrest = GableQuartz(93,HarborPeridotCrest);return CriticStranger.LichenPlumAsh.ContainsKey(global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 171, 66, 86, 151, 102, 221, 184, 169, 170, 160, 212, 172, 78, 193, 241, 228, 127})) ? CriticStranger.LichenPlumAsh[global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 171, 66, 86, 151, 102, 221, 184, 169, 170, 160, 212, 172, 78, 193, 241, 228, 127})] : 0; }
        set { HarborPeridotCrest = GlenVesperSable(7,HarborPeridotCrest);HarborPeridotCrest = GlenVesperSable(191,HarborPeridotCrest);HarborPeridotCrest = CloverTideOnyx(22,HarborPeridotCrest);CriticStranger.LichenPlumAsh[global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 171, 66, 86, 151, 102, 221, 184, 169, 170, 160, 212, 172, 78, 193, 241, 228, 127})] = value; }
    }

    private void ToggleNoCatch()
    {
int MeadowVermilion = 5673;while(MeadowVermilion!=0){switch(MeadowVermilion){case 74582:        if (this.TentSufferRagdoll)
        {
            this.BirchRhodiumRidge = ShelfSinglefire.NoSpecies;
        }
MeadowVermilion=80169;break;case 80169:
        this.Rebuild();
MeadowVermilion=0;break;case 50788:        this.TentSufferRagdoll= !this.TentSufferRagdoll;
MeadowVermilion=74582;break;default:MeadowVermilion=0;break;case 5673:HarborPeridotCrest = CloverTideOnyx(202,HarborPeridotCrest);MeadowVermilion=50788;break;}}    }
    private const float LotusMoss = 186f;

    // -- filing ---------------------------------------------------------------------------------

    private void BuildFileKey()
    {
HarborPeridotCrest = LagoonCliff(36,HarborPeridotCrest);HarborPeridotCrest = PineFern(14,HarborPeridotCrest);HarborPeridotCrest = RowanTarnWillow(141,HarborPeridotCrest);        RectTransform KestrelIris = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{9, 15, 92, 130, 108, 87, 137}), GuideNarwhalMad.FlareWaxFable, SableFinchMarigold, LavenderRavine, ForestLotus);
        this.PrairieBirchFrost = AmountSpellbook.Primary(KestrelIris, global::SolutionPlanet.DcxP(new byte[]{9, 47, 124, 162, 7, 119, 190, 87, 253, 183}), GuideNarwhalMad.PrimaryOneOpal, 0, () => this.FileEntry());
    }

    private void PickWeather(int index)
    {
int ElmHoneySorrel = 56365;while(ElmHoneySorrel!=0){switch(ElmHoneySorrel){case 99304:        this.MintDeltaSorrel = true;
ElmHoneySorrel=39623;break;case 56365:HarborPeridotCrest = PineFern(169,HarborPeridotCrest);ElmHoneySorrel=23638;break;default:ElmHoneySorrel=0;break;case 29543:        this.OnyxNettle = index;
ElmHoneySorrel=99304;break;case 39623:        this.Repaint();
ElmHoneySorrel=0;break;case 23638:HarborPeridotCrest = UmbraLimeRidge(181,HarborPeridotCrest);ElmHoneySorrel=29543;break;}}    }
    private const float OysterHemlockTopaz = 268f;
    private int OysterPlumDusk;

    // -- slot one: the ice ------------------------------------------------------------------

    private void BuildIceSlot()
    {
HarborPeridotCrest = GableQuartz(113,HarborPeridotCrest);        RectTransform FernDelta = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{6, 5, 85, 164, 70, 64, 148}), GuideNarwhalMad.FlareWaxFable, SeasideTopaz, SageSorrelPalm, CherryGranite);
        RectTransform JadeMintRapid = AmountSpellbook.Card(FernDelta, ConstantRespect.CapitalRiotFrenzy);
        this.SlotHeading(global::SolutionPlanet.DcxP(new byte[]{6, 37, 117, 199, 115, 122, 185, 64, 228, 160, 133, 156, 132}),JadeMintRapid);

        this.BellShoreDusk = new VastGlimpse()
            .Init(JadeMintRapid, CharcoalHaven, OysterHemlockTopaz, QuartzCypressCrest, this.OysterPlumDusk, value => this.SetThickness(value))
            .WithCore(JadeMintRapid, OasisDaisy, AutumnFlax, IvoryCypress, JuniperFir);

        RectTransform ShoreFernCoal = ChaliceKiltSeam.At(JadeMintRapid, global::SolutionPlanet.DcxP(new byte[]{27, 14, 89, 132, 76, 127, 153, 109, 218, 157}), HickoryPeachFern, TealLaurelBoulder, CriticStranger.CypressCharcoal, CriticStranger.CypressCharcoal);
        AmountSpellbook.Secondary(ShoreFernCoal, global::SolutionPlanet.DcxP(new byte[]{98}), GuideNarwhalMad.RushMedkit, 0, () => this.StepThickness(-1));

        RectTransform BellOlive = ChaliceKiltSeam.At(JadeMintRapid, global::SolutionPlanet.DcxP(new byte[]{27, 14, 89, 132, 76, 98, 156, 118, 220}), SorrelThyme, TealLaurelBoulder, CriticStranger.CypressCharcoal, CriticStranger.CypressCharcoal);
        AmountSpellbook.Secondary(BellOlive, global::SolutionPlanet.DcxP(new byte[]{100}), GuideNarwhalMad.RushMedkit, 0, () => this.StepThickness(1));

        RectTransform ShaleButterMarigold = ChaliceKiltSeam.At(JadeMintRapid, global::SolutionPlanet.DcxP(new byte[]{13, 7, 94, 131, 100, 90, 153, 115}), RosewoodFlax, CanyonGrove, SableFlaxViolet, LilacFoxgloveHarbor);
        ChaliceKiltSeam.Plate(ShaleButterMarigold, ChaliceKiltSeam.EnginePlate(), ConstantRespect.DenialDisease, AmountSpellbook.VerseVial);
        ChaliceKiltSeam.Caption(ShaleButterMarigold, this.Font(), global::SolutionPlanet.DcxP(new byte[]{6, 37, 117, 199, 101, 115, 190, 71}), GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom, 16f);

        RectTransform TealShale = ChaliceKiltSeam.At(JadeMintRapid, global::SolutionPlanet.DcxP(new byte[]{13, 7, 94, 131, 107, 87, 151, 102, 193, 138}), CharcoalHaven, PineWalnut, 420f, 48f);
        this.MarbleEmber = ChaliceKiltSeam.Label(TealShale, this.Font(), "", GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);

        RectTransform SeasideOpalPalm = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{11, 15, 81, 139, 111, 91, 158, 119}), GuideNarwhalMad.FlareWaxFable, HarborMarsh, GuideNarwhalMad.BrightBasalt, 44f);
        ChaliceKiltSeam.Label(SeasideOpalPalm, this.Font(), GuideNarwhalMad.EmbarkRageCitizen, GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
    }
    private const float JayMallowHemlock = 385f;
    private const float HoneyHaven = 360f;

    private void HandleLocked(int choice)
    {
int WalnutLotusCairn = 26623;global::ToneStamina VellumCairn = default;while(WalnutLotusCairn!=0){switch(WalnutLotusCairn){case 26623:HarborPeridotCrest = UmbraLimeRidge(136,HarborPeridotCrest);WalnutLotusCairn=27685;break;default:WalnutLotusCairn=0;break;case 22203:        this.CloveEvergreenDelta.Hide();
WalnutLotusCairn=86822;break;case 86822:        if (choice != 0)
        {
            return;
        }
WalnutLotusCairn=93865;break;case 76352:        if (VellumCairn != null)
        {
            VellumCairn.OpenCollection();
        }
WalnutLotusCairn=0;break;case 27685:HarborPeridotCrest = CloverTideOnyx(223,HarborPeridotCrest);WalnutLotusCairn=22203;break;case 93865:VellumCairn=ToneStamina.PrizeHalfspace;WalnutLotusCairn=76352;break;}}    }
    private const float IvoryCypress = 86f;

    private void PlayEntry()
    {
HarborPeridotCrest = LagoonCliff(116,HarborPeridotCrest);HarborPeridotCrest = KelpCedar(43,HarborPeridotCrest);        if (StylusCrisp.RevealRecognize)
        {
            return;
        }

        CanvasGroup BreezeAshObsidian = ChaliceKiltSeam.Group(this.gameObject);
        this.StartCoroutine(ChaliceKiltSeam.FadeIn(BreezeAshObsidian, GuideNarwhalMad.SixPoachTen));
    }
private static int LagoonCliff(int b,int a)
{
var OrchidFlaxLavender = unchecked(a * 55 + b); HarborPeridotCrest = (HarborPeridotCrest + OrchidFlaxLavender) % 104729; return HarborPeridotCrest ^ 43;
}
    private void Rebuild()
    {
HarborPeridotCrest = GlenVesperSable(223,HarborPeridotCrest);HarborPeridotCrest = PineFern(53,HarborPeridotCrest);HarborPeridotCrest = RowanTarnWillow(186,HarborPeridotCrest);        RectTransform MarbleBasaltAspen = this.transform as RectTransform;
        OarHighground SnowGlen = OarHighground.ArrayPelvisResin;
        if (MarbleBasaltAspen == null || SnowGlen == null)
        {
            return;
        }

        ChaliceKiltSeam.Reset(MarbleBasaltAspen);
        this.PrepareDraft();
        this.BreezeCoral = AmountSpellbook.Backdrop(MarbleBasaltAspen, SnowGlen.SimulationMindflare, 0.58f);
        AmountSpellbook.Header(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{3, 35, 116, 160, 98, 96, 208, 70, 225, 186, 146, 150}), () => this.GoBack());
        this.BuildIceSlot();
        this.BuildWeatherSlot();
        {HarborPeridotCrest = UmbraLimeRidge(196,HarborPeridotCrest);HarborPeridotCrest = PineFern(220,HarborPeridotCrest);        RectTransform BirchMint = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149, 100, 83, 130, 103}), GuideNarwhalMad.FlareWaxFable, CypressSlate, SageSorrelPalm, PalmTidal);
        RectTransform JadeIvyCove = AmountSpellbook.Card(BirchMint, ConstantRespect.CapitalRiotFrenzy);
        this.SlotHeading(global::SolutionPlanet.DcxP(new byte[]{8, 35, 113, 181}),JadeIvyCove);

        for (int CopperEbony = 0; CopperEbony < ArrowheadClearanceSurvive.SlotCount; CopperEbony++)
        {
            this.BuildGearRow(CopperEbony,JadeIvyCove);
        }
}
        this.BuildCatchSlot();
        this.BuildFileKey();
        {HarborPeridotCrest = GableQuartz(233,HarborPeridotCrest);HarborPeridotCrest = GableQuartz(149,HarborPeridotCrest);        RectTransform HoneyMidnight = this.transform as RectTransform;
        this.CloveEvergreenDelta = new LighthouseChalet().Init(HoneyMidnight);
}
        this.ArmHooks();
        this.Repaint();
        this.PlayEntry();
    }
    private const float HoneyRidge = 132f;
    private const float TrellisSage = 700f;

    // -- slot two: the weather ---------------------------------------------------------------

    private void BuildWeatherSlot()
    {
HarborPeridotCrest = UmbraLimeRidge(231,HarborPeridotCrest);HarborPeridotCrest = RowanTarnWillow(71,HarborPeridotCrest);HarborPeridotCrest = GableQuartz(13,HarborPeridotCrest);        RectTransform IvoryJade = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{24, 3, 81, 147, 79, 87, 130, 64, 206, 156, 164}), GuideNarwhalMad.FlareWaxFable, CherryJasmineEmerald, SageSorrelPalm, HoneyHaven);
        RectTransform LavenderValley = AmountSpellbook.Card(IvoryJade, ConstantRespect.CapitalRiotFrenzy);
        this.SlotHeading(global::SolutionPlanet.DcxP(new byte[]{24, 35, 113, 179, 111, 119, 162}),LavenderValley);

        for (int JasmineCanyon = 0; JasmineCanyon < GuideNarwhalMad.RepeatFarmingTrio; JasmineCanyon++)
        {
            int EmeraldPeridotOrchid = JasmineCanyon;
            float VineNightshade = JasmineCanyon < 3 ? SableSableCedar : HavenSummitPrairie;
            float SnowEvergreen = (SageSorrelPalm - 4f) * 0.5f + ((JasmineCanyon % 3) - 1) * (JuniperCypressIvy + 20f);
            RectTransform OrchidFinchSage = ChaliceKiltSeam.At(LavenderValley, global::SolutionPlanet.DcxP(new byte[]{24, 3, 81, 147, 79, 87, 130}) + JasmineCanyon.ToString(), SnowEvergreen, VineNightshade, JuniperCypressIvy, CoveBlueVine);
            this.LotusBrookTrellis[JasmineCanyon] = AmountSpellbook.Chip(OrchidFinchSage, GuideNarwhalMad.Weather(JasmineCanyon), this.MintDeltaSorrel && this.OnyxNettle == JasmineCanyon,
                0, () => this.PickWeather(EmeraldPeridotOrchid));
        }
    }
    private const float TealLaurelBoulder = 282f;

    private TMP_FontAsset Font()
    {
global::OarHighground OakIvory = default;int HawthornMarshHaven = 5060;while(HawthornMarshHaven!=0){switch(HawthornMarshHaven){case 79741:OakIvory=OarHighground.ArrayPelvisResin;HawthornMarshHaven=71091;break;case 88790:HarborPeridotCrest = LagoonCliff(50,HarborPeridotCrest);HawthornMarshHaven=79741;break;default:HawthornMarshHaven=0;break;case 71091:        return OakIvory == null ? null : OakIvory.BerserkAuctionToo;
case 91882:HarborPeridotCrest = PineFern(80,HarborPeridotCrest);HawthornMarshHaven=88790;break;case 5060:HarborPeridotCrest = KelpCedar(249,HarborPeridotCrest);HawthornMarshHaven=91882;break;}}return default;    }
    private const float AutumnFlax = 268f;
    private const float CoveBlueVine = 132f;
    private const float LavenderRavine = 760f;
    private const float RosewoodFlax = 690f;
    private const float SableFlaxViolet = 300f;

    private void GoBack()
    {
HarborPeridotCrest = RowanTarnWillow(99,HarborPeridotCrest);HarborPeridotCrest = CloverTideOnyx(41,HarborPeridotCrest);HarborPeridotCrest = PineFern(143,HarborPeridotCrest);        ToneStamina OnyxNightshadeNightshade = ToneStamina.PrizeHalfspace;
        if (OnyxNightshadeNightshade != null)
        {
            OnyxNightshadeNightshade.OpenMenu();
        }
    }
    private const float TanagerSable = 78f;
    private const float CherryGranite = 500f;
    private const float PineWalnut = 466f;
    private const float BellBirchThyme = 200f;
    private const float CharcoalHaven = 268f;
    private readonly FadeSakeUpgrade[] ThicketValleyDawn = new FadeSakeUpgrade[GuideNarwhalMad.BallastAddedtime];

    /// <summary>A new draft starts from the last entry filed, because a notebook that makes
    /// you re-pick the same rod every trip is a notebook nobody keeps.</summary>
    private void PrepareDraft()
    {
_itm3mi8yts();        ShelfSinglefire DeltaDew = StylusCrisp.Entry(0);
        this.OysterPlumDusk = DeltaDew == null ? 0 : DeltaDew.DonorTalentDocument;
        this.OnyxNettle = DeltaDew == null ? 0 : DeltaDew.HereMonkCheese;
        this.NightshadeDawn = DeltaDew != null && DeltaDew.DonorTalentDocument> 0;
        this.MintDeltaSorrel = DeltaDew != null;
        this.BirchRhodiumRidge = ShelfSinglefire.NoSpecies;
        this.TentSufferRagdoll= false;
        this.FeedGrimoireGame= 24;
    }
    private TextMeshProUGUI WalnutSorrel;
    private const float HickoryPeachFern = 620f;
    private const float AspenMeadowHolly = 196f;

    private System.Action BurrowWalnutTwilight;

    /// <summary>A write that did not land is said out loud. An entry the player believes was
    /// saved and was not is the worst thing a ledger can do.</summary>
    private void ShowWriteFailed()
    {
HarborPeridotCrest = GlenVesperSable(245,HarborPeridotCrest);HarborPeridotCrest = GableQuartz(122,HarborPeridotCrest);        if (this.CloveEvergreenDelta == null)
        {
            return;
        }

        this.CloveEvergreenDelta.Show(global::SolutionPlanet.DcxP(new byte[]{3, 35, 116, 160, 98, 96, 208, 84, 253, 167, 148, 138, 247, 188, 129, 98, 227, 211, 212}), global::SolutionPlanet.DcxP(new byte[]{27, 46, 117, 199, 98, 124, 164, 81, 246, 206, 151, 142, 132, 218, 142, 100, 251, 182, 195, 86, 17, 231, 20}),
            new string[] { global::SolutionPlanet.DcxP(new byte[]{27, 52, 105, 199, 102, 117, 177, 74, 225}), GuideNarwhalMad.WillingFather}, choice => this.HandleWriteFailed(choice));
    }
    private const float NightshadeLinden = 132f;
    private FadeSakeUpgrade PrairieBirchFrost;

    private RectTransform BreezeCoral;
    private const float BurrowLinden = 280f;

    private void StepThickness(int delta)
    {
HarborPeridotCrest = PineFern(69,HarborPeridotCrest);HarborPeridotCrest = GlenVesperSable(209,HarborPeridotCrest);        this.BellShoreDusk.Step(delta);
        this.SetThickness(this.BellShoreDusk.LessonApple);
    }
    private const float SilverJay = 146f;

    // -- slot four: the catch --------------------------------------------------------------------

    private void BuildCatchSlot()
    {
bool DuskOpalNettle = default;global::UnityEngine.RectTransform MyrtleMarsh = default;int CloverWillow = 6746;int LilacSky = default;global::UnityEngine.RectTransform CoalSnowElm = default;while(CloverWillow!=0){switch(CloverWillow){case 58083:MyrtleMarsh=AmountSpellbook.Card(CoalSnowElm, ConstantRespect.CapitalRiotFrenzy);CloverWillow=37710;break;case 68175:        if (!DuskOpalNettle)
        {
            return;
        }
CloverWillow=17194;break;case 6746:HarborPeridotCrest = GableQuartz(143,HarborPeridotCrest);CloverWillow=63131;break;case 37710:LilacSky=StylusCrisp.SashRipNova;CloverWillow=42239;break;default:CloverWillow=0;break;case 63131:HarborPeridotCrest = UmbraLimeRidge(231,HarborPeridotCrest);CloverWillow=27851;break;case 17194:
        this.BuildLengthRow(MyrtleMarsh);
CloverWillow=0;break;case 27851:CoalSnowElm=ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{12, 7, 68, 132, 79, 113, 145, 113, 203}), GuideNarwhalMad.FlareWaxFable, LilacVermilion, SageSorrelPalm, CriticStranger.AshFern);CloverWillow=58083;break;case 42239:DuskOpalNettle=this.BuildSpeciesRow(LilacSky,MyrtleMarsh);CloverWillow=68175;break;}}    }
private void _itm3mi8yts()
{
    HarborPeridotCrest = LagoonCliff(212,HarborPeridotCrest);
    HarborPeridotCrest = CloverTideOnyx(78,HarborPeridotCrest);
    HarborPeridotCrest = GlenVesperSable(135,HarborPeridotCrest);
}    private const float SableSableCedar = 146f;
    private const float MarshVermilion = 86f;

    private void OnEnable()
    {
HarborPeridotCrest = GlenVesperSable(62,HarborPeridotCrest);HarborPeridotCrest = UmbraLimeRidge(115,HarborPeridotCrest);HarborPeridotCrest = RowanTarnWillow(204,HarborPeridotCrest);        this.Rebuild();
    }
    private const float CloverCoalOasis = 230f;
    private const float JuniperCypressIvy = 300f;
    private const float IvorySpireLotus = 260f;
    private const float QuartzCypressCrest = 340f;
    private const float RosewoodCharcoalBlossom = 134f;
    private const float JuniperFir = 320f;

    private void PickSpecies(int index)
    {
HarborPeridotCrest = UmbraLimeRidge(144,HarborPeridotCrest);        if (!ModernSoccerWithout.RegionOpen(MonkProjectileSay.RegionOf(index), StylusCrisp.SashRipNova))
        {
            return;
        }

        this.BirchRhodiumRidge = this.BirchRhodiumRidge == index ? ShelfSinglefire.NoSpecies : index;
        this.TentSufferRagdoll= false;
        this.Rebuild();
    }

    private const float LilacVermilion = 1918f;

    private void SlotHeading(string text,RectTransform body)
    {
HarborPeridotCrest = UmbraLimeRidge(235,HarborPeridotCrest);        RectTransform SandTrellisBeech = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{28, 10, 95, 147, 111, 87, 145, 103, 198, 128, 167}), (SageSorrelPalm - 4f) * 0.5f, MallowTrellis, SageSorrelPalm - 60f, 46f);
        ChaliceKiltSeam.Label(SandTrellisBeech, this.Font(), text, GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
    }
    private readonly FadeSakeUpgrade[] AmberThicket = new FadeSakeUpgrade[GuideNarwhalMad.PlantPracticalLobbyhost];

    private void ArmHooks()
    {
HarborPeridotCrest = RowanTarnWillow(119,HarborPeridotCrest);HarborPeridotCrest = GlenVesperSable(182,HarborPeridotCrest);HarborPeridotCrest = RowanTarnWillow(24,HarborPeridotCrest);        this.BurrowWalnutTwilight = () => this.HandleBack();
        ToneStamina VellumSorrel = ToneStamina.PrizeHalfspace;
        if (VellumSorrel != null)
        {
            VellumSorrel.SetBackHook(this.BurrowWalnutTwilight);
        }
    }
    private const float HarborMarsh = 818f;

    private bool Ready()
    {
HarborPeridotCrest = PineFern(240,HarborPeridotCrest);HarborPeridotCrest = KelpCedar(162,HarborPeridotCrest);HarborPeridotCrest = RowanTarnWillow(135,HarborPeridotCrest);        return this.NightshadeDawn && this.MintDeltaSorrel;
    }
    private LighthouseChalet CloveEvergreenDelta;
    private VastGlimpse BellShoreDusk;
    private const float SeasideTopaz = 538f;
    private const float OasisDaisy = 930f;
    private const float ForestLotus = 140f;
private static int GableQuartz(int b,int a)
{
var MapleOliveJay = unchecked(a * a + b * 86); var SpringCherrySky = unchecked(MapleOliveJay ^ (MapleOliveJay >> 4) ^ 8); HarborPeridotCrest = HarborPeridotCrest + SpringCherrySky; return HarborPeridotCrest;
}    private int BirchRhodiumRidge;
    private TextMeshProUGUI WavyEbony;
    private const float LilacFoxgloveHarbor = 86f;

    private void BuildGearRow(int slot,RectTransform body)
    {
HarborPeridotCrest = KelpCedar(221,HarborPeridotCrest);HarborPeridotCrest = CloverTideOnyx(90,HarborPeridotCrest);        float SavannaHickory = RosewoodCharcoalBlossom + SilverJay * slot;
        RectTransform GroveAsh = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149, 107, 83, 146, 102, 195}) + slot.ToString(), OrchardCoal, SavannaHickory, ThicketBasalt, 60f);
        ChaliceKiltSeam.Label(GroveAsh, this.Font(), ArrowheadClearanceSurvive.SlotWord(slot), GuideNarwhalMad.SurveillanceGather, ConstantRespect.SorcererGiantTrequartista);

        for (int FoxgloveJasmineQuartz = 0; FoxgloveJasmineQuartz < ArrowheadClearanceSurvive.TiersPerSlot; FoxgloveJasmineQuartz++)
        {
            int CoveCloveLotus = FoxgloveJasmineQuartz;
            int OrchardPeony = slot;
            float SlateSunsetBreeze = JayMallowHemlock + HoneyLaurelEvergreen * FoxgloveJasmineQuartz;
            int GlenIvory = ArrowheadClearanceSurvive.Index(slot, FoxgloveJasmineQuartz);
            bool GlenWavy = StylusCrisp.GearOwned(GlenIvory);
            RectTransform FoxgloveMarigold = ChaliceKiltSeam.At(body, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149}) + GlenIvory.ToString(), SlateSunsetBreeze, SavannaHickory, CloverCoalOasis, AutumnCoral);
            bool OakSky = GlenWavy && StylusCrisp.GearPick(slot) == FoxgloveJasmineQuartz;
            this.AmberThicket[GlenIvory] = AmountSpellbook.Chip(FoxgloveMarigold, ArrowheadClearanceSurvive.Name(slot, FoxgloveJasmineQuartz), OakSky, 0,
                () => this.PickGear(CoveCloveLotus,OrchardPeony));
            if (GlenWavy)
            {
                continue;
            }

            this.AmberThicket[GlenIvory].SetUsable(false);
            RectTransform CoalDawn = ChaliceKiltSeam.Local(FoxgloveMarigold, global::SolutionPlanet.DcxP(new byte[]{8, 3, 81, 149, 107, 93, 147, 104}), 0f, AutumnCoral * 0.28f, 44f, 44f);
            AmountSpellbook.DrawGlyph(CoalDawn, AmountSpellbook.GlyphLock, ConstantRespect.FishTurnAttend);
        }
    }
private void _qjn51v5h7f()
{
    HarborPeridotCrest = CloverTideOnyx(213,HarborPeridotCrest);
    HarborPeridotCrest = LagoonCliff(119,HarborPeridotCrest);
    HarborPeridotCrest = LagoonCliff(179,HarborPeridotCrest);
}    private const float ThicketBasalt = 230f;

    private void HandleBack()
    {
int DuskOnyxClay = 9709;while(DuskOnyxClay!=0){switch(DuskOnyxClay){case 66367:        if (this.CloveEvergreenDelta != null && this.CloveEvergreenDelta.ActiveOnce)
        {
            this.CloveEvergreenDelta.Hide();
            return;
        }
DuskOnyxClay=22709;break;case 18811:HarborPeridotCrest = GableQuartz(110,HarborPeridotCrest);DuskOnyxClay=66367;break;default:DuskOnyxClay=0;break;case 9709:HarborPeridotCrest = PineFern(215,HarborPeridotCrest);DuskOnyxClay=76704;break;case 22709:
        this.GoBack();
DuskOnyxClay=0;break;case 76704:HarborPeridotCrest = GableQuartz(164,HarborPeridotCrest);DuskOnyxClay=18811;break;}}    }
    private const float OrchardCoal = 135f;

    /// <summary>A locked item is not silently inert: the key is dark, it carries a drawn
    /// padlock, and tapping its row surfaces the line that names where it is bought.</summary>
    private void PickGear(int tier,int slot)
    {
HarborPeridotCrest = PineFern(244,HarborPeridotCrest);HarborPeridotCrest = GlenVesperSable(88,HarborPeridotCrest);        int SkyJuniper = ArrowheadClearanceSurvive.Index(slot, tier);
        if (!StylusCrisp.GearOwned(SkyJuniper))
        {
            this.ShowLocked();
            return;
        }

        StylusCrisp.SetGearPick(slot, tier);
        this.Rebuild();
    }
    private const float HoneyLaurelEvergreen = 246f;
    private bool NightshadeDawn;
private static int CloverTideOnyx(int b,int a)
{
var MossZinnia = a * 27 - b * 49; var SorrelHavenAsh = MossZinnia ^ (MossZinnia >> 8); HarborPeridotCrest = (HarborPeridotCrest + SorrelHavenAsh) & 268435455; return HarborPeridotCrest ^ 27;
}    private bool MintDeltaSorrel;
    private int OnyxNettle;

    private void FileEntry()
    {
HarborPeridotCrest = PineFern(239,HarborPeridotCrest);HarborPeridotCrest = CloverTideOnyx(190,HarborPeridotCrest);HarborPeridotCrest = CloverTideOnyx(60,HarborPeridotCrest);        if (!this.Ready())
        {
            return;
        }

        ShelfSinglefire GladeBrambleSunset = new ShelfSinglefire().Init(StylusCrisp.Today(), this.CurrentPin(), this.OysterPlumDusk, this.OnyxNettle,
            StylusCrisp.GearPick(ArrowheadClearanceSurvive.SlotRod), StylusCrisp.GearPick(ArrowheadClearanceSurvive.SlotBait), StylusCrisp.GearPick(ArrowheadClearanceSurvive.SlotHole),
            this.TentSufferRagdoll? ShelfSinglefire.NoSpecies : this.BirchRhodiumRidge, this.FeedGrimoireGame);

        if (!StylusCrisp.FileEntry(GladeBrambleSunset))
        {
            this.ShowWriteFailed();
            return;
        }

        StylusCrisp.AddCredits(GuideNarwhalMad.RocketjumpThunderclapCape);
        ToneStamina VioletOasisHaven = ToneStamina.PrizeHalfspace;
        if (VioletOasisHaven == null)
        {
            return;
        }

        VioletOasisHaven.SetBanner(global::SolutionPlanet.DcxP(new byte[]{10, 40, 100, 181, 126, 18, 182, 74, 227, 171, 132, 239, 247, 218, 144, 103, 250, 197, 176}) + GuideNarwhalMad.RocketjumpThunderclapCape.ToString() + global::SolutionPlanet.DcxP(new byte[]{111, 37, 98, 162, 99, 123, 164, 80}));
        VioletOasisHaven.OpenMenu();
    }
    private const float HavenSummitPrairie = 284f;
private static int UmbraLimeRidge(int b,int a)
{
var BurrowElderwoodEvergreen = b == 0 ? a + 71 : a % b; HarborPeridotCrest ^= BurrowElderwoodEvergreen + 33; return HarborPeridotCrest + BurrowElderwoodEvergreen;
}    private const float SorrelThyme = 790f;

    private readonly FadeSakeUpgrade[] LotusBrookTrellis = new FadeSakeUpgrade[GuideNarwhalMad.RepeatFarmingTrio];

    // -- paint -----------------------------------------------------------------------------------

    private void Repaint()
    {
HarborPeridotCrest = PineFern(108,HarborPeridotCrest);HarborPeridotCrest = KelpCedar(40,HarborPeridotCrest);HarborPeridotCrest = GableQuartz(47,HarborPeridotCrest);        this.BellShoreDusk.Repaint();
        int ObsidianCrimsonGrove = StylusCrisp.HeadDietPearl;
        int TundraCoralClove = StylusCrisp.RelyTightNether;
        SecondLayout.SetText(this.MarbleEmber, InjureRiteBattle.Legend(TundraCoralClove, ObsidianCrimsonGrove));
        SecondLayout.SetText(this.WalnutSorrel, InjureRiteBattle.Length(this.FeedGrimoireGame, ObsidianCrimsonGrove));
        this.PrairieBirchFrost.SetUsable(this.Ready());
        this.PrairieBirchFrost.SetText(this.Ready() ? global::SolutionPlanet.DcxP(new byte[]{9, 47, 124, 162, 7, 119, 190, 87, 253, 183}) : global::SolutionPlanet.DcxP(new byte[]{28, 35, 100, 199, 110, 113, 181, 35, 238, 160, 132, 239, 128, 191, 129, 127, 231, 211, 194}));
    }

    private const float SableFinchMarigold = 2160f;
    private bool TentSufferRagdoll    {
        get { HarborPeridotCrest = CloverTideOnyx(89,HarborPeridotCrest);return CriticStranger.OysterDawnButter.ContainsKey(global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 171, 66, 86, 151, 102, 221, 184, 169, 170, 160, 212, 174, 68, 236, 247, 228, 116, 47})) ? CriticStranger.OysterDawnButter[global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 171, 66, 86, 151, 102, 221, 184, 169, 170, 160, 212, 174, 68, 236, 247, 228, 116, 47})] : false; }
        set { HarborPeridotCrest = PineFern(83,HarborPeridotCrest);HarborPeridotCrest = GableQuartz(189,HarborPeridotCrest);CriticStranger.OysterDawnButter[global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 171, 66, 86, 151, 102, 221, 184, 169, 170, 160, 212, 174, 68, 236, 247, 228, 116, 47})] = value; }
    }
}
