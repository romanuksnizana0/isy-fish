using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// The one and only input path of this app.
///
/// The template EventSystem carries an input module bound to an actions asset this project
/// never ships a copy of, so nothing may depend on a uGUI pointer event arriving at all.
/// This component reads the pointer device of the Input System directly and hit-tests the
/// registered rects itself; every graphic is built with raycastTarget = false so the
/// EventSystem can never deliver a second, competing event.
///
/// The hit-test is given the CANVAS CAMERA rather than a bare null. The null form is correct
/// only for a Screen Space - Overlay canvas; hand it to a Screen Space - Camera one and
/// every rect answers false, with no error and no warning, and every button in the app is
/// silently dead. HitCamera branches on the render mode so the router stays correct
/// whichever way the canvas is configured.
///
/// Layers give modality for free - but the comparison is scoped TO THE POINT. Taking the
/// highest layer among ALL live registrations would make every panel-layer key unreachable
/// for as long as one board cell existed, which is a whole screen of dead buttons that no
/// gate can see. So the top layer is computed among the targets that CONTAIN the tap, and a
/// card that wants the screen registers a full-screen catcher of its own on the card layer.
///
/// Owning the pointer also buys DRAG, which a Button cannot give: the auger dial registers
/// with a drag handler and is fed the pointer position every frame it is held.
/// </summary>
public sealed class HoneySalt : MonoBehaviour
{

    private void HawthornKestrelCherry(Vector2 position)
    {
SorrelElm = EbonySpring(237,SorrelElm);        this.HawthornLilacSlate();
        int RidgeCove = this.FrostOysterOpal(position);
        this.OasisDewWalnut = RidgeCove;
        if (RidgeCove < 0)
        {
            return;
        }

        this.GladeIvory(RidgeCove);
        this.TwilightBlossom();
    }
    private readonly List<Button> SilverBramble = new List<Button>();

    private bool ElmGarnet(int index)
    {
int PeonyWavyTrellis = 37672;global::UnityEngine.RectTransform BrookCherryIvy = default;global::UnityEngine.UI.Button ValleyJadeRhodium = default;while(PeonyWavyTrellis!=0){switch(PeonyWavyTrellis){default:PeonyWavyTrellis=0;break;case 96321:ValleyJadeRhodium=this.SilverBramble[index];PeonyWavyTrellis=47662;break;case 47662:        if (BrookCherryIvy == null || ValleyJadeRhodium == null)
        {
            return false;
        }
PeonyWavyTrellis=91290;break;case 50522:BrookCherryIvy=this.UmberCherrySable[index];PeonyWavyTrellis=96321;break;case 37672:SorrelElm = DeltaVellum(92,SorrelElm);PeonyWavyTrellis=50522;break;case 91290:
        return BrookCherryIvy.gameObject.activeInHierarchy && ValleyJadeRhodium.interactable && ValleyJadeRhodium.isActiveAndEnabled;
}}return default;    }

    private void OnEnable()
    {
SorrelElm = JadeKestrel(96,SorrelElm);SorrelElm = EbonySpring(63,SorrelElm);SorrelElm = IvyRavineBasalt(237,SorrelElm);        {int ThicketHollySalt = 26286;while(ThicketHollySalt!=0){switch(ThicketHollySalt){case 55123:SorrelElm = SpruceOrchid(137,SorrelElm);ThicketHollySalt=7445;break;case 7445:WorthCoinHerb= this;
ThicketHollySalt=0;break;default:ThicketHollySalt=0;break;case 26286:SorrelElm = SpruceOrchid(132,SorrelElm);ThicketHollySalt=27914;break;case 27914:SorrelElm = EbonySpring(79,SorrelElm);ThicketHollySalt=55123;break;}}}
    }

    /// <summary>Raised on every press that lands on a registered control, so the idle
    /// backstop knows the player is still there.</summary>
    public System.Action ElixirPod{ get; set; }

