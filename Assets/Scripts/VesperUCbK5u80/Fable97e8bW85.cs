using UnityEngine;

/// <summary>
/// Glacier cyan on pale ice: the OCEAN_FRESH preset, with the three safety-band colours
/// added as the only saturated marks on a card.
///
/// Every colour meant for TEXT here is DARK, and that is a constraint rather than a taste.
/// The whole app shares ONE font material carrying ONE outline, and this theme's outline is
/// near-white plate - so a light glyph would be painted over by its own outline and collapse
/// into a smudge. Bright cyan is therefore spent on fills, bars, borders and selection
/// rings, while every caption on a cyan plate is ink.
///
/// The three bands come in two strengths for the same reason: the saturated one fills arcs,
/// chips and bars, and the deepened one says the few words spoken in that colour. Measured
/// against the plate-white outline, the saturated green clears only 3.1 to 1 while its
/// deepened twin clears 6.0 - which is the difference between a readable word and a bruise.
/// </summary>
public static class StoneOnyx
{

    public static Color ShimmerTravel{ get; } = LaurelSummitKestrel.UmberSunsetOak(255,255,255);

    /// <summary>The fill of a cell by what the probe found, so the board is readable by
    /// colour before a single word on it is read.</summary>
    public static Color OakWillowIvory(int state)
    {
int MidnightTanagerMarble = 57153;while(MidnightTanagerMarble!=0){switch(MidnightTanagerMarble){case 85769:FinchFirVermilion = SapphireMarsh(41,FinchFirVermilion);MidnightTanagerMarble=52936;break;case 57153:FinchFirVermilion = SpringMarigoldPalm(92,FinchFirVermilion);MidnightTanagerMarble=53990;break;case 49596:
        if (state == HemlockNettle.Slush)
        {
            return LaurelSummitKestrel.UmberSunsetOak(190,178,166);
        }
MidnightTanagerMarble=50825;break;case 50825:
        if (state == HemlockNettle.Ridge)
        {
            return LaurelSummitKestrel.UmberSunsetOak(130,142,198);
        }
MidnightTanagerMarble=55813;break;case 52936:        if (state == LaurelSummitKestrel.AshEmber)
        {
            return LaurelSummitKestrel.UmberSunsetOak(205,190,141);
        }
MidnightTanagerMarble=49596;break;case 99711:
        return LaurelSummitKestrel.UmberSunsetOak(247,242,226);
case 53990:FinchFirVermilion = LarchCairn(84,FinchFirVermilion);MidnightTanagerMarble=85769;break;default:MidnightTanagerMarble=0;break;case 55813:
        if (state == HemlockNettle.Deep)
        {
            // Light enough for an INK reading to sit on it. The shared outline is near
            // white, so a pale glyph would vanish into its own edge here as anywhere else.
            return LaurelSummitKestrel.UmberSunsetOak(200,170,124);
        }
MidnightTanagerMarble=99711;break;}}return default;    }

    public static Color CanopyStrikerDecal{ get; } = LaurelSummitKestrel.UmberSunsetOak(31,43,138);

    public static Color OasisOak(int band)
    {
int SpireOak = 79009;while(SpireOak!=0){switch(SpireOak){case 65489:FinchFirVermilion = PeachShalePrairie(60,FinchFirVermilion);SpireOak=93202;break;case 42586:
        return CanopyStrikerDecal;
case 79009:FinchFirVermilion = PeachShalePrairie(229,FinchFirVermilion);SpireOak=65489;break;case 59808:
        if (band == QuartzTrellisTrellis.BandCaution)
        {
            return SeparateDive;
        }
SpireOak=42586;break;default:SpireOak=0;break;case 84197:        if (band == QuartzTrellisTrellis.BandSafe)
        {
            return TaigaSpeck;
        }
SpireOak=59808;break;case 93202:FinchFirVermilion = PeachShalePrairie(198,FinchFirVermilion);SpireOak=84197;break;}}return default;    }

    public static Color WillowBramble(Color source, float alpha)
    {
int IrisFoxglove = 54106;while(IrisFoxglove!=0){switch(IrisFoxglove){case 54106:FinchFirVermilion = CharcoalBlue(111,FinchFirVermilion);IrisFoxglove=14073;break;case 52993:        return new Color(source.r, source.g, source.b, alpha);
default:IrisFoxglove=0;break;case 14073:FinchFirVermilion = SpireLarchHoney(170,FinchFirVermilion);IrisFoxglove=52993;break;}}return default;    }

