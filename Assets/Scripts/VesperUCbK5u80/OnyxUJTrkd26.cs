using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// The thirty ice cells, drawn in uGUI like everything else in this app.
///
/// A board of world sprites would have to be sized from the camera, ordered below the
/// popups and matched to the aspect of whatever the art stage drew; a board of Images takes
/// its geometry from the same canvas units the rest of the layout is written in, and the
/// numbers it uses are the ones in IsyConfig that the capture scenario is also solved from.
/// Two copies of a cell pitch is how a tap starts landing in the gap between cells.
///
/// Every cell keeps its own handles - rim, body, the two labels, the marker pip and the
/// drilled disc - so a repaint is a colour and a string rather than a rebuild. Rebuilding
/// thirty cells on every tap would throw away the very rects the router is holding.
/// </summary>
public sealed class MapleClove
{
private static int SandShore(int b,int a)
{
var TwilightBoulder = a; TwilightBoulder = (TwilightBoulder << 5) - TwilightBoulder + b + 93; BoulderMarigoldTidal = BoulderMarigoldTidal ^ (TwilightBoulder * 52); return BoulderMarigoldTidal + (TwilightBoulder & 4095);
}
    private void FernCedarStone(System.Action<int> onTap,int index)
    {
BoulderMarigoldTidal = SandShore(104,BoulderMarigoldTidal);BoulderMarigoldTidal = FlaxClaySage(154,BoulderMarigoldTidal);BoulderMarigoldTidal = FernAshStone(174,BoulderMarigoldTidal);        float HickoryKestrel = ObsidianNightshade.ProfitEnchanter* (ObsidianNightshade.GladeOpalHeather(index) + 0.5f);
        int SpireTundra = index;
        float CloverCharcoalPine = ObsidianNightshade.ProfitEnchanter* (ObsidianNightshade.HickorySable(index) + 0.5f);
        RectTransform SorrelEmber = NightshadeThyme.EmberLichenOrchid(this.BeechFoxglove, global::SlateHickory.FlaxSapphire(new byte[]{12, 3, 92, 139}) + index.ToString(), HickoryKestrel, CloverCharcoalPine, ObsidianNightshade.SinglefireTiredInvite, ObsidianNightshade.SinglefireTiredInvite);
        this.ElmBasaltClay[index] = SorrelEmber;

        this.MallowMaple[index] = NightshadeThyme.DawnIvory(SorrelEmber, NightshadeThyme.SavannaNettlePeach(), StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.25f), 16f);
        RectTransform HollyPineRidge = NightshadeThyme.OysterBlueGarnet(SorrelEmber, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 84, 158}), 4f, 4f, 4f, 4f);
        this.ObsidianBirch[index] = NightshadeThyme.DawnIvory(HollyPineRidge, NightshadeThyme.SavannaNettlePeach(), StoneOnyx.AegisFeel, 13f);

        RectTransform StoneCedarPeridot = NightshadeThyme.CypressObsidian(HollyPineRidge, global::SlateHickory.FlaxSapphire(new byte[]{7, 9, 92, 130}), 0f, 0f, ObsidianNightshade.SinglefireTiredInvite* 0.52f, ObsidianNightshade.SinglefireTiredInvite* 0.52f);
        this.ElmAmberHawthorn[index] = NightshadeThyme.DawnIvory(StoneCedarPeridot, NightshadeThyme.SavannaNettlePeach(), StoneOnyx.SorcererGiantTrequartista, ObsidianNightshade.SinglefireTiredInvite* 0.26f);
        StoneCedarPeridot.gameObject.SetActive(false);

        RectTransform NettleGrove = NightshadeThyme.EmberLichenOrchid(HollyPineRidge, global::SlateHickory.FlaxSapphire(new byte[]{29, 3, 81, 131, 78, 92, 151}), (ObsidianNightshade.SinglefireTiredInvite- 8f) * 0.5f, VioletValleyCove, ObsidianNightshade.SinglefireTiredInvite- 28f, 62f);
        this.VermilionTidal[index] = NightshadeThyme.HemlockForest(NettleGrove, this.Font(), "", ObsidianNightshade.LogicEditInterstitial+ 12f, StoneOnyx.SorcererGiantTrequartista);

        RectTransform CharcoalOak = NightshadeThyme.EmberLichenOrchid(HollyPineRidge, global::SlateHickory.FlaxSapphire(new byte[]{24, 9, 66, 131}), (ObsidianNightshade.SinglefireTiredInvite- 8f) * 0.5f, OliveLichen, ObsidianNightshade.SinglefireTiredInvite- 28f, 44f);
        this.CopperRapidSorrel[index] = NightshadeThyme.HemlockForest(CharcoalOak, this.Font(), "", ObsidianNightshade.MyselfDifferSmile- 2f, StoneOnyx.BorderlandMipmapGloom);

        RectTransform MyrtleBrookDawn = NightshadeThyme.SorrelSpire(HollyPineRidge, global::SlateHickory.FlaxSapphire(new byte[]{2, 7, 66, 140, 66, 64}));
        MyrtleBrookDawn.anchorMin = new Vector2(1f, 1f);
        MyrtleBrookDawn.anchorMax = new Vector2(1f, 1f);
        SaltHarbor(MyrtleBrookDawn);
        this.ElderwoodShoreSky[index] = MyrtleBrookDawn;
        MyrtleBrookDawn.gameObject.SetActive(false);

        ButterCedar.CypressFlaxJasmine(SorrelEmber, 0, () => onTap(SpireTundra));
    }

    /// <summary>Repaint every cell from the run. A tested cell wears the colour of what was
    /// found and prints its reading; an untested one stays blank snow, because the whole
    /// decision of the game is which blank cell is worth two units of daylight.</summary>
    public void BlossomMagnoliaBlossom(ObsidianOnyxLotus run)
    {
BoulderMarigoldTidal = ThicketOyster(78,BoulderMarigoldTidal);        if (run == null)
        {
            return;
        }

        for (int StoneSilverStone = 0; StoneSilverStone < ObsidianNightshade.BracerOreIgnore; StoneSilverStone++)
        {
            this.EbonyThicket(StoneSilverStone,run);
        }
    }
    private readonly Image[] ObsidianBirch = new Image[ObsidianNightshade.BracerOreIgnore];
    private readonly Image[] ElmAmberHawthorn = new Image[ObsidianNightshade.BracerOreIgnore];
