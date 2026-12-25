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
public sealed class IsyModal
{
    /// <summary>Keys on a card register here; everything behind a card is on layer 0.</summary>
    public static int Layer { get; } = 10;

    public static float CardWidth { get; } = 880f;

    public static float Rim { get; } = 2f;

    public static float Pad { get; } = 44f;

    public static float HeaderHeight { get; } = 104f;

    public static float BodyHeight { get; } = 128f;

    public static float KeyHeight { get; } = 132f;

    public static float KeyGap { get; } = 20f;

    private RectTransform _root;

    public bool Open
    {
        get { return this._root != null && this._root.gameObject.activeSelf; }
    }

    /// <summary>The centre x of a row inside the card BODY, measured from the body's own
    /// left edge. The body is the card minus its rim on both sides, so a row centred on the
    /// CARD half width would sit a rim's worth off centre on every card in the app.</summary>
    public static float RowCentreX()
    {
        return (CardWidth - Rim * 2f) * 0.5f;
    }

    public static float CardHeight(int keys)
    {
        return Pad * 2f + HeaderHeight + BodyHeight + (KeyHeight + KeyGap) * keys;
    }

    /// <summary>The centre y of key <paramref name="index"/> measured DOWN from the top of
    /// the card body - the same number the layout below places it at.</summary>
    public static float RowY(int keys, int index)
    {
        float row = Pad + HeaderHeight * 0.5f;
        row = row + HeaderHeight * 0.5f + BodyHeight * 0.5f;
        for (int i = 0; i <= index; i++)
        {
            row = row + (i == 0 ? BodyHeight * 0.5f : KeyHeight * 0.5f) + KeyGap + KeyHeight * 0.5f;
        }

        return row;
    }

    /// <summary>The centre y of a key in CANVAS coordinates, measured down from the top of
    /// the screen. The card is centred in a full-screen root, so its own top sits half its
    /// height above the canvas centre.</summary>
    public static float RowCanvasY(int keys, int index)
    {
        float cardTop = IsyConfig.CanvasHeight * 0.5f - CardHeight(keys) * 0.5f;
        return cardTop + Rim + RowY(keys, index);
    }

    /// <summary>Build the veil, hidden, as the last child of <paramref name="host"/> so it
    /// is drawn over everything already on that screen.</summary>
    public IsyModal Init(RectTransform host)
    {
        this._root = IsyUi.Stretch(host, "Modal", 0f, 0f, 0f, 0f);
        IsyUi.Fill(this._root, IsyPalette.WithAlpha(IsyPalette.Ink, 0.62f));
        this._root.gameObject.SetActive(false);
        return this;
    }

    public void Hide()
    {
        if (this._root == null)
        {
            return;
        }

        this.ClearKeys();
        this._root.gameObject.SetActive(false);
    }

    /// <summary>
    /// Raise a card with a header, a body line and up to three keys. It is rebuilt each time
    /// rather than reused: a pause card and a reset question are different questions, and a
    /// reused card is how one of them ends up wearing the other one's caption.
    /// </summary>
    public void Show(string header, string body, string[] captions, System.Action<int> handler)
    {
        if (this._root == null)
        {
            return;
        }

        this.ClearKeys();
        IsyArt art = IsyArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        int keys = captions == null ? 0 : captions.Length;

        // The catcher is created FIRST, so every later sibling of the card draws over it,
        // and it covers the whole screen at the card's own layer - which is what makes the
        // screen underneath unreachable without a flag anyone has to remember to clear.
        RectTransform catcher = IsyUi.Stretch(this._root, "Catcher", 0f, 0f, 0f, 0f);
        IsyUi.Fill(catcher, IsyPalette.WithAlpha(IsyPalette.Ink, 0f));
        IsyWidgets.HitArea(catcher, Layer, () => this.Ignore());

        float height = CardHeight(keys);
        RectTransform card = IsyUi.Local(this._root, "Card", 0f, 0f, CardWidth, height);
        RectTransform cardBody = IsyWidgets.Card(card, IsyPalette.Plate);

        float centre = RowCentreX();
        float row = Pad + HeaderHeight * 0.5f;
        RectTransform headerRect = IsyUi.At(cardBody, "Header", centre, row, CardWidth - Pad * 2.2f, HeaderHeight);
        IsyUi.Label(headerRect, font, header, IsyConfig.TitleSize, IsyPalette.Ink);

        row = row + HeaderHeight * 0.5f + BodyHeight * 0.5f;
        RectTransform bodyRect = IsyUi.At(cardBody, "Body", centre, row, CardWidth - Pad * 2.2f, BodyHeight);
        IsyUi.Label(bodyRect, font, body, IsyConfig.BodySize, IsyPalette.InkSoft);

        for (int i = 0; i < keys; i++)
        {
            int captured = i;
            row = row + (i == 0 ? BodyHeight * 0.5f : KeyHeight * 0.5f) + KeyGap + KeyHeight * 0.5f;
            RectTransform key = IsyUi.At(cardBody, "Key" + i.ToString(), centre, row, CardWidth - Pad * 2.4f, KeyHeight);
            if (i == 0)
            {
                IsyWidgets.Primary(key, captions[i], IsyConfig.CtaSize, Layer, () => handler(captured));
            }
            else
            {
                IsyWidgets.Secondary(key, captions[i], IsyConfig.CtaSize - 6f, Layer, () => handler(captured));
            }
        }

        this._root.gameObject.SetActive(true);
        this._root.SetAsLastSibling();
    }

    /// <summary>A tap on the veil beside the card does nothing on purpose: a card that
    /// closed on an accidental touch would lose whatever the player was being asked.</summary>
    private void Ignore()
    {
    }

    private void ClearKeys()
    {
        if (this._root == null)
        {
            return;
        }

        IsyRouter router = IsyRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._root);
        }

        IsyUi.Clear(this._root);
    }
}
