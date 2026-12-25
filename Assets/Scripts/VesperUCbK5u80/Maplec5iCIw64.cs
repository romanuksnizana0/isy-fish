using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based screen
/// switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the splash ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive a single panel - which pin the next
/// expedition opens, how the last one ended, and what the hub should say when it is next
/// shown - because a card has to be correct on the very first frame anyone sees of it,
/// which means it must be filled before it is shown.
/// </summary>
public sealed class LarchSapphire : MonoBehaviour
{

    public void BasaltWillow()
    {
int PeachPeony = 90327;while(PeachPeony!=0){switch(PeachPeony){case 91973:JayValleyViolet = RosewoodGarnetEvergreen(137,JayValleyViolet);PeachPeony=57182;break;default:PeachPeony=0;break;case 90327:JayValleyViolet = DewPlum(171,JayValleyViolet);PeachPeony=91973;break;case 57182:        this.LarchCrest(this.FernCoalBreeze);
PeachPeony=0;break;}}    }
    [SerializeField] private GameObject PeonyGlen;

    public void HickoryIvory()
    {
int MarshBoulderClover = 71343;while(MarshBoulderClover!=0){switch(MarshBoulderClover){case 94301:JayValleyViolet = EmeraldOysterLavender(165,JayValleyViolet);MarshBoulderClover=42637;break;case 42637:JayValleyViolet = MintSorrel(249,JayValleyViolet);MarshBoulderClover=86235;break;default:MarshBoulderClover=0;break;case 86235:        this.LarchCrest(this.PeonyGlen);
MarshBoulderClover=0;break;case 71343:JayValleyViolet = DewPlum(171,JayValleyViolet);MarshBoulderClover=94301;break;}}    }

    private void Start()
    {
JayValleyViolet = OysterCedarQuartz(143,JayValleyViolet);        {JayValleyViolet = DewPlum(207,JayValleyViolet);JayValleyViolet = RapidSable(62,JayValleyViolet);        this.ShadowstepTale= HoneyLaurel.ThymeOasisForest(DuskMarble.SashRipNova- 1);
}
        this.VioletFinchMaple();
    }

    public int GazetteerWildcardUrge{ get; private set; }
private static int FinchSlate(int b,int a)
{
var TealBasalt = a ^ (b * 67); for (var SpruceBrook = 0; SpruceBrook < 3; SpruceBrook++) TealBasalt = (TealBasalt * 35) ^ JayValleyViolet; JayValleyViolet = TealBasalt; return TealBasalt;
}
    public bool[] InnFarrier{ get; private set; }

    public void MossAspen()
    {
JayValleyViolet = DewPlum(15,JayValleyViolet);JayValleyViolet = MintSorrel(176,JayValleyViolet);        this.LarchCrest(this.LarchCherrySable);
    }

    /// <summary>A one-shot line the hub shows as a banner the next time it opens - how an
    /// entry filed on the ledger confirms itself on the screen that shows its result.</summary>
    public string ScheduleTill{ get; private set; }
private static int RapidSable(int b,int a)
{
var TundraCharcoalZinnia = a; var AshPeach = 51 + (b & 7); while (AshPeach > 15) { TundraCharcoalZinnia = (TundraCharcoalZinnia << 1) ^ b; AshPeach -= 3; } JayValleyViolet += TundraCharcoalZinnia; return JayValleyViolet ^ AshPeach;
}private static int EmeraldOysterLavender(int b,int a)
{
var OrchardAmber = unchecked((a * 30) ^ (b * 34)); JayValleyViolet = (JayValleyViolet + (OrchardAmber >> 3)) & 1073741823; return JayValleyViolet;
}
    /// <summary>The device Back key reaches the Input System as the keyboard escape key. A
    /// screen with a card open answers it first; otherwise forward navigation returns to the
    /// hub, Back on the hub is left to the system, and the splash never answers at all -
    /// start-up belongs to the template.</summary>
    private void GroveSpire()
    {
int RosewoodIvy = 93406;while(RosewoodIvy!=0){switch(RosewoodIvy){case 22171:
        this.SilverHarbor();
RosewoodIvy=0;break;case 53312:JayValleyViolet = OysterCedarQuartz(205,JayValleyViolet);RosewoodIvy=7143;break;case 7143:JayValleyViolet = RosewoodGarnetEvergreen(146,JayValleyViolet);RosewoodIvy=33558;break;case 93406:JayValleyViolet = MintSorrel(123,JayValleyViolet);RosewoodIvy=53312;break;case 33558:        if (!this.BirchMapleDune())
        {
            return;
        }
RosewoodIvy=22171;break;default:RosewoodIvy=0;break;}}    }

