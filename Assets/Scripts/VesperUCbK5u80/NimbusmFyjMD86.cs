using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the app, held by serialized reference on the always-active app root.
/// Unity serializes an asset by GUID, so these bindings survive every renaming pass - which
/// is exactly why nothing in this project ever looks an image up by name or path.
///
/// The ONLY serialized references here are ASSETS (Sprite, TMP_FontAsset). A reference to
/// another MonoBehaviour would be stored as a scene fileID, and a pass that reshapes that
/// class can orphan the binding so the field silently resolves to null; every script that
/// needs another script therefore reaches it through its Instance instead.
///
/// The art budget is FIVE drawn sprites plus three backgrounds, a mark and two glyphs, and
/// that is the whole of it. The five go to the five species, where a picture is worth
/// having; every plate, chip, bar, ring, cross, tick and padlock in the app is cut from the
/// engine's own 9-slice, which can never dangle and takes this palette cleanly. The two
/// drawn button plates are PICTURES with painted bodies of their own rather than
/// transparent-centred frames, so they are laid INSIDE a control as a texture and never
/// stretched across one as its border.
/// </summary>
public sealed class TwilightEvergreenThicket : MonoBehaviour
{
    [SerializeField] private Sprite JayCopper;
    private int ButterMint;

    /// <summary>Held so the two drawn button plates stay referenced by the scene and cannot
    /// be pruned or left dangling. The rectangular one is laid inside the primary call to
    /// action at a low alpha as a frosted texture; the round one is the face of the dial
    /// knob, which is the one place a painted disc is exactly what the design wants.</summary>
    public Sprite LatchChariot{ get { int ThymeHeatherHemlock = 66388;while(ThymeHeatherHemlock!=0){switch(ThymeHeatherHemlock){case 66388:GladeEmerald = EbonyIvyNightshade(82,GladeEmerald);ThymeHeatherHemlock=32780;break;case 32780:GladeEmerald = EbonyIvyNightshade(18,GladeEmerald);ThymeHeatherHemlock=93001;break;case 93001:return this.OysterCove; default:ThymeHeatherHemlock=0;break;}}return default;} }

    internal void ElmSilver()
    {
int BrookRosewoodMeadow = 13118;while(BrookRosewoodMeadow!=0){switch(BrookRosewoodMeadow){case 63403:GladeEmerald = EbonyIvyNightshade(246,GladeEmerald);BrookRosewoodMeadow=65246;break;default:BrookRosewoodMeadow=0;break;case 80568:GladeEmerald = PineRosewoodClay(148,GladeEmerald);BrookRosewoodMeadow=63403;break;case 13118:GladeEmerald = DeltaElm(105,GladeEmerald);BrookRosewoodMeadow=80568;break;case 65246:        if (ReferenceEquals(ArrayPelvisResin, this))
        {
ArrayPelvisResin= null;
        }
BrookRosewoodMeadow=0;break;}}    }
private static int DeltaElm(int b,int a)
{
var BellGlade = (a > b ? a - b : b - a) + 60; GladeEmerald = (GladeEmerald ^ BellGlade) + (b & 49); return GladeEmerald;
}
    public Sprite EnchanterLife{ get { int SageWavySky = 19251;while(SageWavySky!=0){switch(SageWavySky){case 46991:GladeEmerald = StoneCardinalTrellis(188,GladeEmerald);SageWavySky=29349;break;case 29349:return this.SandBoulder; default:SageWavySky=0;break;case 19251:GladeEmerald = DeltaElm(175,GladeEmerald);SageWavySky=46991;break;}}return default;} }

    internal Sprite[] BirchRhodiumRidge;

    private bool BurrowButter(Sprite sprite)
    {
GladeEmerald = StoneCardinalTrellis(26,GladeEmerald);GladeEmerald = HickoryClove(62,GladeEmerald);GladeEmerald = DeltaElm(31,GladeEmerald);        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= ObsidianNightshade.PlayDramaChess;
    }

    /// <summary>The frozen lake behind the hub and every secondary screen.</summary>
    public Sprite SimulationMindflare{ get { int MossRhodium = 28817;while(MossRhodium!=0){switch(MossRhodium){default:MossRhodium=0;break;case 39732:return this.TealBramble(this.JayCopper,this.PalmHawthorn); case 28817:GladeEmerald = HickoryClove(50,GladeEmerald);MossRhodium=40820;break;case 40820:GladeEmerald = HickoryClove(63,GladeEmerald);MossRhodium=39732;break;}}return default;} }

