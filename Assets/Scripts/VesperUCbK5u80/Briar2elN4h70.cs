using UnityEngine;
using TMPro;
using System.Collections.Generic;

// TmpContrastGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3, rule C.14 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TmpContrastGuard.cs.
//
// WHY: every TMP label gets an outline (C.10), and by default that outline is dark.
// A dark face colour on a dark outline merges into a smudge — the label is not
// readable on any backing (ANDROID-3627: PLAY drawn Deep #12151E on the #12151E
// outline read as a black blob). enforce-text-contrast.sh fixes colours SERIALISED
// in scenes/prefabs, but labels built at runtime from C# (UiKit.Cta, VaultUi.Caption,
// label.color = Palette.X ...) never reach a scene file, so that pass cannot see them.
//
// WHAT: after any TMP text is regenerated, compare its face colour with the outline
// colour of the material it actually renders with. Below WCAG 4.5:1 the face is
// blended toward white (dark outline) or black (light outline) until it reaches 7:1.
// Hue is kept; alpha is kept. A label whose outline was deliberately switched to a
// light colour (TextReadability-style per-label material) is measured against THAT
// outline, so intentionally dark text on a light rim is left alone. Labels without
// an outline are left alone too.
public sealed class EvergreenSpring : MonoBehaviour
{
    private const float TopazAutumn = 0.01f;
private static void HavenBoulder(global::UnityEngine.Color face,global::UnityEngine.Color rim,global::TMPro.TMP_Text label)
{
    Color CypressElmOasis = MarigoldPeach(rim) < 0.5f ? Color.white : Color.black;
    Color BeechSpring = default;
    if (PineLagoon(rim,CypressElmOasis) < CrimsonVermilionPrairie)
    {
        BeechSpring = CypressElmOasis;
    }
    else
    {
int RavineDelta = 19915;float SnowOyster = default;float HarborObsidianAmber = default;while(RavineDelta!=0){switch(RavineDelta){case 8051:        for (int SummitHemlock = 0; SummitHemlock < 20; SummitHemlock++)
        {
            float SilverOysterMagnolia = (SnowOyster + HarborObsidianAmber) * 0.5f;
            if (PineLagoon(rim,Color.Lerp(face, CypressElmOasis, SilverOysterMagnolia)) >= CrimsonVermilionPrairie)
                HarborObsidianAmber = SilverOysterMagnolia;
            else
                SnowOyster = SilverOysterMagnolia;
        }

RavineDelta=53718;break;case 68576:HarborObsidianAmber=1f;RavineDelta=8051;break;case 53718:        BeechSpring = Color.Lerp(face, CypressElmOasis, HarborObsidianAmber);
RavineDelta=0;break;default:RavineDelta=0;break;case 19915:SnowOyster=0f;RavineDelta=68576;break;}}    }

    BeechSpring.a = face.a;
    label.color = BeechSpring;
}private static int HemlockSkyLarch(int b,int a)
{
var PeachCanyon = b | 24; var FirPalmAspen = ~a ^ 49; LaurelWavy = (LaurelWavy + FirPalmAspen) ^ PeachCanyon; return LaurelWavy - FirPalmAspen;
}
    private void OnEnable()
    {
int OnyxBurrowOasis = 61749;while(OnyxBurrowOasis!=0){switch(OnyxBurrowOasis){case 22989:        ShaleCobaltBreeze();
OnyxBurrowOasis=0;break;case 61749:LaurelWavy = OysterOlive(55,LaurelWavy);OnyxBurrowOasis=45818;break;case 45818:LaurelWavy = DaisyLagoonSalt(207,LaurelWavy);OnyxBurrowOasis=95635;break;case 95635:LaurelWavy = HemlockSkyLarch(75,LaurelWavy);OnyxBurrowOasis=22989;break;default:OnyxBurrowOasis=0;break;}}    }

