using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The controls and read-outs every screen is assembled from, so a tile on the hub and a key
/// in the expedition bar are the same object with the same height, the same hairline and the
/// same press feedback.
///
/// The surfaces are CARDS in the bento sense: a solid pale fill inside a thin cool rim, a
/// soft corner, a pronounced shadow plate beneath. The corner radius is the one lever the
/// engine 9-slice gives, and the four values below are the whole visual grammar - card 26,
/// key 18, chip 12, track 30.
///
/// Every key registers itself with IsyRouter as it is built. Registration is not something a
/// view can forget: a key that was never registered would look perfect in a screenshot and
/// do nothing at all.
///
/// Captions are DARK everywhere. One font material means one shared outline, and this
/// theme's outline is plate white, so a pale caption would be painted over by its own
/// outline. The primary call to action is therefore a bright cyan plate with an INK caption
/// rather than the other way round.
/// </summary>
public static class IsyWidgets
{
    /// <summary>The smallest any control is allowed to be - a fingertip is about this
    /// wide - and the number the layout mirror checks every key against.</summary>
    public static float KeyFloor { get { return IsyConfig.TouchFloor; } }

    public static float CardRadius { get; } = 26f;

    public static float KeyRadius { get; } = 18f;

    public static float ChipRadius { get; } = 12f;

    public static float TrackRadius { get; } = 30f;

    private static Sprite Plate()
    {
        return IsyUi.EnginePlate();
    }

    private static TMP_FontAsset Font()
    {
        IsyArt art = IsyArt.Instance;
        return art == null ? null : art.Font;
    }

    // -- keys ---------------------------------------------------------------------------

    /// <summary>
    /// The primary call to action: a glacier-cyan ground inside a navy hairline, with the
    /// drawn plate laid over it at a low alpha so the surface has a frosted texture rather
    /// than a flat fill. The art is a PICTURE, not a 9-slice, so it is never stretched
    /// across a control as a border - it only ever tints one.
    /// </summary>
    public static IsyKey Primary(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        IsyArt art = IsyArt.Instance;
        Shadow(rect);
        IsyUi.Plate(rect, Plate(), IsyPalette.WithAlpha(IsyPalette.Navy, 0.5f), KeyRadius);
        RectTransform body = IsyUi.Stretch(rect, "Body", 3f, 3f, 3f, 3f);
        Image fill = IsyUi.Plate(body, Plate(), IsyPalette.Accent, KeyRadius - 2f);
        RectTransform texture = IsyUi.Stretch(body, "Frost", 0f, 0f, 0f, 0f);
        Image grain = IsyUi.Backdrop(texture, art == null ? null : art.ButtonRect, IsyPalette.WithAlpha(Color.white, 0.14f));
        grain.enabled = art != null && art.ButtonRect != null;
        IsyUi.TopWash(body, IsyPalette.Plate, rect.sizeDelta.y * 0.45f, 0.5f);
        TextMeshProUGUI caption = IsyUi.Caption(rect, Font(), text, textSize, IsyPalette.Ink, 36f);
        Button button = IsyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new IsyKey().Init(rect, button, fill, caption,
            IsyPalette.Accent, IsyPalette.Ink, IsyPalette.Sealed, IsyPalette.SealedText);
    }

    /// <summary>A secondary key: a pale surface inside a cool hairline with a navy caption.</summary>
    public static IsyKey Secondary(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        Shadow(rect);
        IsyUi.Plate(rect, Plate(), IsyPalette.WithAlpha(IsyPalette.Navy, 0.3f), KeyRadius);
        RectTransform body = IsyUi.Stretch(rect, "Body", 3f, 3f, 3f, 3f);
        Image fill = IsyUi.Plate(body, Plate(), IsyPalette.Raised, KeyRadius - 2f);
        TextMeshProUGUI caption = IsyUi.Caption(rect, Font(), text, textSize, IsyPalette.Navy, 24f);
        Button button = IsyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new IsyKey().Init(rect, button, fill, caption,
            IsyPalette.Raised, IsyPalette.Navy, IsyPalette.Sealed, IsyPalette.SealedText);
    }

