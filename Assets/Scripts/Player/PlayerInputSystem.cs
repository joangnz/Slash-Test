using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputSystem : MonoBehaviour
{
    [SerializeField] private CharacterController cc;
    [SerializeField] private Camera cam;

    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction interactAction;

    private InputMode inputMode;

    // Camera
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float mouseSensitivity = .3f;
    [SerializeField] private float controllerSensitivity = 100f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;
    [SerializeField] private float rotationSmoothTime = 0.1f;

    private float pitch;
    private float currentYaw;

    [SerializeField] private float moveSpeed;

    private void Awake()
    {
        inputMode = InputMode.Movement;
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

        interactAction = InputSystem.actions.FindAction("Interact");
        interactAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (interactAction.WasPressedThisFrame()) SwitchInputMode();

        if (inputMode == InputMode.Movement)
        {
            MovePlayer();
            MoveCamera();
        }
        else
        {

        }
    }

    private void SwitchInputMode()
    {
        if (inputMode == InputMode.Movement)
        {
            inputMode = InputMode.Attack;

            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }
        else
        {
            inputMode = InputMode.Movement;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Debug.Log("Switched to " + inputMode.ToString());
    }

    private void MovePlayer()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        if (moveValue.sqrMagnitude < 0.01f) return;

        Vector3 camForward = cameraPivot.forward;
        Vector3 camRight = cameraPivot.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * moveValue.y + camRight * moveValue.x;

        cc.Move(moveSpeed * Time.deltaTime * moveDir);

        // Rotate player toward movement
        Quaternion targetRot = Quaternion.LookRotation(moveDir);
        float lerpSpeed = 5f; // higher = snappier

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            lerpSpeed * Time.deltaTime
        );
    }

    private void MoveCamera()
    {
        Vector2 lookValue = lookAction.ReadValue<Vector2>();

        // Mouse Sensivity is not deltaTime based
        bool isMouse = lookAction.activeControl?.device is Mouse;
        float sensitivity = isMouse ? mouseSensitivity : controllerSensitivity * Time.deltaTime;

        currentYaw += lookValue.x * sensitivity;
        pitch -= lookValue.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        cameraPivot.rotation = Quaternion.Euler(pitch, currentYaw, 0f);
    }
}
