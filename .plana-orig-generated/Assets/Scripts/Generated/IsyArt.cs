using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the app, held by serialized reference on the always-active app root.
/// Unity serializes an asset by GUID, so these bindings survive every renaming pass - which
/// is exactly why nothing in this project ever looks an image up by name or path.
///
/// The ONLY serialized references here are ASSETS (Sprite, TMP_FontAsset). A reference to
/// another MonoBehaviour would be stored as a scene fileID, and a pass that reshapes that
/// class can orphan the binding so the field silently resolves to null; every script that
/// needs another script therefore reaches it through its Instance instead.
///
/// The art budget is FIVE drawn sprites plus three backgrounds, a mark and two glyphs, and
/// that is the whole of it. The five go to the five species, where a picture is worth
/// having; every plate, chip, bar, ring, cross, tick and padlock in the app is cut from the
/// engine's own 9-slice, which can never dangle and takes this palette cleanly. The two
/// drawn button plates are PICTURES with painted bodies of their own rather than
/// transparent-centred frames, so they are laid INSIDE a control as a texture and never
/// stretched across one as its border.
/// </summary>
public sealed class IsyArt : MonoBehaviour
{
    [SerializeField] private Sprite _bgSplash;
    [SerializeField] private Sprite _bgMain;
    [SerializeField] private Sprite _bgGame;
    [SerializeField] private Sprite _logo;
    [SerializeField] private Sprite _iconHome;
    [SerializeField] private Sprite _iconPause;
    [SerializeField] private Sprite _species1;
    [SerializeField] private Sprite _species2;
    [SerializeField] private Sprite _species3;
    [SerializeField] private Sprite _species4;
    [SerializeField] private Sprite _species5;
    [SerializeField] private Sprite _buttonRect;
    [SerializeField] private Sprite _buttonRound;
    [SerializeField] private Sprite _plate;
    [SerializeField] private TMP_FontAsset _font;

    private Sprite[] _species;

    public static IsyArt Instance { get; private set; }

    /// <summary>The abstract mark: a drilled ring. It carries no letters, here or anywhere.</summary>
    public Sprite Logo { get { return this._logo; } }

    public Sprite IconHome { get { return this._iconHome; } }

    public Sprite IconPause { get { return this._iconPause; } }

    /// <summary>The engine 9-slice every plate, card, chip, bar and ring is cut from. A
    /// project where it failed to resolve still draws crisp rectangles, which a field
    /// notebook survives.</summary>
    public Sprite Plate { get { return this._plate; } }

    /// <summary>Held so the two drawn button plates stay referenced by the scene and cannot
    /// be pruned or left dangling. The rectangular one is laid inside the primary call to
    /// action at a low alpha as a frosted texture; the round one is the face of the dial
    /// knob, which is the one place a painted disc is exactly what the design wants.</summary>
    public Sprite ButtonRect { get { return this._buttonRect; } }

    public Sprite ButtonRound { get { return this._buttonRound; } }

    public TMP_FontAsset Font { get { return this._font; } }

    /// <summary>The ice field behind the expedition.</summary>
    public Sprite BgGame { get { return this.Backdrop(this._bgGame, this._bgMain); } }

    /// <summary>The frozen lake behind the hub and every secondary screen.</summary>
    public Sprite BgMain { get { return this.Backdrop(this._bgMain, this._bgGame); } }

    /// <summary>The under-ice twilight the brand card stands in.</summary>
    public Sprite BgSplash { get { return this.Backdrop(this._bgSplash, this._bgGame); } }

    /// <summary>One of the five species plates, by index, wrapped so a caller never has to
    /// range-check what it was handed.</summary>
    public Sprite Species(int index)
    {
        Sprite[] plates = this.Plates();
        if (plates.Length == 0)
        {
            return null;
        }

        int at = index % plates.Length;
        if (at < 0)
        {
            at = at + plates.Length;
        }

        return plates[at];
    }

    /// <summary>
    /// A backdrop is only worth stretching across a screen if it was really drawn as one.
    /// The art contract promises one background and clones it for the menu; a splash picture
    /// that came back small would be a blurry semi-transparent smear over 2400 units, and no
    /// gate catches that - so anything under the floor is refused here and the drawn field
    /// is used instead. The worst case is a reused picture rather than a ruined screen.
    /// </summary>
    private Sprite Backdrop(Sprite wanted, Sprite spare)
    {
        if (this.WideEnough(wanted))
        {
            return wanted;
        }

        if (this.WideEnough(spare))
        {
            return spare;
        }

        return null;
    }

    private bool WideEnough(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= IsyConfig.BackdropFloorPx;
    }

    private Sprite[] Plates()
    {
        if (this._species == null)
        {
            this._species = new Sprite[] { this._species1, this._species2, this._species3, this._species4, this._species5 };
        }

        return this._species;
    }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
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
}