    /// <summary>A destructive key. It is the only control in the app wearing the unsafe
    /// band, so the colour means one thing and the player can read the risk.</summary>
    public static IsyKey Danger(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        Shadow(rect);
        IsyUi.Plate(rect, Plate(), IsyPalette.WithAlpha(IsyPalette.Unsafe, 0.65f), KeyRadius);
        RectTransform body = IsyUi.Stretch(rect, "Body", 3f, 3f, 3f, 3f);
        Image fill = IsyUi.Plate(body, Plate(), IsyPalette.WithAlpha(IsyPalette.Unsafe, 0.22f), KeyRadius - 2f);
        TextMeshProUGUI caption = IsyUi.Caption(rect, Font(), text, textSize, IsyPalette.UnsafeText, 24f);
        Button button = IsyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new IsyKey().Init(rect, button, fill, caption,
            IsyPalette.WithAlpha(IsyPalette.Unsafe, 0.22f), IsyPalette.UnsafeText, IsyPalette.Sealed, IsyPalette.SealedText);
    }

    /// <summary>An icon-only key: the two header glyphs. It carries no caption at all rather
    /// than a glyph character, because half of those render as a box on Android and the
    /// atlas this app ships is ASCII.</summary>
    public static IsyKey IconKey(RectTransform rect, Sprite icon, int glyph, int layer, System.Action handler)
    {
        Shadow(rect);
        IsyUi.Plate(rect, Plate(), IsyPalette.WithAlpha(IsyPalette.Navy, 0.3f), KeyRadius);
        RectTransform body = IsyUi.Stretch(rect, "Body", 3f, 3f, 3f, 3f);
        Image fill = IsyUi.Plate(body, Plate(), IsyPalette.Raised, KeyRadius - 2f);
        RectTransform art = IsyUi.Stretch(rect, "Glyph", 30f, 30f, 30f, 30f);
        Image picture = IsyUi.Picture(art, icon, IsyPalette.Navy);
        if (icon == null)
        {
            picture.enabled = false;
            DrawGlyph(art, glyph, IsyPalette.Navy);
        }

        Button button = IsyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new IsyKey().Init(rect, button, fill, null,
            IsyPalette.Raised, IsyPalette.Navy, IsyPalette.Sealed, IsyPalette.SealedText);
    }

    /// <summary>A selectable chip: weather, gear, a verdict, a segmented option. Its fill
    /// AND its rim change with the state, so which one is chosen is readable in a
    /// screenshot without reading a word of it.</summary>
    public static IsyKey Chip(RectTransform rect, string text, bool chosen, int layer, System.Action handler)
    {
        IsyUi.Plate(rect, Plate(), chosen ? IsyPalette.Accent : IsyPalette.WithAlpha(IsyPalette.Navy, 0.22f), ChipRadius);
        RectTransform body = IsyUi.Stretch(rect, "Body", chosen ? 4f : 2f, chosen ? 4f : 2f, chosen ? 4f : 2f, chosen ? 4f : 2f);
        Image fill = IsyUi.Plate(body, Plate(), chosen ? IsyPalette.Raised : IsyPalette.Surface, ChipRadius - 1f);
        TextMeshProUGUI caption = IsyUi.Caption(rect, Font(), text, IsyConfig.CaptionSize, chosen ? IsyPalette.Ink : IsyPalette.InkSoft, 18f);
        Button button = IsyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new IsyKey().Init(rect, button, fill, caption,
            chosen ? IsyPalette.Raised : IsyPalette.Surface,
            chosen ? IsyPalette.Ink : IsyPalette.InkSoft,
            IsyPalette.Sealed, IsyPalette.SealedText);
    }

