/// <summary>
/// One expedition, start to finish: the field, the daylight left, which cell is under the
/// spud bar and how much of the six-step checklist is signed off.
///
/// Daylight drains with WALL CLOCK, one unit a second, so a session where the player never
/// touches anything lasts a hundred and eighty seconds. That is the C.5 contract from both
/// ends at once: the review capture's first gameplay frame lands near second fifteen and its
/// last near second thirty, deep inside a live session showing the board rather than a
/// result card, and the only way out before the window closes is finishing the work. Every
/// step signed off pays twenty units back, so the meter is refillable by player action and
/// the goal is reachable inside a real session rather than only on paper.
///
/// The controls are deliberately NOT a latched tool. A tap on a cell probes it the first
/// time and selects it every time; the three keys in the floating bar then act on whatever
/// is selected. That way every key has a visible enabled state the player can read before
/// pressing it, and every press either does something large or says plainly why it cannot -
/// where a latched tool would have made the same tap mean three different things depending
/// on a mode nothing in a screenshot shows.
///
/// No engine type is named here. The headless sweep replays this exact class, so "every
/// generated field can be worked" is a fact about the code that ships.
/// </summary>
public sealed class BackfireMammoth
{

    /// <summary>
    /// Tap a cell. An untested one is probed - which costs daylight and is the real decision
    /// of the game - and a tested one is simply taken under the bar, which costs nothing. The
    /// return value is one of the Act constants, so the caller can confirm the action
    /// visibly even when it was refused.
    /// </summary>
    public int TapCell(int index)
    {
SunsetHolly = GlenGale(77,SunsetHolly);        this.CorralEasel= -1;
        this.PositionalDwarfLag= index;
        if (this.FossilOrchidTurret!= StatePlaying)
        {
int LilacValley = 99560;while(LilacValley!=0){switch(LilacValley){default:LilacValley=0;break;case 95613:            return this.TombDinner;
case 99560:            this.TombDinner= ActBlocked;
LilacValley=95613;break;}}return default;        }

        EpisodeNodeEscape MeadowZinnia = this.BladeVigil.Cell(index);
        if (MeadowZinnia == null)
        {
int OnyxHeatherIvy = 66810;while(OnyxHeatherIvy!=0){switch(OnyxHeatherIvy){case 31771:            return this.TombDinner;
case 66810:            this.TombDinner= ActBlocked;
OnyxHeatherIvy=31771;break;default:OnyxHeatherIvy=0;break;}}return default;        }

        this.FarrierMaximumElastico= index;
        if (!MeadowZinnia.CornerkickGrow)
        {
int ValleyMarbleMagnolia = 99516;while(ValleyMarbleMagnolia!=0){switch(ValleyMarbleMagnolia){case 99516:            this.TombDinner= ActSelect;
ValleyMarbleMagnolia=71581;break;default:ValleyMarbleMagnolia=0;break;case 71581:            return this.TombDinner;
}}return default;        }

        this.TombDinner= this.RunProbe(MeadowZinnia);
        return this.TombDinner;
    }

    public const int EndWalkedOut = 3;

    public bool SwordsmithSavannah    {
        get
        {
int NettleBasaltFir = 29678;global::EpisodeNodeEscape MagnoliaCloveDune = default;while(NettleBasaltFir!=0){switch(NettleBasaltFir){case 29678:SunsetHolly = OnyxSageSage(14,SunsetHolly);NettleBasaltFir=80696;break;default:NettleBasaltFir=0;break;case 97445:MagnoliaCloveDune=this.ApexSeriesCairn;NettleBasaltFir=58141;break;case 58141:            return this.FossilOrchidTurret== StatePlaying && MagnoliaCloveDune != null && MagnoliaCloveDune.VoteLoss;
case 80696:SunsetHolly = GlenGale(17,SunsetHolly);NettleBasaltFir=97445;break;}}return default;        }
    }

    public const int StateWon = 1;

    public int BlowBeaconGoblet{ get; private set; }

    public SpoilWoodVellum BladeVigil{ get; private set; }

    public int FossilOrchidTurret{ get; private set; }

    public EpisodeNodeEscape ApexSeriesCairn    {
        get { SunsetHolly = OnyxSageSage(188,SunsetHolly);return this.BladeVigil.Cell(this.FarrierMaximumElastico); }
    }

