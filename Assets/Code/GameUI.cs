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

    [SerializeField] AudioSource suspicionTicker;

    private float _suspicion = 0f;
    public void SetSuspicion(float value)
    {
        float suspicionStart = _suspicion;
        _suspicion = Mathf.Clamp01(value);

        if (_suspicion - suspicionStart > 0 && !suspicionTicker.isPlaying)
        {
            suspicionTicker.Play();
        }

        if (suspicionMeter != null)
        {
            suspicionMeter.Value = _suspicion;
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
