using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] Transform playerCamera;
    [SerializeField] Transform camShoulder;
    [SerializeField] CharacterController controller;
    [SerializeField] Animator animator;
    
    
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


    private float shoulderAngle;
    private float shoulderDistance;
    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    private void Start()
    {
        Vector3 camDir = Flat(playerCamera.position - transform.position);
        Vector3 shoulderDir = Flat(camShoulder.position - transform.position);

        shoulderAngle = Vector3.SignedAngle(camDir, shoulderDir, Vector3.up);
        shoulderDistance = shoulderDir.magnitude;
    }

    private float directionForward = 0;
    private float directionSides = 0;

    void Update()
    {
        FixCameraLook();
        
        Vector2 moveInput = playerMoveAction.ReadValue<Vector2>();
        directionSides = moveInput.x;
        directionForward = moveInput.y;

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (Cursor.lockState == CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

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
            animator.SetBool("isWalking", true);
        } else
        {
            
            animator.SetBool("isWalking", false);
        }
    }


    private void FixCameraLook()
    {
        Vector3 camDir = Flat(playerCamera.position - transform.position);
        if (camDir.sqrMagnitude < 0.0001f) return;

        Vector3 dir = Quaternion.AngleAxis(shoulderAngle, Vector3.up) * camDir.normalized;

        Vector3 pos = transform.position + dir * shoulderDistance;
        pos.y = camShoulder.position.y;
        camShoulder.position = pos;
    }
}