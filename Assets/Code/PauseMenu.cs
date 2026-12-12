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
    private VisualElement HowToPlay;
    private bool IsHowToPlayOpen => HowToPlay != null && HowToPlay.ClassListContains("visible");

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
        HowToPlay = root.Q<VisualElement>("how-to-play");

        root.Q<Button>("resume-button").clicked += Resume;
        root.Q<Button>("pause-restart-button").clicked += GameManager.RestartLevel;
        root.Q<Button>("main-menu-button").clicked += GameManager.LoadMainMenu;
        root.Q<Button>("pause-how-to-play-button").clicked += () => HowToPlay.AddToClassList("visible");
        root.Q<Button>("how-to-play-back-button").clicked += CloseHowToPlay;
    }

    void Update()
    {
        if (!PauseAction.WasPressedThisFrame()) return;
        if (GameManager.IsOver) return;

        if (IsPaused)
        {
            if (IsHowToPlayOpen) CloseHowToPlay();
            else Resume();
        }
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
        CloseHowToPlay();
        IsPaused = false;
        Root.RemoveFromClassList("visible");
        GameManager.SetGameplayFrozen(false);
    }

    private void CloseHowToPlay()
    {
        HowToPlay?.RemoveFromClassList("visible");
    }
}