using UnityEngine;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based screen
/// switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the splash ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive a single panel - which pin the next
/// expedition opens, how the last one ended, and what the hub should say when it is next
/// shown - because a card has to be correct on the very first frame anyone sees of it,
/// which means it must be filled before it is shown.
/// </summary>
public sealed class IsyApp : MonoBehaviour
{
    [SerializeField] private GameObject _splashPanel;
    [SerializeField] private GameObject _menuPanel;
    [SerializeField] private GameObject _gamePanel;
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private GameObject _ledgerPanel;
    [SerializeField] private GameObject _progressPanel;
    [SerializeField] private GameObject _collectionPanel;
    [SerializeField] private GameObject _dailyPanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _howToPanel;

    public static IsyApp Instance { get; private set; }

    /// <summary>The pin the expedition panel opens on when it is next shown.</summary>
    public int PendingPin { get; private set; }

    /// <summary>Raised every time a pin is entered again, so two attempts at one pin are
    /// two different fields rather than the same picture twice.</summary>
    public int Attempt { get; private set; }

    /// <summary>A screen with a card open answers the device Back key itself. It is set
    /// while that screen is live and cleared when it leaves, so a stale handler cannot
    /// survive it.</summary>
    public System.Action BackHook { get; private set; }

    /// <summary>A one-shot line the hub shows as a banner the next time it opens - how an
    /// entry filed on the ledger confirms itself on the screen that shows its result.</summary>
    public string PendingBanner { get; private set; }

    public bool LastSigned { get; private set; }

    public int LastEnding { get; private set; }

    public int LastPin { get; private set; }

    public int LastSteps { get; private set; }

    public int LastProbes { get; private set; }

    public int LastMarkers { get; private set; }

    public int LastDrills { get; private set; }

    public int LastRidges { get; private set; }

    public int LastBestReading { get; private set; }

    public int LastPayout { get; private set; }

    public float LastDaylight { get; private set; }

    /// <summary>The six checklist lines of the attempt just played, and which of them were
    /// signed off. They are captured HERE rather than regenerated on the result card: the
    /// attempt counter has already moved on by then, so a second generation would describe a
    /// different field and the card would list a job nobody did.</summary>
    public string[] LastStepLines { get; private set; }

