using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputSystem : MonoBehaviour
{
    [SerializeField] private CharacterController cc;
    [SerializeField] private Camera cam;
    [SerializeField] private AttackCreationCanvasManager UIManager;

    // Input Actions
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction toggleUIAction;
    private InputAction lockToggleAction;

    private MouseInputMode mouseInputMode;

    private LayerMask characterLayer;

    // Camera
    [SerializeField] private float mouseSensitivity = .3f;
    [SerializeField] private float controllerSensitivity = 100f;
    [SerializeField] private float detect = 35f;
    [SerializeField] private float smoothSpeed = 10f;
    private readonly float minPitch = -80f;
    private readonly float maxPitch = 80f;
    private float yaw = 0f;
    private float pitch = 0f;

    [SerializeField] private GameObject target;

    [SerializeField] private float moveSpeed;

    private void Awake()
    {
        characterLayer = LayerMask.GetMask("Character");

        mouseInputMode = MouseInputMode.Free;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();

        lookAction = InputSystem.actions.FindAction("Look");
        lookAction.Enable();

        toggleUIAction = InputSystem.actions.FindAction("ToggleUI");
        toggleUIAction.Enable();

        lockToggleAction = InputSystem.actions.FindAction("LockToggle");
        lockToggleAction.Enable();

        UIManager = Instantiate(UIManager.gameObject, transform).GetComponent<AttackCreationCanvasManager>();
        UIManager.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void HandleInput()
    {
        if (toggleUIAction.WasPressedThisFrame()) ToggleUI();
        if (lockToggleAction.WasPressedThisFrame())
        {
            if (mouseInputMode == MouseInputMode.Lock) SwitchInputMode(MouseInputMode.Free);
            else SwitchInputMode(MouseInputMode.Lock);
        }

        HandleMovement();

        if (mouseInputMode != MouseInputMode.UI)
        {
            HandleCamera();
        }
    }

    private void ToggleUI()
    {
        if (mouseInputMode != MouseInputMode.UI) SwitchInputMode(MouseInputMode.UI);
        else SwitchInputMode(MouseInputMode.Free);
    }

    private void SwitchInputMode(MouseInputMode mode)
    {
        switch (mode)
        {
            case MouseInputMode.UI:
                lockToggleAction.Disable();
                moveAction.Disable();

                mouseInputMode = MouseInputMode.UI;

                Cursor.lockState = CursorLockMode.Confined;
                Cursor.visible = true;
                UIManager.OpenUI();
                break;
            case MouseInputMode.Lock:
                if (!GetTargetOnScreen()) break;
                mouseInputMode = MouseInputMode.Lock;

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                UIManager.CloseUI();
                break;
            default:
                lockToggleAction.Enable();
                moveAction.Enable();

                mouseInputMode = MouseInputMode.Free;

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                UIManager.CloseUI();
                break;
        }

        Debug.Log("Switched to " + mouseInputMode.ToString());
    }

    private void HandleMovement()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        // Read movement input (Vector2)
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        if (moveValue.sqrMagnitude < 0.01f) return;

        // Get forward/right from the first person camera
        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;

        // Keep movement on the horizontal plane
        forward.y = 0f;
        right.y   = 0f;
        forward.Normalize();
        right.Normalize();

        // Build movement direction
        Vector3 moveDir = forward * moveValue.y + right * moveValue.x;

        // Move with CharacterController
        cc.Move(moveSpeed*Time.deltaTime*moveDir);
    }

    private void HandleCamera()
    {
        if (mouseInputMode == MouseInputMode.Lock) LockCamera();
        else if (mouseInputMode == MouseInputMode.Free) MoveCamera();
    }

    private bool GetTargetOnScreen()
    {
        for (float y = -detect; y <= detect; y += detect/10)
        {
            for (float p = -detect; p <= detect; p += detect/10)
            {
                Vector3 dir = Quaternion.Euler(p, y, 0)*cam.transform.forward;
                Debug.DrawRay(cam.transform.position, dir, Color.green);
                if (Physics.Raycast(cam.transform.position, dir, out RaycastHit hit, 50, characterLayer))
                {
                    if (hit.collider == null) continue;

                    target = hit.collider.gameObject;
                    return true;
                }
            }
        }

        target = null;
        return false;
    }

    private void LockCamera()
    {
        // To get the direction, substract player pos from target pos
        Vector3 direction = target.transform.position - cam.transform.position;

        // Convert the direction to a Quaternion
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Use Slerp to rotate the player and camera from its current rotation to the target rotation with a speed
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.Euler(0f, targetRotation.eulerAngles.y, 0f),
            Time.deltaTime * smoothSpeed
        );

        cam.transform.localRotation = Quaternion.Slerp(
            cam.transform.localRotation,
            Quaternion.Euler(targetRotation.eulerAngles.x, 0f, 0f),
            Time.deltaTime * smoothSpeed
        );

        // Update yaw and pitch in Free mode
        yaw = transform.rotation.eulerAngles.y;
        pitch = cam.transform.rotation.eulerAngles.x;
    }

    private void MoveCamera()
    {
        Vector2 lookValue = lookAction.ReadValue<Vector2>();

        // Mouse sensivity doesn't need deltaTime
        bool isMouse = lookAction.activeControl?.device is Mouse;
        float sensitivity = isMouse ? mouseSensitivity : controllerSensitivity * Time.deltaTime;

        // The yaw (x) = horizontal input * input sensitivity
        yaw += lookValue.x * sensitivity;

        // Apply yaw in the Player's rotation
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // The pitch (y) = vertical input * input sensitivity
        pitch -= lookValue.y * sensitivity;

        // Mathf.Clamp sets the pitch between a min and a max
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Apply pitch to the camera
        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
