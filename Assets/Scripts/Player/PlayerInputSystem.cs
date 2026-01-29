using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputSystem : MonoBehaviour
{
    [SerializeField] private CharacterController cc;
    [SerializeField] private Camera cam;
    [SerializeField] private BaseUIManager UIManager;

    // Input Actions
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction openUIAction;
    private InputAction lockToggleAction;

    private MouseInputMode mouseInputMode;

    // Camera
    [SerializeField] private float mouseSensitivity = .3f;
    [SerializeField] private float controllerSensitivity = 100f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private float pitch = 0f;
    private float yaw = 0f;

    [SerializeField] private GameObject target;

    [SerializeField] private float moveSpeed;

    private void Awake()
    {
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

        openUIAction = InputSystem.actions.FindAction("OpenUI");
        openUIAction.Enable();

        lockToggleAction = InputSystem.actions.FindAction("LockToggle");
        lockToggleAction.Enable();

        UIManager = Instantiate(UIManager.gameObject, transform).GetComponent<BaseUIManager>();
        UIManager.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HandleInput()
    {
        if (openUIAction.WasPressedThisFrame()) SwitchInputMode(MouseInputMode.UI);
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

    private void SwitchInputMode(MouseInputMode mode)
    {
        switch (mode)
        {
            case MouseInputMode.UI:
                lockToggleAction.Disable();

                mouseInputMode = MouseInputMode.UI;

                Cursor.lockState = CursorLockMode.Confined;
                Cursor.visible = true;
                UIManager.OpenUI();
                break;
            case MouseInputMode.Lock:
                mouseInputMode = MouseInputMode.Lock;

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                UIManager.CloseUI();
                break;
            default:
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
        else MoveCamera();
    }

    private void LockCamera()
    {
        cam.transform.LookAt(target.transform.position);
    }

    private void MoveCamera()
    {
        Vector2 lookValue = lookAction.ReadValue<Vector2>();

        bool isMouse = lookAction.activeControl?.device is Mouse;
        float sensitivity = isMouse ? mouseSensitivity : controllerSensitivity * Time.deltaTime;

        // Apply yaw to the player body (horizontal look)
        yaw += lookValue.x * sensitivity;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // Apply pitch to the camera (vertical look)
        pitch -= lookValue.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
