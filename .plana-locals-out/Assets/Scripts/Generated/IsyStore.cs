using UnityEngine;

/// <summary>
/// Everything the ledger remembers between sessions: the entries themselves, which pins are
/// open, the best length logged of each species, which gear is owned and selected, the ice
/// credits, the daily streak and the four settings.
///
/// It is PlayerPrefs behind named accessors rather than a save file, because the record is a
/// short list of packed lines and a format of its own would need a version and a corruption
/// story to go with it. Every write flushes, so a force-stop a frame later still keeps it.
///
/// Nothing here delegates to another class's property. A wrapper whose getter merely calls
/// another getter is a nested cross-class accessor, and the obfuscator's flattening pass can
/// lift it into a decoy whose captured state comes back null - which shows up as a crash at
/// the one place the balance is read, in a build nobody can attach a debugger to.
///
/// Every read is total: a key that was never written answers with the value a fresh install
/// should show, so the first launch is an ordinary case rather than a special one.
/// </summary>
public static class StylusCrisp
{

    /// <summary>Entry zero is the NEWEST. The ledger writes to the front so the hub's
    /// last-entry card and the history strip never have to count backwards.</summary>
    public static ShelfSinglefire Entry(int index)
    {
int GraniteDawn = 65978;while(GraniteDawn!=0){switch(GraniteDawn){default:GraniteDawn=0;break;case 27604:MarigoldDune = DuneGable(32,MarigoldDune);GraniteDawn=91194;break;case 94173:
        return ShelfSinglefire.Unpack(PlayerPrefs.GetString(ElderwoodJuniperCedar + index.ToString(),global::SolutionPlanet.Dcx(new byte[]{})));
case 65978:MarigoldDune = MossRiver(79,MarigoldDune);GraniteDawn=27604;break;case 91194:        if (index < 0 || index >= ColliderFree)
        {
            return null;
        }
GraniteDawn=94173;break;}}return default;    }

    public static bool RevealRecognize    {
        get { MarigoldDune = JadeLarch(210,MarigoldDune);MarigoldDune = FernKelpEmber(161,MarigoldDune);MarigoldDune = FernKelpEmber(176,MarigoldDune);return PlayerPrefs.GetInt(CherryPineMaple, 0) == 1; }
    }
    private static readonly string CedarVellum = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 82, 92, 153, 119});

    public static int RelyTightNether    {
        get { MarigoldDune = GroveBirch(142,MarigoldDune);MarigoldDune = DuneGable(39,MarigoldDune);return PlayerPrefs.GetInt(AmberClayZinnia, InjureRiteBattle.StandardFoot); }
    }

    /// <summary>The thickest reading ever filed, which is what the hub's ice watch shows
    /// when there is nothing more recent to say.</summary>
    public static int BestIceCm()
    {
MarigoldDune = JadeLarch(217,MarigoldDune);MarigoldDune = GroveBirch(24,MarigoldDune);        int SageBeechDune = ColliderFree;
        int ShalePeach = 0;
        for (int CobaltSandLaurel = 0; CobaltSandLaurel < SageBeechDune; CobaltSandLaurel++)
        {
global::ShelfSinglefire GarnetWillowShale = default;int HarborTwilightLinden = 93810;while(HarborTwilightLinden!=0){switch(HarborTwilightLinden){default:HarborTwilightLinden=0;break;case 54543:            if (GarnetWillowShale != null && GarnetWillowShale.DonorTalentDocument> ShalePeach)
            {
                ShalePeach = GarnetWillowShale.DonorTalentDocument;
            }
HarborTwilightLinden=0;break;case 93810:GarnetWillowShale=Entry(CobaltSandLaurel);HarborTwilightLinden=54543;break;}}        }

        return ShalePeach;
    }
    private static readonly string JadeMaple = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 84, 70, 130, 102, 206, 133});

    /// <summary>The daylight the selected gear adds to a session's ceiling.</summary>
    public static float GearBonus()
    {
int RosewoodBoulder = default;int SlateOnyx = 7366;while(SlateOnyx!=0){switch(SlateOnyx){case 48299:
        return RosewoodBoulder;
case 64078:MarigoldDune = JadeLarch(182,MarigoldDune);SlateOnyx=52335;break;case 7366:MarigoldDune = MossRiver(16,MarigoldDune);SlateOnyx=64078;break;case 5966:RosewoodBoulder=0;SlateOnyx=13486;break;default:SlateOnyx=0;break;case 52335:MarigoldDune = GroveBirch(116,MarigoldDune);SlateOnyx=5966;break;case 13486:        for (int AspenKestrel = 0; AspenKestrel < ArrowheadClearanceSurvive.SlotCount; AspenKestrel++)
        {
            RosewoodBoulder = RosewoodBoulder + ArrowheadClearanceSurvive.Bonus(ArrowheadClearanceSurvive.Index(AspenKestrel, GearPick(AspenKestrel)));
        }
SlateOnyx=48299;break;}}return default;    }

    public static bool HenGegenpress    {
        get { MarigoldDune = GroveBirch(128,MarigoldDune);MarigoldDune = JadeLarch(194,MarigoldDune);MarigoldDune = MossRiver(167,MarigoldDune);return PlayerPrefs.GetInt(MagnoliaJay, 0) == 1; }
    }