    /// <summary>
    /// Bank a finished expedition and remember it for the result card. The writing happens
    /// HERE, once, rather than on the card: a card can be rebuilt, and an attempt banked
    /// twice would pay its credits and open its pin twice over.
    /// </summary>
    public void WalnutGarnet(ObsidianOnyxLotus run)
    {
JayValleyViolet = FinchSlate(247,JayValleyViolet);JayValleyViolet = RosewoodGarnetEvergreen(211,JayValleyViolet);JayValleyViolet = DewPlum(35,JayValleyViolet);        if (run == null)
        {
            return;
        }

        bool NightshadeElm = run.FossilOrchidTurret== ObsidianOnyxLotus.StateWon;
        this.LobeExact= NightshadeElm;
        this.DealAddspawnDefender= run.BlowBeaconGoblet;
        this.TruceTrumpetDefensive= run.BladeVigil.MilkTelemetryTrick;
        this.SurfPhrase= run.PainMmrReflect;
        this.OssuaryVisit= run.InsistScaler;
        this.CardNobody= run.ExhibitMutualRelax;
        this.PitMinion= run.HudPeregrineKingdom;
        this.BackfireQuest= run.DowelClickHorizon;
        this.BonfireSpurWaxseal= run.RiposteDriftwood;
        this.GazetteerWildcardUrge= run.SquareGlaze;
        this.SignBefore= run.HazelFishDefense;
        {int MarshBellBoulder = default;global::ObsidianOnyxLotus ClayFinch = default;int SnowOakWalnut = 55656;while(SnowOakWalnut!=0){switch(SnowOakWalnut){default:SnowOakWalnut=0;break;case 29778:JayValleyViolet = FinchSlate(216,JayValleyViolet);SnowOakWalnut=56788;break;case 2212:        this.InnFarrier= new bool[MarshBellBoulder];
SnowOakWalnut=83689;break;case 83689:        for (int TrellisFernAutumn = 0; TrellisFernAutumn < MarshBellBoulder; TrellisFernAutumn++)
        {
            this.EstateHappen[TrellisFernAutumn] = ClayFinch.BladeVigil.MaskCompound[TrellisFernAutumn].CloveOrchardHeather();
            this.InnFarrier[TrellisFernAutumn] = ClayFinch.BladeVigil.MaskCompound[TrellisFernAutumn].SimmerEssenceBud;
        }
SnowOakWalnut=0;break;case 55656:ClayFinch=run;SnowOakWalnut=29778;break;case 56788:JayValleyViolet = LilacEbonyRavine(5,JayValleyViolet);SnowOakWalnut=36530;break;case 89034:        this.EstateHappen= new string[MarshBellBoulder];
SnowOakWalnut=2212;break;case 36530:MarshBellBoulder=ClayFinch.BladeVigil.MaskCompound.Length;SnowOakWalnut=89034;break;}}}

        DuskMarble.NettleCobalt(run.SquareGlaze);
        if (NightshadeElm)
        {
            DuskMarble.StoneTanagerMoss(run.BladeVigil.MilkTelemetryTrick);
        }

        this.ShadowstepTale= this.ThymeOasisForest();
        this.NettleBurrowCoral(run);
    }