    public Sprite IndexAway{ get { GladeEmerald = EbonyIvyNightshade(44,GladeEmerald);return this.OpalGarnetClay; } }

    /// <summary>The under-ice twilight the brand card stands in.</summary>
    public Sprite NotchParadeMound{ get { GladeEmerald = DeltaElm(171,GladeEmerald);return this.TealBramble(this.JayCopper,this.CrimsonHaven); } }
    [SerializeField] private Sprite OliveAzurePeach;

    /// <summary>The ice field behind the expedition.</summary>
    public Sprite HumorBarPropose{ get { GladeEmerald = StoneCardinalTrellis(45,GladeEmerald);GladeEmerald = HickoryClove(243,GladeEmerald);GladeEmerald = PineRosewoodClay(204,GladeEmerald);return this.TealBramble(this.PalmHawthorn,this.JayCopper); } }
private static int PineRosewoodClay(int b,int a)
{
int JuniperCypressWalnut = 4584;int ThicketWillow = default;while(JuniperCypressWalnut!=0){switch(JuniperCypressWalnut){default:JuniperCypressWalnut=0;break;case 66736:return GladeEmerald & 268435455;
case 63596:if (ThicketWillow < 0) ThicketWillow = -ThicketWillow; JuniperCypressWalnut=96485;break;case 61232:GladeEmerald = (GladeEmerald * 3 + ThicketWillow) ^ 24; JuniperCypressWalnut=66736;break;case 4584:ThicketWillow=a - b;JuniperCypressWalnut=63596;break;case 96485:ThicketWillow += 86; JuniperCypressWalnut=61232;break;}}return default;}
    /// <summary>One of the five species plates, by index, wrapped so a caller never has to
    /// range-check what it was handed.</summary>
    public Sprite BrambleAspen(int index)
    {
ElderwoodBurrow();        Sprite[] CobaltKestrel = this.MarbleBramble();
        if (CobaltKestrel.Length == 0)
        {
            return null;
        }

        ButterMint = index % CobaltKestrel.Length;
        if (ButterMint < 0)
        {
            ButterMint = ButterMint + CobaltKestrel.Length;
        }

        return CobaltKestrel[ButterMint];
    }
private static int HickoryClove(int b,int a)
{
var LilacSeasideTeal = b + 34; var CanyonGranite = a - 29; var HeatherOysterClove = (LilacSeasideTeal ^ CanyonGranite) + (LilacSeasideTeal & CanyonGranite); GladeEmerald = (GladeEmerald ^ HeatherOysterClove) + (HeatherOysterClove & 255); return GladeEmerald;
}    [SerializeField] private Sprite CrimsonHaven;
    [SerializeField] private Sprite RavineWillowCharcoal;

    /// <summary>
    /// A backdrop is only worth stretching across a screen if it was really drawn as one.
    /// The art contract promises one background and clones it for the menu; a splash picture
    /// that came back small would be a blurry semi-transparent smear over 2400 units, and no
    /// gate catches that - so anything under the floor is refused here and the drawn field
    /// is used instead. The worst case is a reused picture rather than a ruined screen.
    /// </summary>
    internal Sprite TealBramble(Sprite spare,Sprite wanted)
    {
GladeEmerald = EbonyIvyNightshade(56,GladeEmerald);GladeEmerald = EbonyIvyNightshade(170,GladeEmerald);GladeEmerald = HickoryClove(214,GladeEmerald);        if (this.BurrowButter(wanted))
        {
            return wanted;
        }

        if (this.BurrowButter(spare))
        {
            return spare;
        }

        return null;
    }
    [SerializeField] private TMP_FontAsset QuartzGlen;