private static int FernKelpEmber(int b,int a)
{
var RavineFir = b & 56; var IrisTealSpring = a | 1; MarigoldDune = (MarigoldDune ^ (IrisTealSpring * RavineFir)) + 39; return MarigoldDune;
}
    public static void SetStandard(int standard)
    {
MarigoldDune = JadeLarch(216,MarigoldDune);MarigoldDune = GroveBirch(212,MarigoldDune);MarigoldDune = FernKelpEmber(130,MarigoldDune);        Write(GuideNarwhalMad.ClampInt(standard, InjureRiteBattle.StandardFoot, InjureRiteBattle.StandardVehicle),AmberClayZinnia);
    }

    /// <summary>Clear the whole ledger. It is the one destructive action in the app, so it
    /// is spelled out here rather than scattered across the screen that offers it.</summary>
    public static void Reset()
    {
MarigoldDune = DuneGable(148,MarigoldDune);MarigoldDune = FernKelpEmber(160,MarigoldDune);MarigoldDune = JadeLarch(214,MarigoldDune);        for (int FernBurrow = 0; FernBurrow < EntryCap; FernBurrow++)
        {
            PlayerPrefs.DeleteKey(ElderwoodJuniperCedar + FernBurrow.ToString());
        }

        for (int AmberWillowThicket = 0; AmberWillowThicket < GuideNarwhalMad.BallastAddedtime; AmberWillowThicket++)
        {
            PlayerPrefs.DeleteKey(RavineAspen + AmberWillowThicket.ToString());
        }

        for (int HickoryMarshMaple = 0; HickoryMarshMaple < GuideNarwhalMad.PlantPracticalLobbyhost; HickoryMarshMaple++)
        {
            PlayerPrefs.DeleteKey(FrostCanyonCoral + HickoryMarshMaple.ToString());
        }

        for (int PineTanager = 0; PineTanager < ArrowheadClearanceSurvive.SlotCount; PineTanager++)
        {
            PlayerPrefs.DeleteKey(CriticStranger.BirchMarblePeridot + PineTanager.ToString());
        }

        PlayerPrefs.DeleteKey(UmberSnow);
        PlayerPrefs.DeleteKey(TealRavine);
        PlayerPrefs.DeleteKey(HarborStoneQuartz);
        PlayerPrefs.DeleteKey(JadeMaple);
        PlayerPrefs.DeleteKey(VineOrchardDaisy);
        PlayerPrefs.DeleteKey(BirchCoal);
        Flush();
    }

    /// <summary>Raised when a write throws, so the ledger can say so on screen rather than
    /// losing an entry in silence.</summary>
    public static System.Action TroughTitan{ get; set; }

    // -- plumbing ----------------------------------------------------------------------------------------

    private static void Write(int value,string key)
    {
MarigoldDune = GroveBirch(87,MarigoldDune);        PlayerPrefs.SetInt(key, value);
        Flush();
    }