    private void HemlockSlateWavy()
    {
int EvergreenPrairie = 47102;global::UnityEngine.InputSystem.Pointer GarnetAshDaisy = default;global::UnityEngine.Vector2 CobaltHolly = default;while(EvergreenPrairie!=0){switch(EvergreenPrairie){case 27723:
        if (GarnetAshDaisy.press.wasReleasedThisFrame)
        {
            this.DewWalnutSable(CobaltHolly);
        }
EvergreenPrairie=0;break;default:EvergreenPrairie=0;break;case 24059:GarnetAshDaisy=UnityEngine.InputSystem.Pointer.current;EvergreenPrairie=6888;break;case 47102:SorrelElm = LarchPeridotGranite(73,SorrelElm);EvergreenPrairie=24059;break;case 6888:        if (GarnetAshDaisy == null)
        {
            return;
        }
EvergreenPrairie=95200;break;case 19939:        if (GarnetAshDaisy.press.wasPressedThisFrame)
        {
            this.HawthornKestrelCherry(CobaltHolly);
        }
EvergreenPrairie=7805;break;case 7805:
        if (GarnetAshDaisy.press.isPressed)
        {
            this.CedarLilacTopaz(CobaltHolly);
        }
EvergreenPrairie=27723;break;case 95200:CobaltHolly=GarnetAshDaisy.position.ReadValue();EvergreenPrairie=19939;break;}}    }

    /// <summary>A control that is dragged rather than tapped. The handler is fed the pointer
    /// position on the press and on every frame it is held, and the button's own click never
    /// fires - a drag that also clicked would set the value twice.</summary>
    public void DuneCypress(RectTransform rect, Button button, int layer, System.Action<Vector2> onDrag)
    {
SorrelElm = HavenOyster(119,SorrelElm);        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this.UmberCherrySable.Add(rect);
        this.SilverBramble.Add(button);
        this.VellumTanagerCypress.Add(layer);
        this.TopazBrookBasalt.Add(onDrag == null && this.OrchidSkyKestrel(rect));
        this.OnyxSand.Add(onDrag);
    }

    private void HawthornLilacSlate()
    {
int SorrelPalmSage = 23688;while(SorrelPalmSage!=0){switch(SorrelPalmSage){case 23688:SorrelElm = IvyRavineBasalt(185,SorrelElm);SorrelPalmSage=26040;break;case 68634:        for (int TrellisTrellisCobalt = 0; TrellisTrellisCobalt < this.UmberCherrySable.Count; TrellisTrellisCobalt++)
        {
            this.PrairieBurrow(TrellisTrellisCobalt);
        }
SorrelPalmSage=0;break;default:SorrelPalmSage=0;break;case 26040:SorrelElm = JadeKestrel(43,SorrelElm);SorrelPalmSage=68634;break;}}    }
private static int JadeKestrel(int b,int a)
{
int HavenJuniper = default;int LaurelSorrelBlue = 79093;int TanagerLilacRidge = default;int PineSummit = default;while(LaurelSorrelBlue!=0){switch(LaurelSorrelBlue){case 31969:return SorrelElm;
case 28420:HavenJuniper=a - 36;LaurelSorrelBlue=34295;break;case 34295:TanagerLilacRidge=(PineSummit ^ HavenJuniper) + (PineSummit & HavenJuniper);LaurelSorrelBlue=30208;break;case 79093:PineSummit=b + 25;LaurelSorrelBlue=28420;break;default:LaurelSorrelBlue=0;break;case 30208:SorrelElm = (SorrelElm ^ TanagerLilacRidge) + (TanagerLilacRidge & 255); LaurelSorrelBlue=31969;break;}}return default;}    private readonly List<int> VellumTanagerCypress = new List<int>();
    private const float OrchidBoulder = 0.4f;

    internal void TwilightBlossom()
    {
int SavannaOpal = 37169;while(SavannaOpal!=0){switch(SavannaOpal){case 93170:        if (this.ElixirPod== null)
        {
            return;
        }
SavannaOpal=75533;break;default:SavannaOpal=0;break;case 10622:SorrelElm = JadeKestrel(33,SorrelElm);SavannaOpal=93170;break;case 75533:
        this.ElixirPod();
SavannaOpal=0;break;case 37169:SorrelElm = LarchPeridotGranite(108,SorrelElm);SavannaOpal=24219;break;case 24219:SorrelElm = IvyRavineBasalt(179,SorrelElm);SavannaOpal=10622;break;}}    }
    private const float JayTanagerBoulder = 0.95f;
    private readonly List<bool> TopazBrookBasalt = new List<bool>();
    private readonly List<System.Action<Vector2>> OnyxSand = new List<System.Action<Vector2>>();

    [SerializeField] private Canvas CoalLavender;

