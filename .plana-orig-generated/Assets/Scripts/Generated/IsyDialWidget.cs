using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The auger dial: a 270 degree gauge the player drags to set the ice thickness, with the
/// reading in its middle and the safety band painted into its arc.
///
/// A drag is the one gesture in this app that is not a tap, so it is named on screen under
/// the card with the result it produces - and the two stepper keys beside it do the same job
/// a unit at a time, because a drag is awkward for a precise value and impossible for a
/// blind capture script.
///
/// The arc is twenty-four tick plates rather than a radial fill. A radial fill needs a
/// sprite drawn for it, and the art budget is five pictures; twenty-four plates cut from the
/// engine 9-slice cost nothing and let each tick carry the colour of the band it falls in,
/// so the gauge says SAFE, CAUTION and UNSAFE by shape as well as by the word beneath.
/// </summary>
public sealed class IsyDialWidget
{
    private const int TickCount = 24;
    private const float SweepDegrees = 270f;
    private const float StartDegrees = 225f;
    private const float TickLength = 34f;
    private const float TickThickness = 13f;
    private const float KnobSize = 54f;

    private RectTransform _dial;
    private RectTransform _knob;
    private TextMeshProUGUI _reading;
    private TextMeshProUGUI _unit;
    private RectTransform _core;
    private RectTransform _coreFill;
    private readonly Image[] _ticks = new Image[TickCount];

    private int _value;
    private System.Action<int> _onChange;

    public int Value
    {
        get { return this._value; }
    }

    public IsyDialWidget Init(RectTransform host, float centreX, float centreY, float size, int value, System.Action<int> onChange)
    {
        this._value = IsyConfig.ClampInt(value, 0, IsyConfig.ThicknessMaxCm);
        this._onChange = onChange;
        this._dial = IsyUi.At(host, "Dial", centreX, centreY, size, size);
        IsyUi.Plate(this._dial, IsyUi.EnginePlate(), IsyPalette.WithAlpha(IsyPalette.Navy, 0.2f), size * 0.5f);
        RectTransform face = IsyUi.Stretch(this._dial, "DialFace", 10f, 10f, 10f, 10f);
        IsyUi.Plate(face, IsyUi.EnginePlate(), IsyPalette.Plate, size * 0.5f);

        this.BuildTicks(face, size);
        this.BuildKnob(face, size);
        this.BuildReadout(face, size);
        IsyWidgets.DragArea(this._dial, 0, position => this.Drag(position));
        return this;
    }

    /// <summary>The ice-core column beside the dial. It grows with the value, so the drag is
    /// confirmed by a picture as well as by a number - a control that only changes a numeral
    /// is a control a review screenshot cannot show working.</summary>
    public IsyDialWidget WithCore(RectTransform host, float centreX, float centreY, float width, float height)
    {
        this._core = IsyUi.At(host, "CoreStrip", centreX, centreY, width, height);
        RectTransform well = IsyWidgets.Well(this._core, 14f);
        this._coreFill = IsyUi.Node(well, "CoreFill");
        this._coreFill.anchorMin = new Vector2(0f, 0f);
        this._coreFill.anchorMax = new Vector2(1f, 0.1f);
        this._coreFill.pivot = new Vector2(0.5f, 0f);
        this._coreFill.offsetMin = new Vector2(5f, 4f);
        this._coreFill.offsetMax = new Vector2(-5f, 0f);
        IsyUi.Plate(this._coreFill, IsyUi.EnginePlate(), IsyPalette.Accent, 12f);
        IsyUi.Cracks(well, width * 0.6f, IsyPalette.WithAlpha(IsyPalette.Navy, 0.18f));
        return this;
    }

    private void BuildTicks(RectTransform face, float size)
    {
        float radius = size * 0.5f - 42f;
        for (int i = 0; i < TickCount; i++)
        {
            float degrees = StartDegrees - SweepDegrees * i / (TickCount - 1);
            float radians = degrees * Mathf.Deg2Rad;
            float x = Mathf.Cos(radians) * radius;
            float y = Mathf.Sin(radians) * radius;
            RectTransform tick = IsyUi.Local(face, "Tick" + i.ToString(), x, -y, TickLength, TickThickness);
            this._ticks[i] = IsyUi.Plate(tick, IsyUi.EnginePlate(), IsyPalette.Sealed, TickThickness * 0.5f);
            IsyUi.SetAngle(tick, degrees);
        }
    }

