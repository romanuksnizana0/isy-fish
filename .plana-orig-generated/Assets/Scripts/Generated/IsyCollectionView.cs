using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The collection: five species cards and nine pieces of gear.
///
/// A species card is a silhouette until the species has been logged in a ledger entry, and
/// the locked face names the region that would open it rather than only refusing. The five
/// drawn pictures of the art contract go here, which is the one place in the app where a
/// picture is worth more than a plate.
///
/// Buying gear is confirmed three ways at once: the card flips to its owned look, the
/// credits badge at the top counts down, and a card raises itself to say what was bought.
/// An item that cannot be afforded says what it would cost instead of wearing a buy label
/// that does nothing.
/// </summary>
public sealed class IsyCollectionView : MonoBehaviour
{
    private const float TitleX = 470f;
    private const float TitleWidth = 420f;
    private const float BadgeX = 880f;
    private const float BadgeWidth = 300f;
    private const float BadgeHeight = 112f;

    private const float SpeciesTop = 290f;
    private const float SpeciesWidth = 490f;
    private const float SpeciesHeight = 260f;
    private const float SpeciesGap = 20f;

    private const float GearTop = 1160f;
    private const float GearWidth = 320f;
    private const float GearHeight = 230f;
    private const float GearGap = 20f;

    private const float LinkY = 2010f;
    private const float LinkWidth = 760f;
    private const float LinkHeight = 140f;

    private RectTransform _frame;
    private IsyModal _card;
    private System.Action _backHook;

    private void OnEnable()
    {
        this.Rebuild();
    }

    private void OnDisable()
    {
        this.Release();
    }

    private void Rebuild()
    {
        RectTransform root = this.transform as RectTransform;
        IsyArt art = IsyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        IsyUi.Reset(root);
        this._frame = IsyWidgets.Backdrop(root, art.BgMain, 0.46f);
        IsyWidgets.Header(this._frame, "COLLECTION", TitleX, TitleWidth, () => this.GoBack());
        this.BuildBadge();
        this.BuildSpecies();
        this.BuildGear();
        this.BuildLink();
        IsyWidgets.Note(this._frame, IsyConfig.Disclaimer, IsyConfig.FooterY);
        this._card = new IsyModal().Init(root);
        this.ArmHooks();
        this.PlayEntry();
    }