    /// <summary>A toggle pill: the fill colour AND the knob side change together.</summary>
    public static IsyKey Toggle(RectTransform rect, bool on, int layer, System.Action handler)
    {
        IsyUi.Plate(rect, Plate(), IsyPalette.WithAlpha(IsyPalette.Navy, 0.3f), rect.sizeDelta.y * 0.5f);
        RectTransform body = IsyUi.Stretch(rect, "Body", 4f, 4f, 4f, 4f);
        Image fill = IsyUi.Plate(body, Plate(), on ? IsyPalette.Accent : IsyPalette.Deep, rect.sizeDelta.y * 0.5f);
        float knob = rect.sizeDelta.y - 26f;
        RectTransform dot = IsyUi.Node(body, "Knob");
        dot.anchorMin = new Vector2(on ? 1f : 0f, 0.5f);
        dot.anchorMax = new Vector2(on ? 1f : 0f, 0.5f);
        dot.pivot = new Vector2(0.5f, 0.5f);
        dot.sizeDelta = new Vector2(knob, knob);
        dot.anchoredPosition = new Vector2(on ? -knob * 0.62f : knob * 0.62f, 0f);
        IsyUi.Plate(dot, Plate(), IsyPalette.Plate, knob * 0.5f);
        RectTransform caption = IsyUi.Node(body, "State");
        caption.anchorMin = new Vector2(on ? 0f : 1f, 0.5f);
        caption.anchorMax = new Vector2(on ? 0f : 1f, 0.5f);
        caption.pivot = new Vector2(on ? 0f : 1f, 0.5f);
        caption.sizeDelta = new Vector2(rect.sizeDelta.x - knob - 34f, rect.sizeDelta.y - 30f);
        caption.anchoredPosition = new Vector2(on ? 20f : -20f, 0f);
        TextMeshProUGUI label = IsyUi.Label(caption, Font(), on ? IsyConfig.On : IsyConfig.Off,
            IsyConfig.CaptionSize, IsyPalette.Ink);
        Button button = IsyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new IsyKey().Init(rect, button, fill, label,
            on ? IsyPalette.Accent : IsyPalette.Deep, IsyPalette.Ink, IsyPalette.Sealed, IsyPalette.SealedText);
    }

    // -- surfaces -----------------------------------------------------------------------

    /// <summary>The pronounced shadow this theme's cards and keys sit on: a plate of the
    /// same shape, offset down, at a low alpha. It is created BEFORE the surface, so it is
    /// an earlier sibling and can never be drawn over the thing it sits under.</summary>
    public static void Shadow(RectTransform rect)
    {
        RectTransform shade = IsyUi.Node(rect.parent, rect.name + "Shadow");
        shade.anchorMin = rect.anchorMin;
        shade.anchorMax = rect.anchorMax;
        shade.pivot = rect.pivot;
        shade.sizeDelta = rect.sizeDelta;
        shade.anchoredPosition = rect.anchoredPosition + new Vector2(0f, -7f);
        IsyUi.Plate(shade, Plate(), IsyPalette.WithAlpha(IsyPalette.Ink, 0.18f), CardRadius);
        shade.SetSiblingIndex(rect.GetSiblingIndex());
    }

    /// <summary>A bento card: a solid pale fill inside a thin cool rim, a soft corner and a
    /// hairline along the top edge. Returns the BODY, so nothing a caller adds can be laid
    /// over the rim and clipped by it.</summary>
    public static RectTransform Card(RectTransform rect, Color fill)
    {
        Shadow(rect);
        RectTransform body = IsyUi.Surface(rect, Plate(), fill, CardRadius,
            IsyPalette.WithAlpha(IsyPalette.Navy, 0.22f), 2f);
        IsyUi.TopRule(body, IsyPalette.WithAlpha(IsyPalette.Plate, 0.75f), 3f);
        return body;
    }

    public static RectTransform Card(RectTransform rect)
    {
        return Card(rect, IsyPalette.Surface);
    }

