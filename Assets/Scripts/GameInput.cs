using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    [Header("Input Actions Asset")]
    [SerializeField] private InputActionAsset inputActions;

    private InputActionMap player1Map;
    private InputActionMap player2Map;
    private InputActionMap uiMap;
    private InputAction cancelAction;

    private readonly PlayerInputState player1 = new PlayerInputState();
    private readonly PlayerInputState player2 = new PlayerInputState();

    private Gamepad lastPlayer1Gamepad;
    private Gamepad lastPlayer2Gamepad;

    // Player 1
    public float Move1 => player1.Move;
    public bool Jump1Pressed => player1.JumpPressed;
    public bool Fire1Pressed => player1.FirePressed;
    public bool Fire1Held => player1.FireHeld;

    // Player 2
    public float Move2 => player2.Move;
    public bool Jump2Pressed => player2.JumpPressed;
    public bool Fire2Pressed => player2.FirePressed;
    public bool Fire2Held => player2.FireHeld;

    // UI
    public bool CancelPressed { get; private set; }
    public bool BothFireHeld => player1.FireHeld && player2.FireHeld;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        player1Map = inputActions.FindActionMap("Player1", throwIfNotFound: true);
        player2Map = inputActions.FindActionMap("Player2", throwIfNotFound: true);
        uiMap      = inputActions.FindActionMap("UI",      throwIfNotFound: true);

        player1.Bind(player1Map);
        player2.Bind(player2Map);

        cancelAction = uiMap.FindAction("Cancel", throwIfNotFound: true);
        cancelAction.performed += OnCancelPerformed;
    }

    private void OnEnable()
    {
        player1Map?.Enable();
        player2Map?.Enable();
        uiMap?.Enable();
    }

    private void OnDisable()
    {
        player1Map?.Disable();
        player2Map?.Disable();
        uiMap?.Disable();
    }

    private void Update()
    {
        var gamepads = Gamepad.all;
        Gamepad player1Gamepad = gamepads.Count > 0 ? gamepads[0] : null;
        Gamepad player2Gamepad = gamepads.Count > 1 ? gamepads[1] : null;

        if (player1Gamepad != null)
            player1.ApplyGamepad(player1Gamepad);
        else if (lastPlayer1Gamepad != null)
            player1.ClearGamepadInput();

        if (player2Gamepad != null)
            player2.ApplyGamepad(player2Gamepad);
        else if (lastPlayer2Gamepad != null)
            player2.ClearGamepadInput();

        lastPlayer1Gamepad = player1Gamepad;
        lastPlayer2Gamepad = player2Gamepad;
    }

    private void LateUpdate()
    {
        player1.ClearFrameFlags();
        player2.ClearFrameFlags();
        CancelPressed = false;
    }

    private void OnDestroy()
    {
        if (cancelAction != null)
            cancelAction.performed -= OnCancelPerformed;

        player1.Unbind();
        player2.Unbind();

        if (Instance == this)
            Instance = null;
    }

    private void OnCancelPerformed(InputAction.CallbackContext context) => CancelPressed = true;
}
