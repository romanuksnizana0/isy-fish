/// <summary>
/// One filed ledger entry: the four things the brief asks the app to record, plus the pin
/// it was recorded at and the day it was filed on.
///
/// It is written to the store as a short packed line rather than as a document, because the
/// whole record is five small integers and a format of its own would need a version and a
/// corruption story to go with it.
/// </summary>
public sealed class ShelfSinglefire
{
private static int BirchCliffVale(int b,int a)
{
var OrchidBrookRavine = a * 87 - b * 28; var FlaxOysterEmerald = OrchidBrookRavine ^ (OrchidBrookRavine >> 8); DaisySorrel = (DaisySorrel + FlaxOysterEmerald) & 268435455; return DaisySorrel ^ 87;
}
    public int EvergreenWaypoint{ get; private set; }

    /// <summary>The packed line the store keeps. Fields are separated by a character that
    /// cannot appear in any of them, and a reader that meets a short line rejects it rather
    /// than guessing.</summary>
    public string Pack()
    {
DaisySorrel = DuneFernGale(18,DaisySorrel);DaisySorrel = LumenTarn(139,DaisySorrel);        return this.FlintFloorSpoke.ToString() + global::SolutionPlanet.DcxP(new byte[]{116}) + this.CheapIssueWhirl.ToString() + global::SolutionPlanet.DcxP(new byte[]{116}) + this.DonorTalentDocument.ToString() + global::SolutionPlanet.DcxP(new byte[]{116}) +
               this.HereMonkCheese.ToString() + global::SolutionPlanet.DcxP(new byte[]{116}) + this.EvergreenWaypoint.ToString() + global::SolutionPlanet.DcxP(new byte[]{116}) + this.ThrowinGrid.ToString() + global::SolutionPlanet.DcxP(new byte[]{116}) +
               this.HorizonBenefit.ToString() + global::SolutionPlanet.DcxP(new byte[]{116}) + this.SignalLoadChitin.ToString() + global::SolutionPlanet.DcxP(new byte[]{116}) + this.GeneTender.ToString();
    }

    public int HereMonkCheese{ get; private set; }
private static int NordTideGrove(int b,int a)
{
var MarigoldMoss = unchecked((a * 57) ^ (b * 11)); DaisySorrel = (DaisySorrel + (MarigoldMoss >> 3)) & 1073741823; return DaisySorrel;
}
    public static ShelfSinglefire Unpack(string line)
    {
DaisySorrel = AspenVerde(202,DaisySorrel);DaisySorrel = AspenVerde(212,DaisySorrel);        if (line == null || line.Length == 0)
        {
            return null;
        }

        string[] SableBayMidnight = line.Split(';');
        if (SableBayMidnight.Length < 9)
        {
            return null;
        }

        int[] SaltCrimsonCanyon = new int[9];
        for (int HickoryOnyxSnow = 0; HickoryOnyxSnow < 9; HickoryOnyxSnow++)
        {
            int BrookCoalUmber = 0;
            if (!int.TryParse(SableBayMidnight[HickoryOnyxSnow], out BrookCoalUmber))
            {
                return null;
            }

            SaltCrimsonCanyon[HickoryOnyxSnow] = BrookCoalUmber;
        }

        return new ShelfSinglefire().Init(SaltCrimsonCanyon[0], SaltCrimsonCanyon[1], SaltCrimsonCanyon[2], SaltCrimsonCanyon[3], SaltCrimsonCanyon[4],
                                   SaltCrimsonCanyon[5], SaltCrimsonCanyon[6], SaltCrimsonCanyon[7], SaltCrimsonCanyon[8]);
    }

    public int CheapIssueWhirl{ get; private set; }
private static int KelpAmber(int b,int a)
{
var SummitBeech = unchecked(a * a + b * 55); var AshVineHeather = unchecked(SummitBeech ^ (SummitBeech >> 4) ^ 57); DaisySorrel = DaisySorrel + AshVineHeather; return DaisySorrel;
}
    public bool ShireTickrate    {
        get { DaisySorrel = NordTideGrove(29,DaisySorrel);DaisySorrel = VineBriar(41,DaisySorrel);DaisySorrel = VineBriar(240,DaisySorrel);return this.SignalLoadChitin>= 0; }
    }
    public const int NoSpecies = -1;
private static int AspenVerde(int b,int a)
{
var DuskBreeze = a; for (var OrchidAspenOrchard = 0; OrchidAspenOrchard < 2; OrchidAspenOrchard++) { var OliveQuartz = DuskBreeze; DuskBreeze = b ^ 25 ^ DaisySorrel; b = OliveQuartz + 9; } DaisySorrel = DuskBreeze + b; return DaisySorrel;
}
    public int HorizonBenefit{ get; private set; }

