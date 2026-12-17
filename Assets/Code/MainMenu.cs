using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using Cursor = UnityEngine.Cursor;

public class MainMenu : MonoBehaviour
{
    private PanelRenderer Renderer;
    private VisualElement HowToPlay;
    private VisualElement Results;
    private VisualElement ResultsList;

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

        Results = root.Q<VisualElement>("results");
        ResultsList = root.Q<VisualElement>("results-list");
        root.Q<Button>("results-button").clicked += ShowResults;
        root.Q<Button>("results-back-button").clicked += () => Results.RemoveFromClassList("visible");
    }

    private void ShowResults()
    {
        ResultsList.Clear();
        ScoreList list = ScoreManager.Load();

        if (list.Entries.Count == 0)
            AddRow("No victories yet");

        for (int i = 0; i < list.Entries.Count; i++)
        {
            ScoreEntry e = list.Entries[i];
            AddRow($"{i + 1}", $"{e.Total}", $"{e.Seconds / 60}:{e.Seconds % 60:00}", $"{e.Suspicion}%", $"{e.ItemsTaken}");
        }

        Results.AddToClassList("visible");
    }

    private void AddRow(params string[] values)
    {
        VisualElement row = new VisualElement();
        row.AddToClassList("how-to-play_row");
        foreach (string value in values)
        {
            Label cell = new Label(value);
            cell.AddToClassList("results_cell");
            row.Add(cell);
        }
        ResultsList.Add(row);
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