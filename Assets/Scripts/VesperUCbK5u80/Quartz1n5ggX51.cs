using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// The whole app is uGUI built at runtime on one canvas, so this factory is the only place a
/// RectTransform is ever positioned.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and only its width moves. That buys ONE placement convention that
/// works everywhere: every screen opens a 1080-wide Frame centred in the canvas, and inside
/// it a box is placed by its CENTRE at x from the frame's left edge and y DOWN from its top.
/// Both numbers are absolute on every phone, which is what lets the review capture be solved
/// out of the layout rather than estimated from a picture.
///
/// Every runtime label is point-anchored with an explicit sizeDelta set BEFORE the TMP
/// component is added. Flipping a rect to stretch anchors and then adding a Graphic
/// re-derives its offsets around the pivot, and the leading characters then fall off the
/// left of the screen on device while the editor shows them fine.
///
/// Every graphic is created with raycastTarget = false. Input belongs to IsyRouter, which
/// hit-tests the registered rects itself, so a uGUI raycast could only ever deliver a
/// second, competing event.
/// </summary>
public static class NightshadeThyme
{

    /// <summary>A plate fading from one colour to another, used for the red flash a ridge
    /// throws over the board and for the confirmation banner.</summary>
    public static System.Collections.IEnumerator CoalPeonySilver(Image image, Color peak, float seconds)
    {
AshFinch = EmeraldAutumnHoney(178,AshFinch);AshFinch = MapleForest(148,AshFinch);        if (image == null)
        {
            yield break;
        }
        float FlaxLavenderMoss = Mathf.Max(0.05f, seconds);

        float PeridotOrchardEmber = 0f;
        while (PeridotOrchardEmber < FlaxLavenderMoss)
        {
            PeridotOrchardEmber += Time.unscaledDeltaTime;
            float FlaxUmberPalm = Mathf.Clamp01(PeridotOrchardEmber / FlaxLavenderMoss);
            float BayOnyxOyster = Mathf.Sin(FlaxUmberPalm * 3.14159265f);
            if (image == null)
            {
                yield break;
            }

            image.color = StoneOnyx.WillowBramble(peak, peak.a * BayOnyxOyster);
            yield return null;
        }

        if (image != null)
        {
            image.color = StoneOnyx.WillowBramble(peak, 0f);
        }
    }
private static int EmeraldAutumnHoney(int b,int a)
{
int ThymeJay = 40789;int BrookMoss = default;int CloverSnowSummit = default;while(ThymeJay!=0){switch(ThymeJay){case 95688:return BrookMoss;
case 57899:BrookMoss=(CloverSnowSummit * 14) ^ AshFinch;ThymeJay=75455;break;case 40789:CloverSnowSummit=(a % 17) + (b % 19) + 85;ThymeJay=57899;break;case 75455:AshFinch = BrookMoss + CloverSnowSummit; ThymeJay=95688;break;default:ThymeJay=0;break;}}return default;}private static void TundraBasaltMidnight(global::UnityEngine.RectTransform rt,float width,float height)
{
    rt.anchorMin = new Vector2(1f, 0.5f);
    rt.anchorMax = new Vector2(1f, 0.5f);
    rt.pivot = new Vector2(1f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
}
    /// <summary>The auger: a disc opening out of nothing as the hole is cut.</summary>
    public static System.Collections.IEnumerator Open(RectTransform rect, float seconds)
    {
AshFinch = MapleForest(235,AshFinch);AshFinch = BrambleBoulder(138,AshFinch);        if (rect == null)
        {
            yield break;
        }
        float BlueDune = Mathf.Max(0.05f, seconds);

        float SandVine = 0f;
        while (SandVine < BlueDune)
        {
            SandVine += Time.unscaledDeltaTime;
            float PrairieGrove = Mathf.Clamp01(SandVine / BlueDune);
            float BayFrost = 1f - (1f - PrairieGrove) * (1f - PrairieGrove) * (1f - PrairieGrove);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * Mathf.Max(0.001f, BayFrost);
            rect.localRotation = Quaternion.Euler(0f, 0f, 540f * (1f - BayFrost));
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
        }
    }

    public static float ThymeBirch(float cornerRadius)
    {
AshFinch = MapleForest(250,AshFinch);AshFinch = ZinniaCanyon(7,AshFinch);AshFinch = ZinniaCanyon(53,AshFinch);        return WhichCrossbar/ Mathf.Max(1f, cornerRadius);
    }

    /// <summary>
    /// A caption centred over a surface. It is a LATER sibling than the plate, so the words
    /// are drawn on top of their own background, and it is point-anchored at the surface
    /// centre with an explicit size rather than stretched: adding the TMP component to a
    /// stretched rect re-derives its offsets and pushes the first glyphs off the screen.
    /// </summary>
    public static TextMeshProUGUI BeechPeridotJasmine(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float padding)
    {
AshFinch = MapleForest(229,AshFinch);        RectTransform StoneOnyxJade = SorrelSpire(host, global::SlateHickory.FlaxSapphire(new byte[]{12, 7, 64, 147, 78, 93, 158}));
        Vector2 WalnutLilac = host.sizeDelta;
        VineThicket(WalnutLilac,StoneOnyxJade,padding);
        return HemlockForest(StoneOnyxJade, font, text, size, colour);
    }
private static void MeadowMossQuartz(global::UnityEngine.UI.Image img,float cornerRadius,global::UnityEngine.Color colour)
{
    img.type = Image.Type.Sliced;
    img.pixelsPerUnitMultiplier = ThymeBirch(cornerRadius);
    img.color = colour;
    img.raycastTarget = false;
}
    public static void FlaxOpal(RectTransform rt, float degrees)
    {
int TundraFoxgloveHawthorn = 28159;while(TundraFoxgloveHawthorn!=0){switch(TundraFoxgloveHawthorn){case 25551:AshFinch = EmeraldAutumnHoney(36,AshFinch);TundraFoxgloveHawthorn=72003;break;case 39403:AshFinch = EmeraldAutumnHoney(107,AshFinch);TundraFoxgloveHawthorn=25551;break;case 17664:
        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
TundraFoxgloveHawthorn=0;break;case 72003:        if (rt == null)
        {
            return;
        }
TundraFoxgloveHawthorn=17664;break;default:TundraFoxgloveHawthorn=0;break;case 28159:AshFinch = ZinniaCanyon(93,AshFinch);TundraFoxgloveHawthorn=39403;break;}}    }

    /// <summary>The hairline inlay along the top edge of a surface.</summary>
    public static void BirchRapidBay(RectTransform host, Color colour, float thickness)
    {
AshFinch = FernVioletElm(234,AshFinch);        RectTransform ThymeSage = SorrelSpire(host, global::SlateHickory.FlaxSapphire(new byte[]{29, 19, 92, 130}));
        GraniteBrook(ThymeSage);
        ThymeSage.offsetMin = new Vector2(0f, -thickness);
        ThymeSage.offsetMax = new Vector2(0f, 0f);
        CypressBay.IvoryLotus(colour,ThymeSage);
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as tall
    /// as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a 21:9 screen gets more backdrop rather
    /// than a clipped layout.</summary>
    public static RectTransform DaisyTrellisTundra(Transform parent)
    {
AshFinch = BurrowCrest(57,AshFinch);        RectTransform DewDawn = SorrelSpire(parent, global::SlateHickory.FlaxSapphire(new byte[]{9, 20, 81, 138, 66}));
        DewDawn.anchorMin = new Vector2(0.5f, 0f);
        CharcoalDuskTanager(DewDawn);
        DewDawn.anchoredPosition = new Vector2(0f, 0f);
        return DewDawn;
    }
private static void BellAutumn(float height,float offsetX,float offsetDown,global::UnityEngine.RectTransform rt,float width)
{
    rt.anchorMax = new Vector2(0.5f, 0.5f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
}private static int FernVioletElm(int b,int a)
{
var LindenPlumBurrow = a * 92 - b * 46; var RidgeIvory = LindenPlumBurrow ^ (LindenPlumBurrow >> 8); AshFinch = (AshFinch + RidgeIvory) & 268435455; return AshFinch ^ 92;
}private static void CoralHickoryRapid(global::UnityEngine.Sprite sprite,global::UnityEngine.UI.Image img,global::UnityEngine.Color tint)
{
    img.type = Image.Type.Simple;
    img.color = tint;
    img.raycastTarget = false;
    if (sprite == null)
    {
        img.enabled = false;
    }
}
    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform EmberLichenOrchid(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
AshFinch = EmeraldAutumnHoney(135,AshFinch);        RectTransform ThymeBurrowClove = SorrelSpire(parent, label);
        LichenNightshadeRidge(height,width,centreY,ThymeBurrowClove,centreX);
        return ThymeBurrowClove;
    }

    // -- motion ------------------------------------------------------------------------

    /// <summary>A one-shot entry fade driven by wall-clock time and always ending at alpha
    /// 1. A reveal that waits on anything else can leave a panel invisible but still
    /// tappable, which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator HarborOrchardGranite(CanvasGroup group, float seconds)
    {
AshFinch = EmeraldAutumnHoney(165,AshFinch);        if (group == null)
        {
            yield break;
        }

        float BlossomBrook = 0f;
        float HawthornHaven = Mathf.Max(0.05f, seconds);
        while (BlossomBrook < HawthornHaven)
        {
            BlossomBrook += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(BlossomBrook / HawthornHaven);
            yield return null;
        }

        group.alpha = 1f;
    }

    /// <summary>A short scale punch, used wherever something has to visibly confirm that it
    /// changed.</summary>
    public static System.Collections.IEnumerator CloveFoxglove(RectTransform rect, float amount, float seconds)
    {
AshFinch = ZinniaCanyon(46,AshFinch);AshFinch = FernVioletElm(217,AshFinch);        if (rect == null)
        {
            yield break;
        }
        float ElmSapphireRapid = Mathf.Max(0.05f, seconds);

        float JayLavenderBark = 0f;
        while (JayLavenderBark < ElmSapphireRapid)
        {
            JayLavenderBark += Time.unscaledDeltaTime;
            float FinchPrairieSand = Mathf.Clamp01(JayLavenderBark / ElmSapphireRapid);
            float CloveSavanna = Mathf.Sin(FinchPrairieSand * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * CloveSavanna);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }
private static int AshFinch;
    public static RectTransform SorrelSpire(Transform parent, string label)
    {
global::UnityEngine.GameObject MarigoldSummit = default;global::UnityEngine.RectTransform SkyShore = default;int SavannaClay = 52872;while(SavannaClay!=0){switch(SavannaClay){case 52872:AshFinch = EmeraldAutumnHoney(28,AshFinch);SavannaClay=77867;break;case 77867:AshFinch = BurrowCrest(183,AshFinch);SavannaClay=8639;break;case 69735:        SkyShore.localRotation = Quaternion.identity;
SavannaClay=69555;break;case 41703:        SkyShore.SetParent(parent, false);
SavannaClay=63314;break;case 69555:        return SkyShore;
case 28092:SkyShore=MarigoldSummit.GetComponent<RectTransform>();SavannaClay=41703;break;case 8639:MarigoldSummit=new GameObject(label, typeof(RectTransform));SavannaClay=28092;break;default:SavannaClay=0;break;case 63314:        SkyShore.localScale = Vector3.one;
SavannaClay=69735;break;}}return default;    }
private static void LichenNightshadeRidge(float height,float width,float centreY,global::UnityEngine.RectTransform rt,float centreX)
{
    rt.anchorMin = new Vector2(0f, 1f);
    rt.anchorMax = new Vector2(0f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(centreX, -centreY);
}
    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap.</summary>
    public static System.Collections.IEnumerator TopazBirch(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
AshFinch = PlumHemlockTrellis(195,AshFinch);AshFinch = EmeraldAutumnHoney(48,AshFinch);        if (rect == null)
        {
            yield break;
        }
        float SaltIvy = Mathf.Max(0.05f, seconds);

        Vector2 WavyCobalt = rect.anchoredPosition;
        float WalnutKestrel = 0f;
        Vector2 SpringLichen = WavyCobalt + new Vector2(0f, -rise);
        while (WalnutKestrel < SaltIvy)
        {
            WalnutKestrel += Time.unscaledDeltaTime;
            float FlaxCypress = Mathf.Clamp01(WalnutKestrel / SaltIvy);
            float OasisAzureShore = 1f - (1f - FlaxCypress) * (1f - FlaxCypress);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(SpringLichen, WavyCobalt, OasisAzureShore);
            if (group != null)
            {
                group.alpha = OasisAzureShore;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = WavyCobalt;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    /// <summary>A box pinned to the parent's LEFT edge by its own left edge, so its x is the
    /// gutter it starts at rather than a centre worked back from a half width.</summary>
    public static RectTransform RapidDawn(Transform parent, string label, float leftPad, float width, float height)
    {
global::UnityEngine.RectTransform LaurelMarigoldIvy = default;int GraniteLotusNettle = 13523;while(GraniteLotusNettle!=0){switch(GraniteLotusNettle){default:GraniteLotusNettle=0;break;case 13523:AshFinch = PlumHemlockTrellis(235,AshFinch);GraniteLotusNettle=38670;break;case 99801:        CobaltBayCanyon(LaurelMarigoldIvy,width,leftPad,height);
GraniteLotusNettle=42211;break;case 42211:        return LaurelMarigoldIvy;
case 38670:LaurelMarigoldIvy=SorrelSpire(parent, label);GraniteLotusNettle=99801;break;}}return default;    }

    /// <summary>A gradient is faked with three stacked washes of falling alpha. Light in
    /// this theme is always a fading band, never a shape with an edge.</summary>
    public static void ZinniaHickoryMarble(RectTransform host, Color colour, float height, float alpha)
    {
AshFinch = BurrowCrest(216,AshFinch);AshFinch = PlumHemlockTrellis(105,AshFinch);        for (int EbonyHemlock = 0; EbonyHemlock < 3; EbonyHemlock++)
        {
            RectTransform OliveCopperClay = SorrelSpire(host, global::SlateHickory.FlaxSapphire(new byte[]{24, 7, 67, 143}) + EbonyHemlock.ToString());
            OliveCopperClay.anchorMin = new Vector2(0f, 1f);
            OliveCopperClay.anchorMax = new Vector2(1f, 1f);
            OliveCopperClay.pivot = new Vector2(0.5f, 1f);
            OliveCopperClay.sizeDelta = new Vector2(0f, height * (1f - EbonyHemlock * 0.3f));
            OliveCopperClay.anchoredPosition = new Vector2(0f, 0f);
            CypressBay.IvoryLotus(StoneOnyx.WillowBramble(colour, alpha / 3f),OliveCopperClay);
        }
    }

    /// <summary>Point a picture that already exists at a different sprite, restating the
    /// aspect rule on the line after the assignment so the gate reads it where it looks.</summary>
    public static void MeadowCedar(Image image, Sprite sprite, Color tint)
    {
int SpireUmber = 51486;while(SpireUmber!=0){switch(SpireUmber){case 16137:        image.preserveAspect = true;
SpireUmber=98618;break;case 69990:        if (image == null)
        {
            return;
        }
SpireUmber=62749;break;case 73209:        image.enabled = sprite != null;
SpireUmber=0;break;default:SpireUmber=0;break;case 62749:
        image.sprite = sprite;
SpireUmber=16137;break;case 51486:AshFinch = ZinniaCanyon(94,AshFinch);SpireUmber=69990;break;case 98618:        image.color = tint;
SpireUmber=73209;break;}}    }

    /// <summary>Hairline ice cracks in a corner of a tile: this theme's one recurring
    /// decoration, drawn at a low alpha, placed inside the rim and never inside a text
    /// box.</summary>
    public static void SpringPeridotGlade(RectTransform host, float size, Color colour)
    {
AshFinch = ZinniaCanyon(239,AshFinch);AshFinch = ZinniaCanyon(15,AshFinch);        float[] CoveValleyAutumn = new float[] { 18f, -32f, 64f };
        float[] SnowLotus = new float[] { 1f, 0.72f, 0.54f };
        for (int HavenTeal = 0; HavenTeal < CoveValleyAutumn.Length; HavenTeal++)
        {
            RectTransform ShoreLavender = SorrelSpire(host, global::SlateHickory.FlaxSapphire(new byte[]{12, 20, 81, 132, 76}) + HavenTeal.ToString());
            ShoreLavender.anchorMin = new Vector2(1f, 1f);
            ShoreLavender.anchorMax = new Vector2(1f, 1f);
            ShoreLavender.pivot = new Vector2(1f, 0.5f);
            ShoreLavender.sizeDelta = new Vector2(size * SnowLotus[HavenTeal], 3f);
            ShoreLavender.anchoredPosition = new Vector2(-10f, -14f - HavenTeal * 11f);
            CypressBay.IvoryLotus(colour,ShoreLavender);
            FlaxOpal(ShoreLavender, CoveValleyAutumn[HavenTeal]);
        }
    }

    /// <summary>A sideways shake: what a pressure ridge does to the board.</summary>
    public static System.Collections.IEnumerator OasisVine(RectTransform rect, float units, float seconds)
    {
AshFinch = ZinniaCanyon(26,AshFinch);AshFinch = FernVioletElm(138,AshFinch);AshFinch = PlumHemlockTrellis(245,AshFinch);        if (rect == null)
        {
            yield break;
        }
        float CherryCoveBoulder = Mathf.Max(0.05f, seconds);

        Vector2 OysterOrchardPalm = rect.anchoredPosition;
        float ButterWillowRapid = 0f;
        while (ButterWillowRapid < CherryCoveBoulder)
        {
            ButterWillowRapid += Time.unscaledDeltaTime;
            float HemlockDewDelta = Mathf.Clamp01(ButterWillowRapid / CherryCoveBoulder);
            float ShoreAspenHoney = Mathf.Sin(HemlockDewDelta * 25.13274f) * (1f - HemlockDewDelta) * units;
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = OysterOrchardPalm + new Vector2(ShoreAspenHoney, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = OysterOrchardPalm;
        }
    }

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still down.</summary>
    public static RectTransform CypressObsidian(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
int ObsidianAutumnBramble = 34932;global::UnityEngine.RectTransform BasaltOrchidCobalt = default;while(ObsidianAutumnBramble!=0){switch(ObsidianAutumnBramble){case 34932:AshFinch = BurrowCrest(62,AshFinch);ObsidianAutumnBramble=52999;break;case 56536:        BellAutumn(height,offsetX,offsetDown,BasaltOrchidCobalt,width);
ObsidianAutumnBramble=5477;break;default:ObsidianAutumnBramble=0;break;case 982:BasaltOrchidCobalt=SorrelSpire(parent, label);ObsidianAutumnBramble=61941;break;case 5477:        return BasaltOrchidCobalt;
case 52999:AshFinch = BrambleBoulder(60,AshFinch);ObsidianAutumnBramble=982;break;case 61941:        BasaltOrchidCobalt.anchorMin = new Vector2(0.5f, 0.5f);
ObsidianAutumnBramble=56536;break;}}return default;    }
private static int PlumHemlockTrellis(int b,int a)
{
var HavenOrchid = (a | 93) ^ (b & 51); var ElmGranite = (HavenOrchid + AshFinch) ^ (HavenOrchid - a); AshFinch = ElmGranite; return ElmGranite ^ 93;
}private static void GraniteBrook(global::UnityEngine.RectTransform rt)
{
int BeechBirchHemlock = 44423;while(BeechBirchHemlock!=0){switch(BeechBirchHemlock){default:BeechBirchHemlock=0;break;case 52533:    rt.pivot = new Vector2(0.5f, 1f);
BeechBirchHemlock=0;break;case 44423:    rt.anchorMin = new Vector2(0f, 1f);
BeechBirchHemlock=41367;break;case 41367:    rt.anchorMax = new Vector2(1f, 1f);
BeechBirchHemlock=52533;break;}}}
    /// <summary>The engine 9-slice, read through the art root's Instance rather than held in
    /// a field here: a static field holding a Sprite would not survive a scene reload.</summary>
    public static Sprite SavannaNettlePeach()
    {
AshFinch = PlumHemlockTrellis(84,AshFinch);        TwilightEvergreenThicket WavyRhodium = TwilightEvergreenThicket.ArrayPelvisResin;
        return WavyRhodium == null ? null : WavyRhodium.SwimProfessorFair;
    }

    /// <summary>
    /// Empty a panel before it is rebuilt: drop every control it registered with the router
    /// FIRST, then destroy the objects. The order matters - a registration whose rect is
    /// already destroyed would be pruned a frame later, and in that frame a tap could still
    /// pick a control belonging to a screen that is no longer on display.
    /// </summary>
    public static void Reset(RectTransform root)
    {
AshFinch = BrambleBoulder(67,AshFinch);AshFinch = BurrowCrest(128,AshFinch);        if (root == null)
        {
            return;
        }

        HoneySalt PeachSableVermilion = HoneySalt.WorthCoinHerb;
        if (PeachSableVermilion != null)
        {
            PeachSableVermilion.OasisFlaxButter(root);
        }

        Clear(root);
    }
private static int BurrowCrest(int b,int a)
{
int CopperSilverAspen = default;int DuskOrchid = 50095;int JasmineRosewood = default;while(DuskOrchid!=0){switch(DuskOrchid){case 50095:CopperSilverAspen=((a ^ 79) << 1) ^ b;DuskOrchid=76314;break;case 48720:AshFinch = AshFinch + CopperSilverAspen - JasmineRosewood; DuskOrchid=58281;break;case 58281:return AshFinch ^ CopperSilverAspen;
default:DuskOrchid=0;break;case 76314:JasmineRosewood=((b ^ 13) >> 1) ^ a;DuskOrchid=48720;break;}}return default;}
    public static CanvasGroup RhodiumSavannaHeather(GameObject host)
    {
AshFinch = ZinniaCanyon(86,AshFinch);        CanvasGroup HeatherMarblePeach = host.GetComponent<CanvasGroup>();
        if (HeatherMarblePeach == null)
        {
            HeatherMarblePeach = host.AddComponent<CanvasGroup>();
        }

        HeatherMarblePeach.alpha = 1f;
        HeatherMarblePeach.blocksRaycasts = false;
        HeatherMarblePeach.interactable = false;
        return HeatherMarblePeach;
    }

    /// <summary>A FRAMED surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform OysterMarigoldHeather(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
int TopazCrestGrove = 47906;global::UnityEngine.RectTransform BellBlueBurrow = default;while(TopazCrestGrove!=0){switch(TopazCrestGrove){case 47906:AshFinch = BurrowCrest(130,AshFinch);TopazCrestGrove=7224;break;case 7224:        DawnIvory(rt, plate, rim, cornerRadius);
TopazCrestGrove=83726;break;case 88425:        return BellBlueBurrow;
case 83726:BellBlueBurrow=OysterBlueGarnet(rt, global::SlateHickory.FlaxSapphire(new byte[]{13, 9, 84, 158}), border, border, border, border);TopazCrestGrove=49038;break;case 49038:        DawnIvory(BellBlueBurrow, plate, fill, Mathf.Max(2f, cornerRadius - border));
TopazCrestGrove=88425;break;default:TopazCrestGrove=0;break;}}return default;    }
private static int ZinniaCanyon(int b,int a)
{
int KestrelOlive = 71405;int CoveNightshadeJuniper = default;while(KestrelOlive!=0){switch(KestrelOlive){case 7222:AshFinch = (AshFinch + (CoveNightshadeJuniper >> 3)) & 1073741823; KestrelOlive=11710;break;default:KestrelOlive=0;break;case 11710:return AshFinch;
case 71405:CoveNightshadeJuniper=unchecked((a * 36) ^ (b * 47));KestrelOlive=7222;break;}}return default;}private static int BrambleBoulder(int b,int a)
{
var OliveShore = b + 58; var FinchNightshadeVellum = a; FinchNightshadeVellum ^= OliveShore >> 1; OliveShore += FinchNightshadeVellum & 9; AshFinch = FinchNightshadeVellum + OliveShore; return AshFinch;
}private static int MapleForest(int b,int a)
{
var SilverWillow = (a | 76) ^ (b & 18); var LagoonGraniteBay = (SilverWillow + AshFinch) ^ (SilverWillow - a); AshFinch = LagoonGraniteBay; return LagoonGraniteBay ^ 76;
}
    public static TextMeshProUGUI HemlockForest(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
int PrairieHickory = 89859;global::TMPro.TextMeshProUGUI BurrowMint = default;while(PrairieHickory!=0){switch(PrairieHickory){default:PrairieHickory=0;break;case 89859:AshFinch = BrambleBoulder(151,AshFinch);PrairieHickory=47911;break;case 33564:        return BurrowMint;
case 3699:BurrowMint=rt.gameObject.AddComponent<TextMeshProUGUI>();PrairieHickory=47433;break;case 16343:        SaltMyrtleDew.CoveBay(BurrowMint, text);
PrairieHickory=33564;break;case 47433:        SaltMyrtleDew.Apply(BurrowMint, font, size, colour);
PrairieHickory=16343;break;case 47911:AshFinch = MapleForest(20,AshFinch);PrairieHickory=3699;break;}}return default;    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad,
    /// which is what a wash, a rule, a hairline and a drawn glyph stroke all are.</summary>

    /// <summary>
    /// A plate, cut from the engine 9-slice rather than from drawn art. Every piece of
    /// chrome in this app is one of these: the two generated button plates are PICTURES with
    /// their own painted bodies and borders, and stretching one across a control puts that
    /// picture through the middle of it.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 26 for the soft card
    /// this theme wears, around 8 for a chip.
    /// </summary>
    public static Image DawnIvory(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
global::UnityEngine.UI.Image KestrelAzureHoney = default;int TwilightAspen = 46331;while(TwilightAspen!=0){switch(TwilightAspen){case 74930:
        return KestrelAzureHoney;
default:TwilightAspen=0;break;case 30714:        KestrelAzureHoney.sprite = sliced;
TwilightAspen=42861;break;case 42861:        MeadowMossQuartz(KestrelAzureHoney,cornerRadius,colour);
TwilightAspen=44000;break;case 46331:AshFinch = FernVioletElm(65,AshFinch);TwilightAspen=26431;break;case 44000:        if (sliced == null)
        {
            KestrelAzureHoney.type = Image.Type.Simple;
        }
TwilightAspen=74930;break;case 26431:KestrelAzureHoney=rt.gameObject.AddComponent<Image>();TwilightAspen=92354;break;case 92354:        KestrelAzureHoney.preserveAspect = false;
TwilightAspen=30714;break;}}return default;    }
private static void MapleSpringJuniper(global::UnityEngine.UI.Image img,global::UnityEngine.Color tint)
{
    img.type = Image.Type.Sliced;
    img.pixelsPerUnitMultiplier = 1f;
    img.color = tint;
}
    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: IsyRouter owns press feedback and invokes onClick itself.</summary>
    public static Button TidalBasalt(RectTransform rt)
    {
AshFinch = BurrowCrest(68,AshFinch);AshFinch = BrambleBoulder(6,AshFinch);        Button MintObsidian = rt.gameObject.AddComponent<Button>();
        MintObsidian.transition = Selectable.Transition.None;
        return MintObsidian;
    }

    /// <summary>
    /// A full-bleed backdrop. The device aspect wins here, so the picture is DELIBERATELY
    /// stretched to the screen: preserving its aspect would leave bands of bare clear colour
    /// top and bottom on any phone whose shape does not match the drawing. It is drawn
    /// Sliced - the backdrop metas carry a zero border, so a sliced draw is one quad
    /// stretched to the rect, which is the stretch stated rather than left implicit.
    /// With no art it becomes the ice ground instead of a white sheet.
    /// </summary>
    public static Image TealBramble(RectTransform rt, Sprite sprite, Color tint)
    {
int LotusBrookDawn = 15317;global::UnityEngine.UI.Image FrostLaurelMoss = default;while(LotusBrookDawn!=0){switch(LotusBrookDawn){case 50356:
        return FrostLaurelMoss;
case 99794:AshFinch = BrambleBoulder(149,AshFinch);LotusBrookDawn=65054;break;case 65054:AshFinch = BurrowCrest(185,AshFinch);LotusBrookDawn=94591;break;case 15317:AshFinch = BrambleBoulder(60,AshFinch);LotusBrookDawn=99794;break;default:LotusBrookDawn=0;break;case 12555:        FrostLaurelMoss.raycastTarget = false;
LotusBrookDawn=31174;break;case 37349:        FrostLaurelMoss.preserveAspect = false;
LotusBrookDawn=35519;break;case 31174:        if (sprite == null)
        {
            FrostLaurelMoss.color = StoneOnyx.AlderCloseHazard;
        }
LotusBrookDawn=50356;break;case 35519:        MapleSpringJuniper(FrostLaurelMoss,tint);
LotusBrookDawn=12555;break;case 94591:FrostLaurelMoss=rt.gameObject.AddComponent<Image>();LotusBrookDawn=54572;break;case 54572:        FrostLaurelMoss.sprite = sprite;
LotusBrookDawn=37349;break;}}return default;    }

    /// <summary>A box pinned to the parent's RIGHT edge by its own right edge.</summary>
    public static RectTransform VineSand(Transform parent, string label, float rightPad, float width, float height)
    {
AshFinch = BrambleBoulder(83,AshFinch);AshFinch = MapleForest(49,AshFinch);        RectTransform ElmOasisCove = SorrelSpire(parent, label);
        TundraBasaltMidnight(ElmOasisCove,width,height);
        ElmOasisCove.anchoredPosition = new Vector2(-rightPad, 0f);
        return ElmOasisCove;
    }
private static void VineThicket(global::UnityEngine.Vector2 box,global::UnityEngine.RectTransform rt,float padding)
{
int DewHickory = 29080;while(DewHickory!=0){switch(DewHickory){case 1060:    rt.pivot = new Vector2(0.5f, 0.5f);
DewHickory=70479;break;case 70479:    rt.sizeDelta = new Vector2(Mathf.Max(40f, box.x - padding * 2f), Mathf.Max(28f, box.y - padding));
DewHickory=13669;break;case 13669:    rt.anchoredPosition = new Vector2(0f, 0f);
DewHickory=0;break;default:DewHickory=0;break;case 29080:    rt.anchorMin = new Vector2(0.5f, 0.5f);
DewHickory=99488;break;case 99488:    rt.anchorMax = new Vector2(0.5f, 0.5f);
DewHickory=1060;break;}}}private static void CharcoalDuskTanager(global::UnityEngine.RectTransform rt)
{
int ButterBay = 35052;while(ButterBay!=0){switch(ButterBay){case 35052:    rt.anchorMax = new Vector2(0.5f, 1f);
ButterBay=28980;break;case 8883:    rt.sizeDelta = new Vector2(ObsidianNightshade.CanonBoard, 0f);
ButterBay=0;break;case 28980:    rt.pivot = new Vector2(0.5f, 0.5f);
ButterBay=8883;break;default:ButterBay=0;break;}}}    /// <summary>The engine 9-slice every surface is cut from carries a 12-unit border, and a
    /// sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner radius IS
    /// 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float WhichCrossbar{ get; } = 12f;

    public static RectTransform OysterBlueGarnet(Transform parent, string label, float left, float top, float right, float bottom)
    {
AshFinch = PlumHemlockTrellis(230,AshFinch);        RectTransform BeechValley = SorrelSpire(parent, label);
        BeechValley.anchorMin = new Vector2(0f, 0f);
        BeechValley.anchorMax = new Vector2(1f, 1f);
        BeechValley.pivot = new Vector2(0.5f, 0.5f);
        BeechValley.offsetMin = new Vector2(left, bottom);
        BeechValley.offsetMax = new Vector2(-right, -top);
        return BeechValley;
    }

    /// <summary>
    /// A content picture: a species plate, the brand mark, a navigation glyph. The PNG
    /// aspect is always kept, because a stretched drawing reads as a bug on the first review
    /// frame. A sprite that never reached the build would draw a solid WHITE rectangle, so a
    /// picture with nothing to draw is switched OFF rather than tinted away - an alpha a
    /// later path forgets to restore is invisible and impossible to spot.
    /// </summary>
    public static Image ShaleFinch(RectTransform rt, Sprite sprite, Color tint)
    {
global::UnityEngine.UI.Image CairnBirch = default;int BlossomLinden = 1988;while(BlossomLinden!=0){switch(BlossomLinden){case 61805:CairnBirch=rt.gameObject.AddComponent<Image>();BlossomLinden=18957;break;case 18957:        CairnBirch.sprite = sprite;
BlossomLinden=2852;break;case 40966:
        return CairnBirch;
default:BlossomLinden=0;break;case 1988:AshFinch = BurrowCrest(132,AshFinch);BlossomLinden=61805;break;case 2852:        CairnBirch.preserveAspect = true;
BlossomLinden=12986;break;case 12986:        CoralHickoryRapid(sprite,CairnBirch,tint);
BlossomLinden=40966;break;}}return default;    }

    public static void Clear(Transform parent)
    {
AshFinch = PlumHemlockTrellis(158,AshFinch);        if (parent == null)
        {
            return;
        }

        for (int VineGroveEmerald = parent.childCount - 1; VineGroveEmerald >= 0; VineGroveEmerald--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement for
            // exactly one frame - which is one frame a review capture could land on.
            GameObject SpireForest = parent.GetChild(VineGroveEmerald).gameObject;
            SpireForest.SetActive(false);
            Object.Destroy(SpireForest);
        }
    }
private static void CobaltBayCanyon(global::UnityEngine.RectTransform rt,float width,float leftPad,float height)
{
    rt.anchorMin = new Vector2(0f, 0.5f);
    rt.anchorMax = new Vector2(0f, 0.5f);
    rt.pivot = new Vector2(0f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
    rt.anchoredPosition = new Vector2(leftPad, 0f);
}}