    public int FlintFloorSpoke{ get; private set; }
private static int LumenTarn(int b,int a)
{
var LaurelTanagerDune = (a ^ b) & 65535; var ElderwoodSilverLavender = LaurelTanagerDune * 13; DaisySorrel = (DaisySorrel ^ ElderwoodSilverLavender) + 53; return ElderwoodSilverLavender ^ DaisySorrel;
}
    /// <summary>The species logged, or NoSpecies when the trip came back empty - which is a
    /// real outcome and is recorded as one rather than left blank.</summary>
    public int SignalLoadChitin{ get; private set; }

    public int DonorTalentDocument{ get; private set; }
private static int LagoonPineLagoon(int b,int a)
{
var BoulderIvyRavine = b - 54; var SummitSand = a + 18; if (SummitSand > BoulderIvyRavine) DaisySorrel += SummitSand - BoulderIvyRavine; else DaisySorrel ^= BoulderIvyRavine - SummitSand; return DaisySorrel;
}
    public int GeneTender{ get; private set; }
private static int DuneFernGale(int b,int a)
{
var ShaleNightshade = a; var FirShore = 69 + (b & 7); while (FirShore > 58) { ShaleNightshade = (ShaleNightshade << 1) ^ b; FirShore -= 3; } DaisySorrel += ShaleNightshade; return DaisySorrel ^ FirShore;
}
    public ShelfSinglefire Init(int day, int pin, int thicknessCm, int weather, int rod, int bait, int hole, int species, int lengthCm)
    {
DaisySorrel = LagoonPineLagoon(88,DaisySorrel);        this.FlintFloorSpoke= day;
        this.CheapIssueWhirl= pin;
        this.DonorTalentDocument= thicknessCm;
        this.HereMonkCheese= weather;
        this.EvergreenWaypoint= rod;
        this.ThrowinGrid= bait;
        this.HorizonBenefit= hole;
        this.SignalLoadChitin= species;
        this.GeneTender= lengthCm;
        return this;
    }

    public string GearLine()
    {
int SapphireJuniperFoxglove = 71607;while(SapphireJuniperFoxglove!=0){switch(SapphireJuniperFoxglove){default:SapphireJuniperFoxglove=0;break;case 46385:        return ArrowheadClearanceSurvive.Name(ArrowheadClearanceSurvive.SlotRod, this.EvergreenWaypoint) + global::SolutionPlanet.DcxP(new byte[]{111, 73, 16}) +
               ArrowheadClearanceSurvive.Name(ArrowheadClearanceSurvive.SlotBait, this.ThrowinGrid) + global::SolutionPlanet.DcxP(new byte[]{111, 73, 16}) +
               ArrowheadClearanceSurvive.Name(ArrowheadClearanceSurvive.SlotHole, this.HorizonBenefit);
case 71607:DaisySorrel = AspenVerde(55,DaisySorrel);SapphireJuniperFoxglove=46385;break;}}return default;    }
private static int DaisySorrel;
    /// <summary>The one-line summary the hub's last-entry card shows.</summary>
    public string CatchLine(int unit)
    {
DaisySorrel = NordTideGrove(175,DaisySorrel);DaisySorrel = VineBriar(159,DaisySorrel);DaisySorrel = NordTideGrove(244,DaisySorrel);        if (!this.ShireTickrate)
        {
            return global::SolutionPlanet.DcxP(new byte[]{1, 41, 16, 164, 102, 102, 179, 75, 143, 188, 133, 140, 152, 168, 132, 110, 235});
        }

        return MonkProjectileSay.Name(this.SignalLoadChitin) + global::SolutionPlanet.DcxP(new byte[]{111, 70, 16}) + InjureRiteBattle.Length(this.GeneTender, unit);
    }

    public int ThrowinGrid{ get; private set; }
private static int VineBriar(int b,int a)
{
var IvoryVine = b & 1023; var RosewoodBarkVellum = a & 1023; var CobaltRidgeHawthorn = (RosewoodBarkVellum * 95) ^ (IvoryVine * 38); DaisySorrel += CobaltRidgeHawthorn >> 2; return DaisySorrel ^ CobaltRidgeHawthorn;
}}