    /// <summary>A recessed well: a bar track, a strip backing, the inside of a stat plate.</summary>
    public static RectTransform Well(RectTransform rect, float radius)
    {
        return IsyUi.Surface(rect, Plate(), IsyPalette.Deep, radius,
            IsyPalette.WithAlpha(IsyPalette.Navy, 0.25f), 2f);
    }

    /// <summary>The heading every secondary screen opens with, over a short rule.</summary>
    public static void Heading(RectTransform parent, string text, float centreY)
    {
        RectTransform rt = IsyUi.At(parent, "Heading", IsyConfig.CanvasHalf, centreY, 640f, 86f);
        IsyUi.Label(rt, Font(), text, IsyConfig.TitleSize, IsyPalette.Ink);
        RectTransform rule = IsyUi.At(parent, "HeadingRule", IsyConfig.CanvasHalf, centreY + 58f, 300f, 4f);
        IsyUi.Fill(rule, IsyPalette.WithAlpha(IsyPalette.Accent, 0.85f));
    }

    /// <summary>The no-real-money register, in the words the brief asks for and nowhere near
    /// a control.</summary>
    public static void Note(RectTransform parent, string text, float centreY)
    {
        RectTransform rt = IsyUi.At(parent, "Note", IsyConfig.CanvasHalf, centreY, IsyConfig.ContentWidth, 56f);
        TextMeshProUGUI label = IsyUi.Label(rt, Font(), text, IsyConfig.MicroSize, IsyPalette.InkSoft);
        IsyText.SetColour(label, IsyPalette.WithAlpha(IsyPalette.InkSoft, 0.9f));
    }

    /// <summary>A themed line for a list with nothing in it yet, placed in the band the list
    /// would have filled. An empty area with no explanation reads as a broken screen, so
    /// every list that can be empty gets one of these.</summary>
    public static TextMeshProUGUI EmptyNote(RectTransform frame, string message, float centreY, float width, float height)
    {
        RectTransform rt = IsyUi.At(frame, "Empty", IsyConfig.CanvasHalf, centreY, width, height);
        return IsyUi.Label(rt, Font(), message, IsyConfig.BodySize, IsyPalette.InkSoft);
    }

    /// <summary>
    /// The backdrop every panel opens with: the drawn picture stretched to the screen, then
    /// a wash of the ice ground over it. The wash alpha is what keeps two screens apart -
    /// the splash is nearly opaque ink, the hub is a light veil, the ledger a heavier one so
    /// it reads as a writing surface rather than a view.
    /// </summary>
    public static RectTransform Backdrop(RectTransform root, Sprite picture, float washAlpha)
    {
        RectTransform back = IsyUi.Stretch(root, "Backdrop", 0f, 0f, 0f, 0f);
        IsyUi.Backdrop(back, picture, Color.white);
        RectTransform wash = IsyUi.Stretch(root, "Wash", 0f, 0f, 0f, 0f);
        IsyUi.Fill(wash, IsyPalette.WithAlpha(IsyPalette.Ground, washAlpha));
        return IsyUi.Frame(root);
    }

    /// <summary>The header every secondary screen wears: a back key on the left and the
    /// screen's name across the middle. The key carries a DRAWN chevron rather than a glyph
    /// character, and it clears the touch floor on every device.</summary>
    public static IsyKey Header(RectTransform frame, string title, System.Action onBack)
    {
        return Header(frame, title, IsyConfig.CanvasHalf, 600f, onBack);
    }

    /// <summary>The same header with the title box given explicitly, for a screen that puts
    /// something else on the header row: a centred title and a credits badge beside it would
    /// otherwise share an x-band and the longer caption would run under the plate.</summary>
    public static IsyKey Header(RectTransform frame, string title, float titleX, float titleWidth, System.Action onBack)
    {
        IsyArt art = IsyArt.Instance;
        RectTransform keyRect = IsyUi.At(frame, "BackKey", IsyConfig.BackKeyX, IsyConfig.HeaderY,
            IsyConfig.HeaderKeySize, IsyConfig.HeaderKeySize);
        IsyKey key = IconKey(keyRect, art == null ? null : art.IconHome, GlyphChevron, 0, onBack);
        RectTransform titleRect = IsyUi.At(frame, "Title", titleX, IsyConfig.HeaderY, titleWidth, 86f);
        IsyUi.Label(titleRect, Font(), title, IsyConfig.TitleSize, IsyPalette.Ink);
        return key;
    }

