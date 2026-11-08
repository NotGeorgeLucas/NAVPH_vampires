using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using Cursor = UnityEngine.Cursor;


public class Notebook : MonoBehaviour
{
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] CinemachineInputAxisController CameraInput;
    private InputAction NotebookAction;
    private PanelRenderer Renderer;
    private VisualElement NotebookRoot;

    void Awake()
    {
        Renderer = GetComponent<PanelRenderer>();
        Renderer.RegisterUIReloadCallback(OnUiReload);
        NotebookAction = InputActions.FindAction("Notebook", throwIfNotFound: true);
    }

    void Update()
    {
        if (NotebookAction.WasPressedThisFrame())
        {
            Toggle();
        }
    }

    void OnDestroy()
    {
        Renderer.UnregisterUIReloadCallback(OnUiReload);
    }

    private void OnUiReload(PanelRenderer panelRenderer, VisualElement root)
    {
        NotebookRoot = root.Q<VisualElement>("notebook");

        Button tab = root.Q<Button>("notebook-tab");
        tab.focusable = false;
        tab.clicked += Toggle;
    }

    private void Toggle()
    {
        if (NotebookRoot == null) return;
        NotebookRoot.ToggleInClassList("open");
        bool isOpen = NotebookRoot.ClassListContains("open");

        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;
        CameraInput.enabled = !isOpen;
    }
}
