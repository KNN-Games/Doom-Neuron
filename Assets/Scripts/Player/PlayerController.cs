using UnityEngine;

/// <summary>
/// The main player Script.
/// Handles player movement, looking around, and interaction with objects in the game world. Also handles the camera and some other generic player functions.
/// </summary>
/// <remarks>
/// Remember to not directly reference the player GameObject in scenes, but instead use PlayerController.Instance to access the singleton instance.
/// </remarks>
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Transform))]
public class PlayerController : Singleton<PlayerController>
{
    [HideInInspector] public Transform playerTransform;
    [Header("Base stats")]
    [field: SerializeField] public PlayerStat MoveSpeedStat { get; private set; } = new(8f);
    [field: SerializeField] public PlayerStat JumpHeightStat { get; private set; } = new(1.5f);
    private float MoveSpeed => MoveSpeedStat.Value;
    private float JumpHeight => JumpHeightStat.Value;
    public float gravity = -9.81f; // Earth gravity
    [Header("References")]
    public Camera camera; // As in: player camera
    [SerializeField] private GameObject interactionText;
    // Get these from InputManager.cs
    [HideInInspector] public Vector2 moveInput;
    [HideInInspector] public Vector2 lookInput;
    // Settings
    private float mouseSensitivity = 1f;
    private float gamepadSensitivity = 1f;
    private bool invertGamepadY = false;
    // other
    private CharacterController characterController;
    private Vector3 velocity;
    private float xRotation;
    private Interactable interactable;
    private float lookSensitivity = 1f;
    private int lookInvertY = 1; // works only on gamepad, 1f = normal, -1f = inverted

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        characterController = GetComponent<CharacterController>();
    }
    private void OnEnable()
    {
        SettingsService.Instance.Changed += ApplySettings;
        ApplySettings(SettingsService.Instance.Current, false);
    }
    private void Start()
    {
        playerTransform = GetComponent<Transform>();
        InputManager.Instance.UpdateCursorState();
        InputManager.Instance.DeviceChanged += UpdateSensitivity;
        UpdateSensitivity();
    }
    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        // WASD movement
        Vector3 movement = transform.right * moveInput.x + transform.forward * moveInput.y;
        movement.Normalize();
        characterController.Move(MoveSpeed * Time.deltaTime * movement);

        // Gravity
        if (characterController.isGrounded && velocity.y < 0) // Apparently this prevents problems with floor collision
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);

        // Looking around
        float mouseX = lookInput.x * lookSensitivity;
        float mouseY = lookInput.y * lookSensitivity * lookInvertY;

        transform.Rotate(Vector3.up * mouseX); // left-right
        xRotation -= mouseY; // up-down
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        camera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Handle interaction with objects in sight
        Ray interactRay = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); // Raycast in front of the player camera (center of the screen)
        Debug.DrawRay(interactRay.origin, interactRay.direction * 100f, Color.red); // Debug ray that points where player is looking
        if (Physics.Raycast(interactRay, out RaycastHit hit, 3f) && hit.collider.TryGetComponent(out interactable))
        {
            interactionText.SetActive(true);
        }
        else
        {
            interactionText.SetActive(false);
            interactable = null;
        }
    }
    private void OnDisable()
    {
        SettingsService.Instance.Changed -= ApplySettings;
    }
    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.DeviceChanged -= UpdateSensitivity;
        }
    }
    // Functions used by InputManager.cs
    public void Jump()
    {
        if (characterController.isGrounded)
        {
            velocity.y = Mathf.Sqrt(JumpHeight * -2f * gravity);
        }
    }
    public void Interact()
    {
        if (interactable == null) return;
        interactable.Interact();
    }
    // Used to get and set player location
    public void Teleport(Vector3 position, Vector3 rotation, bool resetVelocity = true)
    {
        // CharacterController overrides transform.position while enabled
        characterController.enabled = false;
        transform.position = position;
        SetRotation(rotation);
        characterController.enabled = true;
        if (resetVelocity) velocity = Vector3.zero;
    }
    public void SetRotation(Vector3 rotation)
    {
        transform.rotation = Quaternion.Euler(0f, rotation.y, 0f);
        xRotation = rotation.x;
        camera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
    public Vector3 GetRotation()
    {
        return new Vector3(xRotation, transform.eulerAngles.y, 0f);
    }
    #region APPLY SETTINGS
    private void ApplySettings(GameSettings s, bool isPreview)
    {
        camera.fieldOfView = s.fov;
        mouseSensitivity = s.mouseSensitivity;
        gamepadSensitivity = s.gamepadSensitivity;
        invertGamepadY = s.gamepadInvertY;
        if (InputManager.Instance != null) UpdateSensitivity(); // InputManager may not exist yet in OnEnable, Start() covers that case
    }
    private void UpdateSensitivity()
    {
        bool isGamepad = InputManager.Instance.IsGamepad;
        lookSensitivity = isGamepad ? gamepadSensitivity : mouseSensitivity;
        lookInvertY = (isGamepad && invertGamepadY) ? -1 : 1;
        //Debug.Log("Updated sensitivity");
    }
    #endregion
}
