using UnityEngine;

public class InputManager : MonoBehaviour
{
    private static InputManager _instance = null;

    public static InputManager Instance
    {
        get => _instance;
        private set => _instance = value;
    }

    private PlayerControls playerControls;

    private bool shootQueued;
    private bool reloadQueued;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(gameObject);
            return;
        }

        _instance = this;

        DontDestroyOnLoad(gameObject);

        Debug.Log("Instance created");

        playerControls = new PlayerControls();
    }

    private void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls();
        }

        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls?.Disable();
    }

    private void Update()
    {
        // Disparo
        if (Input.GetMouseButtonDown(0))
        {
            shootQueued = true;
        }

        // Recarga
        if (Input.GetKeyDown(KeyCode.R))
        {
            reloadQueued = true;
        }
    }

    public bool ConsumeShootRequest()
    {
        bool value = shootQueued;

        shootQueued = false;

        return value;
    }

    public bool ConsumeReloadRequest()
    {
        bool value = reloadQueued;

        reloadQueued = false;

        return value;
    }

    public Vector2 GetMoveInput()
    {
        return playerControls.Player.Move.ReadValue<Vector2>();
    }

    public bool IsMoveInputPressed()
    {
        return playerControls.Player.Move.IsPressed();
    }

    public bool WasRunInputPressed()
    {
        return playerControls.Player.Run.IsPressed();
    }

    public bool IsMovingBackwards()
    {
        return playerControls.Player.Move.ReadValue<Vector2>().y < 0;
    }

    public bool IsMovingOnXAxis()
    {
        return playerControls.Player.Move.ReadValue<Vector2>().x != 0;
    }

    public Vector2 GetMouseDelta()
    {
        return playerControls.Player.Look.ReadValue<Vector2>();
    }
}