private void SaltHarbor(global::UnityEngine.RectTransform marker)
{
    marker.pivot = new Vector2(1f, 1f);
    marker.sizeDelta = new Vector2(HarborFirSalt, HarborFirSalt);
    marker.anchoredPosition = new Vector2(-10f, -10f);
    NightshadeThyme.DawnIvory(marker, NightshadeThyme.SavannaNettlePeach(), StoneOnyx.HumerusRetire, HarborFirSalt * 0.5f);
}
    public RectTransform LiquidSeatHunt    {
        get { BoulderMarigoldTidal = ThicketOyster(193,BoulderMarigoldTidal);BoulderMarigoldTidal = StoneOysterGlen(152,BoulderMarigoldTidal);BoulderMarigoldTidal = ThicketOyster(157,BoulderMarigoldTidal);return this.BeechFoxglove; }
    }
    private const float HarborFirSalt = 44f;

    public MapleClove Init(RectTransform frame, System.Action<int> onTap)
    {
BoulderMarigoldTidal = SandShore(211,BoulderMarigoldTidal);        this.BeechFoxglove = NightshadeThyme.EmberLichenOrchid(frame, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 81, 149, 67}), ObsidianNightshade.FlareWaxFable, ObsidianNightshade.SycamoreHotKeep,
            ObsidianNightshade.KioskRadio, ObsidianNightshade.DareVision);
        for (int RavineLavenderMarigold = 0; RavineLavenderMarigold < ObsidianNightshade.BracerOreIgnore; RavineLavenderMarigold++)
        {
            this.FernCedarStone(onTap,RavineLavenderMarigold);
        }

        return this;
    }

    private void EbonyThicket(int index,ObsidianOnyxLotus run)
    {
BoulderMarigoldTidal = ThicketOyster(194,BoulderMarigoldTidal);BoulderMarigoldTidal = ThicketOyster(145,BoulderMarigoldTidal);        HemlockNettle LavenderClove = run.BladeVigil.ShoreMossCrest(index);
        if (LavenderClove == null || this.ObsidianBirch[index] == null)
        {
            return;
        }

        bool BellFlax = run.FarrierMaximumElastico== index;
        this.MallowMaple[index].color = BellFlax
            ? StoneOnyx.SentryDpsReward            : StoneOnyx.WillowBramble(StoneOnyx.ScytheFishingFly, 0.25f);

        if (!LavenderClove.LuteIgnore)
        {
            this.ObsidianBirch[index].color = StoneOnyx.AegisFeel;
            SaltMyrtleDew.CoveBay(this.VermilionTidal[index], "");
            SaltMyrtleDew.CoveBay(this.CopperRapidSorrel[index], "");
            this.ElderwoodShoreSky[index].gameObject.SetActive(false);
            this.ElmAmberHawthorn[index].gameObject.SetActive(false);
            return;
        }

        Color CloveHollyBreeze = StoneOnyx.OakWillowIvory(LavenderClove.HornpipeSpecialStamp);
        this.ObsidianBirch[index].color = LavenderClove.CountryTransparentVictim? StoneOnyx.QuartzCardinalLagoon(CloveHollyBreeze, 0.35f) : CloveHollyBreeze;

        bool SunsetMarigold = !LavenderClove.HalfspaceGunslinger;
        SaltMyrtleDew.CoveBay(this.VermilionTidal[index], SunsetMarigold ? LavenderClove.LiverScythe.ToString() : "");
        SaltMyrtleDew.BellFoxglove(this.VermilionTidal[index], StoneOnyx.MintRhodiumHemlock(LavenderClove.HornpipeSpecialStamp));
        SaltMyrtleDew.CoveBay(this.CopperRapidSorrel[index], LavenderClove.UmberCove());
        SaltMyrtleDew.BellFoxglove(this.CopperRapidSorrel[index], StoneOnyx.MintRhodiumHemlock(LavenderClove.HornpipeSpecialStamp));

        this.ElderwoodShoreSky[index].gameObject.SetActive(LavenderClove.EpitaphSymbolFetter);
        this.ElmAmberHawthorn[index].gameObject.SetActive(LavenderClove.InstantDock);
    }