    private void ArmHooks()
    {
        this._backHook = () => this.HandleBack();
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.SetBackHook(this._backHook);
        }
    }

    private void Release()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.ClearBackHook(this._backHook);
        }

        this._backHook = null;
        this._card = null;
    }

    private void PlayEntry()
    {
        if (IsyStore.ReduceMotion)
        {
            return;
        }

        CanvasGroup group = IsyUi.Group(this.gameObject);
        this.StartCoroutine(IsyUi.FadeIn(group, IsyConfig.FadeSeconds));
    }

    private void BuildBadge()
    {
        RectTransform badge = IsyUi.At(this._frame, "CreditsBadge", BadgeX, IsyConfig.HeaderY, BadgeWidth, BadgeHeight);
        RectTransform body = IsyWidgets.Card(badge, IsyPalette.Raised);
        IsyWidgets.Readout(body, badge.sizeDelta - new Vector2(4f, 4f),
            IsyConfig.Credits, IsyStore.Credits.ToString(), IsyPalette.Navy);
    }

    // -- the species -----------------------------------------------------------------------

    private void BuildSpecies()
    {
        int open = IsyStore.PinsOpen;
        for (int i = 0; i < IsyConfig.SpeciesCount; i++)
        {
            this.BuildSpeciesCard(i, open);
        }

        this.BuildSpeciesTally();
    }

    private void BuildSpeciesCard(int species, int open)
    {
        float x = IsyConfig.CanvasHalf + ((species % 2) == 0 ? -1f : 1f) * (SpeciesGap * 0.5f + SpeciesWidth * 0.5f);
        float y = SpeciesTop + SpeciesHeight * 0.5f + (species / 2) * (SpeciesHeight + SpeciesGap);
        RectTransform rect = IsyUi.At(this._frame, "SpeciesCard" + species.ToString(), x, y, SpeciesWidth, SpeciesHeight);
        bool logged = IsyStore.SpeciesLogged(species);
        RectTransform body = IsyWidgets.Card(rect, logged ? IsyPalette.Surface : IsyPalette.WithAlpha(IsyPalette.Sealed, 0.8f));

        IsyArt art = IsyArt.Instance;
        RectTransform picture = IsyUi.LeftOf(body, "SpeciesArt", 18f, 150f, 150f);
        Image image = IsyUi.Picture(picture, art == null ? null : art.Species(IsySpecies.Art(species)),
            logged ? Color.white : IsyPalette.WithAlpha(IsyPalette.Sealed, 0.65f));
        if (art == null || art.Species(IsySpecies.Art(species)) == null)
        {
            image.enabled = false;
            IsyWidgets.DrawGlyph(picture, logged ? IsyWidgets.GlyphRing : IsyWidgets.GlyphLock,
                logged ? IsyPalette.Accent : IsyPalette.SealedText);
        }

        RectTransform name = IsyUi.At(body, "SpeciesName", 310f, 76f, 300f, 54f);
        TextMeshProUGUI nameLabel = IsyUi.Label(name, this.Font(), IsySpecies.Name(species), IsyConfig.BodySize + 6f,
            logged ? IsyPalette.Ink : IsyPalette.SealedText);
        IsyText.Align(nameLabel, TextAlignmentOptions.Left);

        RectTransform line = IsyUi.At(body, "SpeciesLine", 310f, 150f, 300f, 110f);
        TextMeshProUGUI lineLabel = IsyUi.Label(line, this.Font(),
            logged ? IsyText.Lines("BEST " + IsySafety.Length(IsyStore.SpeciesBest(species), IsyStore.Unit), IsySpecies.Habit(species))
                   : IsySpecies.LockLine(species),
            IsyConfig.MicroSize - 2f, logged ? IsyPalette.InkSoft : IsyPalette.SealedText);
        IsyText.Align(lineLabel, TextAlignmentOptions.Left);
    }

    /// <summary>The sixth slot of the five-card grid. It carries the tally rather than being
    /// left as a hole, and it is the screen's empty state when nothing is logged.</summary>
    private void BuildSpeciesTally()
    {
        float x = IsyConfig.CanvasHalf + SpeciesGap * 0.5f + SpeciesWidth * 0.5f;
        float y = SpeciesTop + SpeciesHeight * 0.5f + 2 * (SpeciesHeight + SpeciesGap);
        RectTransform rect = IsyUi.At(this._frame, "SpeciesTally", x, y, SpeciesWidth, SpeciesHeight);
        RectTransform body = IsyWidgets.Card(rect, IsyPalette.Raised);
        int logged = IsyStore.SpeciesLoggedCount();
        if (logged == 0)
        {
            IsyUi.Caption(body, this.Font(), IsyConfig.EmptyLogged, IsyConfig.MicroSize, IsyPalette.InkSoft, 30f);
            return;
        }

        IsyWidgets.Readout(body, rect.sizeDelta - new Vector2(4f, 4f), "SPECIES LOGGED",
            IsyText.OutOf(logged, IsyConfig.SpeciesCount), IsyPalette.SafeText);
    }

    // -- the gear ---------------------------------------------------------------------------

    private void BuildGear()
    {
        for (int i = 0; i < IsyConfig.GearCount; i++)
        {
            this.BuildGearCard(i);
        }
    }

    private void BuildGearCard(int index)
    {
        int captured = index;
        float x = IsyConfig.CanvasHalf + ((index % 3) - 1) * (GearWidth + GearGap);
        float y = GearTop + GearHeight * 0.5f + (index / 3) * (GearHeight + GearGap);
        RectTransform rect = IsyUi.At(this._frame, "GearCard" + index.ToString(), x, y, GearWidth, GearHeight);
        bool owned = IsyStore.GearOwned(index);
        bool affordable = IsyStore.Credits >= IsyGear.Price(index);
        RectTransform body = IsyWidgets.Card(rect, owned ? IsyPalette.Surface : IsyPalette.Raised);

        RectTransform slot = IsyUi.At(body, "GearSlot", (GearWidth - 4f) * 0.5f, 40f, GearWidth - 30f, 42f);
        IsyUi.Label(slot, this.Font(), IsyGear.SlotWord(IsyGear.SlotOf(index)), IsyConfig.MicroSize - 4f, IsyPalette.InkSoft);

        RectTransform name = IsyUi.At(body, "GearName", (GearWidth - 4f) * 0.5f, 92f, GearWidth - 24f, 52f);
        IsyUi.Label(name, this.Font(), IsyGear.NameOf(index), IsyConfig.BodySize, IsyPalette.Ink);

        RectTransform effect = IsyUi.At(body, "GearEffect", (GearWidth - 4f) * 0.5f, 142f, GearWidth - 24f, 44f);
        IsyUi.Label(effect, this.Font(), IsyGear.EffectLine(index), IsyConfig.MicroSize - 6f, IsyPalette.InkSoft);

        RectTransform state = IsyUi.At(body, "GearState", (GearWidth - 4f) * 0.5f, 192f, GearWidth - 24f, 48f);
        IsyUi.Label(state, this.Font(), this.GearStateLine(index, owned, affordable), IsyConfig.CaptionSize - 2f,
            owned ? IsyPalette.SafeText : (affordable ? IsyPalette.Navy : IsyPalette.SealedText));

        if (owned)
        {
            return;
        }

        IsyWidgets.HitArea(rect, 0, () => this.Buy(captured));
    }

    private string GearStateLine(int index, bool owned, bool affordable)
    {
        if (owned)
        {
            return "OWNED";
        }

        if (!affordable)
        {
            return "NEED " + IsyGear.Price(index).ToString();
        }

        return "BUY " + IsyGear.Price(index).ToString();
    }

    private void Buy(int index)
    {
        if (IsyStore.GearOwned(index))
        {
            return;
        }

        if (!IsyStore.SpendCredits(IsyGear.Price(index)))
        {
            this.ShowShort(index);
            return;
        }

        IsyStore.BuyGear(index);
        IsyStore.SetGearPick(IsyGear.SlotOf(index), IsyGear.TierOf(index));
        this.Rebuild();
        this.ShowBought(index);
    }

    private void ShowBought(int index)
    {
        if (this._card == null)
        {
            return;
        }

        this._card.Show(IsyGear.NameOf(index), IsyText.Lines("ADDED TO THE KIT AND SELECTED", IsyGear.EffectLine(index)),
            new string[] { "CLOSE" }, choice => this.CloseCard());
    }

    private void ShowShort(int index)
    {
        if (this._card == null)
        {
            return;
        }

        int missing = IsyGear.Price(index) - IsyStore.Credits;
        this._card.Show("NOT ENOUGH CREDITS",
            IsyText.Lines(IsyGear.NameOf(index) + " COSTS " + IsyGear.Price(index).ToString(),
                          "EARN " + missing.ToString() + " MORE ON THE ICE"),
            new string[] { IsyConfig.Play, "CLOSE" }, choice => this.HandleShort(choice));
    }

    private void HandleShort(int choice)
    {
        this.CloseCard();
        if (choice != 0)
        {
            return;
        }

        this.GoExpedition();
    }

    private void CloseCard()
    {
        if (this._card != null)
        {
            this._card.Hide();
        }
    }

    // -- routes --------------------------------------------------------------------------------

    private void BuildLink()
    {
        RectTransform rect = IsyUi.At(this._frame, "StartLink", IsyConfig.CanvasHalf, LinkY, LinkWidth, LinkHeight);
        IsyWidgets.Primary(rect, IsyConfig.Play, IsyConfig.CtaSize - 4f, 0, () => this.GoExpedition());
    }

    private void GoExpedition()
    {
        IsyApp app = IsyApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenExpedition(app.NextPin());
    }

    private void HandleBack()
    {
        if (this._card != null && this._card.Open)
        {
            this.CloseCard();
            return;
        }

        this.GoBack();
    }

    private void GoBack()
    {
        IsyApp app = IsyApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }

    private TMP_FontAsset Font()
    {
        IsyArt art = IsyArt.Instance;
        return art == null ? null : art.Font;
    }
}