    /// <summary>
    /// Enter an expedition. The panel is switched OFF first even when it is already the open
    /// one, because SetActive(true) on an active object raises no OnEnable - and without
    /// that the one key every finishing player reaches, LOG AGAIN, would be dead.
    /// </summary>
    public void WillowGroveSavanna(int pin)
    {
JayValleyViolet = MintSorrel(15,JayValleyViolet);JayValleyViolet = RosewoodGarnetEvergreen(188,JayValleyViolet);JayValleyViolet = LilacEbonyRavine(214,JayValleyViolet);        this.ShadowstepTale= ObsidianNightshade.SableOnyx(pin, 0, ObsidianNightshade.VehicleJoust- 1);
        this.MentionMagmaChalk= this.MentionMagmaChalk+ 1;
        this.SpringVineHawthorn();
        this.LarchCrest(this.LarchLavender);
    }

    /// <summary>The six checklist lines of the attempt just played, and which of them were
    /// signed off. They are captured HERE rather than regenerated on the result card: the
    /// attempt counter has already moved on by then, so a second generation would describe a
    /// different field and the card would list a job nobody did.</summary>
    public string[] EstateHappen{ get; private set; }

    public void DawnMarigoldBreeze()
    {
JayValleyViolet = MintSorrel(240,JayValleyViolet);JayValleyViolet = RosewoodGarnetEvergreen(14,JayValleyViolet);        this.LarchCrest(this.CherryHemlockAsh);
    }
    [SerializeField] private GameObject FernCoalBreeze;

    /// <summary>The pin the hub's primary key opens: the first one not yet signed off.</summary>
    public int ThymeOasisForest()
    {
int CairnIvy = 14161;while(CairnIvy!=0){switch(CairnIvy){case 96245:        return HoneyLaurel.ThymeOasisForest(DuskMarble.SashRipNova- 1);
default:CairnIvy=0;break;case 14161:JayValleyViolet = EmeraldOysterLavender(177,JayValleyViolet);CairnIvy=96245;break;}}return default;    }

