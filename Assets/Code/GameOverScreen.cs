using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using Cursor = UnityEngine.Cursor;

public class GameOverScreen : MonoBehaviour
{
    private PanelRenderer Renderer;
    private VisualElement Root;
    private Label Title;
    private Label Text;
    private Label ScoreText;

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
        ScoreText = root.Q<Label>("game-over-score");

        Button restart = root.Q<Button>("restart-button");
        restart.clicked += Restart;

        root.Q<Button>("game-over-menu-button").clicked += GameManager.LoadMainMenu;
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

        bool won = result == GameResult.VampireKilled;
        ScoreText.EnableInClassList("visible", won);
        if (won)
        {
            ScoreEntry s = ScoreManager.Last;
            ScoreText.text =
                $"Time: {s.Seconds / 60}:{s.Seconds % 60:00} (+{s.TimePoints})\n" +
                $"Suspicion: {s.Suspicion}% (+{s.SuspicionPoints})\n" +
                $"Items taken: {s.ItemsTaken} (+{s.ItemPoints})\n" +
                $"Score: {s.Total}\n" +
                $"Best: {ScoreManager.Load().Entries[0].Total}";
        }

        Root.AddToClassList("visible");
        GameManager.SetGameplayFrozen(true);
    }

    private void Restart()
    {
        GameManager.RestartLevel();
    }
}