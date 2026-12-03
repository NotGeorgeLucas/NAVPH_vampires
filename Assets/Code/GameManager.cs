using System;
using System.Collections;
using UnityEngine;

public enum GameResult
{
    VampireKilled,
    InnocentKilled,
    SuspicionExceededLimit
}

public class GameManager : MonoBehaviour
{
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
}