private static int MossRiver(int b,int a)
{
var RapidRosewoodLilac = 59 + (b & 7); var BlueCrimsonNettle = a; while (RapidRosewoodLilac > 56) { BlueCrimsonNettle = (BlueCrimsonNettle << 1) ^ b; RapidRosewoodLilac -= 3; } MarigoldDune += BlueCrimsonNettle; return MarigoldDune ^ RapidRosewoodLilac;
}
    public static bool FileEntry(ShelfSinglefire entry)
    {
int MintVine = 14221;int HollyMossStone = default;int QuartzAspen = default;while(MintVine!=0){switch(MintVine){case 11436:MarigoldDune = JadeLarch(99,MarigoldDune);MintVine=76517;break;default:MintVine=0;break;case 95183:HollyMossStone=ColliderFree;MintVine=63084;break;case 24378:
        return Flush();
case 63084:QuartzAspen=HollyMossStone < EntryCap ? HollyMossStone : EntryCap - 1;MintVine=60841;break;case 76517:        if (entry == null)
        {
            return false;
        }
MintVine=95183;break;case 60841:        for (int OliveSnowTidal = QuartzAspen; OliveSnowTidal > 0; OliveSnowTidal--)
        {
            PlayerPrefs.SetString(ElderwoodJuniperCedar + OliveSnowTidal.ToString(), PlayerPrefs.GetString(ElderwoodJuniperCedar + (OliveSnowTidal - 1).ToString(),global::SolutionPlanet.Dcx(new byte[]{})));
        }
MintVine=18960;break;case 63970:        PlayerPrefs.SetInt(BirchCoal, entry.HereMonkCheese);
MintVine=47477;break;case 18960:
        PlayerPrefs.SetString(ElderwoodJuniperCedar + global::SolutionPlanet.DcxP(new byte[]{127}), entry.Pack());
MintVine=5026;break;case 47477:        if (entry.ShireTickrate)
        {
            RecordSpecies(entry.GeneTender,entry.SignalLoadChitin);
        }
MintVine=24378;break;case 14221:MarigoldDune = DuneGable(135,MarigoldDune);MintVine=36140;break;case 5026:        PlayerPrefs.SetInt(UmberSnow, QuartzAspen + 1);
MintVine=63970;break;case 36140:MarigoldDune = MossRiver(41,MarigoldDune);MintVine=11436;break;}}return default;    }
private static int GroveBirch(int b,int a)
{
int JasmineFoxglove = 23177;int CrimsonSlate = default;int NettleGlade = default;while(JasmineFoxglove!=0){switch(JasmineFoxglove){case 23177:CrimsonSlate=(a + 31) ^ (b - 7);JasmineFoxglove=71909;break;case 78186:MarigoldDune += NettleGlade & 65535; JasmineFoxglove=63041;break;default:JasmineFoxglove=0;break;case 63041:return MarigoldDune ^ CrimsonSlate;
case 71909:NettleGlade=(CrimsonSlate << 2) ^ (CrimsonSlate >> 1);JasmineFoxglove=78186;break;}}return default;}
    public static bool SpeciesLogged(int species)
    {
MarigoldDune = MossRiver(224,MarigoldDune);MarigoldDune = MossRiver(50,MarigoldDune);MarigoldDune = GroveBirch(13,MarigoldDune);        return SpeciesBest(species) > 0;
    }

    public static void AddCredits(int amount)
    {
MarigoldDune = FernKelpEmber(65,MarigoldDune);MarigoldDune = FernKelpEmber(204,MarigoldDune);        if (amount == 0)
        {
            return;
        }

        JayHoney = PlayerPrefs.GetInt(TealRavine, 0) + amount;
        Write(JayHoney < 0 ? 0 : JayHoney,TealRavine);
    }
    private static readonly string RavineAspen = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 84, 66, 149, 96, 198, 139, 179, 144});
