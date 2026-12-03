using System;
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

    void Awake()
    {
        IsOver = false;
    }

    public static void EndGame(GameResult result)
    {
        if (IsOver) return;
        IsOver = true;

        Debug.Log($"Game over: {result}");
        OnGameEnded?.Invoke(result);
    }
}