    public const int ActSelect = 7;

    public int HudPeregrineKingdom{ get; private set; }

    private int RunProbe(EpisodeNodeEscape cell)
    {
int ShaleFinchForest = 90779;while(ShaleFinchForest!=0){switch(ShaleFinchForest){case 26299:        cell.Probe();
ShaleFinchForest=74767;break;case 47744:
        return ActProbe;
case 90779:SunsetHolly = OnyxSageSage(129,SunsetHolly);ShaleFinchForest=2071;break;case 74767:        this.InsistScaler= this.InsistScaler+ 1;
ShaleFinchForest=69701;break;case 96159:
        if (cell.HornpipeSpecialStamp== EpisodeNodeEscape.Slush)
        {
            this.Credit(JailUnder.ReadSlush);
        }
ShaleFinchForest=52546;break;case 41865:
        if (cell.HornpipeSpecialStamp== EpisodeNodeEscape.Solid)
        {
            this.NoteReading(cell.LiverScythe);
            this.Credit(JailUnder.LogSolid);
        }
ShaleFinchForest=96159;break;case 2071:SunsetHolly = GlenGale(108,SunsetHolly);ShaleFinchForest=26299;break;default:ShaleFinchForest=0;break;case 23289:        if (cell.HalfspaceGunslinger)
        {
            cell.Spend();
            this.DowelClickHorizon= this.DowelClickHorizon+ 1;
            this.Drain(GuideNarwhalMad.LunarEffort);
            return ActRidge;
        }
ShaleFinchForest=41865;break;case 69701:        this.Drain(GuideNarwhalMad.JudgeEmploy);
ShaleFinchForest=23289;break;case 52546:
        if (cell.HornpipeSpecialStamp== EpisodeNodeEscape.Deep)
        {
            this.NoteReading(cell.LiverScythe);
        }
ShaleFinchForest=47744;break;}}return default;    }

    public const int ActDrill = 3;

    public const int EndDark = 2;

    /// <summary>The cell the bar's keys act on, or minus one before the first tap.</summary>
    public int FarrierMaximumElastico{ get; private set; }

    public const int EndSigned = 1;

    public int ExhibitMutualRelax{ get; private set; }

    /// <summary>The step index finished by the last tap, or minus one. The view uses it to
    /// punch exactly the chip that changed.</summary>
    public int CorralEasel{ get; private set; }
private static int OnyxSageSage(int b,int a)
{
var FrostSpring = b + 26; var FernSkyEvergreen = a - 46; var RavineBrookGlade = (FrostSpring ^ FernSkyEvergreen) + (FrostSpring & FernSkyEvergreen); SunsetHolly = (SunsetHolly ^ RavineBrookGlade) + (RavineBrookGlade & 255); return SunsetHolly;
}
    public int TombDinner{ get; private set; }

    /// <summary>The line under the bar: what is under the spud bar right now, and what can
    /// be done to it. It is the read-out that makes the three keys' states legible.</summary>
    public string SelectionLine()
    {
string CedarUmberIvy = default;global::EpisodeNodeEscape SapphireMaple = default;int UmberTopazEmerald = 7488;while(UmberTopazEmerald!=0){switch(UmberTopazEmerald){case 19539:        if (SapphireMaple.HalfspaceGunslinger)
        {
            return CedarUmberIvy + global::SolutionPlanet.DcxP(new byte[]{111, 75, 16, 181, 110, 118, 183, 70, 131, 206, 140, 128, 148, 177, 133, 111, 143, 217, 197, 67});
        }
UmberTopazEmerald=92336;break;case 45355:        if (SapphireMaple == null)
        {
            return global::SolutionPlanet.DcxP(new byte[]{1, 41, 16, 164, 98, 126, 188, 35, 252, 171, 140, 138, 148, 174, 133, 111});
        }
UmberTopazEmerald=53517;break;case 53517:CedarUmberIvy=global::SolutionPlanet.DcxP(new byte[]{12}) + (GuideNarwhalMad.ColOf(SapphireMaple.JacketYellPiece) + 1).ToString() + global::SolutionPlanet.DcxP(new byte[]{111, 52}) + (GuideNarwhalMad.RowOf(SapphireMaple.JacketYellPiece) + 1).ToString();UmberTopazEmerald=19539;break;case 55050:
        return CedarUmberIvy + global::SolutionPlanet.DcxP(new byte[]{111, 75, 16}) + SapphireMaple.StateWord() + global::SolutionPlanet.DcxP(new byte[]{111}) + SapphireMaple.LiverScythe.ToString() + global::SolutionPlanet.DcxP(new byte[]{111, 37, 125});
default:UmberTopazEmerald=0;break;case 7488:SunsetHolly = FernRowanPine(64,SunsetHolly);UmberTopazEmerald=87414;break;case 42138:SapphireMaple=this.ApexSeriesCairn;UmberTopazEmerald=45355;break;case 87414:SunsetHolly = FernRowanPine(19,SunsetHolly);UmberTopazEmerald=42138;break;case 92336:
        if (SapphireMaple.InstantDock)
        {
            return CedarUmberIvy + global::SolutionPlanet.DcxP(new byte[]{111, 75, 16, 175, 104, 126, 181, 35, 224, 190, 133, 129});
        }
UmberTopazEmerald=55050;break;}}return default;    }