    public void OasisFlaxButter(Transform root)
    {
SorrelElm = EbonySpring(79,SorrelElm);SorrelElm = JadeKestrel(206,SorrelElm);        if (root == null)
        {
            return;
        }

        for (int MintTanager = this.UmberCherrySable.Count - 1; MintTanager >= 0; MintTanager--)
        {
            RectTransform VineShoreLichen = this.UmberCherrySable[MintTanager];
            if (VineShoreLichen == null || VineShoreLichen.IsChildOf(root))
            {
                this.RemoveAt(MintTanager);
            }
        }
    }

    private void PrairieBurrow(int index)
    {
int CobaltCoral = 36892;global::UnityEngine.RectTransform HemlockRhodiumStone = default;while(CobaltCoral!=0){switch(CobaltCoral){case 73878:SorrelElm = AutumnCardinalNightshade(4,SorrelElm);CobaltCoral=91427;break;case 84597:
        HemlockRhodiumStone.localScale = Vector3.one;
CobaltCoral=0;break;case 91427:HemlockRhodiumStone=this.UmberCherrySable[index];CobaltCoral=68132;break;case 68132:        if (HemlockRhodiumStone == null)
        {
            return;
        }
CobaltCoral=84597;break;default:CobaltCoral=0;break;case 62624:SorrelElm = HavenOyster(11,SorrelElm);CobaltCoral=73878;break;case 36892:SorrelElm = HavenOyster(238,SorrelElm);CobaltCoral=62624;break;}}    }

    private void Fire(int index)
    {
global::UnityEngine.UI.Button GroveSaltIvy = default;int RosewoodPine = 29060;while(RosewoodPine!=0){switch(RosewoodPine){case 12904:
        GroveSaltIvy.onClick.Invoke();
RosewoodPine=0;break;case 17405:        if (GroveSaltIvy == null || !GroveSaltIvy.interactable || !GroveSaltIvy.isActiveAndEnabled)
        {
            return;
        }
RosewoodPine=12904;break;case 82038:GroveSaltIvy=this.SilverBramble[index];RosewoodPine=17405;break;case 29060:SorrelElm = IvyRavineBasalt(91,SorrelElm);RosewoodPine=69224;break;default:RosewoodPine=0;break;case 69224:SorrelElm = JadeKestrel(112,SorrelElm);RosewoodPine=82038;break;}}    }
private static int EbonySpring(int b,int a)
{
var PineFernBay = a - b; if (PineFernBay < 0) PineFernBay = -PineFernBay; PineFernBay += 32; SorrelElm = (SorrelElm * 3 + PineFernBay) ^ 30; return SorrelElm & 268435455;
}private static int AutumnCardinalNightshade(int b,int a)
{
int MyrtleDaisy = default;int ThymeStoneLotus = 91718;while(ThymeStoneLotus!=0){switch(ThymeStoneLotus){case 91718:MyrtleDaisy=unchecked(a * 79 + b);ThymeStoneLotus=77682;break;case 61183:return SorrelElm ^ 48;
case 77682:SorrelElm = (SorrelElm + MyrtleDaisy) % 104729; ThymeStoneLotus=61183;break;default:ThymeStoneLotus=0;break;}}return default;}private static int DeltaVellum(int b,int a)
{
var IrisCanyonWavy = a; switch ((b + 17) & 3) { default: IrisCanyonWavy |= 17; break; case 1: IrisCanyonWavy ^= SorrelElm; break; case 2: IrisCanyonWavy -= b; break; case 0: IrisCanyonWavy += 10; break; } SorrelElm ^= IrisCanyonWavy; return SorrelElm;
}private static int HavenOyster(int b,int a)
{
var BasaltValley = (a | 85) ^ (b & 29); var SeasideNettle = (BasaltValley + SorrelElm) ^ (BasaltValley - a); SorrelElm = SeasideNettle; return SeasideNettle ^ 85;
}
    public static HoneySalt WorthCoinHerb{ get; private set; }

    private readonly List<RectTransform> UmberCherrySable = new List<RectTransform>();

