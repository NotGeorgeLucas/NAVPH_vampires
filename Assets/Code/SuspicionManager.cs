using UnityEngine;

public class SuspicionManager : MonoBehaviour
{
    [SerializeField] GameUI guiRef;
    private float _currentSuspicion;
    float currentSuspicionValue
    {
        get => _currentSuspicion;
        set
        {
            _currentSuspicion = value;
            if (guiRef == null)
                return;

            float normalizedValue = _currentSuspicion / maxSuspicionValue;

            guiRef.SetSuspicion(normalizedValue);
        }
    }
    float maxSuspicionValue = 100f;

    public float CurrentSuspicion => _currentSuspicion;

    public void increaseSuspicion(float value)
    {
        // Just like negative damage should not be healing, negative suspicion should not work like this
        if (value <= 0f) return;

        currentSuspicionValue = Mathf.Clamp(currentSuspicionValue + value, 0f, maxSuspicionValue);

        if (currentSuspicionValue >= maxSuspicionValue)
            GameManager.EndGame(GameResult.SuspicionExceededLimit);
    }
}
