using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using Cursor = UnityEngine.Cursor;

public enum GameResult
{
    VampireKilled,
    InnocentKilled,
    SuspicionExceededLimit
}

public class GameManager : MonoBehaviour
{
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] CinemachineInputAxisController CameraInput;
    private static readonly string[] GameplayActions = { "Interact", "Attack", "Notebook", "Look", "SwitchCameraPov"};
    public static event Action<GameResult> OnGameEnded;
    public static bool IsOver { get; private set; }
    private static GameManager instance;

    void Awake()
    {
        instance = this;
        IsOver = false;
    }

    public static void EndGame(GameResult result, float delay = 0f)
    {
        if (IsOver) return;
        IsOver = true;

        if (result == GameResult.VampireKilled)
        {
            SuspicionManager suspicion = FindAnyObjectByType<SuspicionManager>();
            ScoreManager.AddResult(Time.timeSinceLevelLoad,
                suspicion != null ? suspicion.CurrentSuspicion : 0f);
        }

        Debug.Log($"Game over: {result}");

        if (delay > 0f && instance != null)
            instance.StartCoroutine(InvokeAfterDelay(result, delay));
        else
            OnGameEnded?.Invoke(result);
    }

    private static IEnumerator InvokeAfterDelay(GameResult result, float delay)
    {
        yield return new WaitForSeconds(delay);
        OnGameEnded?.Invoke(result);
    }

    public static void SetGameplayFrozen(bool frozen)
    {
        Time.timeScale = frozen ? 0f : 1f;
        Cursor.lockState = frozen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = frozen;

        if (instance == null) return;

        if (instance.CameraInput != null)
            instance.CameraInput.enabled = !frozen;

        foreach (string name in GameplayActions)
        {
            InputAction action = instance.InputActions.FindAction(name);
            if (action == null) continue;
            if (frozen) action.Disable();
            else action.Enable();
        }
    }

    public static void RestartLevel()
    {
        SetGameplayFrozen(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Start()
    {
        SetGameplayFrozen(false);
    }

    public static void LoadMainMenu()
    {
        SetGameplayFrozen(false);
        SceneManager.LoadScene(SceneNames.MainMenu);
    }
}