    private void PlumSummitTundra()
    {
int SandStone = 45470;while(SandStone!=0){switch(SandStone){case 37081:        for (int HickoryHaven = 0; HickoryHaven < this.ThicketMossHemlock.Count; HickoryHaven++)
            JasmineSkyCoral(this.ThicketMossHemlock[HickoryHaven]);
SandStone=0;break;case 45470:LaurelWavy = OysterOlive(102,LaurelWavy);SandStone=88571;break;case 64343:        this.ThicketMossHemlock.AddRange(this.RavineBasalt);
SandStone=76363;break;case 88571:LaurelWavy = OysterOlive(68,LaurelWavy);SandStone=48118;break;case 48118:        if (this.RavineBasalt.Count == 0)
            return;
SandStone=41082;break;case 41082:
        this.ThicketMossHemlock.Clear();
SandStone=64343;break;case 76363:        this.RavineBasalt.Clear();
SandStone=37081;break;default:SandStone=0;break;}}    }

    private static void JasmineSkyCoral(TMP_Text label)
    {
LaurelWavy = DaisyLagoonSalt(245,LaurelWavy);LaurelWavy = HemlockSkyLarch(99,LaurelWavy);LaurelWavy = HemlockSkyLarch(220,LaurelWavy);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material SummitCairn = label.fontSharedMaterial;
        if (SummitCairn == null
            || !SummitCairn.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !SummitCairn.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (SummitCairn.GetFloat(ShaderUtilities.ID_OutlineWidth) < TopazAutumn)
            return;

        Color LindenRapidSapphire = label.color;
        if (LindenRapidSapphire.a <= 0f)
            return;

        Color MarbleHaven = SummitCairn.GetColor(ShaderUtilities.ID_OutlineColor);
        if (PineLagoon(MarbleHaven,LindenRapidSapphire) >= FinchVine)
            return;

        HavenBoulder(LindenRapidSapphire,MarbleHaven,label);
    }
private static int OysterOlive(int b,int a)
{
int CairnNightshade = 26257;int WavyIris = default;while(CairnNightshade!=0){switch(CairnNightshade){case 39137:return WavyIris;
case 26257:WavyIris=a ^ (b * 11);CairnNightshade=60568;break;case 66834:LaurelWavy = WavyIris; CairnNightshade=39137;break;case 60568:for (var SaltGroveCopper = 0; SaltGroveCopper < 3; SaltGroveCopper++) WavyIris = (WavyIris * 11) ^ LaurelWavy; CairnNightshade=66834;break;default:CairnNightshade=0;break;}}return default;}
    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> KestrelBay;
private static int DaisyLagoonSalt(int b,int a)
{
int PlumHaven = default;int CairnCobaltJuniper = default;int HeatherBlossom = 31716;while(HeatherBlossom!=0){switch(HeatherBlossom){case 44442:return LaurelWavy + PlumHaven;
default:HeatherBlossom=0;break;case 4154:LaurelWavy = LaurelWavy ^ (PlumHaven * CairnCobaltJuniper % 100003); HeatherBlossom=44442;break;case 31716:PlumHaven=(a ^ 8) + 1;HeatherBlossom=90176;break;case 90176:CairnCobaltJuniper=(b ^ 66) | 1;HeatherBlossom=4154;break;}}return default;}
    private void LarchFlaxDaisy()
    {
LaurelWavy = DuskSkyLotus(140,LaurelWavy);        if (this.KestrelBay != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.KestrelBay);
    }

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void MarigoldMallowSavanna(Object obj)
    {
LaurelWavy = OysterOlive(136,LaurelWavy);LaurelWavy = HemlockSkyLarch(193,LaurelWavy);LaurelWavy = OysterOlive(4,LaurelWavy);        TMP_Text ValleyOrchid = obj as TMP_Text;
        if (ValleyOrchid != null)
            this.RavineBasalt.Add(ValleyOrchid);
    }
    private const float FinchVine = 4.5f;

    private void ShaleCobaltBreeze()
    {
LaurelWavy = KestrelPalmPeony(138,LaurelWavy);LaurelWavy = OysterOlive(49,LaurelWavy);LaurelWavy = DaisyLagoonSalt(118,LaurelWavy);        if (this.KestrelBay == null)
            this.KestrelBay = obj => this.MarigoldMallowSavanna(obj);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.KestrelBay);
    }
    private readonly List<TMP_Text> ThicketMossHemlock = new List<TMP_Text>();