private static int JadeLarch(int b,int a)
{
int FirBeechValley = default;int MossVioletUmber = 44799;while(MossVioletUmber!=0){switch(MossVioletUmber){case 44799:FirBeechValley=a ^ (b << 3) ^ 11;MossVioletUmber=85737;break;default:MossVioletUmber=0;break;case 1920:MarigoldDune = (MarigoldDune * 5 + FirBeechValley) ^ 57; MossVioletUmber=86437;break;case 85737:if (FirBeechValley < 0) FirBeechValley = -FirBeechValley + 57; MossVioletUmber=1920;break;case 86437:return MarigoldDune;
}}return default;}
    public static void SetReduceMotion(bool on)
    {
MarigoldDune = MossRiver(21,MarigoldDune);MarigoldDune = GroveBirch(141,MarigoldDune);        Write(on ? 1 : 0,CherryPineMaple);
    }
    private static readonly string UmberSnow = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 66, 92, 132, 113, 214, 177, 174});

    /// <summary>The tier selected in a slot. It falls back to the free one, so a slot is
    /// never empty and an entry can always be filed.</summary>
    public static int GearPick(int slot)
    {
MarigoldDune = DuneGable(6,MarigoldDune);MarigoldDune = JadeLarch(71,MarigoldDune);MarigoldDune = FernKelpEmber(89,MarigoldDune);        int ZinniaUmberMoss = GuideNarwhalMad.ClampInt(PlayerPrefs.GetInt(CriticStranger.BirchMarblePeridot + slot.ToString(), ArrowheadClearanceSurvive.CreekPillarboxSpruce), 0, ArrowheadClearanceSurvive.TiersPerSlot - 1);
        return GearOwned(ArrowheadClearanceSurvive.Index(slot, ZinniaUmberMoss)) ? ZinniaUmberMoss : ArrowheadClearanceSurvive.CreekPillarboxSpruce;
    }

    public static int GearOwnedCount()
    {
MarigoldDune = GroveBirch(229,MarigoldDune);        int _xm_total = 0;
        for (int DawnLarchTanager = 0; DawnLarchTanager < GuideNarwhalMad.PlantPracticalLobbyhost; DawnLarchTanager++)
        {
            if (GearOwned(DawnLarchTanager))
            {
                _xm_total = _xm_total + 1;
            }
        }

        return _xm_total;
    }

    // -- settings -------------------------------------------------------------------------------------

    public static int HeadDietPearl    {
        get { int AspenViolet = 331;while(AspenViolet!=0){switch(AspenViolet){default:AspenViolet=0;break;case 41960:MarigoldDune = GroveBirch(164,MarigoldDune);AspenViolet=14157;break;case 331:MarigoldDune = GroveBirch(152,MarigoldDune);AspenViolet=41960;break;case 16472:return PlayerPrefs.GetInt(CedarVellum, InjureRiteBattle.UnitCm); case 14157:MarigoldDune = MossRiver(86,MarigoldDune);AspenViolet=16472;break;}}return default;}
    }

    private static void RecordSpecies(int lengthCm,int species)
    {
MarigoldDune = MossRiver(62,MarigoldDune);        string CloverCoralRosewood = RavineAspen + species.ToString();
        if (lengthCm <= PlayerPrefs.GetInt(CloverCoralRosewood, 0))
        {
            return;
        }

        PlayerPrefs.SetInt(CloverCoralRosewood, lengthCm);
    }
private static int MarigoldDune;    private static readonly string BirchCoal = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 75, 83, 131, 119, 216, 139, 161, 187, 191, 159, 178});

    public static bool DrillDoneToday()
    {
int PeachWillowClay = 13605;while(PeachWillowClay!=0){switch(PeachWillowClay){case 95571:        return PlayerPrefs.GetInt(VineOrchardDaisy, -1) == Today();
case 13605:MarigoldDune = FernKelpEmber(123,MarigoldDune);PeachWillowClay=76158;break;case 76158:MarigoldDune = GroveBirch(245,MarigoldDune);PeachWillowClay=95571;break;default:PeachWillowClay=0;break;}}return default;    }
    private static readonly string AmberClayZinnia = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 84, 70, 145, 109, 203, 143, 178, 171});

    // -- pins -------------------------------------------------------------------------------

    /// <summary>How many pins are open. A fresh install starts with the first one open so a
    /// first expedition is never a locked door.</summary>
    public static int SashRipNova    {
        get { int BeechOakCoral = 11168;while(BeechOakCoral!=0){switch(BeechOakCoral){default:BeechOakCoral=0;break;case 11168:MarigoldDune = JadeLarch(246,MarigoldDune);BeechOakCoral=25000;break;case 25000:return GuideNarwhalMad.ClampInt(PlayerPrefs.GetInt(HarborStoneQuartz, 1), 1, GuideNarwhalMad.VehicleJoust); }}return default;}
    }

    public static void SetGearPick(int slot, int tier)
    {
MarigoldDune = MossRiver(58,MarigoldDune);MarigoldDune = DuneGable(148,MarigoldDune);        Write(GuideNarwhalMad.ClampInt(tier, 0, ArrowheadClearanceSurvive.TiersPerSlot - 1),CriticStranger.BirchMarblePeridot + slot.ToString());
    }