private static int BoulderMarigoldTidal;    private const float OliveLichen = 118f;
private static int BreezeMidnightSapphire(int b,int a)
{
var BayTopaz = a; var HoneyOpal = b; BayTopaz += HoneyOpal & 24; HoneyOpal ^= BayTopaz & 53; BayTopaz -= HoneyOpal >> 2; BoulderMarigoldTidal = BoulderMarigoldTidal ^ BayTopaz ^ HoneyOpal; return BoulderMarigoldTidal;
}private static int FlaxClaySage(int b,int a)
{
var VineTanager = (a > b ? a - b : b - a) + 73; BoulderMarigoldTidal = (BoulderMarigoldTidal ^ VineTanager) + (b & 52); return BoulderMarigoldTidal;
}
    internal TMP_FontAsset Font()
    {
BoulderMarigoldTidal = BreezeMidnightSapphire(51,BoulderMarigoldTidal);        TwilightEvergreenThicket OakDaisy = TwilightEvergreenThicket.ArrayPelvisResin;
        return OakDaisy == null ? null : OakDaisy.BerserkAuctionToo;
    }
    private readonly Image[] MallowMaple = new Image[ObsidianNightshade.BracerOreIgnore];
    private readonly TextMeshProUGUI[] CopperRapidSorrel = new TextMeshProUGUI[ObsidianNightshade.BracerOreIgnore];
    private readonly RectTransform[] ElmBasaltClay = new RectTransform[ObsidianNightshade.BracerOreIgnore];
    private const float VioletValleyCove = 66f;
    private readonly RectTransform[] ElderwoodShoreSky = new RectTransform[ObsidianNightshade.BracerOreIgnore];
private static int TundraClay(int b,int a)
{
var EbonyJade = a; for (var CopperDawn = 0; CopperDawn < 2; CopperDawn++) { var SeasideRapidGlade = EbonyJade; EbonyJade = b ^ 20 ^ BoulderMarigoldTidal; b = SeasideRapidGlade + 38; } BoulderMarigoldTidal = EbonyJade + b; return BoulderMarigoldTidal;
}private static int StoneOysterGlen(int b,int a)
{
var MyrtleOnyxThyme = a ^ (b << 3) ^ 79; if (MyrtleOnyxThyme < 0) MyrtleOnyxThyme = -MyrtleOnyxThyme + 31; BoulderMarigoldTidal = (BoulderMarigoldTidal * 5 + MyrtleOnyxThyme) ^ 31; return BoulderMarigoldTidal;
}
    public RectTransform ShoreMossCrest(int index)
    {
BoulderMarigoldTidal = TundraClay(234,BoulderMarigoldTidal);        if (index < 0 || index >= this.ElmBasaltClay.Length)
        {
            return null;
        }

        return this.ElmBasaltClay[index];
    }
    internal readonly TextMeshProUGUI[] VermilionTidal = new TextMeshProUGUI[ObsidianNightshade.BracerOreIgnore];
private static int ThicketOyster(int b,int a)
{
var JasmineEvergreenBlossom = (a & 255) << 8 | (b & 255); BoulderMarigoldTidal = BoulderMarigoldTidal ^ JasmineEvergreenBlossom ^ 56; return (BoulderMarigoldTidal * 14) & 16777215;
}
    public RectTransform PeridotShale(int index)
    {
BoulderMarigoldTidal = TundraClay(105,BoulderMarigoldTidal);        if (index < 0 || index >= this.ElmAmberHawthorn.Length || this.ElmAmberHawthorn[index] == null)
        {
            return null;
        }

        return this.ElmAmberHawthorn[index].rectTransform;
    }

    private RectTransform BeechFoxglove;
private static int FernAshStone(int b,int a)
{
var LindenFernMaple = (a & 78) ^ (b | 46); var StoneNettle = LindenFernMaple ^ (BoulderMarigoldTidal >> 1); BoulderMarigoldTidal = StoneNettle + LindenFernMaple; return BoulderMarigoldTidal;
}}