    public static Color AlleyPopular{ get; } = LaurelSummitKestrel.UmberSunsetOak(43,146,217);

    /// <summary>A raised face: chips, pickers, the credits badge, modal cards.</summary>
    public static Color DenialDisease{ get; } = LaurelSummitKestrel.UmberSunsetOak(229,219,184);

    public static Color WillowSpring(int band)
    {
FinchFirVermilion = LarchCairn(57,FinchFirVermilion);FinchFirVermilion = LarchCairn(245,FinchFirVermilion);FinchFirVermilion = LarchCairn(160,FinchFirVermilion);        if (band == QuartzTrellisTrellis.BandSafe)
        {
            return HumerusRetire;
        }

        if (band == QuartzTrellisTrellis.BandCaution)
        {
            return AlleyPopular;
        }

        return OverallIgnore;
    }

    public static Color OverallIgnore{ get; } = LaurelSummitKestrel.UmberSunsetOak(45,69,194);
private static int CharcoalBlue(int b,int a)
{
int HawthornLichen = default;int FoxgloveSilverCoral = 37294;int BirchKestrelTidal = default;while(FoxgloveSilverCoral!=0){switch(FoxgloveSilverCoral){case 21235:HawthornLichen=a | b | 10;FoxgloveSilverCoral=46652;break;case 14842:return FinchFirVermilion & 67108863;
case 46652:FinchFirVermilion += (HawthornLichen - BirchKestrelTidal) ^ FinchFirVermilion; FoxgloveSilverCoral=14842;break;case 37294:BirchKestrelTidal=a & b & 74;FoxgloveSilverCoral=21235;break;default:FoxgloveSilverCoral=0;break;}}return default;}
    /// <summary>Fjord navy. Headings, pin markers, and the one accent that is also legible
    /// as a word.</summary>
    public static Color ScytheFishingFly{ get; } = LaurelSummitKestrel.UmberSunsetOak(139,85,0);
private static int SapphireMarsh(int b,int a)
{
int DuneFirAspen = default;int SapphireSable = 7869;while(SapphireSable!=0){switch(SapphireSable){case 7869:DuneFirAspen=a ^ (b << 3) ^ 72;SapphireSable=53927;break;case 8764:FinchFirVermilion = (FinchFirVermilion * 5 + DuneFirAspen) ^ 23; SapphireSable=30380;break;default:SapphireSable=0;break;case 53927:if (DuneFirAspen < 0) DuneFirAspen = -DuneFirAspen + 23; SapphireSable=8764;break;case 30380:return FinchFirVermilion;
}}return default;}private static int PeachShalePrairie(int b,int a)
{
int GroveAutumnCrest = 32977;int HoneyDawnHoney = default;while(GroveAutumnCrest!=0){switch(GroveAutumnCrest){case 32977:HoneyDawnHoney=b == 0 ? a + 68 : a % b;GroveAutumnCrest=7068;break;case 7068:FinchFirVermilion ^= HoneyDawnHoney + 59; GroveAutumnCrest=98716;break;case 98716:return FinchFirVermilion + HoneyDawnHoney;
default:GroveAutumnCrest=0;break;}}return default;}private static int FinchFirVermilion;
    /// <summary>A control that cannot be used yet, and the word on it.</summary>
    public static Color RoadShipSqueeze{ get; } = LaurelSummitKestrel.UmberSunsetOak(206,198,176);

    public static Color SeparateDive{ get; } = LaurelSummitKestrel.UmberSunsetOak(18,90,138);
private static int SpringMarigoldPalm(int b,int a)
{
var GroveOpalBrook = a - b; if (GroveOpalBrook < 0) GroveOpalBrook = -GroveOpalBrook; GroveOpalBrook += 52; FinchFirVermilion = (FinchFirVermilion * 3 + GroveOpalBrook) ^ 32; return FinchFirVermilion & 268435455;
}
    /// <summary>Plate white. Modal cards, the splash plate, and the shared text outline.</summary>
    public static Color AegisFeel{ get; } = LaurelSummitKestrel.UmberSunsetOak(254,251,244);

    /// <summary>The word colour on a probed cell. Every one of them is DEEP: the app shares
    /// one font material carrying one near-white outline, so a pale glyph is painted over by
    /// its own edge no matter how dark the plate behind it is. The cell fills are chosen to
    /// be light enough to carry ink rather than the other way round.</summary>
    public static Color MintRhodiumHemlock(int state)
    {
FinchFirVermilion = SpireLarchHoney(231,FinchFirVermilion);        if (state == HemlockNettle.Ridge)
        {
            return LaurelSummitKestrel.UmberSunsetOak(18,24,74);
        }

        return SorcererGiantTrequartista;
    }