    public bool[] LastStepDone { get; private set; }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.PrepareProfile();
        this.OpenSplash();
    }

    private void Update()
    {
        this.TickBackKey();
    }

    private void BindInstance()
    {
        Instance = this;
        this.PendingPin = IsyPin.NextPin(IsyStore.PinsOpen - 1);
        this.PendingBanner = "";
        this.LastStepLines = new string[0];
        this.LastStepDone = new bool[0];
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    /// <summary>Settle the profile ONCE, at start-up, rather than wherever a value is read:
    /// two copies of that rule is how two screens come to disagree.</summary>
    private void PrepareProfile()
    {
        this.PendingPin = IsyPin.NextPin(IsyStore.PinsOpen - 1);
    }

    public void SetBackHook(System.Action hook)
    {
        this.BackHook = hook;
    }

    /// <summary>Drop a Back handler only when it is still the one that screen installed.
    /// Panels are toggled in a fixed order, so a screen can be switched OFF after its
    /// replacement was switched ON; an unconditional clear there would wipe the incoming
    /// screen's handler and leave the device Back key dead on it.</summary>
    public void ClearBackHook(System.Action hook)
    {
        if (!ReferenceEquals(this.BackHook, hook))
        {
            return;
        }

        this.BackHook = null;
    }

    public void SetBanner(string line)
    {
        this.PendingBanner = line;
    }

    /// <summary>Take the pending banner and clear it, so a confirmation is shown once.</summary>
    public string TakeBanner()
    {
        string line = this.PendingBanner;
        this.PendingBanner = "";
        return line;
    }

    public void OpenSplash()
    {
        this.SetPanel(this._splashPanel);
    }

    public void OpenMenu()
    {
        this.SetPanel(this._menuPanel);
    }

    public void OpenLedger()
    {
        this.SetPanel(this._ledgerPanel);
    }

    public void OpenProgress()
    {
        this.SetPanel(this._progressPanel);
    }

    public void OpenCollection()
    {
        this.SetPanel(this._collectionPanel);
    }

    public void OpenDaily()
    {
        this.SetPanel(this._dailyPanel);
    }

    public void OpenSettings()
    {
        this.SetPanel(this._settingsPanel);
    }

    public void OpenHowTo()
    {
        this.SetPanel(this._howToPanel);
    }

    public void OpenResult()
    {
        this.SetPanel(this._resultPanel);
    }

    /// <summary>
    /// Enter an expedition. The panel is switched OFF first even when it is already the open
    /// one, because SetActive(true) on an active object raises no OnEnable - and without
    /// that the one key every finishing player reaches, LOG AGAIN, would be dead.
    /// </summary>
    public void OpenExpedition(int pin)
    {
        this.PendingPin = IsyConfig.ClampInt(pin, 0, IsyConfig.PinCount - 1);
        this.Attempt = this.Attempt + 1;
        this.HideAll();
        this.SetPanel(this._gamePanel);
    }

    /// <summary>The pin the hub's primary key opens: the first one not yet signed off.</summary>
    public int NextPin()
    {
        return IsyPin.NextPin(IsyStore.PinsOpen - 1);
    }

    /// <summary>
    /// Bank a finished expedition and remember it for the result card. The writing happens
    /// HERE, once, rather than on the card: a card can be rebuilt, and an attempt banked
    /// twice would pay its credits and open its pin twice over.
    /// </summary>
    public void RecordRun(IsyRun run)
    {
        if (run == null)
        {
            return;
        }

        bool signed = run.State == IsyRun.StateWon;
        this.LastSigned = signed;
        this.LastEnding = run.Ending;
        this.LastPin = run.Layout.Pin;
        this.LastSteps = run.StepsDone;
        this.LastProbes = run.Probes;
        this.LastMarkers = run.Markers;
        this.LastDrills = run.Drills;
        this.LastRidges = run.RidgeHits;
        this.LastBestReading = run.BestReading;
        this.LastPayout = run.Payout;
        this.LastDaylight = run.Daylight;
        this.CaptureSteps(run);

        IsyStore.AddCredits(run.Payout);
        if (signed)
        {
            IsyStore.OpenPin(run.Layout.Pin);
        }

        this.PendingPin = this.NextPin();
        this.LogRun(run);
    }

    private void CaptureSteps(IsyRun run)
    {
        int count = run.Layout.Steps.Length;
        this.LastStepLines = new string[count];
        this.LastStepDone = new bool[count];
        for (int i = 0; i < count; i++)
        {
            this.LastStepLines[i] = run.Layout.Steps[i].Sentence();
            this.LastStepDone[i] = run.Layout.Steps[i].Complete;
        }
    }

    private void LogRun(IsyRun run)
    {
        {
#if B_LOGS
            {
                Debug.Log("[run] pin=" + run.Layout.Pin + " seed=" + run.Layout.Seed +
                          " steps=" + run.StepsDone + " ending=" + run.Ending +
                          " daylight=" + run.Daylight.ToString("0.0"));
            }
#endif
        }
    }

    /// <summary>The header of the result card, in this game's words rather than a generic
    /// win or lose.</summary>
    public string ResultHeader()
    {
        if (this.LastSigned)
        {
            return "CHECKLIST SIGNED OFF";
        }

        if (this.LastEnding == IsyRun.EndWalkedOut)
        {
            return "WALKED OFF THE ICE";
        }

        return "WINDOW CLOSED";
    }

    public string ResultBody()
    {
        if (this.LastSigned)
        {
            return IsyConfig.Pin(this.LastPin) + " IS OPEN";
        }

        if (this.LastEnding == IsyRun.EndWalkedOut)
        {
            return "THE PIN STAYS LOCKED";
        }

        return "DAYLIGHT RAN OUT AT " + this.LastSteps.ToString() + " OF " + IsyConfig.StepCount.ToString() + " STEPS";
    }

    private void HideAll()
    {
        this.SetPanel(null);
    }

    private void SetPanel(GameObject target)
    {
        this.Toggle(this._splashPanel, target);
        this.Toggle(this._menuPanel, target);
        this.Toggle(this._gamePanel, target);
        this.Toggle(this._resultPanel, target);
        this.Toggle(this._ledgerPanel, target);
        this.Toggle(this._progressPanel, target);
        this.Toggle(this._collectionPanel, target);
        this.Toggle(this._dailyPanel, target);
        this.Toggle(this._settingsPanel, target);
        this.Toggle(this._howToPanel, target);
    }

    private void Toggle(GameObject panel, GameObject target)
    {
        if (panel == null)
        {
            return;
        }

        bool wanted = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != wanted)
        {
            panel.SetActive(wanted);
        }
    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key. A
    /// screen with a card open answers it first; otherwise forward navigation returns to the
    /// hub, Back on the hub is left to the system, and the splash never answers at all -
    /// start-up belongs to the template.</summary>
    private void TickBackKey()
    {
        if (!this.BackPressed())
        {
            return;
        }

        this.HandleBack();
    }

    private bool BackPressed()
    {
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return keyboard.escapeKey.wasPressedThisFrame;
    }

    private void HandleBack()
    {
        if (this._splashPanel != null && this._splashPanel.activeSelf)
        {
            return;
        }

        if (this.BackHook != null)
        {
            this.BackHook();
            return;
        }

        if (this._menuPanel != null && this._menuPanel.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }
}