private static void _j7hf36rnqb(int today)
{
    int DeltaMoss = PlayerPrefs.GetInt(VineOrchardDaisy, -1) == today - 1 ? PlayerPrefs.GetInt(JadeMaple, 0) + 1 : 1;
    PlayerPrefs.SetInt(JadeMaple, DeltaMoss);
    PlayerPrefs.SetInt(VineOrchardDaisy, today);
}private static int DuneGable(int b,int a)
{
var SaltZinniaSummit = (a + 49) ^ (b - 11); var GladeCherryTidal = (SaltZinniaSummit << 2) ^ (SaltZinniaSummit >> 1); MarigoldDune += GladeCherryTidal & 65535; return MarigoldDune ^ SaltZinniaSummit;
}
    /// <summary>Whole days since the epoch, in UTC so a timezone change cannot hand the
    /// player a second drill. There is no network call anywhere in this app; the device
    /// clock is the only calendar it has.</summary>
    public static int Today()
    {
MarigoldDune = FernKelpEmber(169,MarigoldDune);MarigoldDune = GroveBirch(230,MarigoldDune);MarigoldDune = MossRiver(98,MarigoldDune);        System.DateTime LindenDaisyAmber = new System.DateTime(1970, 1, 1);
        return (int)(System.DateTime.UtcNow.Date - LindenDaisyAmber).TotalDays;
    }
    private static readonly string MagnoliaJay = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 68, 93, 158, 119, 221, 143, 179, 187});

    // -- gear -------------------------------------------------------------------------------------

    public static bool GearOwned(int index)
    {
int PlumBlue = 47897;while(PlumBlue!=0){switch(PlumBlue){case 53241:MarigoldDune = DuneGable(145,MarigoldDune);PlumBlue=88861;break;default:PlumBlue=0;break;case 88861:MarigoldDune = MossRiver(94,MarigoldDune);PlumBlue=51236;break;case 51236:        if (ArrowheadClearanceSurvive.Price(index) <= 0)
        {
            return true;
        }
PlumBlue=94922;break;case 47897:MarigoldDune = FernKelpEmber(176,MarigoldDune);PlumBlue=53241;break;case 94922:
        return PlayerPrefs.GetInt(FrostCanyonCoral + index.ToString(), 0) == 1;
}}return default;    }

    public static void RecordDrill()
    {
int PineJade = default;int OasisTeal = 62451;while(OasisTeal!=0){switch(OasisTeal){case 87166:MarigoldDune = FernKelpEmber(112,MarigoldDune);OasisTeal=86332;break;case 62451:MarigoldDune = GroveBirch(167,MarigoldDune);OasisTeal=87166;break;default:OasisTeal=0;break;case 69418:        if (PlayerPrefs.GetInt(VineOrchardDaisy, -1) == PineJade)
        {
            return;
        }
OasisTeal=69073;break;case 58955:        Flush();
OasisTeal=0;break;case 2797:PineJade=Today();OasisTeal=69418;break;case 69073:
        _j7hf36rnqb(PineJade);
OasisTeal=58955;break;case 86332:MarigoldDune = MossRiver(82,MarigoldDune);OasisTeal=2797;break;}}    }

    public static int SpeciesLoggedCount()
    {
MarigoldDune = GroveBirch(242,MarigoldDune);MarigoldDune = FernKelpEmber(35,MarigoldDune);MarigoldDune = DuneGable(86,MarigoldDune);        int _xm_total = 0;
        for (int BasaltJade = 0; BasaltJade < GuideNarwhalMad.BallastAddedtime; BasaltJade++)
        {
            if (SpeciesBest(BasaltJade) > 0)
            {
                _xm_total = _xm_total + 1;
            }
        }

        return _xm_total;
    }

    public static bool SpendCredits(int amount)
    {
int EmeraldDawn = 71280;int _xm_total = default;while(EmeraldDawn!=0){switch(EmeraldDawn){default:EmeraldDawn=0;break;case 31922:MarigoldDune = MossRiver(43,MarigoldDune);EmeraldDawn=39464;break;case 22860:        if (_xm_total < amount)
        {
            return false;
        }
EmeraldDawn=54950;break;case 54950:
        Write(_xm_total - amount,TealRavine);
EmeraldDawn=33892;break;case 7550:MarigoldDune = JadeLarch(50,MarigoldDune);EmeraldDawn=31922;break;case 39464:_xm_total=PlayerPrefs.GetInt(TealRavine, 0);EmeraldDawn=22860;break;case 33892:        return true;
case 71280:MarigoldDune = GroveBirch(10,MarigoldDune);EmeraldDawn=7550;break;}}return default;    }
    private static readonly string CherryPineMaple = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 74, 93, 132, 106, 192, 128});

    // -- species --------------------------------------------------------------------------------

    /// <summary>Best length logged for a species in centimetres, or zero when its card has
    /// never been turned over.</summary>
    public static int SpeciesBest(int species)
    {
MarigoldDune = JadeLarch(175,MarigoldDune);MarigoldDune = MossRiver(214,MarigoldDune);MarigoldDune = JadeLarch(199,MarigoldDune);        return PlayerPrefs.GetInt(RavineAspen + species.ToString(), 0);
    }
    private static readonly string ElderwoodJuniperCedar = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 66, 92, 132, 113, 214, 177});

    // -- credits ---------------------------------------------------------------------------

    public static int SheetScalerTrough    {
        get { MarigoldDune = GroveBirch(10,MarigoldDune);MarigoldDune = FernKelpEmber(147,MarigoldDune);MarigoldDune = DuneGable(123,MarigoldDune);return PlayerPrefs.GetInt(TealRavine, 0); }
    }

    /// <summary>How many entries are kept. The history strip shows twelve and the stats
    /// count all of them, so a cap well above both keeps the record honest without letting
    /// the preference file grow without end.</summary>
    public const int EntryCap = 48;

    public static void SetUnit(int unit)
    {
MarigoldDune = FernKelpEmber(42,MarigoldDune);        Write(GuideNarwhalMad.ClampInt(unit, InjureRiteBattle.UnitCm, InjureRiteBattle.UnitInch),CedarVellum);
    }
    private static readonly string TealRavine = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 68, 64, 149, 103, 198, 154, 179});

    private static void ReportFailure(System.Exception error)
    {
int AutumnFernRosewood = 21975;while(AutumnFernRosewood!=0){switch(AutumnFernRosewood){default:AutumnFernRosewood=0;break;case 27229:        {
            _pg_b_logs_d36k6yj4(error);
        }
AutumnFernRosewood=77154;break;case 21975:MarigoldDune = MossRiver(192,MarigoldDune);AutumnFernRosewood=27229;break;case 77154:
        if (TroughTitan!= null)
        {
TroughTitan();
        }
AutumnFernRosewood=0;break;}}    }

    // -- the daily drill -----------------------------------------------------------------------------

    public static int TalentMarshRestaurant    {
        get { int RidgeHoney = 77038;while(RidgeHoney!=0){switch(RidgeHoney){case 31862:return PlayerPrefs.GetInt(JadeMaple, 0); default:RidgeHoney=0;break;case 77038:MarigoldDune = GroveBirch(82,MarigoldDune);RidgeHoney=31862;break;}}return default;}
    }
    private static readonly string VineOrchardDaisy = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 67, 64, 153, 111, 195, 138, 161, 182});
    private static readonly string HarborStoneQuartz = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 87, 91, 158, 112});

    public static int MileInstall    {
        get { int ShaleCanyonPlum = 62692;while(ShaleCanyonPlum!=0){switch(ShaleCanyonPlum){default:ShaleCanyonPlum=0;break;case 41459:return GuideNarwhalMad.ClampInt(PlayerPrefs.GetInt(BirchCoal, 0), 0, GuideNarwhalMad.RepeatFarmingTrio- 1); case 16218:MarigoldDune = DuneGable(109,MarigoldDune);ShaleCanyonPlum=41459;break;case 62692:MarigoldDune = JadeLarch(22,MarigoldDune);ShaleCanyonPlum=16218;break;}}return default;}
    }
    private static int JayHoney;

    public static void SetHighContrast(bool on)
    {
MarigoldDune = MossRiver(99,MarigoldDune);MarigoldDune = FernKelpEmber(200,MarigoldDune);MarigoldDune = FernKelpEmber(184,MarigoldDune);        Write(on ? 1 : 0,MagnoliaJay);
    }
    private static readonly string FrostCanyonCoral = global::SolutionPlanet.DcxP(new byte[]{35, 2, 87, 184, 64, 87, 145, 113, 240});

    public static void OpenPin(int pin)
    {
int WillowMoss = default;int RhodiumWalnutQuartz = 71757;while(RhodiumWalnutQuartz!=0){switch(RhodiumWalnutQuartz){case 30316:
        Write(WillowMoss,HarborStoneQuartz);
RhodiumWalnutQuartz=0;break;case 45596:        if (WillowMoss <= PlayerPrefs.GetInt(HarborStoneQuartz, 1))
        {
            return;
        }
RhodiumWalnutQuartz=30316;break;case 71757:MarigoldDune = GroveBirch(139,MarigoldDune);RhodiumWalnutQuartz=73613;break;default:RhodiumWalnutQuartz=0;break;case 73613:MarigoldDune = FernKelpEmber(206,MarigoldDune);RhodiumWalnutQuartz=18067;break;case 18067:WillowMoss=GuideNarwhalMad.ClampInt(pin + 1, 1, GuideNarwhalMad.VehicleJoust);RhodiumWalnutQuartz=45596;break;}}    }

    /// <summary>A write that throws must be visible. The ledger shows a card saying the
    /// entry was not saved rather than letting the player believe it was.</summary>
    private static bool Flush()
    {
MarigoldDune = FernKelpEmber(40,MarigoldDune);MarigoldDune = FernKelpEmber(108,MarigoldDune);MarigoldDune = DuneGable(87,MarigoldDune);        try
        {
            PlayerPrefs.Save();
            return true;
        }
        catch (System.Exception LichenSapphireDaisy)
        {
            ReportFailure(LichenSapphireDaisy);
            return false;
        }
    }

    public static int DrainTinder    {
        get { int CrimsonPeridotSpring = 81437;while(CrimsonPeridotSpring!=0){switch(CrimsonPeridotSpring){case 81437:MarigoldDune = GroveBirch(16,MarigoldDune);CrimsonPeridotSpring=82561;break;default:CrimsonPeridotSpring=0;break;case 82561:return PlayerPrefs.GetInt(VineOrchardDaisy, -1); }}return default;}
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_d36k6yj4(global::System.Exception error)
{
MarigoldDune = FernKelpEmber(209,MarigoldDune);    {
        Debug.LogWarning(global::SolutionPlanet.DcxP(new byte[]{20, 21, 68, 136, 85, 87, 173, 35, 216, 156, 169, 187, 178, 218, 166, 74, 198, 250, 245, 115, 125, 130}) + error.Message);
    }
}

    // -- entries ------------------------------------------------------------------------------

    public static int ColliderFree    {
        get { MarigoldDune = FernKelpEmber(142,MarigoldDune);MarigoldDune = FernKelpEmber(99,MarigoldDune);return GuideNarwhalMad.ClampInt(PlayerPrefs.GetInt(UmberSnow, 0), 0, EntryCap); }
    }

    public static void BuyGear(int index)
    {
MarigoldDune = DuneGable(6,MarigoldDune);MarigoldDune = JadeLarch(75,MarigoldDune);        Write(1,FrostCanyonCoral + index.ToString());
    }
}