    private static EvergreenSpring CrestTwilightHarbor;
private static int LaurelWavy;private static int DuskSkyLotus(int b,int a)
{
var CrestTeal = b == 0 ? a + 57 : a % b; LaurelWavy ^= CrestTeal + 41; return LaurelWavy + CrestTeal;
}    private const float CrimsonVermilionPrairie = 7f;

    private static float PineLagoon(Color b,Color a)
    {
LaurelWavy = HemlockSkyLarch(198,LaurelWavy);LaurelWavy = KestrelPalmPeony(53,LaurelWavy);LaurelWavy = OysterOlive(137,LaurelWavy);        float FernTidalCardinal = MarigoldPeach(b);
        float NightshadeBarkDawn = MarigoldPeach(a);
        return (Mathf.Max(NightshadeBarkDawn, FernTidalCardinal) + 0.05f) / (Mathf.Min(NightshadeBarkDawn, FernTidalCardinal) + 0.05f);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
LaurelWavy = HemlockSkyLarch(249,LaurelWavy);        if (CrestTwilightHarbor != null)
            return;

        GameObject EmberBarkFern = new GameObject(global::SlateHickory.FlaxSapphire(new byte[]{27, 11, 64, 164, 72, 92, 132, 113, 206, 157, 180, 136, 162, 155, 178, 79}));
        EmberBarkFern.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(EmberBarkFern);
        CrestTwilightHarbor = EmberBarkFern.AddComponent<EvergreenSpring>();
    }

    private void LateUpdate()
    {
LaurelWavy = DuskSkyLotus(92,LaurelWavy);        PlumSummitTundra();
    }

    private readonly HashSet<TMP_Text> RavineBasalt = new HashSet<TMP_Text>();

    private void OnDisable()
    {
int RavineRavineIris = 15781;while(RavineRavineIris!=0){switch(RavineRavineIris){case 25376:LaurelWavy = DaisyLagoonSalt(153,LaurelWavy);RavineRavineIris=52436;break;case 42018:LaurelWavy = HemlockSkyLarch(143,LaurelWavy);RavineRavineIris=25376;break;case 52436:        LarchFlaxDaisy();
RavineRavineIris=0;break;case 15781:LaurelWavy = DaisyLagoonSalt(211,LaurelWavy);RavineRavineIris=42018;break;default:RavineRavineIris=0;break;}}    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float MarigoldPeach(Color c)
    {
int RapidStone = 90443;while(RapidStone!=0){switch(RapidStone){case 90443:LaurelWavy = OysterOlive(151,LaurelWavy);RapidStone=56706;break;case 86829:        return 0.2126f * DewSand(c.r) + 0.7152f * DewSand(c.g) + 0.0722f * DewSand(c.b);
case 56706:LaurelWavy = OysterOlive(215,LaurelWavy);RapidStone=44054;break;case 44054:LaurelWavy = HemlockSkyLarch(119,LaurelWavy);RapidStone=86829;break;default:RapidStone=0;break;}}return default;    }

    private static float DewSand(float v)
    {
LaurelWavy = HemlockSkyLarch(224,LaurelWavy);LaurelWavy = HemlockSkyLarch(166,LaurelWavy);        v = Mathf.Clamp01(v);
        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }
private static int KestrelPalmPeony(int b,int a)
{
var BurrowLagoon = b - 43; var ThymeBrambleHeather = a + 68; if (ThymeBrambleHeather > BurrowLagoon) LaurelWavy += ThymeBrambleHeather - BurrowLagoon; else LaurelWavy ^= BurrowLagoon - ThymeBrambleHeather; return LaurelWavy;
}}