    public string SlateSpire()
    {
JayValleyViolet = RapidSable(202,JayValleyViolet);JayValleyViolet = RapidSable(233,JayValleyViolet);        if (this.LobeExact)
        {
            return ObsidianNightshade.PeridotCopper(this.TruceTrumpetDefensive) + global::SlateHickory.FlaxSapphire(new byte[]{111, 47, 99, 199, 104, 98, 181, 77});
        }

        if (this.DealAddspawnDefender== ObsidianOnyxLotus.EndWalkedOut)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{27, 46, 117, 199, 119, 123, 190, 35, 252, 186, 129, 150, 132, 218, 140, 100, 236, 221, 213, 83});
        }

        return global::SlateHickory.FlaxSapphire(new byte[]{11, 39, 105, 171, 110, 117, 184, 87, 143, 188, 129, 129, 247, 181, 149, 127, 143, 215, 196, 55}) + this.SurfPhrase.ToString() + global::SlateHickory.FlaxSapphire(new byte[]{111, 41, 118, 199}) + ObsidianNightshade.TreasureKnife.ToString() + global::SlateHickory.FlaxSapphire(new byte[]{111, 53, 100, 162, 119, 97});
    }

    internal void Toggle(GameObject target,GameObject panel)
    {
JayValleyViolet = RosewoodGarnetEvergreen(107,JayValleyViolet);JayValleyViolet = FinchSlate(173,JayValleyViolet);JayValleyViolet = OysterCedarQuartz(49,JayValleyViolet);        if (panel == null)
        {
            return;
        }

        bool CloverSpireSand = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != CloverSpireSand)
        {
            panel.SetActive(CloverSpireSand);
        }
    }

    public int SurfPhrase{ get; private set; }

    public int CardNobody{ get; private set; }

    private void NettleBurrowCoral(ObsidianOnyxLotus run)
    {
JayValleyViolet = EmeraldOysterLavender(66,JayValleyViolet);JayValleyViolet = LilacEbonyRavine(211,JayValleyViolet);        {
            {var NightshadeThicket = run;JayValleyViolet = FinchSlate(199,JayValleyViolet);JayValleyViolet = FinchSlate(89,JayValleyViolet);    {
        Debug.Log(global::SlateHickory.FlaxSapphire(new byte[]{20, 20, 69, 137, 122, 18, 128, 106, 193, 211}) + NightshadeThicket.BladeVigil.MilkTelemetryTrick+ global::SlateHickory.FlaxSapphire(new byte[]{111, 21, 85, 130, 67, 15}) + NightshadeThicket.BladeVigil.EnvoyIntroduce+ global::SlateHickory.FlaxSapphire(new byte[]{111, 21, 68, 130, 87, 65, 205}) + NightshadeThicket.PainMmrReflect+ global::SlateHickory.FlaxSapphire(new byte[]{111, 3, 94, 131, 78, 92, 151, 62}) + NightshadeThicket.BlowBeaconGoblet+ global::SlateHickory.FlaxSapphire(new byte[]{111, 2, 81, 158, 75, 91, 151, 107, 219, 211}) + NightshadeThicket.HazelFishDefense.ToString(global::SlateHickory.FlaxSapphire(new byte[]{127, 72, 0})));
    }
}
        }
    }

    public int BackfireQuest{ get; private set; }

    private void LarchCrest(GameObject target)
    {
VioletMyrtle();        this.Toggle(target,this.HollyStone);
        this.Toggle(target,this.LarchCherrySable);
        this.Toggle(target,this.LarchLavender);
        this.Toggle(target,this.PineTrellisCoral);
        this.Toggle(target,this.NettleSavanna);
        this.Toggle(target,this.OasisGlade);
        this.Toggle(target,this.TundraZinnia);
        this.Toggle(target,this.CherryHemlockAsh);
        this.Toggle(target,this.PeonyGlen);
        this.Toggle(target,this.FernCoalBreeze);
    }
private static int DewPlum(int b,int a)
{
int FoxgloveHarborAspen = default;int SandSage = 417;int TealFinchKestrel = default;while(SandSage!=0){switch(SandSage){case 417:TealFinchKestrel=a;SandSage=38737;break;case 38737:FoxgloveHarborAspen=24;SandSage=40360;break;case 6437:JayValleyViolet ^= TealFinchKestrel + 16; SandSage=63091;break;default:SandSage=0;break;case 40360:while (FoxgloveHarborAspen > 0) { TealFinchKestrel ^= b + FoxgloveHarborAspen; FoxgloveHarborAspen--; } SandSage=6437;break;case 63091:return JayValleyViolet;
}}return default;}    [SerializeField] private GameObject PineTrellisCoral;

    public void KestrelOrchidPeony()
    {
JayValleyViolet = MintSorrel(97,JayValleyViolet);JayValleyViolet = DewPlum(152,JayValleyViolet);JayValleyViolet = OysterCedarQuartz(88,JayValleyViolet);        this.LarchCrest(this.TundraZinnia);
    }

    public bool LobeExact{ get; private set; }

    public int BonfireSpurWaxseal{ get; private set; }

    public int PitMinion{ get; private set; }
    [SerializeField] private GameObject TundraZinnia;

    private void Update()
    {
JayValleyViolet = MintSorrel(226,JayValleyViolet);JayValleyViolet = RapidSable(191,JayValleyViolet);JayValleyViolet = EmeraldOysterLavender(181,JayValleyViolet);        this.GroveSpire();
    }

    public int OssuaryVisit{ get; private set; }
