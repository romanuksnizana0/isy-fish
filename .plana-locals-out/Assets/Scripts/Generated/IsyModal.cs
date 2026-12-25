using TMPro;
using UnityEngine;

/// <summary>
/// A card raised over the screen that owns it: the pause card, the question the ledger reset
/// asks, and the confirmation that walks the player off the ice.
///
/// Modality is bought with a touch LAYER rather than with a flag. The card registers its
/// keys one layer above everything under it AND registers a full-screen catcher of its own
/// on that same layer, so every point of the screen is covered at the card's layer while it
/// is open: the screen beneath becomes unreachable the moment the card opens and reachable
/// again the moment it closes, with no state for a path to forget to clear.
///
/// The geometry is exposed as STATIC members, because the review scenario has to tap the
/// card's keys and a tap solved from a picture drifts the moment a padding changes. The
/// scenario generator reads RowCanvasY out of this class, which is the same arithmetic the
/// card lays itself out with.
/// </summary>
public sealed class LighthouseChalet
{
private static int YarnPine(int b,int a)
{
int DaisyDewCrimson = default;int HavenPine = 25353;while(HavenPine!=0){switch(HavenPine){default:HavenPine=0;break;case 30285:OnyxEbony = (OnyxEbony ^ DaisyDewCrimson) + 27; HavenPine=86163;break;case 86163:return OnyxEbony & 2147483647;
case 25353:DaisyDewCrimson=a + b + 39;HavenPine=30285;break;}}return default;}
    /// <summary>
    /// Raise a card with a header, a body line and up to three keys. It is rebuilt each time
    /// rather than reused: a pause card and a reset question are different questions, and a
    /// reused card is how one of them ends up wearing the other one's caption.
    /// </summary>
    public void Show(string header, string body, string[] captions, System.Action<int> handler)
    {
OnyxEbony = NimbusSlatePike(25,OnyxEbony);OnyxEbony = DuneOakRiver(103,OnyxEbony);OnyxEbony = NimbusSlatePike(68,OnyxEbony);        if (this.ShorePrairie == null)
        {
            return;
        }

        this.ClearKeys();

        // The catcher is created FIRST, so every later sibling of the card draws over it,
        // and it covers the whole screen at the card's own layer - which is what makes the
        // screen underneath unreachable without a flag anyone has to remember to clear.
        RectTransform DuskButter = ChaliceKiltSeam.Stretch(this.ShorePrairie, global::SolutionPlanet.DcxP(new byte[]{12, 7, 68, 132, 79, 87, 130}), 0f, 0f, 0f, 0f);
        int KestrelThicketEbony = captions == null ? 0 : captions.Length;
        OarHighground HollyAmber = OarHighground.ArrayPelvisResin;
        TMP_FontAsset MarigoldTrellisHaven = HollyAmber == null ? null : HollyAmber.BerserkAuctionToo;
        CoastTarJackal._mum_Fill(ConstantRespect.WithAlpha(ConstantRespect.SorcererGiantTrequartista, 0f),DuskButter);
        AmountSpellbook.HitArea(DuskButter, GlossaryForgetCountry, () => this.Ignore());

        float CloverMeadow = CardHeight(KestrelThicketEbony);

        float MapleNettleTopaz = RowCentreX();
        float CardinalCairnMeadow = LighthouseDaze+ DreadGliderWhisper* 0.5f;
        RectTransform ElderwoodSpringClover = ChaliceKiltSeam.Local(this.ShorePrairie, global::SolutionPlanet.DcxP(new byte[]{12, 7, 66, 131}), 0f, 0f, NumerousMobile, CloverMeadow);
        RectTransform SandEvergreen = AmountSpellbook.Card(ElderwoodSpringClover, ConstantRespect.AegisFeel);
        RectTransform WalnutVioletLaurel = ChaliceKiltSeam.At(SandEvergreen, global::SolutionPlanet.DcxP(new byte[]{7, 3, 81, 131, 66, 64}), MapleNettleTopaz, CardinalCairnMeadow, NumerousMobile- LighthouseDaze* 2.2f, DreadGliderWhisper);
        ChaliceKiltSeam.Label(WalnutVioletLaurel, MarigoldTrellisHaven, header, GuideNarwhalMad.GlazeSuppose, ConstantRespect.SorcererGiantTrequartista);

        CardinalCairnMeadow = CardinalCairnMeadow + DreadGliderWhisper* 0.5f + BootFenceUpper* 0.5f;
        RectTransform KestrelFrost = ChaliceKiltSeam.At(SandEvergreen, global::SolutionPlanet.DcxP(new byte[]{13, 9, 84, 158}), MapleNettleTopaz, CardinalCairnMeadow, NumerousMobile- LighthouseDaze* 2.2f, BootFenceUpper);
        ChaliceKiltSeam.Label(KestrelFrost, MarigoldTrellisHaven, body, GuideNarwhalMad.LogicEditInterstitial, ConstantRespect.BorderlandMipmapGloom);

        for (int TidalEmberCoal = 0; TidalEmberCoal < KestrelThicketEbony; TidalEmberCoal++)
        {
            int HemlockMeadowButter = TidalEmberCoal;
            CardinalCairnMeadow = CardinalCairnMeadow + (TidalEmberCoal == 0 ? BootFenceUpper* 0.5f : PhotoBuff* 0.5f) + BirdsongTrigger+ PhotoBuff* 0.5f;
            RectTransform CedarSavannaRidge = ChaliceKiltSeam.At(SandEvergreen, global::SolutionPlanet.DcxP(new byte[]{4, 3, 73}) + TidalEmberCoal.ToString(), MapleNettleTopaz, CardinalCairnMeadow, NumerousMobile- LighthouseDaze* 2.4f, PhotoBuff);
            if (TidalEmberCoal == 0)
            {
                AmountSpellbook.Primary(CedarSavannaRidge, captions[TidalEmberCoal], GuideNarwhalMad.PrimaryOneOpal, GlossaryForgetCountry, () => handler(HemlockMeadowButter));
            }
            else
            {
                AmountSpellbook.Secondary(CedarSavannaRidge, captions[TidalEmberCoal], GuideNarwhalMad.PrimaryOneOpal- 6f, GlossaryForgetCountry, () => handler(HemlockMeadowButter));
            }
        }

        this.ShorePrairie.gameObject.SetActive(true);
        this.ShorePrairie.SetAsLastSibling();
    }

