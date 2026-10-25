using TMPro.Examples;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 Move { get; private set; }
    public Vector2 Look { get; private set; }
    public Vector2 Zoom { get; set; }
    public bool LeftClick { get; private set; }

    public bool Jump { get; private set; }
    public bool Sprint { get; private set; }
    public bool AttackTap { get; private set; }
    public bool AttackHeld { get; private set; }
    public bool AttackHoldReleased { get; private set; }

    private float attackStartTime;

    public bool InteractTap { get; private set; }
    public bool InteractHold { get; private set; }

    // Aiming
    public bool AimHeld { get; set; }
    public bool AimTap { get; private set; }
    public bool AimReleased { get; private set; }

    // Ability 1
    public bool Ability1Tap { get; private set; }
    public bool Ability1Held { get; private set; }
    public bool Ability1HoldReleased { get; private set; }

    // Ability 2
    public bool Ability2Tap { get; private set; }
    public bool Ability2Held { get; private set; }
    public bool Ability2HoldReleased { get; private set; }

    // Extra Ability
    public bool ExtraAbility3Held { get; private set; }
    public bool ExtraAbilityHoldReleased { get; private set; }

    // Menu
    public bool MenuHeld { get; private set; }
    public bool MenuReleased { get; private set; }

    public bool PauseTap { get; set; }
    public bool EnterTap { get; set; }

    public bool MapTap { get; set; }

    public bool CodexTap { get; set; }
    public bool EscapeTap { get; set; }

    [SerializeField] private InputActionAsset inputAction;

    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction attackAction;

    private InputAction aimAction;
    private InputAction interactAction;

    private InputAction ability1Action;
    private InputAction ability2Action;
    private InputAction extraAbilityAction;
    private InputAction menuAction;
    private InputAction leftClickAction;
    private InputAction pauseAction;
    private InputAction enterAction;
    private InputAction nextAction;
    private InputAction prevAction;

    private InputAction codexAction;

    private InputAction mapAction;
    public InputAction escapeAction;

    private InputAction zoomAction;
    // timing
    private float ability1StartTime;
    private float ability2StartTime;
    private float extraAbilityStartTime;

    private float menuStartTime;

    private float aimStartTime;
    public bool blockGameplayUIInput;


    private const float tapThreshold = 0.2f;

    private void Awake()
    {
        var map = inputAction.FindActionMap("Player");
        var cam = inputAction.FindActionMap("Camera");

        moveAction = map.FindAction("Move");
        lookAction = map.FindAction("Look");
        jumpAction = map.FindAction("Jump");
        sprintAction = map.FindAction("Sprint");
        attackAction = map.FindAction("Attack");
        aimAction = map.FindAction("Aim");
        interactAction = map.FindAction("Interact");

        // Pause Menu
        pauseAction = map.FindAction("Pause");
        nextAction = map.FindAction("MenuNext");
        prevAction = map.FindAction("MenuPrev");

        // Map
        mapAction = map.FindAction("Map");

        // Codex
        codexAction = map.FindAction("Codex");

        enterAction = map.FindAction("Enter");

        // Escape
        escapeAction = map.FindAction("Escape");

        ability1Action = map.FindAction("Ability1");
        ability2Action = map.FindAction("Ability2");
        extraAbilityAction = map.FindAction("ExtraAbility");

        menuAction = map.FindAction("TabMenu");

        leftClickAction = map.FindAction("Mouse_Click");

        zoomAction = cam.FindAction("Zoom");

        // Movement
        moveAction.performed += ctx => Move = ctx.ReadValue<Vector2>();
        moveAction.canceled += ctx => Move = Vector2.zero;

        // Canera movement
        zoomAction.performed += ctx => Zoom = ctx.ReadValue<Vector2>();
        zoomAction.canceled += ctx => Zoom = Vector2.zero;

        lookAction.performed += ctx => Look = ctx.ReadValue<Vector2>();
        lookAction.canceled += ctx => Look = Vector2.zero;

        // Simple actions
        jumpAction.performed += _ => Jump = true;

        sprintAction.performed += _ => Sprint = true;
        sprintAction.canceled += _ => Sprint = false;

        escapeAction.performed += _ => EscapeTap = true;

        attackAction.started += _ =>
        {
            attackStartTime = Time.time;
            AttackHeld = true;
        };

        attackAction.canceled += _ =>
        {
            AttackHeld = false;

            float heldTime = Time.time - attackStartTime;

            if (heldTime < tapThreshold)
            {
                AttackTap = true;
            }
            else
            {
                AttackHoldReleased = true;
            }
        }; attackAction.started += _ =>
        {
            attackStartTime = Time.time;
            AttackHeld = true;
        };

        attackAction.canceled += _ =>
        {
            AttackHeld = false;

            float heldTime = Time.time - attackStartTime;

            if (heldTime < tapThreshold)
            {
                AttackTap = true;
            }
            else
            {
                AttackHoldReleased = true;
            }
        };

        // Interact
        interactAction.performed += ctx =>
        {
            InteractTap = true;
            InteractHold = true;
        };

        interactAction.canceled += ctx =>
        {
            InteractTap = false;
            InteractHold = false;
        };

        // ============================
        // LEFT MOUSE CLICK
        // ============================

        leftClickAction.performed += _ => LeftClick = true;

        // ============================
        // RIGHT MOUSE HOLD
        // ============================
        aimAction.started += _ =>
        {
            aimStartTime = Time.time;
            AimHeld = true;

            // Debug.Log("Aim STARTED");
        };

        aimAction.canceled += _ =>
        {
            AimHeld = false;

            float heldTime = Time.time - aimStartTime;

            if (heldTime < tapThreshold)
            {
                AimTap = true;
                // Debug.Log("Aim TAP");
            }
            else
            {
                AimReleased = true;
                // Debug.Log("Aim HOLD released");
            }
        };

        // =========================
        // ABILITY 1
        // =========================
        ability1Action.started += _ =>
        {
            ability1StartTime = Time.time;
            Ability1Held = true;

            // Debug.Log("Ability1 STARTED (hold began)");
        };

        ability1Action.canceled += _ =>
        {
            Ability1Held = false;

            float heldTime = Time.time - ability1StartTime;

            if (heldTime < tapThreshold)
            {
                Ability1Tap = true;
                // Debug.Log("Ability1 TAP triggered (" + heldTime + "s)");
            }
            else
            {
                Ability1HoldReleased = true;
                // Debug.Log("Ability1 HOLD released (" + heldTime + "s)");
            }
        };

        // =========================
        // ABILITY 2
        // =========================
        ability2Action.started += _ =>
        {
            ability2StartTime = Time.time;
            Ability2Held = true;

        };

        ability2Action.canceled += _ =>
        {
            Ability2Held = false;

            float heldTime = Time.time - ability2StartTime;

            if (heldTime < tapThreshold)
            {
                Ability2Tap = true;
                // Debug.Log("Ability2 TAP triggered (" + heldTime + "s)");
            }
            else
            {
                Ability2HoldReleased = true;
                // Debug.Log("Ability2 HOLD released (" + heldTime + "s)");
            }
        };

        // EXTRA ABILITY

        extraAbilityAction.started += _ =>
        {
            extraAbilityStartTime = Time.time;
            ExtraAbility3Held = true;
        };

        extraAbilityAction.canceled += _ =>
        {
            ExtraAbility3Held = false;

            float heldTime = Time.time - extraAbilityStartTime;

            ExtraAbilityHoldReleased = true;
        };

        //  MENU

        menuAction.started += _ =>
        {
            menuStartTime = Time.time;
            MenuHeld = true;
        };

        menuAction.canceled += _ =>
        {
            MenuHeld = false;

            float heldTime = Time.time - menuStartTime;

            MenuReleased = true;
        };

        // =========================
        // PAUSE MENU
        // =========================
        pauseAction.performed += ctx =>
        {
            if (ShouldBlockCommands()) return;
            PauseTap = true;
        };

        mapAction.performed += ctx =>
        {
            if (ShouldBlockCommands()) return;
            MapTap = true;
        };

        codexAction.performed += ctx =>
        {
            if (ShouldBlockCommands()) return;
            CodexTap = true;
        };

        enterAction.performed += ctx =>
        {
            if (ShouldBlockCommands()) return;
            EnterTap = true;
        };

        // interactAction.performed += ctx =>
        // {
        //     if (ShouldBlockCommands()) return;
        //     InteractTap = true;
        //     InteractHold = true;
        // };

    }

    private void OnEnable()
    {
        if (IsTypingInTextBox()) return;
        moveAction.Enable();
        lookAction.Enable();
        jumpAction.Enable();
        sprintAction.Enable();
        attackAction.Enable();
        leftClickAction.Enable();
        interactAction.Enable();
        aimAction.Enable();

        ability1Action.Enable();
        ability2Action.Enable();
        extraAbilityAction.Enable();

        menuAction.Enable();
        pauseAction.Enable();
        enterAction.Enable();
        mapAction.Enable();
        codexAction.Enable();
        escapeAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        lookAction.Disable();
        jumpAction.Disable();
        sprintAction.Disable();
        attackAction.Disable();
        interactAction.Disable();
        leftClickAction.Disable();
        aimAction.Disable();

        ability1Action.Disable();
        ability2Action.Disable();
        extraAbilityAction.Disable();

        menuAction.Disable();
        pauseAction.Disable();
        enterAction.Disable();
        mapAction.Disable();
        codexAction.Disable();
        escapeAction.Disable();
    }

    public void DisableGameplayInput()
    {
        moveAction.Disable();
        lookAction.Disable();
        jumpAction.Disable();
        sprintAction.Disable();
        attackAction.Disable();
        interactAction.Disable();
        leftClickAction.Disable();
        aimAction.Disable();

        ability1Action.Disable();
        ability2Action.Disable();
        extraAbilityAction.Disable();

        menuAction.Disable();
        pauseAction.Disable();
        enterAction.Disable();
        mapAction.Disable();
        codexAction.Disable();
        escapeAction.Disable();
    }

    public void EnableGameplayInput()
    {
        moveAction.Enable();
        lookAction.Enable();
        jumpAction.Enable();
        sprintAction.Enable();
        attackAction.Enable();
        interactAction.Enable();
        leftClickAction.Enable();
        aimAction.Enable();

        ability1Action.Enable();
        ability2Action.Enable();
        extraAbilityAction.Enable();

        menuAction.Enable();
        pauseAction.Enable();
        enterAction.Enable();
        mapAction.Enable();
        codexAction.Enable();
        escapeAction.Enable();
    }

    private bool ShouldBlockCommands()
    {
        return IsTypingInTextBox() || blockGameplayUIInput;
    }

    public void DisableMenu()
    {
        menuAction.Disable();
        pauseAction.Disable();
        enterAction.Disable();
        mapAction.Disable();
        codexAction.Disable();
    }

    public void EnableMenu()
    {
        menuAction.Enable();
        pauseAction.Enable();
        enterAction.Enable();
        mapAction.Enable();
        codexAction.Enable();
    }

    private void LateUpdate()
    {
        if (IsTypingInTextBox()) return;
        Jump = false;
        AttackTap = false;
        AttackHoldReleased = false;
        AimTap = false;
        AimReleased = false;

        InteractTap = false;

        Ability1Tap = false;
        Ability1HoldReleased = false;

        Ability2Tap = false;
        Ability2HoldReleased = false;

        ExtraAbilityHoldReleased = false;

        MenuReleased = false;

        EscapeTap = false;
    }

    private void ValidateActions()
    {
        if (moveAction == null) Debug.LogError("Move action missing");
        if (lookAction == null) Debug.LogError("Look action missing");
        if (jumpAction == null) Debug.LogError("Jump action missing");
        if (sprintAction == null) Debug.LogError("Sprint action missing");
        if (attackAction == null) Debug.LogError("Attack action missing");
        if (leftClickAction == null) Debug.LogError("Left Click Action action missing");
        if (interactAction == null) Debug.LogError("Interact action missing");
        if (escapeAction == null) Debug.LogError("Escape action missing");

        if (ability1Action == null) Debug.LogError("Ability1 missing");
        if (ability2Action == null) Debug.LogError("Ability2 missing");
        if (extraAbilityAction == null) Debug.LogError("ExtraAbility missing");
        if (menuAction == null) Debug.LogError("Menu missing");
    }

    public bool IsTypingInTextBox()
    {
        if (EventSystem.current == null)
            return false;

        GameObject selectedObject = EventSystem.current.currentSelectedGameObject;

        if (selectedObject == null)
            return false;

        TMP_InputField inputField = selectedObject.GetComponentInParent<TMP_InputField>();

        return inputField != null && inputField.isFocused;
    }

    public void ClearUITaps()
    {
        PauseTap = false;
        MapTap = false;
        CodexTap = false;
        EnterTap = false;
        InteractTap = false;
    }
}