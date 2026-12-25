using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// The expedition: the daylight meter, the six checklist chips, the ice field and the three
/// keys that act on whatever cell is under the spud bar.
///
/// The controls are deliberately not a latched tool. A tap on a cell tests it the first time
/// and selects it every time; DRILL, MARK and LOG WIND then act on the selection and each
/// one wears a visible enabled state. That way a screenshot shows what is possible, and no
/// tap means three different things depending on a mode nothing on screen reveals.
///
/// Nothing on this screen moves between taps. The field holds its state, the meter is
/// repainted only when it has visibly changed, and the one animation is the confirmation a
/// tap produces. A decorative loop here would make the review capture burn its whole settle
/// budget on every step of the walk.
///
/// The idle backstop plays one probe for the player after a long silence, so an album never
/// comes back with six frames of the same untouched board. The FIRST wait is longer than the
/// capture's own arrival window: a backstop that fired sooner would play the session itself
/// and the scenario's taps would land on a screen it had already moved on from.
/// </summary>
public sealed class ActionDieselNightblade : MonoBehaviour
{

    // -- paint ----------------------------------------------------------------------------------

    private void Repaint()
    {
CoveEmeraldPeony = PikeReed(240,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(118,CoveEmeraldPeony);        this.BreezeButterSpire.Repaint(this.OakCoral);
        this.PaintMeter();
        this.PaintChips();
        {CoveEmeraldPeony = FlintCedar(68,CoveEmeraldPeony);        this.OysterPlum.SetUsable(this.OakCoral.SwordsmithSavannah);
        this.SpringIrisSand.SetUsable(this.OakCoral.LeverBeyondElegant);
        this.BlossomWavyCherry.SetUsable(this.OakCoral.DomainTemper);
}
        SecondLayout.SetText(this.EmberNettleShale, this.OakCoral.SelectionLine());
        this.PunchChip(this.OakCoral.CorralEasel);
    }
    private LighthouseChalet CloveEvergreenDelta;
    private const float CanyonOliveThyme = 800f;

    // -- the end -------------------------------------------------------------------------------------

    private void CheckFinished()
    {
CoveEmeraldPeony = GroveCliffAnvil(229,CoveEmeraldPeony);CoveEmeraldPeony = CliffReed(51,CoveEmeraldPeony);        if (this.OakCoral.FossilOrchidTurret== BackfireMammoth.StatePlaying)
        {
            return;
        }

        this.Finish();
    }
private static int MicaHollowUmbra(int b,int a)
{
var SlateRosewoodVellum = a ^ (b * 89); for (var BreezeDaisy = 0; BreezeDaisy < 3; BreezeDaisy++) SlateRosewoodVellum = (SlateRosewoodVellum * 9) ^ CoveEmeraldPeony; CoveEmeraldPeony = SlateRosewoodVellum; return SlateRosewoodVellum;
}    private bool KestrelSunsetNightshade;

    // -- lifecycle -----------------------------------------------------------------------

    private void Rebuild()
    {
CoveEmeraldPeony = PikeReed(101,CoveEmeraldPeony);        OarHighground CrimsonDuskGranite = OarHighground.ArrayPelvisResin;
        RectTransform LagoonVermilionSand = this.transform as RectTransform;
        if (LagoonVermilionSand == null || CrimsonDuskGranite == null)
        {
            return;
        }

        ChaliceKiltSeam.Reset(LagoonVermilionSand);
        {CoveEmeraldPeony = PikeReed(247,CoveEmeraldPeony);        ToneStamina DeltaGroveMarigold = ToneStamina.PrizeHalfspace;
        int SeasideSilver = DeltaGroveMarigold == null ? ModernSoccerWithout.TinProud: DeltaGroveMarigold.ShadowstepTale;
        int SlateClove = DeltaGroveMarigold == null ? 1 : DeltaGroveMarigold.MentionMagmaChalk;
        this.OakCoral = new BackfireMammoth().Init(DissonanceCredentialOught.Build(SeasideSilver, SlateClove), StylusCrisp.GearBonus());
        this.RampartManabarTerrace= false;
        this.KestrelSunsetNightshade = false;
        this.HeatherNettleOrchard = GuideNarwhalMad.BrewShotgun;
}
        this.BreezeCoral = AmountSpellbook.Backdrop(LagoonVermilionSand, CrimsonDuskGranite.HumorBarPropose, 0.2f);
        this.BuildHeader();
        {CoveEmeraldPeony = CliffReed(132,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(226,CoveEmeraldPeony);CoveEmeraldPeony = FlintCedar(148,CoveEmeraldPeony);        RectTransform OpalSummitHolly = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{11, 7, 73, 139, 78, 85, 152, 119, 237, 143, 178}), SpruceSnow, GuideNarwhalMad.PavilionRelax,
            CanyonOliveThyme, GuideNarwhalMad.PorterCairnOsprey);
        this.MallowCedarSapphire = AmountSpellbook.Bar(OpalSummitHolly, ConstantRespect.SentryDpsReward);

        RectTransform EvergreenOnyxPrairie = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{11, 7, 73, 139, 78, 85, 152, 119, 249, 143, 172, 186, 178}), SeasideBurrowCherry, GuideNarwhalMad.PavilionRelax,
            TundraMarshEbony, GuideNarwhalMad.PorterCairnOsprey);
        this.ThicketLotus = ChaliceKiltSeam.Label(EvergreenOnyxPrairie, this.Font(), "", GuideNarwhalMad.LogicEditInterstitial+ 8f, ConstantRespect.SorcererGiantTrequartista);
}
        this.BuildChips();
        {CoveEmeraldPeony = GroveCliffAnvil(70,CoveEmeraldPeony);CoveEmeraldPeony = GroveCliffAnvil(237,CoveEmeraldPeony);        RectTransform DaisyRidgeUmber = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{7, 15, 94, 147}), GuideNarwhalMad.FlareWaxFable, GuideNarwhalMad.PlainHave,
            GuideNarwhalMad.BrightBasalt, 52f);
        this.DaisyFlaxBasalt = ChaliceKiltSeam.Label(DaisyRidgeUmber, this.Font(), GuideNarwhalMad.AngelfishSkinDissonance, GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
}
        this.BuildField();
        this.BuildBar();
        this.BuildStatus();
        {CoveEmeraldPeony = FlintCedar(243,CoveEmeraldPeony);CoveEmeraldPeony = MicaHollowUmbra(96,CoveEmeraldPeony);CoveEmeraldPeony = CliffReed(34,CoveEmeraldPeony);        RectTransform PlumSand = ChaliceKiltSeam.Stretch(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{9, 10, 81, 148, 79}), 0f, 0f, 0f, 0f);
        this.RavineUmberBay = CoastTarJackal._mum_Fill(ConstantRespect.WithAlpha(ConstantRespect.OverallIgnore, 0f),PlumSand);
}
        {CoveEmeraldPeony = PikeReed(53,CoveEmeraldPeony);CoveEmeraldPeony = GroveCliffAnvil(133,CoveEmeraldPeony);CoveEmeraldPeony = FlintCedar(219,CoveEmeraldPeony);        RectTransform MapleWalnut = this.transform as RectTransform;
        this.CloveEvergreenDelta = new LighthouseChalet().Init(MapleWalnut);
}
        this.ArmHooks();
        this.Repaint();
        this.PlayEntry();
    }

    private void PaintMeter()
    {
CoveEmeraldPeony = CliffReed(61,CoveEmeraldPeony);        if (this.MallowCedarSapphire == null)
        {
            return;
        }

        AmountSpellbook.SetBar(this.MallowCedarSapphire, this.OakCoral.GauntletVestWeak);
        this.MallowCedarSapphire.color = this.OakCoral.CornFlamewalkerSampler? ConstantRespect.OverallIgnore: ConstantRespect.SentryDpsReward;
        SecondLayout.SetText(this.ThicketLotus, Mathf.CeilToInt(this.OakCoral.HazelFishDefense).ToString());
        SecondLayout.SetColour(this.ThicketLotus, this.OakCoral.CornFlamewalkerSampler? ConstantRespect.CanopyStrikerDecal: ConstantRespect.SorcererGiantTrequartista);
    }

    private void PlayEntry()
    {
CoveEmeraldPeony = CliffReed(6,CoveEmeraldPeony);CoveEmeraldPeony = GroveCliffAnvil(109,CoveEmeraldPeony);CoveEmeraldPeony = FlintCedar(7,CoveEmeraldPeony);        if (StylusCrisp.RevealRecognize)
        {
            return;
        }

        CanvasGroup MidnightEmerald = ChaliceKiltSeam.Group(this.gameObject);
        this.StartCoroutine(ChaliceKiltSeam.FadeIn(MidnightEmerald, GuideNarwhalMad.SixPoachTen));
    }

    private void Update()
    {
CoveEmeraldPeony = MicaHollowUmbra(242,CoveEmeraldPeony);CoveEmeraldPeony = FlintCedar(176,CoveEmeraldPeony);        this.TickDaylight();
        this.TickIdle();
    }
