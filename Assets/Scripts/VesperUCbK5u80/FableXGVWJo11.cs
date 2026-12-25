using UnityEngine;
using TMPro;

/// <summary>
/// The one place every TMP label in this app is configured: word wrapping OFF so the engine
/// never decides where a line ends, breaks placed by hand in the string, autosize ALWAYS on,
/// and the minimum held above the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in release".
/// A line that will not fit at the floor gets a hand-placed break instead of a smaller font.
///
/// Nothing here reads fontMaterial. On a label whose first frame has not run that THROWS
/// rather than returning null, and one throw inside a screen build leaves the rest of the
/// screen unbuilt. The outline lives in the shared font material, themed to this palette, so
/// no label needs an instance of its own.
/// </summary>
public static class SaltMyrtleDew
{
private static int HavenFernGrove(int b,int a)
{
var LotusMarsh = (a & 51) ^ (b | 50); var LavenderSapphire = LotusMarsh ^ (IvorySavanna >> 1); IvorySavanna = LavenderSapphire + LotusMarsh; return IvorySavanna;
}private static int CoalVellum(int b,int a)
{
var BrambleVellumKestrel = (a ^ 57) | 1; var ShaleHoneyJay = 0; for (var BeechCherryCypress = 0; BeechCherryCypress < 3; BeechCherryCypress++) ShaleHoneyJay = (ShaleHoneyJay + BrambleVellumKestrel) ^ (b + BeechCherryCypress * 60); IvorySavanna ^= ShaleHoneyJay; return IvorySavanna;
}private static int GarnetEvergreenSable(int b,int a)
{
int BellMagnoliaVermilion = 3668;int FirHickoryHickory = default;while(BellMagnoliaVermilion!=0){switch(BellMagnoliaVermilion){case 3668:FirHickoryHickory=a;BellMagnoliaVermilion=50414;break;default:BellMagnoliaVermilion=0;break;case 50414:FirHickoryHickory = (FirHickoryHickory << 5) - FirHickoryHickory + b + 82; BellMagnoliaVermilion=16527;break;case 16527:IvorySavanna = IvorySavanna ^ (FirHickoryHickory * 16); BellMagnoliaVermilion=78070;break;case 78070:return IvorySavanna + (FirHickoryHickory & 4095);
}}return default;}private static int ButterObsidianCrest(int b,int a)
{
var ThymeSorrelGlade = unchecked((a * 28) ^ (b * 16)); IvorySavanna = (IvorySavanna + (ThymeSorrelGlade >> 3)) & 1073741823; return IvorySavanna;
}private static int IvorySavanna;    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
IvorySavanna = CoalVellum(66,IvorySavanna);IvorySavanna = CrimsonMintRosewood(72,IvorySavanna);IvorySavanna = ButterObsidianCrest(241,IvorySavanna);        if (label == null)
        {
            return;
        }

        if (font != null)
        {
            label.font = font;
        }

        CloverHollyEmerald(label);
        label.fontSizeMax = Mathf.Max(ObsidianNightshade.LatticeFameDescribe, size);
        label.fontSize = Mathf.Max(ObsidianNightshade.LatticeFameDescribe, size);
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = false;
    }

    public static void CoveBay(TextMeshProUGUI label, string value)
    {
IvorySavanna = CoalVellum(157,IvorySavanna);IvorySavanna = CoalVellum(243,IvorySavanna);IvorySavanna = PrairieAutumn(10,IvorySavanna);        if (label == null)
        {
            return;
        }

        label.text = value;
    }

    /// <summary>A count against a total, the way every bar and quota in the app says it.</summary>
    public static string OakDeltaFir(int value, int total)
    {
IvorySavanna = AzureVineCopper(140,IvorySavanna);IvorySavanna = CrimsonMintRosewood(77,IvorySavanna);IvorySavanna = AzureVineCopper(90,IvorySavanna);        return value.ToString() + global::SlateHickory.FlaxSapphire(new byte[]{111, 73, 16}) + total.ToString();
    }
private static int CrimsonMintRosewood(int b,int a)
{
var ThymeButterSapphire = (a & 62) ^ (b | 57); var StoneHoneyJasmine = ThymeButterSapphire ^ (IvorySavanna >> 1); IvorySavanna = StoneHoneyJasmine + ThymeButterSapphire; return IvorySavanna;
}
    /// <summary>A day number written as a short stamp. The ledger wants a date on every
    /// entry and the app has no calendar of its own, so the day the entry was filed is
    /// counted from the same epoch the daily drill uses.</summary>
    public static string TidalQuartz(int day)
    {
IvorySavanna = AzureVineCopper(154,IvorySavanna);IvorySavanna = CoalVellum(23,IvorySavanna);IvorySavanna = CoralCloverSorrel(234,IvorySavanna);        return global::SlateHickory.FlaxSapphire(new byte[]{11, 39, 105, 199}) + day.ToString();
    }

    public static void HeatherCardinal(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
IvorySavanna = ButterObsidianCrest(45,IvorySavanna);IvorySavanna = AzureVineCopper(161,IvorySavanna);        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }
private static int AzureVineCopper(int b,int a)
{
var FrostEvergreen = (a % 17) + (b % 19) + 41; var CoalLaurelDawn = (FrostEvergreen * 57) ^ IvorySavanna; IvorySavanna = CoalLaurelDawn + FrostEvergreen; return CoalLaurelDawn;
}
    public static void BellFoxglove(TextMeshProUGUI label, Color colour)
    {
IvorySavanna = ButterObsidianCrest(150,IvorySavanna);IvorySavanna = CrimsonMintRosewood(180,IvorySavanna);IvorySavanna = ButterObsidianCrest(250,IvorySavanna);        if (label == null)
        {
            return;
        }

        label.color = colour;
    }
private static int CoralCloverSorrel(int b,int a)
{
var FrostShaleMaple = b | 19; var GlenForest = ~a ^ 55; IvorySavanna = (IvorySavanna + GlenForest) ^ FrostShaleMaple; return IvorySavanna - GlenForest;
}
    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string OrchardCloverSage(string first, string second)
    {
IvorySavanna = AzureVineCopper(48,IvorySavanna);IvorySavanna = CrimsonMintRosewood(191,IvorySavanna);IvorySavanna = HavenFernGrove(53,IvorySavanna);        return first + ObsidianNightshade.TonightSoupInsure+ second;
    }
private static void CloverHollyEmerald(global::TMPro.TextMeshProUGUI label)
{
    label.textWrappingMode = TextWrappingModes.NoWrap;
    label.overflowMode = TextOverflowModes.Overflow;
    label.enableAutoSizing = true;
    label.fontSizeMin = ObsidianNightshade.LatticeFameDescribe;
}private static int PrairieAutumn(int b,int a)
{
var ElmButterOak = a ^ (b << 3) ^ 80; if (ElmButterOak < 0) ElmButterOak = -ElmButterOak + 56; IvorySavanna = (IvorySavanna * 5 + ElmButterOak) ^ 56; return IvorySavanna;
}}
