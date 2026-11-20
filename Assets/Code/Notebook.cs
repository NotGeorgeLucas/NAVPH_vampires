using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using Cursor = UnityEngine.Cursor;


public class Notebook : MonoBehaviour
{
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] CinemachineInputAxisController CameraInput;
    [SerializeField] LayerMask NpcLayer;
    [SerializeField, Range(0f, 1f)] float TimeScaleWhenOpen = 0f;
    private InputAction NotebookAction;
    private PanelRenderer Renderer;
    private VisualElement NotebookRoot;
    private bool IsOpen => NotebookRoot != null && NotebookRoot.ClassListContains("open");
    private InputAction InteractAction;
    private InputAction AttackAction;

    void Awake()
    {
        Renderer = GetComponent<PanelRenderer>();
        Renderer.RegisterUIReloadCallback(OnUiReload);
        NotebookAction = InputActions.FindAction("Notebook", throwIfNotFound: true);
        InteractAction = InputActions.FindAction("Interact", throwIfNotFound: true);
        AttackAction = InputActions.FindAction("Attack", throwIfNotFound: true);
    }

    void Update()
    {
        if (NotebookAction.WasPressedThisFrame())
        {
            ToggleNotebook();
        }
        if (IsOpen && Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryClickNpc();
        }
    }

    void OnDestroy()
    {
        Renderer.UnregisterUIReloadCallback(OnUiReload);
        Time.timeScale = 1f;
    }

    private void OnUiReload(PanelRenderer panelRenderer, VisualElement root)
    {
        NotebookRoot = root.Q<VisualElement>("notebook");

        Button tab = root.Q<Button>("notebook-tab");
        tab.focusable = false;
        tab.clicked += ToggleNotebook;
    }

    private void ToggleNotebook()
    {
        if (NotebookRoot == null) return;
        NotebookRoot.ToggleInClassList("open");

        Cursor.lockState = IsOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = IsOpen;
        CameraInput.enabled = !IsOpen;

        Time.timeScale = IsOpen ? TimeScaleWhenOpen : 1f;

        if (IsOpen)
        {
            InteractAction.Disable();
            AttackAction.Disable();
        }
        else
        {
            InteractAction.Enable();
            AttackAction.Enable();
        }
    }

    private void TryClickNpc()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, NpcLayer, QueryTriggerInteraction.Collide))
        {
            TraitManager npc = hit.collider.GetComponentInParent<TraitManager>();
            if (npc != null)
            {
                Debug.Log("Clicked NPC: " + npc.name);
            }
        }
    }

}
