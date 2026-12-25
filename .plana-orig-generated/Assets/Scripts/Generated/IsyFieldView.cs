using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The thirty ice cells, drawn in uGUI like everything else in this app.
///
/// A board of world sprites would have to be sized from the camera, ordered below the
/// popups and matched to the aspect of whatever the art stage drew; a board of Images takes
/// its geometry from the same canvas units the rest of the layout is written in, and the
/// numbers it uses are the ones in IsyConfig that the capture scenario is also solved from.
/// Two copies of a cell pitch is how a tap starts landing in the gap between cells.
///
/// Every cell keeps its own handles - rim, body, the two labels, the marker pip and the
/// drilled disc - so a repaint is a colour and a string rather than a rebuild. Rebuilding
/// thirty cells on every tap would throw away the very rects the router is holding.
/// </summary>
public sealed class IsyFieldView
{
    private const float ReadingY = 66f;
    private const float WordY = 118f;
    private const float MarkerSize = 44f;

    private RectTransform _board;
    private readonly RectTransform[] _cells = new RectTransform[IsyConfig.CellCount];
    private readonly Image[] _rims = new Image[IsyConfig.CellCount];
    private readonly Image[] _bodies = new Image[IsyConfig.CellCount];
    private readonly Image[] _holes = new Image[IsyConfig.CellCount];
    private readonly RectTransform[] _markers = new RectTransform[IsyConfig.CellCount];
    private readonly TextMeshProUGUI[] _readings = new TextMeshProUGUI[IsyConfig.CellCount];
    private readonly TextMeshProUGUI[] _words = new TextMeshProUGUI[IsyConfig.CellCount];

    public RectTransform Board
    {
        get { return this._board; }
    }

    public RectTransform Cell(int index)
    {
        if (index < 0 || index >= this._cells.Length)
        {
            return null;
        }

        return this._cells[index];
    }

    public IsyFieldView Init(RectTransform frame, System.Action<int> onTap)
    {
        this._board = IsyUi.At(frame, "Board", IsyConfig.CanvasHalf, IsyConfig.BoardCentreY,
            IsyConfig.BoardWidth, IsyConfig.BoardHeight);
        for (int i = 0; i < IsyConfig.CellCount; i++)
        {
            this.BuildCell(i, onTap);
        }

        return this;
    }

    private void BuildCell(int index, System.Action<int> onTap)
    {
        int captured = index;
        float x = IsyConfig.Pitch * (IsyConfig.ColOf(index) + 0.5f);
        float y = IsyConfig.Pitch * (IsyConfig.RowOf(index) + 0.5f);
        RectTransform rect = IsyUi.At(this._board, "Cell" + index.ToString(), x, y, IsyConfig.Tile, IsyConfig.Tile);
        this._cells[index] = rect;

        this._rims[index] = IsyUi.Plate(rect, IsyUi.EnginePlate(), IsyPalette.WithAlpha(IsyPalette.Navy, 0.25f), 16f);
        RectTransform body = IsyUi.Stretch(rect, "Body", 4f, 4f, 4f, 4f);
        this._bodies[index] = IsyUi.Plate(body, IsyUi.EnginePlate(), IsyPalette.Plate, 13f);

        RectTransform hole = IsyUi.Local(body, "Hole", 0f, 0f, IsyConfig.Tile * 0.52f, IsyConfig.Tile * 0.52f);
        this._holes[index] = IsyUi.Plate(hole, IsyUi.EnginePlate(), IsyPalette.Ink, IsyConfig.Tile * 0.26f);
        hole.gameObject.SetActive(false);

        RectTransform reading = IsyUi.At(body, "Reading", (IsyConfig.Tile - 8f) * 0.5f, ReadingY, IsyConfig.Tile - 28f, 62f);
        this._readings[index] = IsyUi.Label(reading, this.Font(), "", IsyConfig.BodySize + 12f, IsyPalette.Ink);

        RectTransform word = IsyUi.At(body, "Word", (IsyConfig.Tile - 8f) * 0.5f, WordY, IsyConfig.Tile - 28f, 44f);
        this._words[index] = IsyUi.Label(word, this.Font(), "", IsyConfig.MicroSize - 2f, IsyPalette.InkSoft);

        RectTransform marker = IsyUi.Node(body, "Marker");
        marker.anchorMin = new Vector2(1f, 1f);
        marker.anchorMax = new Vector2(1f, 1f);
        marker.pivot = new Vector2(1f, 1f);
        marker.sizeDelta = new Vector2(MarkerSize, MarkerSize);
        marker.anchoredPosition = new Vector2(-10f, -10f);
        IsyUi.Plate(marker, IsyUi.EnginePlate(), IsyPalette.Safe, MarkerSize * 0.5f);
        this._markers[index] = marker;
        marker.gameObject.SetActive(false);

        IsyWidgets.HitArea(rect, 0, () => onTap(captured));
    }

    /// <summary>Repaint every cell from the run. A tested cell wears the colour of what was
    /// found and prints its reading; an untested one stays blank snow, because the whole
    /// decision of the game is which blank cell is worth two units of daylight.</summary>
    public void Repaint(IsyRun run)
    {
        if (run == null)
        {
            return;
        }

        for (int i = 0; i < IsyConfig.CellCount; i++)
        {
            this.PaintCell(run, i);
        }
    }

    private void PaintCell(IsyRun run, int index)
    {
        IsyCell cell = run.Layout.Cell(index);
        if (cell == null || this._bodies[index] == null)
        {
            return;
        }

        bool selected = run.Selected == index;
        this._rims[index].color = selected
            ? IsyPalette.Accent
            : IsyPalette.WithAlpha(IsyPalette.Navy, 0.25f);

        if (!cell.Probed)
        {
            this._bodies[index].color = IsyPalette.Plate;
            IsyText.SetText(this._readings[index], "");
            IsyText.SetText(this._words[index], "");
            this._markers[index].gameObject.SetActive(false);
            this._holes[index].gameObject.SetActive(false);
            return;
        }

        Color fill = IsyPalette.CellFill(cell.State);
        this._bodies[index].color = cell.Spent ? IsyPalette.Drained(fill, 0.35f) : fill;

        bool showReading = !cell.IsRidge;
        IsyText.SetText(this._readings[index], showReading ? cell.Reading.ToString() : "");
        IsyText.SetColour(this._readings[index], IsyPalette.CellInk(cell.State));
        IsyText.SetText(this._words[index], cell.StateWord());
        IsyText.SetColour(this._words[index], IsyPalette.CellInk(cell.State));

        this._markers[index].gameObject.SetActive(cell.Marked);
        this._holes[index].gameObject.SetActive(cell.Drilled);
    }

    public RectTransform Hole(int index)
    {
        if (index < 0 || index >= this._holes.Length || this._holes[index] == null)
        {
            return null;
        }

        return this._holes[index].rectTransform;
    }

    private TMP_FontAsset Font()
    {
        IsyArt art = IsyArt.Instance;
        return art == null ? null : art.Font;
    }
}
