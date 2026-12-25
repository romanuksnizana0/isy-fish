/// <summary>
/// Draws an ice field for one attempt, and PROVES it can be worked before it is shown.
///
/// Every quantity comes from the design (twelve solid cells, seven thin, five slush, three
/// ridges, three deep holes); every PLACEMENT comes from the seed, together with the order
/// of the six checklist steps and their targets. Two attempts at the same pin are therefore
/// a different map and a different job, not the same picture with a different number over
/// it.
///
/// The seed is one per attempt and deterministic - (pin * 7919) ^ (attempt * 104729) - with
/// a LOCAL random stream rather than a global one, so two systems drawing at the same time
/// cannot pull each other off their sequence and a defect is reproducible from its seed.
///
/// Solvability is not asserted, it is REPLAYED: a reference line of play walks the field
/// through the real IsyRun, charging the real costs and the real wall clock, and the field
/// is only accepted when that line signs off all six steps with daylight to spare. Up to
/// twenty draws, then the written fallback - which is a guarantee, not the game, and the
/// headless sweep prints how often it was needed rather than only that it exists.
/// </summary>
public static class JadeGlenCedar
{
    public static int SpruceVellum(int pin, int attempt)
    {
BrambleWillow = VioletHoneyRidge(42,BrambleWillow);BrambleWillow = FernFinch(69,BrambleWillow);BrambleWillow = MarigoldWalnutFlax(247,BrambleWillow);        return (pin * 7919) ^ (attempt * 104729);
    }

    public static BarkRapidGlen Build(int pin, int attempt)
    {
BrambleWillow = MarigoldWalnutFlax(214,BrambleWillow);BrambleWillow = LavenderHemlockMallow(112,BrambleWillow);        int LagoonWavy = SpruceVellum(pin, attempt);
        System.Random MossWavy = new System.Random(LagoonWavy);
        for (int VellumLichenOrchid = 0; VellumLichenOrchid < ObsidianNightshade.DataProspect; VellumLichenOrchid++)
        {
int MyrtleSpruceLilac = 75673;global::BarkRapidGlen AutumnSpruce = default;while(MyrtleSpruceLilac!=0){switch(MyrtleSpruceLilac){case 75673:AutumnSpruce=UmberOnyx(MossWavy,LagoonWavy,pin);MyrtleSpruceLilac=41207;break;default:MyrtleSpruceLilac=0;break;case 41207:            if (FoxgloveFirMint(AutumnSpruce))
            {
                return AutumnSpruce;
            }
MyrtleSpruceLilac=0;break;}}        }

        return LaurelSummitKestrel.MidnightDew(pin,LagoonWavy);
    }

    private static void JuniperEvergreen(int index,ObsidianOnyxLotus run)
    {
BrambleWillow = MarigoldWalnutFlax(100,BrambleWillow);BrambleWillow = LavenderHemlockMallow(139,BrambleWillow);        HemlockNettle WillowSage = run.BladeVigil.ShoreMossCrest(index);
        if (WillowSage == null)
        {
            return;
        }

        ZinniaCypress(run);
        if (run.FossilOrchidTurret!= ObsidianOnyxLotus.StatePlaying)
        {
            return;
        }

        run.RosewoodJadeViolet(index);
        if (run.FossilOrchidTurret!= ObsidianOnyxLotus.StatePlaying)
        {
            return;
        }

        if (run.SwordsmithSavannah&& !LaurelSummitKestrel.FlaxOak(DaisySeaside.DrillDeep,run))
        {
int SunsetJuniper = 92416;while(SunsetJuniper!=0){switch(SunsetJuniper){default:SunsetJuniper=0;break;case 2549:            run.MarshEvergreenSapphire();
SunsetJuniper=0;break;case 92416:            ZinniaCypress(run);
SunsetJuniper=2549;break;}}        }

        if (run.FossilOrchidTurret!= ObsidianOnyxLotus.StatePlaying)
        {
            return;
        }

        if (run.LeverBeyondElegant&& PineSapphireOasis(index,run,WillowSage))
        {
            ZinniaCypress(run);
            run.AshTealBramble();
        }
    }