    public bool ActiveOnce    {
        get { OnyxEbony = YarnPine(174,OnyxEbony);return this.ShorePrairie != null && this.ShorePrairie.gameObject.activeSelf; }
    }

    public static float BirdsongTrigger{ get; } = 20f;

    /// <summary>A tap on the veil beside the card does nothing on purpose: a card that
    /// closed on an accidental touch would lose whatever the player was being asked.</summary>
    private void Ignore()
    {
int BlueOrchardMarigold = 67226;while(BlueOrchardMarigold!=0){switch(BlueOrchardMarigold){case 67226:OnyxEbony = ReedSageDune(188,OnyxEbony);BlueOrchardMarigold=78623;break;case 78623:OnyxEbony = ReedSageDune(146,OnyxEbony);BlueOrchardMarigold=73758;break;default:BlueOrchardMarigold=0;break;case 73758:OnyxEbony = YarnPine(191,OnyxEbony);BlueOrchardMarigold=0;break;}}    }

    private void ClearKeys()
    {
OnyxEbony = GableFableBasin(198,OnyxEbony);OnyxEbony = DuneOakRiver(60,OnyxEbony);OnyxEbony = UmberMicaUmbra(182,OnyxEbony);        if (this.ShorePrairie == null)
        {
            return;
        }

        TopicMerchantGlaze KestrelMint = TopicMerchantGlaze.WorthCoinHerb;
        if (KestrelMint != null)
        {
            KestrelMint.UnregisterUnder(this.ShorePrairie);
        }

        ChaliceKiltSeam.Clear(this.ShorePrairie);
    }
private static int GableFableBasin(int b,int a)
{
var UmberBramble = a ^ (b << 3) ^ 42; if (UmberBramble < 0) UmberBramble = -UmberBramble + 18; OnyxEbony = (OnyxEbony * 5 + UmberBramble) ^ 18; return OnyxEbony;
}
    public static float BootFenceUpper{ get; } = 128f;

    /// <summary>The centre y of a key in CANVAS coordinates, measured down from the top of
    /// the screen. The card is centred in a full-screen root, so its own top sits half its
    /// height above the canvas centre.</summary>
    public static float RowCanvasY(int keys, int index)
    {
OnyxEbony = YarnPine(124,OnyxEbony);OnyxEbony = GableFableBasin(51,OnyxEbony);        float CardinalKestrelSunset = GuideNarwhalMad.VambraceFlashCage* 0.5f - CardHeight(keys) * 0.5f;
        return CardinalKestrelSunset + RedoubtVioletMetal+ RowY(keys, index);
    }

    public static float RedoubtVioletMetal{ get; } = 2f;

    /// <summary>The centre x of a row inside the card BODY, measured from the body's own
    /// left edge. The body is the card minus its rim on both sides, so a row centred on the
    /// CARD half width would sit a rim's worth off centre on every card in the app.</summary>
    public static float RowCentreX()
    {
OnyxEbony = NimbusSlatePike(5,OnyxEbony);OnyxEbony = ReedSageDune(128,OnyxEbony);OnyxEbony = NimbusSlatePike(159,OnyxEbony);        return (NumerousMobile- RedoubtVioletMetal* 2f) * 0.5f;
    }