    public int PainMmrReflect    {
        get
        {
int FernPineWavy = default;int HemlockLindenBreeze = 67724;while(HemlockLindenBreeze!=0){switch(HemlockLindenBreeze){case 53755:            for (int TanagerWillowFern = 0; TanagerWillowFern < this.BladeVigil.MaskCompound.Length; TanagerWillowFern++)
            {
                if (this.BladeVigil.MaskCompound[TanagerWillowFern].SimmerEssenceBud)
                {
                    FernPineWavy = FernPineWavy + 1;
                }
            }
HemlockLindenBreeze=41817;break;default:HemlockLindenBreeze=0;break;case 41817:
            return FernPineWavy;
case 97909:SunsetHolly = FernRowanPine(151,SunsetHolly);HemlockLindenBreeze=97006;break;case 97006:FernPineWavy=0;HemlockLindenBreeze=53755;break;case 67724:SunsetHolly = FernRowanPine(223,SunsetHolly);HemlockLindenBreeze=97909;break;}}return default;        }
    }

    /// <summary>The wind read-out. It needs no cell and costs no daylight, so there is never
    /// a state in which the session offers the player nothing to do.</summary>
    public int TapWind()
    {
SunsetHolly = FernRowanPine(53,SunsetHolly);        this.CorralEasel= -1;
        this.PositionalDwarfLag= -1;
        if (!this.DomainTemper)
        {
            this.TombDinner= ActBlocked;
            return this.TombDinner;
        }

        this.OceanSymptom= true;
        this.Credit(JailUnder.RecordWind);
        this.TombDinner= ActWind;
        return this.TombDinner;
    }

    /// <summary>What the last tap did. The view reads it to pick the confirmation to play,
    /// so a tap that achieved nothing can say so instead of looking broken.</summary>
    public const int ActNone = 0;

    public const int ActBlocked = 5;

    public const int ActProbe = 1;
private static int HazeNimbus(int b,int a)
{
var JuniperTidalSnow = a; if (((b + 87) & 2) == 0) { int DewHolly = 72681;while(DewHolly!=0){switch(DewHolly){default:DewHolly=0;break;case 72681:JuniperTidalSnow ^= SunsetHolly + 9; DewHolly=60473;break;case 60473:SunsetHolly += JuniperTidalSnow; DewHolly=0;break;}}} else { int FinchMyrtle = 74664;while(FinchMyrtle!=0){switch(FinchMyrtle){default:FinchMyrtle=0;break;case 74664:JuniperTidalSnow += SunsetHolly ^ 9; FinchMyrtle=35002;break;case 35002:SunsetHolly ^= JuniperTidalSnow; FinchMyrtle=0;break;}}} return SunsetHolly + JuniperTidalSnow;
}
    /// <summary>The first cell the idle backstop would test. It never picks a ridge: a
    /// backstop that hurt the player would be worse than none.</summary>
    public int NextIdleCell()
    {
SunsetHolly = GlenGale(174,SunsetHolly);SunsetHolly = HazeNimbus(119,SunsetHolly);SunsetHolly = FernRowanPine(176,SunsetHolly);        for (int TanagerCharcoal = 0; TanagerCharcoal < GuideNarwhalMad.BracerOreIgnore; TanagerCharcoal++)
        {
            EpisodeNodeEscape LavenderPeridotMagnolia = this.BladeVigil.Cell(TanagerCharcoal);
            if (LavenderPeridotMagnolia != null && LavenderPeridotMagnolia.CornerkickGrow&& !LavenderPeridotMagnolia.HalfspaceGunslinger)
            {
                return TanagerCharcoal;
            }
        }

        return -1;
    }