    private static bool CloverBarkSnow(BarkRapidGlen layout)
    {
BrambleWillow = LavenderHemlockMallow(8,BrambleWillow);        if (layout.ZinniaDew(HemlockNettle.Solid) < layout.HawthornAutumnDew(DaisySeaside.LogSolid))
        {
            return false;
        }

        if (layout.ZinniaDew(LaurelSummitKestrel.AshEmber) < layout.HawthornAutumnDew(DaisySeaside.MarkThin))
        {
            return false;
        }

        if (layout.ZinniaDew(HemlockNettle.Slush) < layout.HawthornAutumnDew(DaisySeaside.ReadSlush))
        {
            return false;
        }

        if (layout.ZinniaDew(HemlockNettle.Deep) < layout.HawthornAutumnDew(DaisySeaside.DrillDeep))
        {
            return false;
        }

        return layout.DeltaObsidian() >= layout.HawthornAutumnDew(DaisySeaside.ExitLine);
    }


    /// <summary>The wall clock a player spends reaching for one deliberate tap. Charging it
    /// is what makes this a proof about a real session rather than about a cost table.</summary>
    private static void ZinniaCypress(ObsidianOnyxLotus run)
    {
int TidalMarsh = 91479;while(TidalMarsh!=0){switch(TidalMarsh){case 16514:        run.Tick(ObsidianNightshade.TogetherMail);
TidalMarsh=0;break;case 91479:BrambleWillow = VioletHoneyRidge(43,BrambleWillow);TidalMarsh=54006;break;case 54006:BrambleWillow = FernFinch(186,BrambleWillow);TidalMarsh=50083;break;case 50083:BrambleWillow = VioletHoneyRidge(141,BrambleWillow);TidalMarsh=16514;break;default:TidalMarsh=0;break;}}    }
private static int PrairieShale(int b,int a)
{
var UmberLaurel = (a ^ 7) + 1; var VineBrookHarbor = (b ^ 84) | 1; BrambleWillow = BrambleWillow ^ (UmberLaurel * VineBrookHarbor % 100003); return BrambleWillow + UmberLaurel;
}private static int BrambleWillow;
    private static DaisySeaside[] LotusClove(System.Random rng)
    {
BrambleWillow = LavenderHemlockMallow(137,BrambleWillow);BrambleWillow = ShaleVellumPine(32,BrambleWillow);        int[] OrchidMarigold = new int[DaisySeaside.KindCount];
        for (int SkyPlumHarbor = 0; SkyPlumHarbor < OrchidMarigold.Length; SkyPlumHarbor++)
        {
            OrchidMarigold[SkyPlumHarbor] = SkyPlumHarbor;
        }

        SpireCobaltOasis(rng,OrchidMarigold);
        DaisySeaside[] CobaltValley = new DaisySeaside[OrchidMarigold.Length];
        for (int ZinniaHoney = 0; ZinniaHoney < OrchidMarigold.Length; ZinniaHoney++)
        {
            CobaltValley[ZinniaHoney] = new DaisySeaside().Init(OrchidMarigold[ZinniaHoney], DawnMarigoldHarbor(rng,OrchidMarigold[ZinniaHoney]));
        }

        return CobaltValley;
    }

    private static bool PineSapphireOasis(int index,ObsidianOnyxLotus run,HemlockNettle cell)
    {
BrambleWillow = LavenderHemlockMallow(110,BrambleWillow);BrambleWillow = VioletHoneyRidge(204,BrambleWillow);        if (cell.HornpipeSpecialStamp== LaurelSummitKestrel.AshEmber && !LaurelSummitKestrel.FlaxOak(DaisySeaside.MarkThin,run))
        {
            return true;
        }

        return ObsidianNightshade.AshPeony(index) && !LaurelSummitKestrel.FlaxOak(DaisySeaside.ExitLine,run);
    }

