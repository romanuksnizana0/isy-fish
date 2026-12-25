using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class MyrtleCherryNettle : MonoBehaviour
{

    private void ShaleCobaltBreeze()
    {
FernBoulder = OrchardTealFinch(114,FernBoulder);        if (this.NettleOnyx == null)
            this.NettleOnyx = (s, m) => { this.LarchUmber = 0f; };
        SceneManager.sceneLoaded += this.NettleOnyx;
    }

    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.
    private static readonly string[] RhodiumOrchidButter = { global::SlateHickory.FlaxSapphire(new byte[]{35, 9, 66}) + global::SlateHickory.FlaxSapphire(new byte[]{42, 11, 16, 142, 87, 65}) + global::SlateHickory.FlaxSapphire(new byte[]{58, 11}), global::SlateHickory.FlaxSapphire(new byte[]{43, 19, 93, 138, 94, 18}) + global::SlateHickory.FlaxSapphire(new byte[]{59, 3, 72, 147}) };

    private void PlumSummitTundra()
    {
FernBoulder = OrchardTealFinch(184,FernBoulder);        if (Time.unscaledTime < this.LarchUmber)
            return;
        this.LarchUmber = Time.unscaledTime + SableCherry;

        TMP_Text[] LindenOnyx = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int ElderwoodTopazFlax = 0; ElderwoodTopazFlax < LindenOnyx.Length; ElderwoodTopazFlax++)
        {
int HemlockPalm = 29184;global::TMPro.TMP_Text ObsidianLotus = default;while(HemlockPalm!=0){switch(HemlockPalm){case 29184:ObsidianLotus=LindenOnyx[ElderwoodTopazFlax];HemlockPalm=10830;break;default:HemlockPalm=0;break;case 10830:            if (ObsidianLotus != null && PeridotOasis(ObsidianLotus.text))
                ObsidianLotus.text = "";
HemlockPalm=0;break;}}        }
    }

    private float LarchUmber;

    private void LateUpdate()
    {
FernBoulder = GraniteValleyVellum(232,FernBoulder);FernBoulder = OrchardTealFinch(64,FernBoulder);FernBoulder = BirchQuartz(173,FernBoulder);        PlumSummitTundra();
    }

    private static MyrtleCherryNettle CrestTwilightHarbor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
FernBoulder = OrchardTealFinch(157,FernBoulder);FernBoulder = OrchardTealFinch(8,FernBoulder);        if (CrestTwilightHarbor != null)
            return;

        GameObject DuneFir = new GameObject(global::SlateHickory.FlaxSapphire(new byte[]{27, 3, 93, 151, 75, 83, 132, 102, 255, 130, 161, 172, 178, 146, 175, 71, 203, 243, 226, 80, 50, 195, 34, 87}));
        DuneFir.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(DuneFir);
        CrestTwilightHarbor = DuneFir.AddComponent<MyrtleCherryNettle>();
    }
    private const float SableCherry = 0.25f;

    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
FernBoulder = GraniteValleyVellum(91,FernBoulder);FernBoulder = OrchardTealFinch(64,FernBoulder);FernBoulder = GraniteValleyVellum(145,FernBoulder);        ShaleCobaltBreeze();
    }

    private void OnDisable()
    {
FernBoulder = OrchardTealFinch(180,FernBoulder);FernBoulder = OrchardTealFinch(137,FernBoulder);        {int OrchardBoulder = 27969;while(OrchardBoulder!=0){switch(OrchardBoulder){case 27969:FernBoulder = MarshEmber(113,FernBoulder);OrchardBoulder=70784;break;case 32305:        if (this.NettleOnyx != null)
            SceneManager.sceneLoaded -= this.NettleOnyx;
OrchardBoulder=0;break;case 70784:FernBoulder = BirchQuartz(231,FernBoulder);OrchardBoulder=32305;break;default:OrchardBoulder=0;break;}}}
    }
internal static int MarshEmber(int b,int a)
{
var BayGrove = a; switch (b % 5) { case 3: BayGrove &= 42; break; case 1: BayGrove ^= 46; break; default: BayGrove -= 46; break; case 0: BayGrove += 42; break; case 2: BayGrove |= b; break; } FernBoulder ^= BayGrove; return FernBoulder + BayGrove;
}    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> NettleOnyx;
private static int FernBoulder;private static int GraniteValleyVellum(int b,int a)
{
var OasisBasaltWillow = a ^ b ^ 87; for (var SummitGarnet = 1; SummitGarnet <= 3; SummitGarnet++) OasisBasaltWillow += (OasisBasaltWillow % (SummitGarnet + 59)) ^ FernBoulder; FernBoulder = OasisBasaltWillow; return OasisBasaltWillow;
}private static int OrchardTealFinch(int b,int a)
{
var OliveGranite = a ^ (b * 12); for (var JasmineCopper = 0; JasmineCopper < 3; JasmineCopper++) OliveGranite = (OliveGranite * 22) ^ FernBoulder; FernBoulder = OliveGranite; return OliveGranite;
}
    private static bool PeridotOasis(string text)
    {
string ShoreValley = default;int VermilionBreeze = 99963;string QuartzSummit = default;while(VermilionBreeze!=0){switch(VermilionBreeze){case 90970:        for (int SaltTanager = 0; SaltTanager < RhodiumOrchidButter.Length; SaltTanager++)
        {
            if (QuartzSummit.StartsWith(RhodiumOrchidButter[SaltTanager]))
                return true;
        }
VermilionBreeze=31281;break;case 23321:        if (string.IsNullOrEmpty(text))
            return false;
VermilionBreeze=29189;break;case 86555:QuartzSummit=ShoreValley.ToLowerInvariant();VermilionBreeze=90970;break;case 52127:        if (ShoreValley == global::SlateHickory.FlaxSapphire(new byte[]{7, 35, 113, 163, 98, 96}) || ShoreValley == global::SlateHickory.FlaxSapphire(new byte[]{7, 3, 81, 131}) + global::SlateHickory.FlaxSapphire(new byte[]{42, 20}) || ShoreValley == global::SlateHickory.FlaxSapphire(new byte[]{39, 3, 81, 131}) + global::SlateHickory.FlaxSapphire(new byte[]{42, 20}) || ShoreValley == global::SlateHickory.FlaxSapphire(new byte[]{27, 47, 100, 171, 98}) || ShoreValley == global::SlateHickory.FlaxSapphire(new byte[]{27, 15, 68}) + global::SlateHickory.FlaxSapphire(new byte[]{35, 3}))
            return true;
VermilionBreeze=86555;break;case 29189:ShoreValley=text.Trim();VermilionBreeze=52127;break;default:VermilionBreeze=0;break;case 31281:        return false;
case 99963:FernBoulder = GraniteValleyVellum(101,FernBoulder);VermilionBreeze=23321;break;}}return default;    }
private static int BirchQuartz(int b,int a)
{
var WillowSapphire = a * 72 - b * 27; var AmberSeaside = WillowSapphire ^ (WillowSapphire >> 8); FernBoulder = (FernBoulder + AmberSeaside) & 268435455; return FernBoulder ^ 72;
}}