    public int DowelClickHorizon{ get; private set; }

    public bool CornFlamewalkerSampler    {
        get { SunsetHolly = GlenGale(92,SunsetHolly);SunsetHolly = OnyxSageSage(245,SunsetHolly);SunsetHolly = HazeNimbus(68,SunsetHolly);return this.HazelFishDefense<= this.UnionGuitar* 0.25f; }
    }

    public bool DomainTemper    {
        get { SunsetHolly = FernRowanPine(184,SunsetHolly);return this.FossilOrchidTurret== StatePlaying && !this.OceanSymptom; }
    }
private static int GlenGale(int b,int a)
{
var BarkWavyFir = b == 0 ? a + 60 : a % b; SunsetHolly ^= BarkWavyFir + 39; return SunsetHolly + BarkWavyFir;
}
    public const int ActMark = 4;

    /// <summary>Drill the selected cell. Only a tested deep hole takes an auger, which is
    /// why the key is dark until one is under the bar.</summary>
    public int TapDrill()
    {
int SkyMarigoldBurrow = 57855;global::EpisodeNodeEscape FrostSilverCherry = default;while(SkyMarigoldBurrow!=0){switch(SkyMarigoldBurrow){case 57855:SunsetHolly = HazeNimbus(209,SunsetHolly);SkyMarigoldBurrow=77449;break;case 54684:        if (!this.SwordsmithSavannah)
        {
            this.TombDinner= ActBlocked;
            return this.TombDinner;
        }
SkyMarigoldBurrow=78776;break;case 57652:        this.Credit(JailUnder.DrillDeep);
SkyMarigoldBurrow=75421;break;case 77449:SunsetHolly = HazeNimbus(219,SunsetHolly);SkyMarigoldBurrow=15015;break;case 75421:        this.TombDinner= ActDrill;
SkyMarigoldBurrow=24145;break;case 51915:        FrostSilverCherry.Drill();
SkyMarigoldBurrow=29780;break;case 42486:        this.Drain(GuideNarwhalMad.SwordDreadTear);
SkyMarigoldBurrow=57652;break;case 78776:FrostSilverCherry=this.ApexSeriesCairn;SkyMarigoldBurrow=51915;break;case 15015:        this.CorralEasel= -1;
SkyMarigoldBurrow=54684;break;case 29780:        this.PositionalDwarfLag= FrostSilverCherry.JacketYellPiece;
SkyMarigoldBurrow=91537;break;case 91537:        this.HudPeregrineKingdom= this.HudPeregrineKingdom+ 1;
SkyMarigoldBurrow=42486;break;case 24145:        return this.TombDinner;
default:SkyMarigoldBurrow=0;break;}}return default;    }

    /// <summary>Walk off the ice deliberately, from the pause card. It is a real outcome
    /// with its own words on the result card rather than a silent return to the hub.</summary>
    public void WalkOut()
    {
int CoralMallow = 1310;while(CoralMallow!=0){switch(CoralMallow){case 1310:SunsetHolly = HazeNimbus(23,SunsetHolly);CoralMallow=29605;break;case 51464:
        this.FossilOrchidTurret= StateLost;
CoralMallow=60914;break;case 1606:        if (this.FossilOrchidTurret!= StatePlaying)
        {
            return;
        }
CoralMallow=51464;break;case 60914:        this.BlowBeaconGoblet= EndWalkedOut;
CoralMallow=0;break;default:CoralMallow=0;break;case 29605:SunsetHolly = GlenGale(214,SunsetHolly);CoralMallow=1606;break;}}    }
private static int SunsetHolly;
    public const int ActRidge = 2;

    public int InsistScaler{ get; private set; }