private static int MintSorrel(int b,int a)
{
int CoralCoralCoal = default;int JadeNettle = 58719;int ElderwoodObsidian = default;while(JadeNettle!=0){switch(JadeNettle){default:JadeNettle=0;break;case 8912:ElderwoodObsidian=23;JadeNettle=45432;break;case 45432:CoralCoralCoal = (CoralCoralCoal + b) * ElderwoodObsidian + 64; JadeNettle=32703;break;case 56587:return JayValleyViolet;
case 58719:CoralCoralCoal=a;JadeNettle=8912;break;case 32703:ElderwoodObsidian = (ElderwoodObsidian ^ CoralCoralCoal) & 255; JadeNettle=82534;break;case 82534:JayValleyViolet ^= CoralCoralCoal + ElderwoodObsidian; JadeNettle=56587;break;}}return default;}
    public void ShoreMarigoldTopaz(string line)
    {
JayValleyViolet = DewPlum(225,JayValleyViolet);JayValleyViolet = RosewoodGarnetEvergreen(77,JayValleyViolet);        this.ScheduleTill= line;
    }
    [SerializeField] private GameObject CherryHemlockAsh;

    public int DealAddspawnDefender{ get; private set; }

    public void VioletFinchMaple()
    {
JayValleyViolet = DewPlum(141,JayValleyViolet);JayValleyViolet = RosewoodGarnetEvergreen(38,JayValleyViolet);JayValleyViolet = DewPlum(147,JayValleyViolet);        this.LarchCrest(this.HollyStone);
    }

    public void AutumnRapidHeather()
    {
JayValleyViolet = RosewoodGarnetEvergreen(222,JayValleyViolet);JayValleyViolet = RapidSable(199,JayValleyViolet);JayValleyViolet = RosewoodGarnetEvergreen(244,JayValleyViolet);        this.LarchCrest(this.NettleSavanna);
    }
    [SerializeField] private GameObject LarchLavender;
private static int RosewoodGarnetEvergreen(int b,int a)
{
int OnyxAutumnGranite = default;int MintSeasideEmerald = default;int CoalBayDew = 54567;while(CoalBayDew!=0){switch(CoalBayDew){default:CoalBayDew=0;break;case 14277:return JayValleyViolet ^ MintSeasideEmerald;
case 54567:OnyxAutumnGranite=b;CoalBayDew=93315;break;case 6235:JayValleyViolet += (MintSeasideEmerald ^ OnyxAutumnGranite) % (35 + 2); CoalBayDew=14277;break;case 93315:MintSeasideEmerald=a + 14;CoalBayDew=99071;break;case 99071:if (MintSeasideEmerald < 0) MintSeasideEmerald = -MintSeasideEmerald; CoalBayDew=6235;break;}}return default;}
    private void SpringVineHawthorn()
    {
int SableCrest = 87404;while(SableCrest!=0){switch(SableCrest){default:SableCrest=0;break;case 34178:        this.LarchCrest(null);
SableCrest=0;break;case 87404:JayValleyViolet = EmeraldOysterLavender(104,JayValleyViolet);SableCrest=1844;break;case 1844:JayValleyViolet = FinchSlate(228,JayValleyViolet);SableCrest=34178;break;}}    }

    /// <summary>Raised every time a pin is entered again, so two attempts at one pin are
    /// two different fields rather than the same picture twice.</summary>
    public int MentionMagmaChalk{ get; private set; }