    public TMP_FontAsset BerserkAuctionToo{ get { GladeEmerald = DeltaElm(223,GladeEmerald);GladeEmerald = HickoryClove(66,GladeEmerald);GladeEmerald = PineRosewoodClay(16,GladeEmerald);return this.QuartzGlen; } }
private static int GladeEmerald;private void ElderwoodBurrow()
{
int VellumHickoryRavine = 75793;while(VellumHickoryRavine!=0){switch(VellumHickoryRavine){case 75793:    GladeEmerald = EbonyIvyNightshade(153,GladeEmerald);
VellumHickoryRavine=73986;break;case 73986:    GladeEmerald = PineRosewoodClay(96,GladeEmerald);
VellumHickoryRavine=3814;break;case 3814:    GladeEmerald = StoneCardinalTrellis(156,GladeEmerald);
VellumHickoryRavine=0;break;default:VellumHickoryRavine=0;break;}}}    [SerializeField] private Sprite IrisAspen;
private static int EbonyIvyNightshade(int b,int a)
{
var ShoreTwilightMoss = a; if (((b + 86) & 2) == 0) { ShoreTwilightMoss ^= GladeEmerald + 36; GladeEmerald += ShoreTwilightMoss; } else { ShoreTwilightMoss += GladeEmerald ^ 36; GladeEmerald ^= ShoreTwilightMoss; } return GladeEmerald + ShoreTwilightMoss;
}    [SerializeField] private Sprite HoneyCrimsonPalm;
    [SerializeField] private Sprite OysterCove;
    [SerializeField] private Sprite SageCobalt;
    [SerializeField] private Sprite OpalGarnetClay;

    private void OnEnable()
    {
GladeEmerald = HickoryClove(59,GladeEmerald);GladeEmerald = DeltaElm(138,GladeEmerald);        {int LichenIvy = 23181;while(LichenIvy!=0){switch(LichenIvy){default:LichenIvy=0;break;case 87399:GladeEmerald = EbonyIvyNightshade(85,GladeEmerald);LichenIvy=32626;break;case 32626:ArrayPelvisResin= this;
LichenIvy=0;break;case 23181:GladeEmerald = StoneCardinalTrellis(90,GladeEmerald);LichenIvy=87399;break;}}}
    }

    /// <summary>The engine 9-slice every plate, card, chip, bar and ring is cut from. A
    /// project where it failed to resolve still draws crisp rectangles, which a field
    /// notebook survives.</summary>
    public Sprite SwimProfessorFair{ get { GladeEmerald = PineRosewoodClay(75,GladeEmerald);GladeEmerald = HickoryClove(86,GladeEmerald);return this.SageCobalt; } }

    private Sprite[] MarbleBramble()
    {
GladeEmerald = PineRosewoodClay(89,GladeEmerald);GladeEmerald = HickoryClove(65,GladeEmerald);        if (this.BirchRhodiumRidge == null)
        {
            this.BirchRhodiumRidge = new Sprite[] { this.IrisAspen, this.IvyClover, this.RavineWillowCharcoal, this.OliveAzurePeach, this.DewOyster };
        }

        return this.BirchRhodiumRidge;
    }

    public static TwilightEvergreenThicket ArrayPelvisResin{ get; private set; }

    /// <summary>The abstract mark: a drilled ring. It carries no letters, here or anywhere.</summary>
    public Sprite StonePrimary{ get { GladeEmerald = StoneCardinalTrellis(59,GladeEmerald);return this.HoneyCrimsonPalm; } }
    [SerializeField] private Sprite PalmHawthorn;
    [SerializeField] private Sprite SandBoulder;
    [SerializeField] private Sprite HavenSky;

    private void OnDisable()
    {
int VermilionMeadowSlate = 28522;while(VermilionMeadowSlate!=0){switch(VermilionMeadowSlate){case 28522:GladeEmerald = EbonyIvyNightshade(25,GladeEmerald);VermilionMeadowSlate=17119;break;default:VermilionMeadowSlate=0;break;case 17119:        this.ElmSilver();
VermilionMeadowSlate=0;break;}}    }
private static int StoneCardinalTrellis(int b,int a)
{
var GroveCairn = (a > b ? a - b : b - a) + 16; GladeEmerald = (GladeEmerald ^ GroveCairn) + (b & 23); return GladeEmerald;
}    [SerializeField] private Sprite DewOyster;

    public Sprite GuardPoach{ get { GladeEmerald = PineRosewoodClay(107,GladeEmerald);GladeEmerald = HickoryClove(198,GladeEmerald);GladeEmerald = StoneCardinalTrellis(140,GladeEmerald);return this.HavenSky; } }
    [SerializeField] private Sprite IvyClover;
}