    private void BuildKnob(RectTransform face, float size)
    {
        IsyArt art = IsyArt.Instance;
        this._knob = IsyUi.Local(face, "Knob", 0f, 0f, KnobSize, KnobSize);
        Image picture = IsyUi.Picture(this._knob, art == null ? null : art.ButtonRound, Color.white);
        if (art == null || art.ButtonRound == null)
        {
            picture.enabled = false;
            IsyUi.Plate(this._knob, IsyUi.EnginePlate(), IsyPalette.Navy, KnobSize * 0.5f);
        }
    }

    private void BuildReadout(RectTransform face, float size)
    {
        RectTransform value = IsyUi.Local(face, "DialValue", 0f, -14f, size * 0.62f, size * 0.3f);
        this._reading = IsyUi.Label(value, this.Font(), "", IsyConfig.HeroSize, IsyPalette.Ink);
        RectTransform unit = IsyUi.Local(face, "DialUnit", 0f, size * 0.17f, size * 0.5f, 48f);
        this._unit = IsyUi.Label(unit, this.Font(), "", IsyConfig.CaptionSize, IsyPalette.InkSoft);
    }

    // -- input --------------------------------------------------------------------------

    /// <summary>
    /// Turn a pointer position into a value. The gauge runs clockwise over the top from the
    /// lower left to the lower right, so the angle is shifted into a single sweep first:
    /// without that, a point just past the start reads as the far end of the scale and the
    /// dial jumps from empty to full under the finger.
    /// </summary>
    private void Drag(Vector2 screenPosition)
    {
        Vector2 local = Vector2.zero;
        Camera camera = this.DialCamera();
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this._dial, screenPosition, camera, out local))
        {
            return;
        }

        if (local.sqrMagnitude < 400f)
        {
            return;
        }

        float degrees = Mathf.Atan2(local.y, local.x) * Mathf.Rad2Deg;
        float swept = Mathf.Repeat(StartDegrees - degrees, 360f);
        float share = swept > SweepDegrees + 45f ? 0f : Mathf.Clamp01(swept / SweepDegrees);
        this.Set(IsyConfig.RoundToInt(share * IsyConfig.ThicknessMaxCm));
    }

    private Camera DialCamera()
    {
        Canvas canvas = this._dial == null ? null : this._dial.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            return null;
        }

        return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    public void Step(int delta)
    {
        this.Set(this._value + delta * IsyConfig.ThicknessStepCm);
    }

    public void Set(int centimetres)
    {
        int wanted = IsyConfig.ClampInt(centimetres, 0, IsyConfig.ThicknessMaxCm);
        if (wanted == this._value)
        {
            return;
        }

        this._value = wanted;
        this.Repaint();
        if (this._onChange != null)
        {
            this._onChange(wanted);
        }
    }

    // -- paint ----------------------------------------------------------------------------

    public void Repaint()
    {
        int unit = IsyStore.Unit;
        int standard = IsyStore.Standard;
        int band = IsySafety.Band(this._value, standard);
        float share = (float)this._value / IsyConfig.ThicknessMaxCm;

        IsyText.SetText(this._reading, IsySafety.Amount(this._value, unit));
        IsyText.SetColour(this._reading, IsyPalette.BandText(band));
        IsyText.SetText(this._unit, IsySafety.UnitWord(unit) + "   " + IsySafety.BandWord(band));
        IsyText.SetColour(this._unit, IsyPalette.BandText(band));

        float lit = share * (TickCount - 1);
        for (int i = 0; i < TickCount; i++)
        {
            if (this._ticks[i] == null)
            {
                continue;
            }

            int atCm = IsyConfig.RoundToInt((float)i / (TickCount - 1) * IsyConfig.ThicknessMaxCm);
            this._ticks[i].color = i <= lit ? IsyPalette.Band(IsySafety.Band(atCm, standard)) : IsyPalette.Sealed;
        }

        this.PlaceKnob(share);
        this.PaintCore(share, band);
    }

    private void PlaceKnob(float share)
    {
        if (this._knob == null || this._dial == null)
        {
            return;
        }

        float radius = this._dial.sizeDelta.x * 0.5f - 42f;
        float degrees = StartDegrees - SweepDegrees * share;
        float radians = degrees * Mathf.Deg2Rad;
        this._knob.anchoredPosition = new Vector2(Mathf.Cos(radians) * radius, Mathf.Sin(radians) * radius);
    }

    private void PaintCore(float share, int band)
    {
        if (this._coreFill == null)
        {
            return;
        }

        Image fill = this._coreFill.GetComponent<Image>();
        this._coreFill.anchorMax = new Vector2(1f, Mathf.Max(0.04f, share));
        if (fill != null)
        {
            fill.color = IsyPalette.Band(band);
        }
    }

    private TMP_FontAsset Font()
    {
        IsyArt art = IsyArt.Instance;
        return art == null ? null : art.Font;
    }
}
