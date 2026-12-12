using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using Cursor = UnityEngine.Cursor;

public class MainMenu : MonoBehaviour
{
    private PanelRenderer Renderer;
    private VisualElement HowToPlay;

    void Awake()
    {
        Renderer = GetComponent<PanelRenderer>();
        Renderer.RegisterUIReloadCallback(OnUiReload);
    }

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnDestroy()
    {
        Renderer.UnregisterUIReloadCallback(OnUiReload);
    }

    private void OnUiReload(PanelRenderer panelRenderer, VisualElement root)
    {
        HowToPlay = root.Q<VisualElement>("how-to-play");

        root.Q<Button>("play-button").clicked += Play;
        root.Q<Button>("quit-button").clicked += Quit;
        root.Q<Button>("how-to-play-button").clicked += () => HowToPlay.AddToClassList("visible");
        root.Q<Button>("how-to-play-back-button").clicked += () => HowToPlay.RemoveFromClassList("visible");
    }

    private void Play()
    {
        SceneManager.LoadScene(SceneNames.Game);
    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}