private static int JayValleyViolet;
    /// <summary>A screen with a card open answers the device Back key itself. It is set
    /// while that screen is live and cleared when it leaves, so a stale handler cannot
    /// survive it.</summary>
    public System.Action IsletPassageContest{ get; private set; }

    public float SignBefore{ get; private set; }

    /// <summary>Take the pending banner and clear it, so a confirmation is shown once.</summary>
    public string MallowTeal()
    {
int SavannaOrchid = 95562;string HollyBramble = default;while(SavannaOrchid!=0){switch(SavannaOrchid){case 95562:JayValleyViolet = EmeraldOysterLavender(88,JayValleyViolet);SavannaOrchid=34084;break;case 91831:        this.ScheduleTill= "";
SavannaOrchid=20197;break;case 20197:        return HollyBramble;
case 34084:HollyBramble=this.ScheduleTill;SavannaOrchid=91831;break;default:SavannaOrchid=0;break;}}return default;    }

    /// <summary>Drop a Back handler only when it is still the one that screen installed.
    /// Panels are toggled in a fixed order, so a screen can be switched OFF after its
    /// replacement was switched ON; an unconditional clear there would wipe the incoming
    /// screen's handler and leave the device Back key dead on it.</summary>
    public void MagnoliaTopazBoulder(System.Action hook)
    {
int LotusTopaz = 44582;while(LotusTopaz!=0){switch(LotusTopaz){case 37857:
        this.IsletPassageContest= null;
LotusTopaz=0;break;case 7272:        if (!ReferenceEquals(this.IsletPassageContest, hook))
        {
            return;
        }
LotusTopaz=37857;break;default:LotusTopaz=0;break;case 44582:JayValleyViolet = MintSorrel(16,JayValleyViolet);LotusTopaz=7272;break;}}    }

    public void VermilionOnyxOlive()
    {
int SaltAmberFir = 39864;while(SaltAmberFir!=0){switch(SaltAmberFir){case 6660:JayValleyViolet = FinchSlate(128,JayValleyViolet);SaltAmberFir=5235;break;case 5235:        this.LarchCrest(this.OasisGlade);
SaltAmberFir=0;break;default:SaltAmberFir=0;break;case 39864:JayValleyViolet = EmeraldOysterLavender(3,JayValleyViolet);SaltAmberFir=6660;break;}}    }

    /// <summary>The header of the result card, in this game's words rather than a generic
    /// win or lose.</summary>
    public string ThicketVineLaurel()
    {
JayValleyViolet = FinchSlate(181,JayValleyViolet);JayValleyViolet = FinchSlate(85,JayValleyViolet);JayValleyViolet = FinchSlate(103,JayValleyViolet);        if (this.LobeExact)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{12, 46, 117, 164, 108, 126, 185, 80, 251, 206, 147, 134, 144, 180, 133, 111, 143, 217, 214, 81});
        }

        if (this.DealAddspawnDefender== ObsidianOnyxLotus.EndWalkedOut)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{24, 39, 124, 172, 98, 118, 208, 76, 233, 168, 224, 155, 159, 191, 224, 98, 236, 211});
        }

        return global::SlateHickory.FlaxSapphire(new byte[]{24, 47, 126, 163, 104, 101, 208, 64, 227, 161, 147, 138, 147});
    }
private static int LilacEbonyRavine(int b,int a)
{
var OrchardOysterUmber = a; for (var MapleMeadowOrchid = 0; MapleMeadowOrchid < 2; MapleMeadowOrchid++) { var AzureBeechCairn = OrchardOysterUmber; OrchardOysterUmber = b ^ 10 ^ JayValleyViolet; b = AzureBeechCairn + 11; } JayValleyViolet = OrchardOysterUmber + b; return JayValleyViolet;
}
    /// <summary>The pin the expedition panel opens on when it is next shown.</summary>
    public int ShadowstepTale{ get; private set; }

    public void BoulderWalnut()
    {
int EmeraldAutumnIris = 50561;while(EmeraldAutumnIris!=0){switch(EmeraldAutumnIris){default:EmeraldAutumnIris=0;break;case 50561:JayValleyViolet = MintSorrel(58,JayValleyViolet);EmeraldAutumnIris=68805;break;case 68805:JayValleyViolet = FinchSlate(63,JayValleyViolet);EmeraldAutumnIris=16058;break;case 16058:JayValleyViolet = LilacEbonyRavine(139,JayValleyViolet);EmeraldAutumnIris=18915;break;case 18915:        this.LarchCrest(this.PineTrellisCoral);
EmeraldAutumnIris=0;break;}}    }

    private bool BirchMapleDune()
    {
JayValleyViolet = RosewoodGarnetEvergreen(146,JayValleyViolet);JayValleyViolet = DewPlum(73,JayValleyViolet);        UnityEngine.InputSystem.Keyboard HoneyVellum = UnityEngine.InputSystem.Keyboard.current;
        if (HoneyVellum == null)
        {
            return false;
        }

        return HoneyVellum.escapeKey.wasPressedThisFrame;
    }
