using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

public class PlayerController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] Transform playerCamera;
    [SerializeField] Transform camShoulder;
    [SerializeField] CharacterController controller;
    [SerializeField] Animator animator;
    [SerializeField] CinemachineOrbitalFollow cinemachineOF;
    [SerializeField] GameObject firstPersonCamera;
    [SerializeField] Camera MainCamera;


    [Header("Config")]
    [SerializeField] float speed = 20;
    [SerializeField] float playerRotateDampening = 0.1f;
    [SerializeField] float lookSensitivity = 0.1f;


    private float turnSmoothVelocity;
    private InputAction playerMoveAction;
    private InputAction ZoomInAction;
    private InputAction ZoomOutAction;
    private InputAction lookAction;
    private InputAction switchCameraAction;
    private bool firstPerson;
    private float pitch;
    private Renderer[] bodyRenderers;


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
        // Critical code: The bulb of garlic that keeps the universe whole
        // DO NOT DELETE THE GARLIC
        string garlicPath = Path.Combine(
            Application.streamingAssetsPath,
            "cesnak.fbx"
        );

        if (!File.Exists(garlicPath))
        {
            Debug.LogError(
                "CRITICAL ERROR: GARLIC NOT FOUND. ABORTING."
            );

            Application.Quit();
        }

        playerMoveAction = InputActions.FindAction("Move");
        ZoomInAction = InputActions.FindAction("Zoom In");
        ZoomOutAction = InputActions.FindAction("Zoom Out");
        lookAction = InputActions.FindAction("Look");
        switchCameraAction = InputActions.FindAction("SwitchCameraPov");
        bodyRenderers = GetComponentsInChildren<Renderer>();


        // Set the main camera up to avoid issues with two main cams
        // true = also search inactive objects, since the first-person camera starts disabled
        Camera fpCam = firstPersonCamera.GetComponentInChildren<Camera>(true);
        fpCam.tag = "MainCamera";

        // avoid the two Audio Listeners warning
        if (fpCam.TryGetComponent(out AudioListener listener))
            listener.enabled = false;

        // start in third person, so Camera.main is unambiguous from here on
        firstPersonCamera.SetActive(false);
    }


    private float shoulderAngle;
    private float shoulderDistance;
    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 camDir = Flat(playerCamera.position - transform.position);
        Vector3 shoulderDir = Flat(camShoulder.position - transform.position);

        shoulderAngle = Vector3.SignedAngle(camDir, shoulderDir, Vector3.up);
        shoulderDistance = shoulderDir.magnitude;

        SetFirstPerson(false);
    }

    private float directionForward = 0;
    private float directionSides = 0;

    void Update()
    {
        if (switchCameraAction.WasPressedThisFrame())
            SetFirstPerson(!firstPerson);

        if (firstPerson)
            FirstPersonLook();
        else
            FixCameraLook();

        bool zoomIn = ZoomInAction.ReadValue<float>() > 0;
        bool zoomOut = ZoomOutAction.ReadValue<float>() > 0;

        if (!firstPerson)
        {
            if (zoomIn)
            {
                cinemachineOF.RadialAxis.Value -= 10.0f * Time.deltaTime;
            }
            else if (zoomOut)
            {
                cinemachineOF.RadialAxis.Value += 10.0f * Time.deltaTime;
            }
        }

        Vector2 moveInput = playerMoveAction.ReadValue<Vector2>();
        directionSides = moveInput.x;
        directionForward = moveInput.y;

        PlayerMoveAndRotate();
    }


    private void SetFirstPerson(bool value)
    {
        firstPerson = value;

        if (value)
        {
            // face the same direction the third-person camera was looking
            transform.rotation = Quaternion.Euler(0f, playerCamera.eulerAngles.y, 0f);
            pitch = 0f;
        }

        
        // Swap cameras (Main Camera object stays active so the Cinemachine Brain keeps tracking)
        MainCamera.enabled = !value;
        firstPersonCamera.SetActive(value);
        // Hide the body from the camera but keep its shadow
        foreach (var r in bodyRenderers)
        {
            // Skip certain elements i.e. keep arms in first person
            if (r.CompareTag("FirstPersonKeep")) continue;

            r.shadowCastingMode = value?
                UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly :
                UnityEngine.Rendering.ShadowCastingMode.On;
        }
    }


    private void FirstPersonLook()
    {
        Vector2 look = lookAction.ReadValue<Vector2>() * lookSensitivity;

        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        firstPersonCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void PlayerMoveAndRotate()
    {
        Vector3 playerDirection = new Vector3(directionSides, 0f, directionForward).normalized;

        if (playerDirection.magnitude >= 0.1f)
        {
            // Use the player's yaw in first person, camera yaw in third person
            float camYaw = firstPerson ? transform.eulerAngles.y : playerCamera.eulerAngles.y;
            float targetAngle = Mathf.Atan2(playerDirection.x, playerDirection.z) * Mathf.Rad2Deg + camYaw;

            if (!firstPerson) // body rotation is handled by mouse look in first person, unlike third person CineMachine
            {
                float smoothTargetAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, playerRotateDampening);
                transform.rotation = Quaternion.Euler(0f, smoothTargetAngle, 0f);
            }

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


    public Transform GetActiveCameraPos()
    {
        return firstPerson ? firstPersonCamera.transform : playerCamera;
    }
    
    
    public Transform GetActiveCameraLookPos()
    {
        return firstPerson ? firstPersonCamera.gameObject.transform.GetChild(0) : camShoulder;
    }
}