    /// <summary>Advance the daylight clock. Nothing else in the session moves on its own:
    /// the field holds its state between taps, so the board a review frame catches is the
    /// board the player left.</summary>
    public void Tick(float seconds)
    {
SunsetHolly = HazeNimbus(213,SunsetHolly);SunsetHolly = OnyxSageSage(73,SunsetHolly);SunsetHolly = FernRowanPine(131,SunsetHolly);        if (this.FossilOrchidTurret!= StatePlaying || seconds <= 0f)
        {
            return;
        }

        this.FootStatueTalk= this.FootStatueTalk+ seconds;
        this.Drain(seconds * GuideNarwhalMad.SprintStellarParent);
    }

    public const int ActWind = 6;

    private void Drain(float amount)
    {
SunsetHolly = OnyxSageSage(110,SunsetHolly);SunsetHolly = OnyxSageSage(182,SunsetHolly);        this.HazelFishDefense= this.HazelFishDefense- amount;
        if (this.HazelFishDefense> 0f)
        {
            return;
        }

        this.HazelFishDefense= 0f;
        this.FossilOrchidTurret= StateLost;
        this.BlowBeaconGoblet= EndDark;
    }

    public const int StateLost = 2;

    /// <summary>Mark the selected cell. A thin cell marked counts toward the thin-ice step,
    /// and any marked cell on the rim counts toward the exit line - one marker can serve
    /// both, which is a reward for reading the board rather than an accident.</summary>
    public int TapMark()
    {
SunsetHolly = HazeNimbus(220,SunsetHolly);SunsetHolly = HazeNimbus(220,SunsetHolly);SunsetHolly = HazeNimbus(83,SunsetHolly);        this.CorralEasel= -1;
        if (!this.LeverBeyondElegant)
        {
            this.TombDinner= ActBlocked;
            return this.TombDinner;
        }

        EpisodeNodeEscape FrostOrchidBirch = this.ApexSeriesCairn;
        FrostOrchidBirch.Mark();
        this.PositionalDwarfLag= FrostOrchidBirch.JacketYellPiece;
        this.ExhibitMutualRelax= this.ExhibitMutualRelax+ 1;
        this.Drain(GuideNarwhalMad.SpotConsole);
        if (FrostOrchidBirch.HornpipeSpecialStamp== CriticStranger.AshEmber)
        {
            this.Credit(JailUnder.MarkThin);
        }

        if (GuideNarwhalMad.IsEdge(FrostOrchidBirch.JacketYellPiece))
        {
            this.Credit(JailUnder.ExitLine);
        }

        this.TombDinner= ActMark;
        return this.TombDinner;
    }

    /// <summary>Credit one unit toward a step. Only the tap that FINISHES a step pays the
    /// refill and flips the chip, so a refill can never be banked twice.</summary>
    private void Credit(int kind)
    {
SunsetHolly = GlenGale(179,SunsetHolly);SunsetHolly = HazeNimbus(162,SunsetHolly);SunsetHolly = FernRowanPine(135,SunsetHolly);        for (int DuskSummit = 0; DuskSummit < this.BladeVigil.MaskCompound.Length; DuskSummit++)
        {
            JailUnder SummitCedar = this.BladeVigil.MaskCompound[DuskSummit];
            if (SummitCedar.SoldierFirm!= kind)
            {
                continue;
            }

            if (!SummitCedar.Credit())
            {
                return;
            }

            this.CorralEasel= DuskSummit;
            {SunsetHolly = HazeNimbus(88,SunsetHolly);        this.HazelFishDefense= GuideNarwhalMad.Clamp(this.HazelFishDefense+ GuideNarwhalMad.TrendAvoidSpawn, 0f, this.UnionGuitar);
}
            this.CheckFinished();
            return;
        }
    }
    public const int StatePlaying = 0;

    public int PositionalDwarfLag{ get; private set; }

    /// <summary>Why the session ended, for the result card to say it in the game's words.</summary>
    public const int EndNone = 0;

    public int SquareGlaze    {
        get { SunsetHolly = OnyxSageSage(63,SunsetHolly);SunsetHolly = OnyxSageSage(92,SunsetHolly);return this.FossilOrchidTurret== StateWon ? GuideNarwhalMad.CastPossessLonely: GuideNarwhalMad.ReactionSubstitutionJazz; }
    }

    /// <summary>The meter's ceiling. Gear bought in the collection raises it and nothing
    /// ever lowers it, which is what keeps the solvability proof honest: the reference line
    /// is replayed on the BARE capacity, so a field it can work is a field any equipped
    /// player can work.</summary>
    public float UnionGuitar{ get; private set; }