    private void GladeIvory(int index)
    {
global::UnityEngine.RectTransform GraniteJade = default;int MossLindenHickory = 83327;while(MossLindenHickory!=0){switch(MossLindenHickory){default:MossLindenHickory=0;break;case 83327:SorrelElm = HavenOyster(150,SorrelElm);MossLindenHickory=74901;break;case 76102:        if (GraniteJade == null)
        {
            return;
        }
MossLindenHickory=75923;break;case 80056:GraniteJade=this.UmberCherrySable[index];MossLindenHickory=76102;break;case 75923:
        GraniteJade.localScale = Vector3.one * JayTanagerBoulder;
MossLindenHickory=0;break;case 74901:        if (!this.TopazBrookBasalt[index])
        {
            return;
        }
MossLindenHickory=80056;break;}}    }

    /// <summary>
    /// The camera a screen point has to be resolved against. An Overlay canvas wants null
    /// and goes wrong with a camera; a Screen Space - Camera canvas wants its own world
    /// camera and goes wrong - silently, every button dead - with null.
    /// </summary>
    private Camera BlossomLaurel()
    {
SorrelElm = AutumnCardinalNightshade(222,SorrelElm);SorrelElm = IvyRavineBasalt(201,SorrelElm);SorrelElm = JadeKestrel(193,SorrelElm);        Canvas GlenCardinal = this.MyrtleLagoonAsh();
        if (GlenCardinal == null)
        {
            return null;
        }

        return GlenCardinal.renderMode == RenderMode.ScreenSpaceOverlay ? null : GlenCardinal.worldCamera;
    }
private static int SorrelElm;
    internal void RemoveAt(int index)
    {
SorrelElm = IvyRavineBasalt(132,SorrelElm);        this.PrairieBurrow(index);
        this.UmberCherrySable.RemoveAt(index);
        this.SilverBramble.RemoveAt(index);
        this.VellumTanagerCypress.RemoveAt(index);
        this.TopazBrookBasalt.RemoveAt(index);
        this.OnyxSand.RemoveAt(index);
        this.OasisDewWalnut = -1;
    }