    // -- read-outs ----------------------------------------------------------------------

    /// <summary>A labelled number: the value is the big element and the caption the small
    /// one, so the thing worth reading is the thing that reads first. The box is a parameter
    /// because the body of a card is a STRETCH rect whose sizeDelta is the negated inset,
    /// not its size - asking the rect would size the label from minus six units.</summary>
    public static TextMeshProUGUI Readout(RectTransform host, Vector2 box, string caption, string value, Color valueColour)
    {
        float width = Mathf.Max(80f, box.x - 24f);
        float height = Mathf.Max(60f, box.y);

        RectTransform valueRect = IsyUi.Node(host, "Value");
        valueRect.anchorMin = new Vector2(0.5f, 0.5f);
        valueRect.anchorMax = new Vector2(0.5f, 0.5f);
        valueRect.pivot = new Vector2(0.5f, 0.5f);
        valueRect.sizeDelta = new Vector2(width, height * 0.5f);
        valueRect.anchoredPosition = new Vector2(0f, height * 0.14f);
        TextMeshProUGUI valueLabel = IsyUi.Label(valueRect, Font(), value, IsyConfig.ValueSize, valueColour);

        RectTransform captionRect = IsyUi.Node(host, "Caption");
        captionRect.anchorMin = new Vector2(0.5f, 0.5f);
        captionRect.anchorMax = new Vector2(0.5f, 0.5f);
        captionRect.pivot = new Vector2(0.5f, 0.5f);
        captionRect.sizeDelta = new Vector2(width, height * 0.3f);
        captionRect.anchoredPosition = new Vector2(0f, -height * 0.28f);
        IsyUi.Label(captionRect, Font(), caption, IsyConfig.CaptionSize, IsyPalette.InkSoft);
        return valueLabel;
    }

    /// <summary>A stat plate: a card with an accent bar, a big coloured number and a small
    /// uppercase caption. Colour carries the meaning, which is why no raster icon is
    /// involved - five PNGs with five different object bounds read as five different
    /// sizes.</summary>
    public static TextMeshProUGUI StatCard(RectTransform rect, string caption, string value, Color accent)
    {
        Vector2 box = rect.sizeDelta - new Vector2(4f, 4f);
        RectTransform body = Card(rect, IsyPalette.Surface);
        RectTransform dot = IsyUi.Node(body, "Accent");
        dot.anchorMin = new Vector2(0.5f, 1f);
        dot.anchorMax = new Vector2(0.5f, 1f);
        dot.pivot = new Vector2(0.5f, 1f);
        dot.sizeDelta = new Vector2(54f, 6f);
        dot.anchoredPosition = new Vector2(0f, -16f);
        IsyUi.Fill(dot, accent);
        return Readout(body, box, caption, value, accent);
    }

