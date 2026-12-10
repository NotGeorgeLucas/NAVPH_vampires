using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] Notebook Notebook;
    private InputAction PauseAction;
    private PanelRenderer Renderer;
    private VisualElement Root;
    private bool IsPaused = false;

    void Awake()
    {
        Renderer = GetComponent<PanelRenderer>();
        Renderer.RegisterUIReloadCallback(OnUiReload);
        PauseAction = InputActions.FindAction("Pause", throwIfNotFound: true);
    }

    void OnDestroy()
    {
        Renderer.UnregisterUIReloadCallback(OnUiReload);
    }

    private void OnUiReload(PanelRenderer panelRenderer, VisualElement root)
    {
        Root = root.Q<VisualElement>("pause-menu");

        root.Q<Button>("resume-button").clicked += Resume;
        root.Q<Button>("pause-restart-button").clicked += GameManager.RestartLevel;
        root.Q<Button>("main-menu-button").clicked += GameManager.LoadMainMenu;
    }

    void Update()
    {
        if (!PauseAction.WasPressedThisFrame()) return;
        if (GameManager.IsOver) return;

        if (IsPaused)
            Resume();
        else if (Notebook != null && Notebook.IsOpen)
            Notebook.Close();
        else
            Pause();
    }

    private void Pause()
    {
        if (Root == null) return;
        IsPaused = true;
        Root.AddToClassList("visible");
        GameManager.SetGameplayFrozen(true);
    }

    private void Resume()
    {
        if (Root == null) return;
        IsPaused = false;
        Root.RemoveFromClassList("visible");
        GameManager.SetGameplayFrozen(false);
    }
}