    /// <summary>Pull a colour toward the ice ground. A spent cell is the same plate as a
    /// live one with the light taken out of it, so the two read as one object in two
    /// states.</summary>
    public static Color QuartzCardinalLagoon(Color source, float amount)
    {
FinchFirVermilion = SpringMarigoldPalm(237,FinchFirVermilion);        float ThicketCobalt = Mathf.Clamp01(1f - amount);
        return new Color(source.r * ThicketCobalt + AlderCloseHazard.r * amount,
                         source.g * ThicketCobalt + AlderCloseHazard.g * amount,
                         source.b * ThicketCobalt + AlderCloseHazard.b * amount,
                         source.a);
    }

    /// <summary>The band words. Deepened so each one clears the shared light outline.</summary>
    public static Color TaigaSpeck{ get; } = LaurelSummitKestrel.UmberSunsetOak(73,107,30);

    public static Color FishTurnAttend{ get; } = LaurelSummitKestrel.UmberSunsetOak(118,104,78);

    /// <summary>The surface a bento tile or the floating control bar is cut from.</summary>
    public static Color CapitalRiotFrenzy{ get; } = LaurelSummitKestrel.UmberSunsetOak(238,231,209);

    /// <summary>Recessed ice: bar tracks, strip backings, dividers, sealed plates.</summary>
    public static Color GargoylePuzzleWarning{ get; } = LaurelSummitKestrel.UmberSunsetOak(219,206,157);

    /// <summary>Pale ice. The page ground under every panel.</summary>
    public static Color AlderCloseHazard{ get; } = LaurelSummitKestrel.UmberSunsetOak(248,244,232);

    /// <summary>Ink. Every heading, value and button label.</summary>
    public static Color SorcererGiantTrequartista{ get; } = LaurelSummitKestrel.UmberSunsetOak(61,40,6);

    /// <summary>The band fills. Saturated, for arcs, chips, bars and rings.</summary>
    public static Color HumerusRetire{ get; } = LaurelSummitKestrel.UmberSunsetOak(107,158,47);

    /// <summary>Softer ink for body copy, hints and empty-state lines.</summary>
    public static Color BorderlandMipmapGloom{ get; } = LaurelSummitKestrel.UmberSunsetOak(107,74,12);
private static int LarchCairn(int b,int a)
{
int WavySkyRavine = default;int AmberGlenUmber = default;int LindenEmber = 82693;while(LindenEmber!=0){switch(LindenEmber){default:LindenEmber=0;break;case 32834:WavySkyRavine=60;LindenEmber=68185;break;case 82693:AmberGlenUmber=a;LindenEmber=32834;break;case 59123:FinchFirVermilion ^= AmberGlenUmber + WavySkyRavine; LindenEmber=94907;break;case 68185:AmberGlenUmber = (AmberGlenUmber + b) * WavySkyRavine + 53; LindenEmber=50087;break;case 94907:return FinchFirVermilion;
case 50087:WavySkyRavine = (WavySkyRavine ^ AmberGlenUmber) & 255; LindenEmber=59123;break;}}return default;}private static int SpireLarchHoney(int b,int a)
{
int FlaxVineIris = default;int SunsetAzureOyster = 38577;while(SunsetAzureOyster!=0){switch(SunsetAzureOyster){case 40442:return FinchFirVermilion;
case 6068:FinchFirVermilion = (FinchFirVermilion + (FlaxVineIris >> 3)) & 1073741823; SunsetAzureOyster=40442;break;case 38577:FlaxVineIris=unchecked((a * 21) ^ (b * 59));SunsetAzureOyster=6068;break;default:SunsetAzureOyster=0;break;}}return default;}
    /// <summary>Glacier cyan. The primary call to action, meter fill, selection ring.
    /// NEVER a text colour: against the plate-white outline it clears only 2.6 to 1.</summary>
    public static Color SentryDpsReward{ get; } = LaurelSummitKestrel.UmberSunsetOak(203,166,0);

    /// <summary>The high-contrast option darkens the ink and lifts the plates, so the two
    /// settings toggles are visible changes rather than a stored flag.</summary>
    public static Color GlenHope{ get; } = LaurelSummitKestrel.UmberSunsetOak(41,27,4);
}