    /// <summary>A progress bar: a recessed track with an anchor-driven fill, so the fill is
    /// a SHARE of the track rather than a measured width that drifts the moment the track is
    /// laid out at another size.</summary>
    public static Image Bar(RectTransform rect, Color fillColour)
    {
        RectTransform track = Well(rect, TrackRadius);
        RectTransform fillRect = IsyUi.Node(track, "Fill");
        fillRect.anchorMin = new Vector2(0f, 0.18f);
        fillRect.anchorMax = new Vector2(1f, 0.82f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.offsetMin = new Vector2(4f, 0f);
        fillRect.offsetMax = new Vector2(-4f, 0f);
        Image fill = IsyUi.Plate(fillRect, Plate(), fillColour, TrackRadius);
        return fill;
    }

    /// <summary>Set a bar's fill by SHARE, through its anchors.</summary>
    public static void SetBar(Image fill, float share)
    {
        if (fill == null)
        {
            return;
        }

        RectTransform rt = fill.rectTransform;
        float held = Mathf.Clamp01(share);
        rt.anchorMin = new Vector2(0f, 0.18f);
        rt.anchorMax = new Vector2(Mathf.Max(0.015f, held), 0.82f);
        fill.enabled = held > 0.001f;
    }

    /// <summary>A row of pips: lit ones take the accent, the rest the sealed grey, so a
    /// count reads at a glance without a number to parse.</summary>
    public static Image[] Pips(RectTransform host, int count, float diameter, float gap)
    {
        Image[] pips = new Image[count];
        float pitch = diameter + gap;
        float first = -(count - 1) * pitch * 0.5f;
        for (int i = 0; i < count; i++)
        {
            RectTransform pip = IsyUi.Local(host, "Pip" + i.ToString(), first + pitch * i, 0f, diameter, diameter);
            pips[i] = IsyUi.Plate(pip, Plate(), IsyPalette.Sealed, diameter * 0.5f);
        }

        return pips;
    }

    public static void PaintPips(Image[] pips, int lit, Color on)
    {
        if (pips == null)
        {
            return;
        }

        for (int i = 0; i < pips.Length; i++)
        {
            if (pips[i] == null)
            {
                continue;
            }

            pips[i].color = i < lit ? on : IsyPalette.Sealed;
        }
    }

    // -- drawn marks ---------------------------------------------------------------------

    public const int GlyphCross = 0;

    public const int GlyphChevron = 1;

    public const int GlyphPause = 2;

    public const int GlyphTick = 3;

    public const int GlyphLock = 4;

    public const int GlyphRing = 5;

    /// <summary>Every mark in this app is DRAWN from plates rather than typed as a glyph.
    /// The atlas ships ASCII only, so an arrow or a tick character would render as a box on
    /// the one screen a reviewer looks at.</summary>
    public static void DrawGlyph(RectTransform host, int glyph, Color colour)
    {
        float size = Mathf.Min(host.sizeDelta.x, host.sizeDelta.y);
        if (size <= 1f)
        {
            size = 60f;
        }

        if (glyph == GlyphChevron)
        {
            DrawChevron(host, size, colour);
            return;
        }

        if (glyph == GlyphPause)
        {
            DrawPause(host, size, colour);
            return;
        }

        if (glyph == GlyphTick)
        {
            DrawTick(host, size, colour);
            return;
        }

        if (glyph == GlyphLock)
        {
            DrawLock(host, size, colour);
            return;
        }

        if (glyph == GlyphRing)
        {
            DrawRing(host, size, colour);
            return;
        }

        DrawCross(host, size, colour);
    }

    public static void DrawCross(RectTransform host, float size, Color colour)
    {
        float thickness = Mathf.Max(5f, size * 0.16f);
        RectTransform first = IsyUi.Local(host, "CrossA", 0f, 0f, size * 0.78f, thickness);
        IsyUi.Fill(first, colour);
        IsyUi.SetAngle(first, 45f);
        RectTransform second = IsyUi.Local(host, "CrossB", 0f, 0f, size * 0.78f, thickness);
        IsyUi.Fill(second, colour);
        IsyUi.SetAngle(second, -45f);
    }

    /// <summary>A back chevron: two leaning bars meeting at a point on the left.</summary>
    public static void DrawChevron(RectTransform host, float size, Color colour)
    {
        float thickness = Mathf.Max(5f, size * 0.15f);
        float arm = size * 0.44f;
        RectTransform upper = IsyUi.Local(host, "ChevronA", size * 0.1f, -arm * 0.35f, arm, thickness);
        IsyUi.Fill(upper, colour);
        IsyUi.SetAngle(upper, -45f);
        RectTransform lower = IsyUi.Local(host, "ChevronB", size * 0.1f, arm * 0.35f, arm, thickness);
        IsyUi.Fill(lower, colour);
        IsyUi.SetAngle(lower, 45f);
    }

    public static void DrawPause(RectTransform host, float size, Color colour)
    {
        float barWidth = Mathf.Max(6f, size * 0.17f);
        RectTransform left = IsyUi.Local(host, "PauseA", -size * 0.16f, 0f, barWidth, size * 0.62f);
        IsyUi.Fill(left, colour);
        RectTransform right = IsyUi.Local(host, "PauseB", size * 0.16f, 0f, barWidth, size * 0.62f);
        IsyUi.Fill(right, colour);
    }

    public static void DrawTick(RectTransform host, float size, Color colour)
    {
        float thickness = Mathf.Max(5f, size * 0.16f);
        RectTransform shortArm = IsyUi.Local(host, "TickA", -size * 0.17f, size * 0.07f, size * 0.34f, thickness);
        IsyUi.Fill(shortArm, colour);
        IsyUi.SetAngle(shortArm, -50f);
        RectTransform longArm = IsyUi.Local(host, "TickB", size * 0.09f, -size * 0.02f, size * 0.62f, thickness);
        IsyUi.Fill(longArm, colour);
        IsyUi.SetAngle(longArm, 45f);
    }

    public static void DrawLock(RectTransform host, float size, Color colour)
    {
        RectTransform body = IsyUi.Local(host, "LockBody", 0f, size * 0.16f, size * 0.58f, size * 0.42f);
        IsyUi.Plate(body, Plate(), colour, 7f);
        RectTransform left = IsyUi.Local(host, "LockLeft", -size * 0.17f, -size * 0.1f, size * 0.09f, size * 0.3f);
        IsyUi.Fill(left, colour);
        RectTransform right = IsyUi.Local(host, "LockRight", size * 0.17f, -size * 0.1f, size * 0.09f, size * 0.3f);
        IsyUi.Fill(right, colour);
        RectTransform top = IsyUi.Local(host, "LockTop", 0f, -size * 0.25f, size * 0.34f, size * 0.09f);
        IsyUi.Fill(top, colour);
    }

    /// <summary>A drilled ring: the mark this app's own brand and its map pins are built
    /// from. The hole is a plate of the ground colour rather than a transparency, because an
    /// Image with no sprite is a solid quad and that is exactly what is wanted here.</summary>
    public static void DrawRing(RectTransform host, float size, Color colour)
    {
        RectTransform ring = IsyUi.Local(host, "Ring", 0f, 0f, size, size);
        IsyUi.Plate(ring, Plate(), colour, size * 0.5f);
        RectTransform hole = IsyUi.Local(ring, "Hole", 0f, 0f, size * 0.56f, size * 0.56f);
        IsyUi.Plate(hole, Plate(), IsyPalette.Plate, size * 0.28f);
    }

    // -- plumbing -------------------------------------------------------------------------

    /// <summary>
    /// Make a rect that is ALREADY drawn answer a tap, without laying anything new over it.
    /// A card with content on it needs this: a plate added on top to catch the touch would
    /// be a later sibling and would cover the very thing the card is for.
    /// </summary>
    public static Button HitArea(RectTransform rect, int layer, System.Action handler)
    {
        Button button = IsyUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return button;
    }

    /// <summary>A control that is dragged rather than tapped.</summary>
    public static Button DragArea(RectTransform rect, int layer, System.Action<Vector2> onDrag)
    {
        Button button = IsyUi.Press(rect);
        IsyRouter router = IsyRouter.Instance;
        if (router != null)
        {
            router.RegisterDrag(rect, button, layer, onDrag);
        }

        return button;
    }

    private static void Bind(Button button, System.Action handler)
    {
        if (button == null || handler == null)
        {
            return;
        }

        button.onClick.AddListener(() => handler());
    }

    private static void Listen(RectTransform rect, Button button, int layer)
    {
        IsyRouter router = IsyRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.Register(rect, button, layer);
    }
}