private static int OysterCedarQuartz(int b,int a)
{
var SavannaTrellisHarbor = b; var BirchBayMint = a; BirchBayMint += SavannaTrellisHarbor & 55; SavannaTrellisHarbor ^= BirchBayMint & 16; BirchBayMint -= SavannaTrellisHarbor >> 2; JayValleyViolet = JayValleyViolet ^ BirchBayMint ^ SavannaTrellisHarbor; return JayValleyViolet;
}private void VioletMyrtle()
{
int BrookMapleGarnet = 31337;while(BrookMapleGarnet!=0){switch(BrookMapleGarnet){case 30679:    JayValleyViolet = MintSorrel(239,JayValleyViolet);
BrookMapleGarnet=64574;break;default:BrookMapleGarnet=0;break;case 31337:    JayValleyViolet = MintSorrel(33,JayValleyViolet);
BrookMapleGarnet=30679;break;case 64574:    JayValleyViolet = DewPlum(26,JayValleyViolet);
BrookMapleGarnet=0;break;}}}
    private void OnDisable()
    {
JayValleyViolet = OysterCedarQuartz(36,JayValleyViolet);JayValleyViolet = DewPlum(176,JayValleyViolet);JayValleyViolet = LilacEbonyRavine(247,JayValleyViolet);        {JayValleyViolet = DewPlum(200,JayValleyViolet);JayValleyViolet = LilacEbonyRavine(77,JayValleyViolet);JayValleyViolet = EmeraldOysterLavender(171,JayValleyViolet);        if (ReferenceEquals(PrizeHalfspace, this))
        {
PrizeHalfspace= null;
        }
}
    }

    private void OnEnable()
    {
JayValleyViolet = MintSorrel(51,JayValleyViolet);JayValleyViolet = LilacEbonyRavine(149,JayValleyViolet);        {JayValleyViolet = DewPlum(80,JayValleyViolet);JayValleyViolet = MintSorrel(11,JayValleyViolet);JayValleyViolet = MintSorrel(126,JayValleyViolet);PrizeHalfspace= this;
        this.ShadowstepTale= HoneyLaurel.ThymeOasisForest(DuskMarble.SashRipNova- 1);
        this.ScheduleTill= "";
        this.EstateHappen= new string[0];
        this.InnFarrier= new bool[0];
}
    }

    public void HickoryVellumUmber(System.Action hook)
    {
int ButterOrchidUmber = 88276;while(ButterOrchidUmber!=0){switch(ButterOrchidUmber){case 5086:        this.IsletPassageContest= hook;
ButterOrchidUmber=0;break;default:ButterOrchidUmber=0;break;case 88276:JayValleyViolet = DewPlum(167,JayValleyViolet);ButterOrchidUmber=5086;break;}}    }

    internal void SilverHarbor()
    {
JayValleyViolet = RapidSable(119,JayValleyViolet);JayValleyViolet = RapidSable(17,JayValleyViolet);JayValleyViolet = OysterCedarQuartz(200,JayValleyViolet);        if (this.HollyStone != null && this.HollyStone.activeSelf)
        {
            return;
        }

        if (this.IsletPassageContest!= null)
        {
            this.IsletPassageContest();
            return;
        }

        if (this.LarchCherrySable != null && this.LarchCherrySable.activeSelf)
        {
            return;
        }

        this.MossAspen();
    }
    [SerializeField] private GameObject OasisGlade;
    [SerializeField] private GameObject LarchCherrySable;
    [SerializeField] private GameObject NettleSavanna;

    public int TruceTrumpetDefensive{ get; private set; }

    public static LarchSapphire PrizeHalfspace{ get; private set; }
    [SerializeField] private GameObject HollyStone;
}