    public void Unregister(RectTransform rect)
    {
SorrelElm = DeltaVellum(17,SorrelElm);SorrelElm = HavenOyster(212,SorrelElm);        int PlumLindenAmber = this.UmberCherrySable.IndexOf(rect);
        if (PlumLindenAmber < 0)
        {
            return;
        }

        this.RemoveAt(PlumLindenAmber);
    }
private static int SpruceOrchid(int b,int a)
{
int FinchBrook = default;int OrchidHarborCove = 30521;int BrookCrimsonMarble = default;while(OrchidHarborCove!=0){switch(OrchidHarborCove){case 30521:FinchBrook=a & b & 80;OrchidHarborCove=51391;break;case 70009:return SorrelElm & 67108863;
case 51391:BrookCrimsonMarble=a | b | 34;OrchidHarborCove=34113;break;default:OrchidHarborCove=0;break;case 34113:SorrelElm += (BrookCrimsonMarble - FinchBrook) ^ SorrelElm; OrchidHarborCove=70009;break;}}return default;}
    /// <summary>Registration is the only way a control becomes clickable, so it lives inside
    /// the widget calls: a key a view forgot to register would look perfect in a screenshot
    /// and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
SorrelElm = JadeKestrel(198,SorrelElm);SorrelElm = IvyRavineBasalt(149,SorrelElm);        this.DuneCypress(rect, button, layer, null);
    }

    private void CedarLilacTopaz(Vector2 position)
    {
SorrelElm = DeltaVellum(198,SorrelElm);SorrelElm = HavenOyster(89,SorrelElm);SorrelElm = EbonySpring(216,SorrelElm);        if (this.OasisDewWalnut < 0 || this.OasisDewWalnut >= this.OnyxSand.Count)
        {
            return;
        }

        System.Action<Vector2> CobaltGladeStone = this.OnyxSand[this.OasisDewWalnut];
        if (CobaltGladeStone == null)
        {
            return;
        }

        CobaltGladeStone(position);
    }

    private void OnDisable()
    {
int RosewoodTundraOrchid = 96576;while(RosewoodTundraOrchid!=0){switch(RosewoodTundraOrchid){case 60537:        this.ElmSilver();
RosewoodTundraOrchid=11181;break;case 96576:SorrelElm = EbonySpring(27,SorrelElm);RosewoodTundraOrchid=60537;break;case 11181:        this.HawthornLilacSlate();
RosewoodTundraOrchid=0;break;default:RosewoodTundraOrchid=0;break;}}    }

    private void DewWalnutSable(Vector2 position)
    {
int TealSalt = default;int SeasideTrellis = 2535;int PeridotGladeIvy = default;while(SeasideTrellis!=0){switch(SeasideTrellis){case 22242:        this.HawthornLilacSlate();
SeasideTrellis=34544;break;case 34544:        this.OasisDewWalnut = -1;
SeasideTrellis=23199;break;case 33329:
        this.Fire(PeridotGladeIvy);
SeasideTrellis=0;break;case 30902:        if (TealSalt != PeridotGladeIvy)
        {
            return;
        }
SeasideTrellis=33329;break;case 2535:SorrelElm = JadeKestrel(124,SorrelElm);SeasideTrellis=94901;break;case 92055:
        if (this.OnyxSand[PeridotGladeIvy] != null)
        {
            return;
        }
SeasideTrellis=57132;break;default:SeasideTrellis=0;break;case 94901:SorrelElm = EbonySpring(175,SorrelElm);SeasideTrellis=15273;break;case 57132:TealSalt=this.FrostOysterOpal(position);SeasideTrellis=30902;break;case 23199:        if (PeridotGladeIvy < 0 || PeridotGladeIvy >= this.UmberCherrySable.Count)
        {
            return;
        }
SeasideTrellis=92055;break;case 15273:PeridotGladeIvy=this.OasisDewWalnut;SeasideTrellis=22242;break;}}    }

    /// <summary>The highest layer among the targets that CONTAIN this point, then the NEWEST
    /// registration on it - a later sibling is drawn on top of an earlier one.</summary>
    private int FrostOysterOpal(Vector2 position)
    {
int BurrowJayFinch = 7915;int BurrowPeony = default;global::UnityEngine.Camera LaurelBoulderSavanna = default;while(BurrowJayFinch!=0){switch(BurrowJayFinch){default:BurrowJayFinch=0;break;case 51668:SorrelElm = AutumnCardinalNightshade(142,SorrelElm);BurrowJayFinch=5829;break;case 11785:        for (int FernMossJade = 0; FernMossJade < this.UmberCherrySable.Count; FernMossJade++)
        {
            if (!this.ElmGarnet(FernMossJade) || this.VellumTanagerCypress[FernMossJade] <= BurrowPeony)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this.UmberCherrySable[FernMossJade], position, LaurelBoulderSavanna))
            {
                BurrowPeony = this.VellumTanagerCypress[FernMossJade];
            }
        }
BurrowJayFinch=46341;break;case 5829:LaurelBoulderSavanna=this.BlossomLaurel();BurrowJayFinch=788;break;case 67173:
        for (int MagnoliaRosewood = this.UmberCherrySable.Count - 1; MagnoliaRosewood >= 0; MagnoliaRosewood--)
        {
            if (!this.ElmGarnet(MagnoliaRosewood) || this.VellumTanagerCypress[MagnoliaRosewood] != BurrowPeony)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this.UmberCherrySable[MagnoliaRosewood], position, LaurelBoulderSavanna))
            {
                return MagnoliaRosewood;
            }
        }
BurrowJayFinch=30205;break;case 7915:SorrelElm = IvyRavineBasalt(63,SorrelElm);BurrowJayFinch=209;break;case 788:BurrowPeony=int.MinValue;BurrowJayFinch=11785;break;case 46341:
        if (BurrowPeony == int.MinValue)
        {
            return -1;
        }