    // -- the proof ------------------------------------------------------------------------

    /// <summary>
    /// Replay a reference line of play on a COPY of the field and report whether it signs
    /// off every step before the daylight runs out.
    ///
    /// The line is deliberately dull: probe every cell in order, including the ridges that
    /// bite, and act on each one the moment it is useful. A real player reads the board and
    /// does far better, so a field this line can finish is a field that can be finished.
    /// </summary>
    public static bool FoxgloveFirMint(BarkRapidGlen layout)
    {
int SageVellumHickory = 44532;global::ObsidianOnyxLotus BreezeMagnoliaThyme = default;while(SageVellumHickory!=0){switch(SageVellumHickory){case 31732:BreezeMagnoliaThyme=new ObsidianOnyxLotus().Init(layout.CloverDuneLagoon());SageVellumHickory=97688;break;default:SageVellumHickory=0;break;case 44532:BrambleWillow = BlueThymeBreeze(4,BrambleWillow);SageVellumHickory=50329;break;case 89129:BrambleWillow = LavenderHemlockMallow(52,BrambleWillow);SageVellumHickory=16770;break;case 50329:BrambleWillow = MarigoldWalnutFlax(192,BrambleWillow);SageVellumHickory=89129;break;case 16770:        if (!CloverBarkSnow(layout))
        {
            return false;
        }
SageVellumHickory=31732;break;case 97688:        return WalnutCardinal(BreezeMagnoliaThyme) && BreezeMagnoliaThyme.FossilOrchidTurret== ObsidianOnyxLotus.StateWon;
}}return default;    }
private static int BlueThymeBreeze(int b,int a)
{
var ForestDawn = (a + 79) ^ (b << 2); var CanyonBlueMidnight = (ForestDawn & 15) + 1; BrambleWillow = BrambleWillow + ForestDawn / CanyonBlueMidnight; return BrambleWillow ^ 32;
}
    // -- drawing -------------------------------------------------------------------------

    private static BarkRapidGlen UmberOnyx(System.Random rng,int seed,int pin)
    {
global::HemlockNettle[] SandCoveBell = default;int SapphireRhodiumBark = 86860;int[] TrellisLavender = default;int SpireZinniaIris = default;global::DaisySeaside[] PrairieButter = default;while(SapphireRhodiumBark!=0){switch(SapphireRhodiumBark){case 17105:        for (int SilverPeridot = 0; SilverPeridot < SandCoveBell.Length; SilverPeridot++)
        {
            SandCoveBell[SilverPeridot] = new HemlockNettle().Init(SilverPeridot, TrellisLavender[SilverPeridot], TopazRosewoodSky(rng,TrellisLavender[SilverPeridot]));
        }
SapphireRhodiumBark=93874;break;case 86860:BrambleWillow = VioletHoneyRidge(206,BrambleWillow);SapphireRhodiumBark=71743;break;case 91345:        return new BarkRapidGlen().Init(seed, pin, SpireZinniaIris, SandCoveBell, PrairieButter, false);
case 93874:PrairieButter=LotusClove(rng);SapphireRhodiumBark=27986;break;default:SapphireRhodiumBark=0;break;case 27986:SpireZinniaIris=rng.Next(0, ObsidianNightshade.RepeatFarmingTrio);SapphireRhodiumBark=91345;break;case 71743:TrellisLavender=GlenBrookCharcoal();SapphireRhodiumBark=95400;break;case 95400:        SpireCobaltOasis(rng,TrellisLavender);
SapphireRhodiumBark=50687;break;case 50687:SandCoveBell=new HemlockNettle[ObsidianNightshade.BracerOreIgnore];SapphireRhodiumBark=17105;break;}}return default;    }

