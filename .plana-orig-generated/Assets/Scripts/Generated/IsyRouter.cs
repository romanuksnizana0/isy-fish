using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
public sealed class IsyRouter : MonoBehaviour
{
    private const float PressScale = 0.95f;

    // A rect this large is a backdrop or the board itself, not a key: scaling it under the
    // finger visibly squashes the whole screen.
    private const float FeedbackMaxWidthShare = 0.72f;
    private const float FeedbackMaxHeightShare = 0.4f;

    [SerializeField] private Canvas _canvas;

    private readonly List<RectTransform> _rects = new List<RectTransform>();
    private readonly List<Button> _buttons = new List<Button>();
    private readonly List<int> _layers = new List<int>();
    private readonly List<bool> _feedback = new List<bool>();
    private readonly List<System.Action<Vector2>> _drags = new List<System.Action<Vector2>>();

    private int _pressedIndex = -1;

    public static IsyRouter Instance { get; private set; }

    /// <summary>Raised on every press that lands on a registered control, so the idle
    /// backstop knows the player is still there.</summary>
    public System.Action OnAnyPress { get; set; }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
        this.ReleaseAll();
    }

    private void Update()
    {
        this.PruneDead();
        this.TickPointer();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    /// <summary>
    /// The camera a screen point has to be resolved against. An Overlay canvas wants null
    /// and goes wrong with a camera; a Screen Space - Camera canvas wants its own world
    /// camera and goes wrong - silently, every button dead - with null.
    /// </summary>
    private Camera HitCamera()
    {
        Canvas canvas = this.ResolveCanvas();
        if (canvas == null)
        {
            return null;
        }

        return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    private Canvas ResolveCanvas()
    {
        if (this._canvas == null)
        {
            this._canvas = this.GetComponentInParent<Canvas>();
        }

        return this._canvas;
    }

    /// <summary>Registration is the only way a control becomes clickable, so it lives inside
    /// the widget calls: a key a view forgot to register would look perfect in a screenshot
    /// and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
        this.RegisterDrag(rect, button, layer, null);
    }

    /// <summary>A control that is dragged rather than tapped. The handler is fed the pointer
    /// position on the press and on every frame it is held, and the button's own click never
    /// fires - a drag that also clicked would set the value twice.</summary>
    public void RegisterDrag(RectTransform rect, Button button, int layer, System.Action<Vector2> onDrag)
    {
        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this._rects.Add(rect);
        this._buttons.Add(button);
        this._layers.Add(layer);
        this._feedback.Add(onDrag == null && this.WantsFeedback(rect));
        this._drags.Add(onDrag);
    }

    public void Unregister(RectTransform rect)
    {
        int at = this._rects.IndexOf(rect);
        if (at < 0)
        {
            return;
        }

        this.RemoveAt(at);
    }

    public void UnregisterUnder(Transform root)
    {
        if (root == null)
        {
            return;
        }

        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            RectTransform rect = this._rects[i];
            if (rect == null || rect.IsChildOf(root))
            {
                this.RemoveAt(i);
            }
        }
    }

    private bool WantsFeedback(RectTransform rect)
    {
        // A STRETCHED rect is a backdrop, a container or a card's raycast catcher - never a
        // key - and scaling one under the finger visibly squashes the whole screen. It is
        // also the one shape whose size cannot be read reliably before the first layout, so
        // it is ruled out by its anchors rather than by its measurements.
        if (rect.anchorMin.x != rect.anchorMax.x || rect.anchorMin.y != rect.anchorMax.y)
        {
            return false;
        }

        Vector2 size = rect.rect.size;
        float width = IsyConfig.CanvasWidth;
        float height = IsyConfig.CanvasHeight;
        Canvas canvas = this.ResolveCanvas();
        if (canvas != null)
        {
            RectTransform canvasRect = canvas.transform as RectTransform;
            if (canvasRect != null && canvasRect.rect.width > 1f)
            {
                width = canvasRect.rect.width;
                height = canvasRect.rect.height;
            }
        }

        bool tooWide = size.x > width * FeedbackMaxWidthShare;
        bool tooTall = size.y > height * FeedbackMaxHeightShare;
        return !tooWide && !tooTall;
    }

    private void PruneDead()
    {
        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            if (this._rects[i] == null || this._buttons[i] == null)
            {
                this.RemoveAt(i);
            }
        }
    }

    private void RemoveAt(int index)
    {
        this.ReleaseVisual(index);
        this._rects.RemoveAt(index);
        this._buttons.RemoveAt(index);
        this._layers.RemoveAt(index);
        this._feedback.RemoveAt(index);
        this._drags.RemoveAt(index);
        this._pressedIndex = -1;
    }

    private void TickPointer()
    {
        UnityEngine.InputSystem.Pointer device = UnityEngine.InputSystem.Pointer.current;
        if (device == null)
        {
            return;
        }

        Vector2 position = device.position.ReadValue();
        if (device.press.wasPressedThisFrame)
        {
            this.BeginPress(position);
        }

        if (device.press.isPressed)
        {
            this.HoldPress(position);
        }

        if (device.press.wasReleasedThisFrame)
        {
            this.EndPress(position);
        }
    }

    private void BeginPress(Vector2 position)
    {
        this.ReleaseAll();
        int hit = this.Pick(position);
        this._pressedIndex = hit;
        if (hit < 0)
        {
            return;
        }

        this.PressVisual(hit);
        this.NotePress();
    }

    private void HoldPress(Vector2 position)
    {
        if (this._pressedIndex < 0 || this._pressedIndex >= this._drags.Count)
        {
            return;
        }

        System.Action<Vector2> drag = this._drags[this._pressedIndex];
        if (drag == null)
        {
            return;
        }

        drag(position);
    }

    private void EndPress(Vector2 position)
    {
        int pressed = this._pressedIndex;
        this.ReleaseAll();
        this._pressedIndex = -1;
        if (pressed < 0 || pressed >= this._rects.Count)
        {
            return;
        }

        if (this._drags[pressed] != null)
        {
            return;
        }

        int hit = this.Pick(position);
        if (hit != pressed)
        {
            return;
        }

        this.Fire(pressed);
    }

    private void Fire(int index)
    {
        Button button = this._buttons[index];
        if (button == null || !button.interactable || !button.isActiveAndEnabled)
        {
            return;
        }

        button.onClick.Invoke();
    }

    private void NotePress()
    {
        if (this.OnAnyPress == null)
        {
            return;
        }

        this.OnAnyPress();
    }

    /// <summary>The highest layer among the targets that CONTAIN this point, then the NEWEST
    /// registration on it - a later sibling is drawn on top of an earlier one.</summary>
    private int Pick(Vector2 position)
    {
        Camera camera = this.HitCamera();
        int topLayer = int.MinValue;
        for (int i = 0; i < this._rects.Count; i++)
        {
            if (!this.IsLive(i) || this._layers[i] <= topLayer)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this._rects[i], position, camera))
            {
                topLayer = this._layers[i];
            }
        }

        if (topLayer == int.MinValue)
        {
            return -1;
        }

        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            if (!this.IsLive(i) || this._layers[i] != topLayer)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this._rects[i], position, camera))
            {
                return i;
            }
        }

        return -1;
    }

    private bool IsLive(int index)
    {
        RectTransform rect = this._rects[index];
        Button button = this._buttons[index];
        if (rect == null || button == null)
        {
            return false;
        }

        return rect.gameObject.activeInHierarchy && button.interactable && button.isActiveAndEnabled;
    }

    private void PressVisual(int index)
    {
        if (!this._feedback[index])
        {
            return;
        }

        RectTransform rect = this._rects[index];
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.one * PressScale;
    }

    private void ReleaseVisual(int index)
    {
        RectTransform rect = this._rects[index];
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.one;
    }

    private void ReleaseAll()
    {
        for (int i = 0; i < this._rects.Count; i++)
        {
            this.ReleaseVisual(i);
        }
    }
}
