using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject Player;

    private ToolUsage Tools => Player.GetComponent<ToolUsage>();
    private List<ToolUsage.Item> Items => Tools.GetItems();
    private int? SelectedItemIndex => Tools.SelectedItemIndex;

    private PanelRenderer Renderer => GetComponent<PanelRenderer>();

    private VisualTreeAsset ItemTemplate;
    private VisualElement ItemContainer;


    [Header("Suspicion Meter")]

    private VisualElement SuspicionContainer;
    private SuspicionMeter suspicionMeter;

    [SerializeField]
    private Color suspicionBackgroundColor = Color.gray;

    [SerializeField]
    private Color suspicionFillColor = Color.red;

    [Header("Heartbeat")]
    [SerializeField] private AudioSource suspicionTicker;

    [Header("Thresholds (0-1)")]
    [SerializeField, Range(0f, 1f)] private float passiveThreshold = 0.3f; // heartbeat becomes constantly audible
    [SerializeField, Range(0f, 1f)] private float fastThreshold = 0.6f; // faster and louder
    [SerializeField, Range(0f, 1f)] private float maxThreshold = 0.9f; // full volume, always

    [Header("Heartbeat Volume / Speed")]
    [SerializeField, Range(0f, 1f)] private float passiveVolume = 0.3f; // between passive and fast thresholds
    [SerializeField, Range(0f, 1f)] private float fastVolume = 0.65f; // between fast and max thresholds
    [SerializeField, Min(1f)] private float fastPitch = 1.3f; // playback speed once fast threshold is reached
    [SerializeField, Min(1)] private int burstLoops = 2; // loops at full volume after an increase
    [SerializeField, Min(0.01f)] private float volumeFadeSpeed = 1.5f; // volume units per second
    [SerializeField, Min(0.01f)] private float pitchChangeSpeed = 0.5f; // pitch units per second

    private float _suspicion = 0f;
    private float _burstTimer = 0f;

    public void SetSuspicion(float value)
    {
        float previous = _suspicion;
        _suspicion = Mathf.Clamp01(value);

        if (_suspicion > previous)
        {
            StartBurst();
        }

        if (suspicionMeter != null)
        {
            suspicionMeter.Value = _suspicion;
        }
    }

    private void StartBurst()
    {
        if (suspicionTicker == null || suspicionTicker.clip == null) return;

        // Loop length in real time depends on the current pitch
        float loopDuration = suspicionTicker.clip.length / Mathf.Max(suspicionTicker.pitch, 0.01f);
        _burstTimer = burstLoops * loopDuration;

        // If it was silent (stopped), start the beat fresh at full volume
        if (!suspicionTicker.isPlaying)
        {
            suspicionTicker.time = 0f;
            suspicionTicker.volume = 1f;
            suspicionTicker.Play();
        }
        else
        {
            suspicionTicker.volume = 1f;
        }
    }

    private float GetBaselineVolume()
    {
        if (_suspicion >= maxThreshold) return 1f;
        if (_suspicion >= fastThreshold) return fastVolume;
        if (_suspicion >= passiveThreshold) return passiveVolume;
        return 0f;
    }

    private float GetTargetPitch()
    {
        return _suspicion >= fastThreshold ? fastPitch : 1f;
    }

    private void UpdateHeartbeat()
    {
        if (suspicionTicker == null) return;

        _burstTimer = Mathf.Max(0f, _burstTimer - Time.deltaTime);

        float target = _burstTimer > 0f ? 1f : GetBaselineVolume();

        suspicionTicker.volume = Mathf.MoveTowards(suspicionTicker.volume, target, volumeFadeSpeed * Time.deltaTime);
        suspicionTicker.pitch = Mathf.MoveTowards(suspicionTicker.pitch, GetTargetPitch(), pitchChangeSpeed * Time.deltaTime);

        // Keep the source running only while it's audible, so the next burst starts on a clean beat
        if (suspicionTicker.volume > 0f && !suspicionTicker.isPlaying)
        {
            suspicionTicker.Play();
        }
        else if (suspicionTicker.volume <= 0f && target <= 0f && suspicionTicker.isPlaying)
        {
            suspicionTicker.Stop();
        }
    }


    void Awake()
    {
	    ItemTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/Templates/Item.uxml");
        Renderer.RegisterUIReloadCallback(OnUiReload);
    }

    void OnDestroy()
    {
        Renderer.UnregisterUIReloadCallback(OnUiReload);
    }

    void Update()
    {
        UpdateHeartbeat();

        if (ItemContainer is null)
	    {
            return;
        }
        ItemContainer.Clear();
        int index = 0;
        foreach (var Item in Items)
        {
            VisualElement element = ItemTemplate.Instantiate();
            VisualElement item = element.Q<VisualElement>("item");
            if (index == SelectedItemIndex)
            {
                item.AddToClassList("selected");
            }
            item.Q<Label>("item-name").text = Item.Name;
            item.Q<Label>("item-count").text = Item.UsesLeft == 0 ? "" : Item.UsesLeft.ToString();
            item.EnableInClassList("not-taken", Loadout.Counts[index] == 0);
            index++;
            ItemContainer.Add(element);
        }
    }

    private void OnUiReload(PanelRenderer panelRenderer, VisualElement root)
    {
        ItemContainer = root.Q<VisualElement>("items");

        SuspicionContainer = root.Q<VisualElement>("SuspicionContainer");

        SuspicionContainer.Clear();

        suspicionMeter = new SuspicionMeter();

        suspicionMeter.BackgroundColor = suspicionBackgroundColor;
        suspicionMeter.FillColor = suspicionFillColor;

        suspicionMeter.AddToClassList("suspicion-meter");

        SuspicionContainer.Add(suspicionMeter);suspicionMeter.Value = _suspicion;
    }
}