    public static float NumerousMobile{ get; } = 880f;

    /// <summary>Build the veil, hidden, as the last child of <paramref name="host"/> so it
    /// is drawn over everything already on that screen.</summary>
    public LighthouseChalet Init(RectTransform host)
    {
OnyxEbony = ReedSageDune(116,OnyxEbony);        this.ShorePrairie = ChaliceKiltSeam.Stretch(host, global::SolutionPlanet.DcxP(new byte[]{2, 9, 84, 134, 75}), 0f, 0f, 0f, 0f);
        CoastTarJackal._mum_Fill(ConstantRespect.WithAlpha(ConstantRespect.SorcererGiantTrequartista, 0.62f),this.ShorePrairie);
        this.ShorePrairie.gameObject.SetActive(false);
        return this;
    }

    /// <summary>The centre y of key <paramref name="index"/> measured DOWN from the top of
    /// the card body - the same number the layout below places it at.</summary>
    public static float RowY(int keys, int index)
    {
OnyxEbony = YarnPine(173,OnyxEbony);OnyxEbony = GableFableBasin(56,OnyxEbony);        float UmberOyster = LighthouseDaze+ DreadGliderWhisper* 0.5f;
        UmberOyster = UmberOyster + DreadGliderWhisper* 0.5f + BootFenceUpper* 0.5f;
        for (int NightshadeCharcoalHolly = 0; NightshadeCharcoalHolly <= index; NightshadeCharcoalHolly++)
        {
            UmberOyster = UmberOyster + (NightshadeCharcoalHolly == 0 ? BootFenceUpper* 0.5f : PhotoBuff* 0.5f) + BirdsongTrigger+ PhotoBuff* 0.5f;
        }

        return UmberOyster;
    }
    /// <summary>Keys on a card register here; everything behind a card is on layer 0.</summary>
    public static int GlossaryForgetCountry{ get; } = 10;

    public static float DreadGliderWhisper{ get; } = 104f;
private static int UmberMicaUmbra(int b,int a)
{
var BlossomCloverForest = 0; var LaurelBrambleBay = (a ^ 73) | 1; for (var FernThymeGlen = 0; FernThymeGlen < 3; FernThymeGlen++) BlossomCloverForest = (BlossomCloverForest + LaurelBrambleBay) ^ (b + FernThymeGlen * 46); OnyxEbony ^= BlossomCloverForest; return OnyxEbony;
}
    public static float PhotoBuff{ get; } = 132f;

    public static float CardHeight(int keys)
    {
OnyxEbony = YarnPine(168,OnyxEbony);OnyxEbony = UmberMicaUmbra(155,OnyxEbony);        return LighthouseDaze* 2f + DreadGliderWhisper+ BootFenceUpper+ (PhotoBuff+ BirdsongTrigger) * keys;
    }
private static int DuneOakRiver(int b,int a)
{
var KestrelBark = a; for (var LindenOliveTanager = 0; LindenOliveTanager < 2; LindenOliveTanager++) { var VellumJasmine = KestrelBark; KestrelBark = b ^ 91 ^ OnyxEbony; b = VellumJasmine + 44; } OnyxEbony = KestrelBark + b; return OnyxEbony;
}private static int ReedSageDune(int b,int a)
{
var PeachBayBirch = a + 28; var AzureClove = b - 22; if (PeachBayBirch > AzureClove) OnyxEbony += PeachBayBirch - AzureClove; else OnyxEbony ^= AzureClove - PeachBayBirch; return OnyxEbony;
}
    private RectTransform ShorePrairie;
private static int OnyxEbony;private static int NimbusSlatePike(int b,int a)
{
int SavannaSpruceBay = default;int BasaltVermilion = default;int DaisyZinnia = 70924;while(DaisyZinnia!=0){switch(DaisyZinnia){case 77139:return OnyxEbony & 67108863;
case 70924:BasaltVermilion=a & b & 52;DaisyZinnia=90288;break;case 90288:SavannaSpruceBay=a | b | 40;DaisyZinnia=36558;break;default:DaisyZinnia=0;break;case 36558:OnyxEbony += (SavannaSpruceBay - BasaltVermilion) ^ OnyxEbony; DaisyZinnia=77139;break;}}return default;}
    public static float LighthouseDaze{ get; } = 44f;

    public void Hide()
    {
OnyxEbony = UmberMicaUmbra(136,OnyxEbony);OnyxEbony = NimbusSlatePike(113,OnyxEbony);        if (this.ShorePrairie == null)
        {
            return;
        }

        this.ClearKeys();
        this.ShorePrairie.gameObject.SetActive(false);
    }
}
