using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using Cursor = UnityEngine.Cursor;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] CinemachineInputAxisController CameraInput;

    private static readonly string[] BlockedActions = { "Interact", "Attack", "Notebook" };
    private PanelRenderer Renderer;
    private VisualElement Root;
    private Label Title;
    private Label Text;

    void Awake()
    {
        Renderer = GetComponent<PanelRenderer>();
        Renderer.RegisterUIReloadCallback(OnUiReload);
    }

    void OnEnable()  { GameManager.OnGameEnded += Show; }
    void OnDisable() { GameManager.OnGameEnded -= Show; }

    void OnDestroy()
    {
        Renderer.UnregisterUIReloadCallback(OnUiReload);
    }

    private void OnUiReload(PanelRenderer panelRenderer, VisualElement root)
    {
        Root = root.Q<VisualElement>("game-over");
        Title = root.Q<Label>("game-over-title");
        Text = root.Q<Label>("game-over-text");

        Button restart = root.Q<Button>("restart-button");
        restart.clicked += Restart;
    }

    private void Show(GameResult result)
    {
        if (Root == null) return;

        (Title.text, Text.text) = result switch
        {
            GameResult.VampireKilled  => ("Victory", "The vampire is dead!"),
            GameResult.InnocentKilled => ("Game Over", "You staked an innocent guest! The guards seize you..."),
            GameResult.SuspicionExceededLimit => ("Game Over", "The vampire sensed the hunt and slipped away..."),
            _ => ("Game Over", "")
        };

        Root.AddToClassList("visible");

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        CameraInput.enabled = false;
        SetGameplayInput(false);
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SetGameplayInput(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetGameplayInput(bool enabled)
    {
        foreach (string name in BlockedActions)
        {
            InputAction action = InputActions.FindAction(name);
            if (action == null) continue;
            if (enabled) action.Enable();
            else action.Disable();
        }
    }
}