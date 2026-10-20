using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] Transform playerCamera;
    [SerializeField] CharacterController controller;
    
    
    [Header("Config")]
    [SerializeField] float speed = 20;
    [SerializeField] float playerRotateDampening = 0.1f;
    private float turnSmoothVelocity;

    private InputAction playerMoveAction;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        playerMoveAction = InputActions.FindAction("Move");
    }

    private float directionForward = 0;
    private float directionSides = 0;

    void Update()
    {
        Vector2 moveInput = playerMoveAction.ReadValue<Vector2>();
        directionSides = moveInput.x;
        directionForward = moveInput.y;

        PlayerMoveAndRotate();
    }

    private void PlayerMoveAndRotate()
    {
        Vector3 playerDirection = new Vector3(directionSides, 0f, directionForward).normalized;

        if (playerDirection.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(playerDirection.x, playerDirection.z) * Mathf.Rad2Deg + playerCamera.eulerAngles.y;
            float smoothTargetAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, playerRotateDampening);
            transform.rotation = Quaternion.Euler(0f, smoothTargetAngle, 0f);

            Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDirection.normalized * speed * Time.deltaTime);
        }
    }
}