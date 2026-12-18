using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]

[RequireComponent(typeof(PlayerCarry))]
public class PlayerController : MonoBehaviour {
    [SerializeField] private float WalkSpeed = 5.5f;
    [SerializeField] private float RunSpeed = 9.0f;

    [SerializeField] private float JumpForce = 8.0f;
    [SerializeField] private float Gravity = 20.0f;

    [SerializeField] private float LookSensitivity = 0.2f;
    [SerializeField] private float LookAngleLimit = 90.0f;
    [SerializeField] private float ThrowForce = 6f;

    private Camera mainCamera;
    private CharacterController characterController;
    private PlayerCarry playerCarry;

    private InputAction moveInput;
    private InputAction runInput;
    private InputAction jumpInput;
    private InputAction throwInput;
    private bool jumped = false;

    private float currentMoveSpeed = 0.0f;
    private Vector3 moveDirection = Vector3.zero;
    private float lookAngle = 0.0f;

    void Awake()
    {
        mainCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();
        playerCarry = GetComponent<PlayerCarry>();

        moveInput = InputSystem.actions.FindAction("Move");
        runInput = InputSystem.actions.FindAction("Sprint");
        jumpInput = InputSystem.actions.FindAction("Jump");
        throwInput = InputSystem.actions.FindAction("Throw");

        currentMoveSpeed = WalkSpeed;
    }

    void OnEnable()
    {
        if(jumpInput != null)
            jumpInput.started += Jumped;
        if(throwInput != null)
            throwInput.performed += OnThrow;
    }

    void OnDisable()
    {
        if(jumpInput!=null)
            jumpInput.started -= Jumped;
        jumped = false;
        if(throwInput!=null)
            throwInput.performed -= OnThrow;
    }

    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue());


        if(!characterController.isGrounded)
            jumped = false;

        currentMoveSpeed = runInput.IsPressed() ? RunSpeed : WalkSpeed;

        HandleMovement(moveVector);
        HandleLooking(mouseDelta);
    }

    private void HandleMovement(Vector2 moveVector)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;            

        Vector2 newSpeed = new Vector2(moveVector.y *currentMoveSpeed, moveVector.x * currentMoveSpeed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        if(jumped && characterController.isGrounded)
            moveDirection.y = JumpForce;
        else
            moveDirection.y = oldY;

        if (!characterController.isGrounded)
            moveDirection.y -= Gravity * Time.deltaTime;

        characterController.Move(moveDirection * Time.deltaTime);
    }

    private void Jumped(InputAction.CallbackContext _)
    {
        jumped = true;
    }

    private void HandleLooking(Vector2 mouseDelta)
    {
        lookAngle += -mouseDelta.y * LookSensitivity;
        lookAngle = Mathf.Clamp(lookAngle, -LookAngleLimit, LookAngleLimit);

        mainCamera.transform.localRotation = Quaternion.Euler(lookAngle, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseDelta.x * LookSensitivity, 0);
    }

    private void OnThrow(InputAction.CallbackContext _)
    {
        if(playerCarry.CurrentItem is not GrapeBunch) return;
        GrapeBunch grape = (GrapeBunch) playerCarry.CurrentItem; 
        playerCarry.ReleaseItem();
        grape.Throw(mainCamera.transform.forward + Vector3.up * 0.25f, ThrowForce);
    }
}