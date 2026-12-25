using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// One built control, handed back whole: its rect, its Button, the plate behind it and the
/// caption on it.
///
/// Whole rather than a bare Button because a disabled state has to be VISIBLE. A DRILL key
/// that drains its plate and its caption while nothing drillable is selected tells the
/// player why nothing happened; a key that only stops responding reads as a broken app.
/// </summary>
public sealed class LarchViolet
{

    private Color CairnFrostRavine;
private static int VioletFoxgloveBlue(int b,int a)
{
var CharcoalBark = (a + 50) ^ (b << 2); var HarborCairnOrchard = (CharcoalBark & 15) + 1; SilverRhodiumMyrtle = SilverRhodiumMyrtle + CharcoalBark / HarborCairnOrchard; return SilverRhodiumMyrtle ^ 25;
}
    public LarchViolet Init(RectTransform rect, Button button, Image fill, TextMeshProUGUI caption,
                       Color fillOn, Color textOn, Color fillOff, Color textOff)
    {
SilverRhodiumMyrtle = ObsidianObsidian(57,SilverRhodiumMyrtle);        this.OasisTannin= rect;
        this.GoalZincCompensation= button;
        this.FabricLockstep= fill;
        this.ImportHot= caption;
        this.CairnFrostRavine = fillOn;
        this.PrairieSpireVermilion = textOn;
        this.MintCypressBoulder = fillOff;
        this.MidnightShaleFoxglove = textOff;
        return this;
    }
private static int SilverRhodiumMyrtle;
    public void BrambleMarshPeridot(bool usable)
    {
SilverRhodiumMyrtle = BlueNightshadeSpring(180,SilverRhodiumMyrtle);SilverRhodiumMyrtle = HarborSavanna(15,SilverRhodiumMyrtle);SilverRhodiumMyrtle = HarborSavanna(119,SilverRhodiumMyrtle);        if (this.GoalZincCompensation!= null)
        {
            this.GoalZincCompensation.interactable = usable;
        }

        if (this.FabricLockstep!= null)
        {
            this.FabricLockstep.color = usable ? this.CairnFrostRavine : this.MintCypressBoulder;
        }

        if (this.ImportHot!= null)
        {
            this.ImportHot.color = usable ? this.PrairieSpireVermilion : this.MidnightShaleFoxglove;
        }
    }
    public RectTransform OasisTannin{ get; private set; }
    private Color PrairieSpireVermilion;
private static int BlueNightshadeSpring(int b,int a)
{
var IvyBellBramble = a; var JayVinePine = b + 20; IvyBellBramble ^= JayVinePine >> 1; JayVinePine += IvyBellBramble & 34; SilverRhodiumMyrtle = IvyBellBramble + JayVinePine; return SilverRhodiumMyrtle;
}private static int OpalAsh(int b,int a)
{
var FoxgloveIvory = unchecked((a * 87) ^ (b * 47)); SilverRhodiumMyrtle = (SilverRhodiumMyrtle + (FoxgloveIvory >> 3)) & 1073741823; return SilverRhodiumMyrtle;
}private static int CharcoalButter(int b,int a)
{
var AzureFlaxBurrow = (a + 47) ^ (b << 2); var BoulderWavy = (AzureFlaxBurrow & 15) + 1; SilverRhodiumMyrtle = SilverRhodiumMyrtle + AzureFlaxBurrow / BoulderWavy; return SilverRhodiumMyrtle ^ 54;
}
    /// <summary>Repaint the enabled look, used when a key's meaning changes under it - a
    /// selected weather chip, the live tool on the bar.</summary>
    public void CrestFrost(Color fillOn, Color textOn)
    {
SilverRhodiumMyrtle = VioletFoxgloveBlue(150,SilverRhodiumMyrtle);SilverRhodiumMyrtle = HarborSavanna(108,SilverRhodiumMyrtle);SilverRhodiumMyrtle = VioletFoxgloveBlue(81,SilverRhodiumMyrtle);        this.CairnFrostRavine = fillOn;
        this.PrairieSpireVermilion = textOn;
        if (this.GoalZincCompensation== null || this.GoalZincCompensation.interactable)
        {
            if (this.FabricLockstep!= null)
            {
                this.FabricLockstep.color = fillOn;
            }

            if (this.ImportHot!= null)
            {
                this.ImportHot.color = textOn;
            }
        }
    }
private static int UmberBellRapid(int b,int a)
{
var DunePrairieCoal = (a & 80) ^ (b | 39); var FoxgloveHaven = DunePrairieCoal ^ (SilverRhodiumMyrtle >> 1); SilverRhodiumMyrtle = FoxgloveHaven + DunePrairieCoal; return SilverRhodiumMyrtle;
}
    public void CoveBay(string value)
    {
SilverRhodiumMyrtle = OpalAsh(74,SilverRhodiumMyrtle);SilverRhodiumMyrtle = UmberBellRapid(57,SilverRhodiumMyrtle);        SaltMyrtleDew.CoveBay(this.ImportHot, value);
    }

    public Button GoalZincCompensation{ get; private set; }
private static int ObsidianObsidian(int b,int a)
{
var DawnIrisBeech = a; switch ((b + 62) & 3) { case 0: DawnIrisBeech += 27; break; case 1: DawnIrisBeech ^= SilverRhodiumMyrtle; break; case 2: DawnIrisBeech -= b; break; default: DawnIrisBeech |= 62; break; } SilverRhodiumMyrtle ^= DawnIrisBeech; return SilverRhodiumMyrtle;
}
    public void SetActive(bool active)
    {
SilverRhodiumMyrtle = HarborSavanna(58,SilverRhodiumMyrtle);        if (this.OasisTannin== null)
        {
            return;
        }

        if (this.OasisTannin.gameObject.activeSelf != active)
        {
            this.OasisTannin.gameObject.SetActive(active);
        }
    }
    private Color MintCypressBoulder;
private static int HarborSavanna(int b,int a)
{
var SunsetRidgeOak = (a << 1) ^ b; SilverRhodiumMyrtle += SunsetRidgeOak * 76; if ((SunsetRidgeOak & 1) == 0) SilverRhodiumMyrtle ^= 53; else SilverRhodiumMyrtle -= a; return SilverRhodiumMyrtle;
}
    public Image FabricLockstep{ get; private set; }
    private Color MidnightShaleFoxglove;
private static int GarnetHoney(int b,int a)
{
int HoneyBark = default;int ZinniaLinden = 6386;while(ZinniaLinden!=0){switch(ZinniaLinden){case 49395:return SilverRhodiumMyrtle ^ 49;
case 92849:SilverRhodiumMyrtle = (SilverRhodiumMyrtle + HoneyBark) % 104729; ZinniaLinden=49395;break;case 6386:HoneyBark=unchecked(a * 25 + b);ZinniaLinden=92849;break;default:ZinniaLinden=0;break;}}return default;}
    public TextMeshProUGUI ImportHot{ get; private set; }
}