    /// <summary>The reference line. Returns false if it ran out of field before it ran out
    /// of work, which is the other way a draw can fail.</summary>
    private static bool WalnutCardinal(ObsidianOnyxLotus run)
    {
int SapphireEbonySky = 65511;while(SapphireEbonySky!=0){switch(SapphireEbonySky){case 40252:        run.SagePalmTrellis();
SapphireEbonySky=43682;break;default:SapphireEbonySky=0;break;case 65511:BrambleWillow = FernFinch(84,BrambleWillow);SapphireEbonySky=74251;break;case 74251:        ZinniaCypress(run);
SapphireEbonySky=40252;break;case 43682:        for (int OysterCypress = 0; OysterCypress < ObsidianNightshade.BracerOreIgnore; OysterCypress++)
        {
            if (run.FossilOrchidTurret!= ObsidianOnyxLotus.StatePlaying)
            {
                break;
            }

            JuniperEvergreen(OysterCypress,run);
        }
SapphireEbonySky=92385;break;case 92385:
        return run.FossilOrchidTurret== ObsidianOnyxLotus.StateWon;
}}return default;    }
private static int VioletHoneyRidge(int b,int a)
{
var PlumMagnolia = (a + 92) ^ (b - 27); var SummitBirchOpal = (PlumMagnolia << 2) ^ (PlumMagnolia >> 1); BrambleWillow += SummitBirchOpal & 65535; return BrambleWillow ^ PlumMagnolia;
}
    private static int CopperHoney(int count,int state,int at,int[] bag)
    {
BrambleWillow = MarigoldWalnutFlax(13,BrambleWillow);        for (int CloveTrellis = 0; CloveTrellis < count && at < bag.Length; CloveTrellis++)
        {
            bag[at] = state;
            at = at + 1;
        }

        return at;
    }
private static int ShaleVellumPine(int b,int a)
{
var MidnightPine = a; switch (b % 5) { case 0: MidnightPine += 29; break; default: MidnightPine -= 38; break; case 2: MidnightPine |= b; break; case 3: MidnightPine &= 29; break; case 1: MidnightPine ^= 38; break; } BrambleWillow ^= MidnightPine; return BrambleWillow + MidnightPine;
}
    private static int[] GlenBrookCharcoal()
    {
BrambleWillow = LavenderHemlockMallow(157,BrambleWillow);        int[] TundraHawthornTopaz = new int[ObsidianNightshade.BracerOreIgnore];
        int HarborJay = 0;
        HarborJay = CopperHoney(ObsidianNightshade.RuneGildCeiling,HemlockNettle.Solid,HarborJay,TundraHawthornTopaz);
        HarborJay = CopperHoney(ObsidianNightshade.ViewNative,LaurelSummitKestrel.AshEmber,HarborJay,TundraHawthornTopaz);
        HarborJay = CopperHoney(ObsidianNightshade.VioletBoomFlower,HemlockNettle.Slush,HarborJay,TundraHawthornTopaz);
        HarborJay = CopperHoney(ObsidianNightshade.GlazeCarpFall,HemlockNettle.Ridge,HarborJay,TundraHawthornTopaz);
        CopperHoney(ObsidianNightshade.DoveBrush,HemlockNettle.Deep,HarborJay,TundraHawthornTopaz);
        return TundraHawthornTopaz;
    }
private static int MarigoldWalnutFlax(int b,int a)
{
var SaltBlossom = a; if ((b & 62) != 0) SaltBlossom = (SaltBlossom + 29) ^ BrambleWillow; else SaltBlossom = (SaltBlossom - 29) ^ b; BrambleWillow = SaltBlossom; return SaltBlossom + 62;
}private static int LavenderHemlockMallow(int b,int a)
{
int SorrelSpireAzure = default;int MarbleOrchard = default;int BeechSummitHarbor = 73095;while(BeechSummitHarbor!=0){switch(BeechSummitHarbor){case 73095:SorrelSpireAzure=(a ^ b) & 65535;BeechSummitHarbor=71703;break;case 24493:BrambleWillow = (BrambleWillow ^ MarbleOrchard) + 30; BeechSummitHarbor=71510;break;case 71703:MarbleOrchard=SorrelSpireAzure * 18;BeechSummitHarbor=24493;break;case 71510:return MarbleOrchard ^ BrambleWillow;
default:BeechSummitHarbor=0;break;}}return default;}private static int FernFinch(int b,int a)
{
var SavannaMarigold = (a ^ b) & 65535; var SandAspen = SavannaMarigold * 15; BrambleWillow = (BrambleWillow ^ SandAspen) + 21; return SandAspen ^ BrambleWillow;
}
    private static int TopazRosewoodSky(System.Random rng,int state)
    {
int LagoonFern = 83465;while(LagoonFern!=0){switch(LagoonFern){case 33602:
        if (state == HemlockNettle.Deep)
        {
            return rng.Next(14, 31);
        }
LagoonFern=31116;break;case 92147:
        if (state == HemlockNettle.Slush)
        {
            return rng.Next(7, 12);
        }
LagoonFern=53928;break;case 53928:
        if (state == HemlockNettle.Ridge)
        {
            return 0;
        }
LagoonFern=33602;break;case 27167:        if (state == LaurelSummitKestrel.AshEmber)
        {
            return rng.Next(3, 10);
        }
LagoonFern=92147;break;case 31116:
        return rng.Next(12, 35);
default:LagoonFern=0;break;case 83465:BrambleWillow = VioletHoneyRidge(95,BrambleWillow);LagoonFern=27167;break;}}return default;    }