BurrowJayFinch=67173;break;case 209:SorrelElm = EbonySpring(242,SorrelElm);BurrowJayFinch=51668;break;case 30205:
        return -1;
}}return default;    }
private static int LarchPeridotGranite(int b,int a)
{
var PeachIris = a; switch (b % 5) { default: PeachIris -= 16; break; case 0: PeachIris += 27; break; case 1: PeachIris ^= 16; break; case 3: PeachIris &= 27; break; case 2: PeachIris |= b; break; } SorrelElm ^= PeachIris; return SorrelElm + PeachIris;
}
    private Canvas MyrtleLagoonAsh()
    {
int ClayPrairieFir = 33291;while(ClayPrairieFir!=0){switch(ClayPrairieFir){case 44906:        if (this.CoalLavender == null)
        {
            this.CoalLavender = this.GetComponentInParent<Canvas>();
        }
ClayPrairieFir=32980;break;case 32980:
        return this.CoalLavender;
case 33291:SorrelElm = LarchPeridotGranite(109,SorrelElm);ClayPrairieFir=41628;break;default:ClayPrairieFir=0;break;case 41628:SorrelElm = LarchPeridotGranite(9,SorrelElm);ClayPrairieFir=44906;break;}}return default;    }

    private bool OrchidSkyKestrel(RectTransform rect)
    {
SorrelElm = SpruceOrchid(34,SorrelElm);SorrelElm = IvyRavineBasalt(163,SorrelElm);        // A STRETCHED rect is a backdrop, a container or a card's raycast catcher - never a
        // key - and scaling one under the finger visibly squashes the whole screen. It is
        // also the one shape whose size cannot be read reliably before the first layout, so
        // it is ruled out by its anchors rather than by its measurements.
        if (rect.anchorMin.x != rect.anchorMax.x || rect.anchorMin.y != rect.anchorMax.y)
        {
            return false;
        }

        Vector2 HoneyCharcoal = rect.rect.size;
        float SpruceSilverDelta = ObsidianNightshade.CanonBoard;
        Canvas ThymeMoss = this.MyrtleLagoonAsh();
        float OrchardTundra = ObsidianNightshade.VambraceFlashCage;
        if (ThymeMoss != null)
        {
            RectTransform MallowDelta = ThymeMoss.transform as RectTransform;
            if (MallowDelta != null && MallowDelta.rect.width > 1f)
            {
                SpruceSilverDelta = MallowDelta.rect.width;
                OrchardTundra = MallowDelta.rect.height;
            }
        }
        bool TopazSpruceAzure = HoneyCharcoal.y > OrchardTundra * OrchidBoulder;

        bool SkyMallowJuniper = HoneyCharcoal.x > SpruceSilverDelta * DuneSalt;
        return !SkyMallowJuniper && !TopazSpruceAzure;
    }
private static int IvyRavineBasalt(int b,int a)
{
int ShaleFoxgloveIvory = default;int IvoryBurrowHaven = 48572;while(IvoryBurrowHaven!=0){switch(IvoryBurrowHaven){case 182:return SorrelElm ^ 9;
default:IvoryBurrowHaven=0;break;case 77029:SorrelElm = (SorrelElm + ShaleFoxgloveIvory) % 104729; IvoryBurrowHaven=182;break;case 48572:ShaleFoxgloveIvory=unchecked(a * 61 + b);IvoryBurrowHaven=77029;break;}}return default;}
    private void Update()
    {
int TealGranite = 58500;while(TealGranite!=0){switch(TealGranite){case 96166:        {SorrelElm = AutumnCardinalNightshade(125,SorrelElm);SorrelElm = DeltaVellum(237,SorrelElm);        for (int DaisyBarkIris = this.UmberCherrySable.Count - 1; DaisyBarkIris >= 0; DaisyBarkIris--)
        {
            if (this.UmberCherrySable[DaisyBarkIris] == null || this.SilverBramble[DaisyBarkIris] == null)
            {
                this.RemoveAt(DaisyBarkIris);
            }
        }
}
TealGranite=50003;break;default:TealGranite=0;break;case 50003:        this.HemlockSlateWavy();
TealGranite=0;break;case 58500:SorrelElm = HavenOyster(187,SorrelElm);TealGranite=53624;break;case 53624:SorrelElm = JadeKestrel(243,SorrelElm);TealGranite=96166;break;}}    }

    // A rect this large is a backdrop or the board itself, not a key: scaling it under the
    // finger visibly squashes the whole screen.
    private const float DuneSalt = 0.72f;

    private int OasisDewWalnut = -1;

    internal void ElmSilver()
    {
int LindenSlateRavine = 15106;while(LindenSlateRavine!=0){switch(LindenSlateRavine){case 15106:SorrelElm = IvyRavineBasalt(143,SorrelElm);LindenSlateRavine=20950;break;case 20950:SorrelElm = HavenOyster(151,SorrelElm);LindenSlateRavine=50932;break;default:LindenSlateRavine=0;break;case 41513:        if (ReferenceEquals(WorthCoinHerb, this))
        {
WorthCoinHerb= null;
        }
LindenSlateRavine=0;break;case 50932:SorrelElm = HavenOyster(244,SorrelElm);LindenSlateRavine=41513;break;}}    }
}