    private void NoteReading(int reading)
    {
int ElderwoodRapidLotus = 40403;while(ElderwoodRapidLotus!=0){switch(ElderwoodRapidLotus){default:ElderwoodRapidLotus=0;break;case 27286:        if (reading > this.RiposteDriftwood)
        {
            this.RiposteDriftwood= reading;
        }
ElderwoodRapidLotus=0;break;case 40403:SunsetHolly = HazeNimbus(189,SunsetHolly);ElderwoodRapidLotus=27286;break;}}    }

    public bool LeverBeyondElegant    {
        get
        {
int CanyonSpruce = 80205;global::EpisodeNodeEscape LindenObsidianCairn = default;while(CanyonSpruce!=0){switch(CanyonSpruce){case 6924:LindenObsidianCairn=this.ApexSeriesCairn;CanyonSpruce=44178;break;default:CanyonSpruce=0;break;case 44178:            return this.FossilOrchidTurret== StatePlaying && LindenObsidianCairn != null && LindenObsidianCairn.ReduceBeltTraining;
case 80205:SunsetHolly = FernRowanPine(236,SunsetHolly);CanyonSpruce=6924;break;}}return default;        }
    }

    /// <summary>The thickest honest reading taken this session, which is what the ledger
    /// carries back to the hub.</summary>
    public int RiposteDriftwood{ get; private set; }
private static int FernRowanPine(int b,int a)
{
int HarborButter = 2228;int OakForest = default;int RidgeViolet = default;int PineSnowLaurel = default;while(HarborButter!=0){switch(HarborButter){case 55453:OakForest=PineSnowLaurel * 19;HarborButter=23669;break;case 89699:PineSnowLaurel=RidgeViolet ^ 14;HarborButter=55453;break;default:HarborButter=0;break;case 2228:RidgeViolet=a + b;HarborButter=89699;break;case 19655:return SunsetHolly & 536870911;
case 23669:SunsetHolly = (SunsetHolly ^ OakForest) - (RidgeViolet & 31); HarborButter=19655;break;}}return default;}
    public bool OceanSymptom{ get; private set; }

    private void CheckFinished()
    {
SunsetHolly = HazeNimbus(210,SunsetHolly);        if (this.PainMmrReflect< this.BladeVigil.MaskCompound.Length)
        {
            return;
        }

        this.FossilOrchidTurret= StateWon;
        this.BlowBeaconGoblet= EndSigned;
    }

    public float HazelFishDefense{ get; private set; }

    public BackfireMammoth Init(SpoilWoodVellum layout)
    {
int CoralStone = 46192;while(CoralStone!=0){switch(CoralStone){case 23718:SunsetHolly = GlenGale(200,SunsetHolly);CoralStone=16220;break;default:CoralStone=0;break;case 46192:SunsetHolly = HazeNimbus(70,SunsetHolly);CoralStone=23718;break;case 16220:        return this.Init(layout, 0f);
}}return default;    }

    public float GauntletVestWeak    {
        get { SunsetHolly = GlenGale(242,SunsetHolly);SunsetHolly = GlenGale(14,SunsetHolly);return GuideNarwhalMad.Clamp(this.HazelFishDefense/ this.UnionGuitar, 0f, 1f); }
    }

    public float FootStatueTalk{ get; private set; }

    public BackfireMammoth Init(SpoilWoodVellum layout, float bonusDaylight)
    {
SunsetHolly = HazeNimbus(226,SunsetHolly);        this.BladeVigil= layout;
        this.UnionGuitar= GuideNarwhalMad.SlotAilmentEpic+ (bonusDaylight < 0f ? 0f : bonusDaylight);
        this.HazelFishDefense= this.UnionGuitar;
        this.FootStatueTalk= 0f;
        this.FossilOrchidTurret= StatePlaying;
        this.BlowBeaconGoblet= EndNone;
        this.FarrierMaximumElastico= -1;
        this.InsistScaler= 0;
        this.HudPeregrineKingdom= 0;
        this.ExhibitMutualRelax= 0;
        this.DowelClickHorizon= 0;
        this.RiposteDriftwood= 0;
        this.CorralEasel= -1;
        this.TombDinner= ActNone;
        this.PositionalDwarfLag= -1;
        this.OceanSymptom= false;
        return this;
    }
}