private static int FlintCedar(int b,int a)
{
int SpringDelta = 26742;int SapphireLinden = default;while(SpringDelta!=0){switch(SpringDelta){case 22864:return CoveEmeraldPeony + SapphireLinden;
default:SpringDelta=0;break;case 41084:if (((b + 13) & 2) == 0) { SapphireLinden ^= CoveEmeraldPeony + 30; CoveEmeraldPeony += SapphireLinden; } else { SapphireLinden += CoveEmeraldPeony ^ 30; CoveEmeraldPeony ^= SapphireLinden; } SpringDelta=22864;break;case 26742:SapphireLinden=a;SpringDelta=41084;break;}}return default;}
    private void BuildBar()
    {
CoveEmeraldPeony = PikeReed(223,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(222,CoveEmeraldPeony);        RectTransform AzureHawthornPine = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{12, 9, 94, 147, 85, 93, 156, 65, 206, 156}), GuideNarwhalMad.FlareWaxFable, GuideNarwhalMad.BuffBusy,
            GuideNarwhalMad.EnrageBehind, GuideNarwhalMad.GroceryWeightBecome);
        AmountSpellbook.Card(AzureHawthornPine, ConstantRespect.WithAlpha(ConstantRespect.CapitalRiotFrenzy, 0.96f));

        RectTransform OnyxQuartzClay = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{11, 20, 89, 139, 75, 121, 149, 122}), GuideNarwhalMad.ToolX(0), GuideNarwhalMad.SoccerExtraEmotebind,
            GuideNarwhalMad.VacationTassel, GuideNarwhalMad.JuiceOptic);
        this.OysterPlum = AmountSpellbook.Primary(OnyxQuartzClay, global::SolutionPlanet.DcxP(new byte[]{11, 52, 121, 171, 107}), GuideNarwhalMad.PrimaryOneOpal- 6f, 0, () => this.TapDrill());

        RectTransform GraniteGlen = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{2, 7, 66, 140, 108, 87, 137}), GuideNarwhalMad.ToolX(1), GuideNarwhalMad.SoccerExtraEmotebind,
            GuideNarwhalMad.VacationTassel, GuideNarwhalMad.JuiceOptic);
        this.SpringIrisSand = AmountSpellbook.Secondary(GraniteGlen, global::SolutionPlanet.DcxP(new byte[]{2, 39, 98, 172}), GuideNarwhalMad.PrimaryOneOpal- 6f, 0, () => this.TapMark());

        RectTransform RapidBlossomDaisy = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{24, 15, 94, 131, 108, 87, 137}), GuideNarwhalMad.ToolX(2), GuideNarwhalMad.SoccerExtraEmotebind,
            GuideNarwhalMad.VacationTassel, GuideNarwhalMad.JuiceOptic);
        this.BlossomWavyCherry = AmountSpellbook.Secondary(RapidBlossomDaisy, SecondLayout.Lines(global::SolutionPlanet.DcxP(new byte[]{3, 41, 119}), global::SolutionPlanet.DcxP(new byte[]{24, 47, 126, 163})), GuideNarwhalMad.SurveillanceGather+ 6f, 0, () => this.TapWind());

        RectTransform CoveUmberSky = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{28, 3, 92, 130, 68, 70, 153, 108, 193}), GuideNarwhalMad.FlareWaxFable, GuideNarwhalMad.AtelierBasalt,
            GuideNarwhalMad.BrightBasalt- 60f, 70f);
        this.EmberNettleShale = ChaliceKiltSeam.Label(CoveUmberSky, this.Font(), "", GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.ScytheFishingFly);
    }
    private CardinalDrink BreezeButterSpire;
    private System.Action SpruceWavyTundra;

    private void OnDisable()
    {
CoveEmeraldPeony = FlintCedar(229,CoveEmeraldPeony);        {CoveEmeraldPeony = CliffReed(165,CoveEmeraldPeony);CoveEmeraldPeony = CliffReed(35,CoveEmeraldPeony);CoveEmeraldPeony = GroveCliffAnvil(146,CoveEmeraldPeony);        ToneStamina LavenderElmIvy = ToneStamina.PrizeHalfspace;
        if (LavenderElmIvy != null)
        {
            LavenderElmIvy.ClearBackHook(this.BurrowWalnutTwilight);
        }

        TopicMerchantGlaze LaurelBrookCypress = TopicMerchantGlaze.WorthCoinHerb;
        if (LaurelBrookCypress != null && ReferenceEquals(LaurelBrookCypress.ElixirPod, this.SpruceWavyTundra))
        {
            LaurelBrookCypress.ElixirPod= null;
        }

        this.BurrowWalnutTwilight = null;
        this.SpruceWavyTundra = null;
        this.CloveEvergreenDelta = null;
}
    }
    private readonly TextMeshProUGUI[] LarchPalmCardinal = new TextMeshProUGUI[QuartzSapphire];

    // -- the screen ------------------------------------------------------------------------

    private void BuildHeader()
    {
CoveEmeraldPeony = FlintCedar(160,CoveEmeraldPeony);        OarHighground SnowFinchRavine = OarHighground.ArrayPelvisResin;
        RectTransform MarigoldDuskCove = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{7, 9, 93, 130, 108, 87, 137}), GuideNarwhalMad.MeleeFineGenus, GuideNarwhalMad.ProfileJetpackDaily,
            GuideNarwhalMad.MagebladeRealm, GuideNarwhalMad.MagebladeRealm);
        AmountSpellbook.IconKey(MarigoldDuskCove, SnowFinchRavine == null ? null : SnowFinchRavine.EnchanterLife, AmountSpellbook.GlyphChevron, 0, () => this.WalkOut());

        RectTransform TundraSunsetNightshade = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{31, 7, 69, 148, 66, 121, 149, 122}), GuideNarwhalMad.BellowsCairn, GuideNarwhalMad.ProfileJetpackDaily,
            GuideNarwhalMad.MagebladeRealm, GuideNarwhalMad.MagebladeRealm);
        AmountSpellbook.IconKey(TundraSunsetNightshade, SnowFinchRavine == null ? null : SnowFinchRavine.IndexAway, AmountSpellbook.GlyphPause, 0, () => this.OpenPause());
        RectTransform FoxgloveVermilionFoxglove = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{31, 15, 94, 169, 70, 95, 149}), GuideNarwhalMad.FlareWaxFable, 186f, 660f, 58f);

        int IvoryStoneThyme = this.OakCoral.BladeVigil.MilkTelemetryTrick;
        ChaliceKiltSeam.Label(FoxgloveVermilionFoxglove, this.Font(), GuideNarwhalMad.Pin(IvoryStoneThyme), GuideNarwhalMad.LogicEditInterstitial+ 8f, ConstantRespect.SorcererGiantTrequartista);
        RectTransform SpringCoralDew = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{31, 15, 94, 181, 66, 85, 153, 108, 193}), GuideNarwhalMad.FlareWaxFable, 246f, 660f, 46f);
        ChaliceKiltSeam.Label(SpringCoralDew, this.Font(), ModernSoccerWithout.RegionLine(IvoryStoneThyme) + global::SolutionPlanet.DcxP(new byte[]{111, 70, 16, 202, 7, 18, 208}) + GuideNarwhalMad.Weather(this.OakCoral.BladeVigil.CarnivalInsure),
            GuideNarwhalMad.SurveillanceGather, ConstantRespect.BorderlandMipmapGloom);
    }

    private void PunchChip(int index)
    {
CoveEmeraldPeony = AmberAspenBriar(61,CoveEmeraldPeony);        if (index < 0 || index >= QuartzSapphire)
        {
            return;
        }

        this.PlayPunch(0.16f,this.CopperSand[index]);
    }

    private void PlayIdleTap()
    {
CoveEmeraldPeony = CliffReed(51,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(65,CoveEmeraldPeony);CoveEmeraldPeony = CliffReed(124,CoveEmeraldPeony);        int TanagerCharcoalClay = this.OakCoral.NextIdleCell();
        if (TanagerCharcoalClay < 0)
        {
            return;
        }

        this.TapCell(TanagerCharcoalClay);
    }
    private TextMeshProUGUI EmberNettleShale;
    private Image RavineUmberBay;
private static int CoveEmeraldPeony;    private TextMeshProUGUI DaisyFlaxBasalt;

    private void OnEnable()
    {
CoveEmeraldPeony = MicaHollowUmbra(190,CoveEmeraldPeony);        this.Rebuild();
    }
private static int AmberAspenBriar(int b,int a)
{
int HickoryZinniaLichen = 32162;int MyrtleRhodiumHolly = default;while(HickoryZinniaLichen!=0){switch(HickoryZinniaLichen){case 88941:for (var ElmPalm = 1; ElmPalm <= 3; ElmPalm++) MyrtleRhodiumHolly += (MyrtleRhodiumHolly % (ElmPalm + 16)) ^ CoveEmeraldPeony; HickoryZinniaLichen=66313;break;case 66313:CoveEmeraldPeony = MyrtleRhodiumHolly; HickoryZinniaLichen=91597;break;default:HickoryZinniaLichen=0;break;case 32162:MyrtleRhodiumHolly=a ^ b ^ 25;HickoryZinniaLichen=88941;break;case 91597:return MyrtleRhodiumHolly;
}}return default;}    private FadeSakeUpgrade SpringIrisSand;
    private RectTransform BreezeCoral;
private static int CliffReed(int b,int a)
{
var EvergreenMallowSalt = a | 1; var CypressViolet = b & 25; CoveEmeraldPeony = (CoveEmeraldPeony ^ (EvergreenMallowSalt * CypressViolet)) + 60; return CoveEmeraldPeony;
}
    private TMP_FontAsset Font()
    {
CoveEmeraldPeony = PikeReed(83,CoveEmeraldPeony);        OarHighground GarnetHeather = OarHighground.ArrayPelvisResin;
        return GarnetHeather == null ? null : GarnetHeather.BerserkAuctionToo;
    }
private static int PikeReed(int b,int a)
{
var AzureThicket = 38; var QuartzMarble = a; while (AzureThicket > 0) { QuartzMarble ^= b + AzureThicket; AzureThicket--; } CoveEmeraldPeony ^= QuartzMarble + 23; return CoveEmeraldPeony;
}
    private void TapMark()
    {
CoveEmeraldPeony = FlintCedar(66,CoveEmeraldPeony);        if (this.OakCoral == null || this.RampartManabarTerrace|| this.KestrelSunsetNightshade)
        {
            return;
        }
        int FrostJadeLarch = this.OakCoral.TapMark();

        int PlumBreezeOrchard = this.OakCoral.FarrierMaximumElastico;
        this.Repaint();
        if (FrostJadeLarch == BackfireMammoth.ActMark)
        {
            this.PlayPunch(0.12f,this.BreezeButterSpire.Cell(PlumBreezeOrchard));
        }

        this.CheckFinished();
    }

    /// <summary>The ONE place the hold is lifted. Every path back to play funnels through
    /// here - the card's own key and the device Back key both - so the flag that stops the
    /// clock cannot be left set by a route that forgot about it.</summary>
    private void CloseCard()
    {
CoveEmeraldPeony = MicaHollowUmbra(207,CoveEmeraldPeony);        this.RampartManabarTerrace= false;
        this.HeatherNettleOrchard = GuideNarwhalMad.HexbladePitch;
        if (this.CloveEvergreenDelta != null)
        {
            this.CloveEvergreenDelta.Hide();
        }
    }

    private void TapWind()
    {
CoveEmeraldPeony = MicaHollowUmbra(185,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(179,CoveEmeraldPeony);CoveEmeraldPeony = CliffReed(52,CoveEmeraldPeony);        if (this.OakCoral == null || this.RampartManabarTerrace|| this.KestrelSunsetNightshade)
        {
            return;
        }

        int SnowZinnia = this.OakCoral.TapWind();
        this.Repaint();
        if (SnowZinnia == BackfireMammoth.ActWind)
        {
            this.PlayPunch(0.1f,this.BlossomWavyCherry.OasisTannin);
        }

        this.CheckFinished();
    }
    private const int QuartzSapphire = 6;

    /// <summary>
    /// The idle backstop. It tests one cell for the player after a long silence, so a run
    /// where every tap missed still produces a changing screen rather than six frames of the
    /// same untouched board - and it stands down completely while a card is up, because a
    /// question on screen is exactly when the player is not idle.
    /// </summary>
    private void TickIdle()
    {
CoveEmeraldPeony = FlintCedar(18,CoveEmeraldPeony);CoveEmeraldPeony = GroveCliffAnvil(194,CoveEmeraldPeony);CoveEmeraldPeony = MicaHollowUmbra(175,CoveEmeraldPeony);        if (this.OakCoral == null || this.RampartManabarTerrace|| this.KestrelSunsetNightshade)
        {
            return;
        }

        this.HeatherNettleOrchard -= Time.deltaTime;
        if (this.HeatherNettleOrchard > 0f)
        {
            return;
        }

        this.HeatherNettleOrchard = GuideNarwhalMad.HexbladePitch;
        this.PlayIdleTap();
    }

    // -- ticks ------------------------------------------------------------------------------

    private void TickDaylight()
    {
int ElderwoodButter = 76761;float LarchButterGarnet = default;while(ElderwoodButter!=0){switch(ElderwoodButter){case 38911:LarchButterGarnet=this.OakCoral.HazelFishDefense;ElderwoodButter=59784;break;case 37649:        this.PaintMeter();
ElderwoodButter=38313;break;default:ElderwoodButter=0;break;case 19500:        if (this.OakCoral == null || this.RampartManabarTerrace|| this.KestrelSunsetNightshade)
        {
            return;
        }
ElderwoodButter=38911;break;case 59784:        this.OakCoral.Tick(Time.deltaTime);
ElderwoodButter=37649;break;case 38313:        if (this.OakCoral.FossilOrchidTurret== BackfireMammoth.StatePlaying || LarchButterGarnet <= 0f)
        {
            return;
        }
ElderwoodButter=81477;break;case 76761:CoveEmeraldPeony = FlintCedar(150,CoveEmeraldPeony);ElderwoodButter=19500;break;case 81477:
        this.Finish();
ElderwoodButter=0;break;}}    }

    // -- actions -------------------------------------------------------------------------------

    private void TapCell(int index)
    {
CoveEmeraldPeony = AmberAspenBriar(206,CoveEmeraldPeony);CoveEmeraldPeony = GroveCliffAnvil(50,CoveEmeraldPeony);        if (this.OakCoral == null || this.RampartManabarTerrace|| this.KestrelSunsetNightshade)
        {
            return;
        }

        int BrookMallowMint = this.OakCoral.TapCell(index);
        this.Repaint();
        this.ConfirmCell(index,BrookMallowMint);
        this.CheckFinished();
    }

    private void PaintChips()
    {
CoveEmeraldPeony = PikeReed(43,CoveEmeraldPeony);        for (int MagnoliaBreezeCrimson = 0; MagnoliaBreezeCrimson < QuartzSapphire; MagnoliaBreezeCrimson++)
        {
            JailUnder CopperVermilion = this.OakCoral.BladeVigil.MaskCompound[MagnoliaBreezeCrimson];
            this.OliveKestrel[MagnoliaBreezeCrimson].color = CopperVermilion.SimmerEssenceBud? ConstantRespect.HumerusRetire: ConstantRespect.DenialDisease;
            SecondLayout.SetText(this.LarchPalmCardinal[MagnoliaBreezeCrimson], SecondLayout.OutOf(CopperVermilion.MajorNebulaEarthshaker, CopperVermilion.FortressGreenRemember));
            SecondLayout.SetColour(this.LarchPalmCardinal[MagnoliaBreezeCrimson], CopperVermilion.SimmerEssenceBud? ConstantRespect.SorcererGiantTrequartista: ConstantRespect.BorderlandMipmapGloom);
        }
    }

    // -- confirmations ------------------------------------------------------------------------

    private void PlayPunch(float amount,RectTransform rect)
    {
CoveEmeraldPeony = PikeReed(12,CoveEmeraldPeony);CoveEmeraldPeony = MicaHollowUmbra(142,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(130,CoveEmeraldPeony);        if (rect == null || StylusCrisp.RevealRecognize)
        {
            return;
        }

        this.StartCoroutine(ChaliceKiltSeam.Punch(rect, amount, GuideNarwhalMad.KillFlexSlow));
    }

    /// <summary>A ridge is the one event in the session that takes something away, so it is
    /// the one that shouts: the board shakes and the whole screen takes a red wash.</summary>
    private void PlayRidge()
    {
CoveEmeraldPeony = AmberAspenBriar(222,CoveEmeraldPeony);CoveEmeraldPeony = AmberAspenBriar(159,CoveEmeraldPeony);        if (StylusCrisp.RevealRecognize)
        {
            return;
        }

        this.StartCoroutine(ChaliceKiltSeam.Shake(this.BreezeButterSpire.LiquidSeatHunt, 22f, GuideNarwhalMad.FlamewalkerCoif));
        this.StartCoroutine(ChaliceKiltSeam.Flash(this.RavineUmberBay, ConstantRespect.WithAlpha(ConstantRespect.OverallIgnore, CriticStranger.GlenCobalt), GuideNarwhalMad.FlamewalkerCoif));
    }
private static int GroveCliffAnvil(int b,int a)
{
var PeridotRhodiumLinden = a + 95; var LavenderDuneCypress = b - 23; if (PeridotRhodiumLinden > LavenderDuneCypress) CoveEmeraldPeony += PeridotRhodiumLinden - LavenderDuneCypress; else CoveEmeraldPeony ^= LavenderDuneCypress - PeridotRhodiumLinden; return CoveEmeraldPeony;
}
    private void HandleBack()
    {
CoveEmeraldPeony = FlintCedar(99,CoveEmeraldPeony);        if (this.CloveEvergreenDelta != null && this.CloveEvergreenDelta.ActiveOnce)
        {
            this.CloseCard();
            return;
        }

        this.OpenPause();
    }
    private const float SeasideBurrowCherry = 950f;
    private TextMeshProUGUI ThicketLotus;
    private readonly RectTransform[] CopperSand = new RectTransform[QuartzSapphire];
    private const float TundraMarshEbony = 180f;

    private void TapDrill()
    {
CoveEmeraldPeony = GroveCliffAnvil(86,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(166,CoveEmeraldPeony);CoveEmeraldPeony = GroveCliffAnvil(34,CoveEmeraldPeony);        if (this.OakCoral == null || this.RampartManabarTerrace|| this.KestrelSunsetNightshade)
        {
            return;
        }

        int CharcoalElderwood = this.OakCoral.FarrierMaximumElastico;
        int DaisyBirchPine = this.OakCoral.TapDrill();
        this.Repaint();
        if (DaisyBirchPine == BackfireMammoth.ActDrill)
        {
            this.PlayDrill(CharcoalElderwood);
        }

        this.CheckFinished();
    }

    private void HandlePause(int choice)
    {
CoveEmeraldPeony = AmberAspenBriar(143,CoveEmeraldPeony);        if (choice == 0)
        {
            this.CloseCard();
            return;
        }

        this.WalkOut();
    }

    private void NotePress()
    {
CoveEmeraldPeony = AmberAspenBriar(11,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(36,CoveEmeraldPeony);CoveEmeraldPeony = AmberAspenBriar(11,CoveEmeraldPeony);        this.HeatherNettleOrchard = GuideNarwhalMad.HexbladePitch;
    }

    private void BuildField()
    {
CoveEmeraldPeony = AmberAspenBriar(82,CoveEmeraldPeony);CoveEmeraldPeony = PikeReed(155,CoveEmeraldPeony);        this.BreezeButterSpire = new CardinalDrink().Init(this.BreezeCoral, index => this.TapCell(index));
    }
    private BackfireMammoth OakCoral;

    private void BuildChips()
    {
int EmeraldHaven = 14160;while(EmeraldHaven!=0){switch(EmeraldHaven){case 72601:        for (int OpalMeadow = 0; OpalMeadow < QuartzSapphire; OpalMeadow++)
        {
            RectTransform MagnoliaBell = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{12, 14, 89, 151}) + OpalMeadow.ToString(), GuideNarwhalMad.ChipX(OpalMeadow), GuideNarwhalMad.FragmovieRule,
                GuideNarwhalMad.CompassroseSteelheartRare, GuideNarwhalMad.PortcullisAnkh);
            this.CopperSand[OpalMeadow] = MagnoliaBell;
            this.OliveKestrel[OpalMeadow] = ChaliceKiltSeam.Plate(MagnoliaBell, ChaliceKiltSeam.EnginePlate(), ConstantRespect.DenialDisease, AmountSpellbook.VerseVial);
            RectTransform DaisyMagnoliaSorrel = ChaliceKiltSeam.At(MagnoliaBell, global::SolutionPlanet.DcxP(new byte[]{12, 14, 89, 151, 100, 83, 128, 119, 198, 129, 174}), GuideNarwhalMad.CompassroseSteelheartRare* 0.5f, 54f, GuideNarwhalMad.CompassroseSteelheartRare- 16f, 68f);
            ChaliceKiltSeam.Label(DaisyMagnoliaSorrel, this.Font(), this.OakCoral.BladeVigil.MaskCompound[OpalMeadow].Caption(), GuideNarwhalMad.MyselfDifferSmile- 4f, ConstantRespect.SorcererGiantTrequartista);
            RectTransform OasisMoss = ChaliceKiltSeam.At(MagnoliaBell, global::SolutionPlanet.DcxP(new byte[]{12, 14, 89, 151, 100, 93, 133, 109, 219}), GuideNarwhalMad.CompassroseSteelheartRare* 0.5f, 118f, GuideNarwhalMad.CompassroseSteelheartRare- 16f, 44f);
            this.LarchPalmCardinal[OpalMeadow] = ChaliceKiltSeam.Label(OasisMoss, this.Font(), "", GuideNarwhalMad.MyselfDifferSmile- 2f, ConstantRespect.BorderlandMipmapGloom);
        }
EmeraldHaven=0;break;default:EmeraldHaven=0;break;case 14160:CoveEmeraldPeony = GroveCliffAnvil(69,CoveEmeraldPeony);EmeraldHaven=72601;break;}}    }

    /// <summary>Bank the attempt and show the result card. The flag is set FIRST, so a
    /// second route into this method - the meter reaching zero on the same frame a key was
    /// pressed - cannot pay the attempt twice.</summary>
    private void Finish()
    {
CoveEmeraldPeony = AmberAspenBriar(244,CoveEmeraldPeony);        if (this.KestrelSunsetNightshade)
        {
            return;
        }

        this.KestrelSunsetNightshade = true;
        this.RampartManabarTerrace= true;
        if (this.CloveEvergreenDelta != null)
        {
            this.CloveEvergreenDelta.Hide();
        }

        ToneStamina MarigoldMagnoliaLinden = ToneStamina.PrizeHalfspace;
        if (MarigoldMagnoliaLinden == null)
        {
            return;
        }

        MarigoldMagnoliaLinden.RecordRun(this.OakCoral);
        MarigoldMagnoliaLinden.OpenResult();
    }

    private readonly Image[] OliveKestrel = new Image[QuartzSapphire];

    // -- the pause card ----------------------------------------------------------------------------

    private void OpenPause()
    {
CoveEmeraldPeony = FlintCedar(60,CoveEmeraldPeony);        if (this.CloveEvergreenDelta == null || this.KestrelSunsetNightshade)
        {
            return;
        }

        this.RampartManabarTerrace= true;
        string DuneElm = global::SolutionPlanet.DcxP(new byte[]{27, 46, 117, 199, 99, 115, 169, 79, 230, 169, 136, 155, 247, 185, 140, 100, 236, 221, 176, 94, 20, 130, 24, 118, 131, 218, 160, 62, 195, 74}) + Mathf.CeilToInt(this.OakCoral.HazelFishDefense).ToString() +
                      GuideNarwhalMad.TonightSoupInsure+ this.OakCoral.PainMmrReflect.ToString() + global::SolutionPlanet.DcxP(new byte[]{111, 41, 118, 199}) + GuideNarwhalMad.TreasureKnife.ToString() + global::SolutionPlanet.DcxP(new byte[]{111, 53, 100, 162, 119, 97, 208, 80, 230, 169, 142, 138, 147, 218, 143, 109, 233});
        this.CloveEvergreenDelta.Show(global::SolutionPlanet.DcxP(new byte[]{10, 62, 96, 162, 99, 123, 164, 74, 224, 160, 224, 159, 150, 175, 147, 110, 235}), DuneElm,
            new string[] { global::SolutionPlanet.DcxP(new byte[]{29, 35, 99, 178, 106, 119}), global::SolutionPlanet.DcxP(new byte[]{10, 40, 116, 199, 98, 106, 160, 70, 235, 167, 148, 134, 152, 180}) }, choice => this.HandlePause(choice));
    }

    private void ArmHooks()
    {
CoveEmeraldPeony = AmberAspenBriar(76,CoveEmeraldPeony);CoveEmeraldPeony = CliffReed(8,CoveEmeraldPeony);CoveEmeraldPeony = CliffReed(67,CoveEmeraldPeony);        this.BurrowWalnutTwilight = () => this.HandleBack();
        this.SpruceWavyTundra = () => this.NotePress();
        ToneStamina PrairieAmber = ToneStamina.PrizeHalfspace;
        if (PrairieAmber != null)
        {
            PrairieAmber.SetBackHook(this.BurrowWalnutTwilight);
        }

        TopicMerchantGlaze LotusVermilion = TopicMerchantGlaze.WorthCoinHerb;
        if (LotusVermilion != null)
        {
            LotusVermilion.ElixirPod= this.SpruceWavyTundra;
        }
    }
    private const float SpruceSnow = 440f;

    private void ConfirmCell(int index,int act)
    {
global::UnityEngine.RectTransform RapidClove = default;int TrellisRidge = 83305;while(TrellisRidge!=0){switch(TrellisRidge){case 28037:CoveEmeraldPeony = AmberAspenBriar(22,CoveEmeraldPeony);TrellisRidge=87886;break;case 57389:
        if (act == BackfireMammoth.ActProbe)
        {
            this.PlayPunch(0.1f,RapidClove);
        }
TrellisRidge=0;break;case 87886:RapidClove=this.BreezeButterSpire.Cell(index);TrellisRidge=62794;break;default:TrellisRidge=0;break;case 83305:CoveEmeraldPeony = PikeReed(237,CoveEmeraldPeony);TrellisRidge=69397;break;case 62794:        if (act == BackfireMammoth.ActRidge)
        {
            this.PlayRidge();
            return;
        }
TrellisRidge=57389;break;case 69397:CoveEmeraldPeony = GroveCliffAnvil(142,CoveEmeraldPeony);TrellisRidge=28037;break;}}    }
    private bool RampartManabarTerrace    {
        get { CoveEmeraldPeony = AmberAspenBriar(151,CoveEmeraldPeony);return CriticStranger.OysterDawnButter.ContainsKey(global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 160, 70, 95, 149, 85, 198, 139, 183, 225, 191, 159, 172, 79})) ? CriticStranger.OysterDawnButter[global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 160, 70, 95, 149, 85, 198, 139, 183, 225, 191, 159, 172, 79})] : false; }
        set { int SlateBreezeSage = 38518;while(SlateBreezeSage!=0){switch(SlateBreezeSage){default:SlateBreezeSage=0;break;case 38518:CoveEmeraldPeony = GroveCliffAnvil(10,CoveEmeraldPeony);SlateBreezeSage=9168;break;case 9168:CriticStranger.OysterDawnButter[global::SolutionPlanet.DcxP(new byte[]{6, 21, 73, 160, 70, 95, 149, 85, 198, 139, 183, 225, 191, 159, 172, 79})] = value; SlateBreezeSage=0;break;}}}
    }

    private void PlayDrill(int index)
    {
CoveEmeraldPeony = GroveCliffAnvil(146,CoveEmeraldPeony);        RectTransform HavenLichenBirch = this.BreezeButterSpire.Hole(index);
        if (HavenLichenBirch == null || StylusCrisp.RevealRecognize)
        {
            return;
        }

        this.StartCoroutine(ChaliceKiltSeam.Open(HavenLichenBirch, GuideNarwhalMad.DinghyFramerate));
    }
    private float HeatherNettleOrchard;
    private FadeSakeUpgrade OysterPlum;

    private System.Action BurrowWalnutTwilight;

    private void WalkOut()
    {
CoveEmeraldPeony = MicaHollowUmbra(39,CoveEmeraldPeony);CoveEmeraldPeony = AmberAspenBriar(172,CoveEmeraldPeony);        if (this.KestrelSunsetNightshade)
        {
            return;
        }

        this.OakCoral.WalkOut();
        this.Finish();
    }
    private FadeSakeUpgrade BlossomWavyCherry;

    private void BuildStatus()
    {
CoveEmeraldPeony = PikeReed(140,CoveEmeraldPeony);        RectTransform VioletLaurel = ChaliceKiltSeam.At(this.BreezeCoral, global::SolutionPlanet.DcxP(new byte[]{28, 18, 81, 147, 82, 65}), GuideNarwhalMad.FlareWaxFable, GuideNarwhalMad.PaperFullauto,
            GuideNarwhalMad.BrightBasalt, 52f);
        ChaliceKiltSeam.Label(VioletLaurel, this.Font(), global::SolutionPlanet.DcxP(new byte[]{27, 35, 99, 179, 7, 0, 208, 35, 143, 170, 146, 134, 155, 182, 224, 29, 143, 182, 176, 90, 6, 240, 27, 19, 253, 190, 196, 62, 206, 38, 73, 156, 7, 50, 16, 199, 7, 31, 208, 35, 143, 175, 224, 157, 158, 190, 135, 110, 143, 213, 223, 68, 19, 241, 112, 1, 250}),
            GuideNarwhalMad.MyselfDifferSmile, ConstantRespect.BorderlandMipmapGloom);
    }

    private Image MallowCedarSapphire;
}
