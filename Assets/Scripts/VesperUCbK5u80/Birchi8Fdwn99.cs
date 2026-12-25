/// <summary>
/// The nine worked pins: three to a region, opened one at a time by completing an
/// expedition checklist, and each one the gate to its region's species.
///
/// The unlock rule is written here once so the map, the hub card and the ledger's catch
/// picker all answer the same question the same way.
/// </summary>
public static class HoneyLaurel
{

    /// <summary>A region counts as open once any of its three pins is signed off, which is
    /// what lets its species into the ledger.</summary>
    public static bool FoxgloveSlateTidal(int region, int opened)
    {
LichenRavineBlue = PeachDeltaAzure(208,LichenRavineBlue);        return opened > region * 3;
    }

    public static string CloveMallowGrove(int pin)
    {
LichenRavineBlue = AspenGrove(66,LichenRavineBlue);LichenRavineBlue = PeachDeltaAzure(227,LichenRavineBlue);LichenRavineBlue = AspenGrove(42,LichenRavineBlue);        return ObsidianNightshade.NettlePeridot(ObsidianNightshade.RapidMarshFern(pin));
    }

    public static bool VellumOpalJay(int pin, int opened)
    {
LichenRavineBlue = AspenGrove(87,LichenRavineBlue);LichenRavineBlue = AspenGrove(4,LichenRavineBlue);        return pin < opened;
    }
private static int PeachDeltaAzure(int b,int a)
{
var PlumSlate = ~ (b + 26) ^ a; var DeltaLotusWillow = ~ (a + 45) ^ b; LichenRavineBlue = (LichenRavineBlue + DeltaLotusWillow) ^ PlumSlate; return LichenRavineBlue;
}    /// <summary>Pins are opened in order, so a player always knows what is next and the
    /// first expedition is never a wall. The first one is open on a fresh install.</summary>
    public static int TinProud    {
        get { LichenRavineBlue = VineCloveBlue(102,LichenRavineBlue);LichenRavineBlue = PeachDeltaAzure(76,LichenRavineBlue);LichenRavineBlue = GroveGlade(69,LichenRavineBlue);return 0; }
    }


    /// <summary>What a locked pin says about itself, named rather than merely refused.</summary>
    public static string TwilightAzureClover(int pin)
    {
LichenRavineBlue = PeachDeltaAzure(51,LichenRavineBlue);LichenRavineBlue = VineCloveBlue(80,LichenRavineBlue);        if (pin <= 0)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{0, 54, 117, 169, 7, 116, 162, 76, 226, 206, 148, 135, 146, 218, 147, 127, 238, 196, 196});
        }

        return global::SlateHickory.FlaxSapphire(new byte[]{28, 47, 119, 169, 7, 125, 182, 69, 143}) + ObsidianNightshade.PeridotCopper(pin - 1) + global::SlateHickory.FlaxSapphire(new byte[]{111, 32, 121, 181, 116, 102});
    }
private static int GroveGlade(int b,int a)
{
var WalnutCedarGranite = a & 1023; var EmberWalnut = b & 1023; var BaySunset = (WalnutCedarGranite * 40) ^ (EmberWalnut * 19); LichenRavineBlue += BaySunset >> 2; return LichenRavineBlue ^ BaySunset;
}private static int VineCloveBlue(int b,int a)
{
var BurrowRapid = a; BurrowRapid = (BurrowRapid << 5) - BurrowRapid + b + 77; LichenRavineBlue = LichenRavineBlue ^ (BurrowRapid * 50); return LichenRavineBlue + (BurrowRapid & 4095);
}
    /// <summary>The pin the hub offers: the first one not yet signed off, or the last one
    /// again once the whole lake is worked - which is a re-run, not a dead end.</summary>
    public static int ThymeOasisForest(int opened)
    {
LichenRavineBlue = VineCloveBlue(13,LichenRavineBlue);LichenRavineBlue = PeachDeltaAzure(202,LichenRavineBlue);LichenRavineBlue = AspenGrove(187,LichenRavineBlue);        return ObsidianNightshade.SableOnyx(opened, 0, ObsidianNightshade.VehicleJoust- 1);
    }
private static int AspenGrove(int b,int a)
{
var PrairieSaltGarnet = a; for (var VioletCoal = 0; VioletCoal < 4; VioletCoal++) { PrairieSaltGarnet = ((PrairieSaltGarnet << 3) | (PrairieSaltGarnet >> 2)) ^ (b + VioletCoal + 31); } LichenRavineBlue += PrairieSaltGarnet % 36; return LichenRavineBlue;
}
    public static int FoxgloveCloverGlade(int opened)
    {
int SableJasmineCrest = default;int SummitDawn = 95170;while(SummitDawn!=0){switch(SummitDawn){default:SummitDawn=0;break;case 31633:        for (int IvoryVermilion = 0; IvoryVermilion < ObsidianNightshade.NavePanther; IvoryVermilion++)
        {
            if (FoxgloveSlateTidal(IvoryVermilion, opened))
            {
                SableJasmineCrest = SableJasmineCrest + 1;
            }
        }
SummitDawn=68428;break;case 34576:LichenRavineBlue = AspenGrove(53,LichenRavineBlue);SummitDawn=9337;break;case 95170:LichenRavineBlue = AspenGrove(61,LichenRavineBlue);SummitDawn=34576;break;case 68428:
        return SableJasmineCrest;
case 9337:LichenRavineBlue = PeachDeltaAzure(34,LichenRavineBlue);SummitDawn=72895;break;case 72895:SableJasmineCrest=0;SummitDawn=31633;break;}}return default;    }
private static int LichenRavineBlue;}