    private static int DawnMarigoldHarbor(System.Random rng,int kind)
    {
BrambleWillow = ShaleVellumPine(210,BrambleWillow);        if (kind == DaisySeaside.LogSolid)
        {
            return rng.Next(ObsidianNightshade.BallastPaw, ObsidianNightshade.BallastPaw+ 2);
        }

        if (kind == DaisySeaside.ExitLine)
        {
            return rng.Next(ObsidianNightshade.TroubleNice, ObsidianNightshade.TroubleNice+ 2);
        }

        if (kind == DaisySeaside.MarkThin)
        {
            return ObsidianNightshade.DigitalRepeat;
        }

        if (kind == DaisySeaside.ReadSlush)
        {
            return ObsidianNightshade.RegimentElo;
        }

        if (kind == DaisySeaside.DrillDeep)
        {
            return ObsidianNightshade.ProperUpland;
        }

        return 1;
    }

    private static void SpireCobaltOasis(System.Random rng,int[] values)
    {
BrambleWillow = PrairieShale(182,BrambleWillow);BrambleWillow = LavenderHemlockMallow(116,BrambleWillow);        for (int ShoreBramble = values.Length - 1; ShoreBramble > 0; ShoreBramble--)
        {
int VellumMidnight = default;int ForestRavineElderwood = default;int ShaleLotusCobalt = 23980;while(ShaleLotusCobalt!=0){switch(ShaleLotusCobalt){case 32873:            values[ShoreBramble] = values[VellumMidnight];
ShaleLotusCobalt=15883;break;case 33868:ForestRavineElderwood=values[ShoreBramble];ShaleLotusCobalt=32873;break;case 23980:VellumMidnight=rng.Next(0, ShoreBramble + 1);ShaleLotusCobalt=33868;break;case 15883:            values[VellumMidnight] = ForestRavineElderwood;
ShaleLotusCobalt=0;break;default:ShaleLotusCobalt=0;break;}}        }
    }

    // -- the fallback ----------------------------------------------------------------------

    /// <summary>
    /// The written field, used only when twenty draws all failed. The states are laid out by
    /// hand so the parts are certainly there: the first row is clear edge, the deep holes
    /// are reachable early, and the three ridges sit away from them.
    /// </summary>
}
