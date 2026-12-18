using UnityEngine;
using UnityEngine.UIElements;

public class UISounds : MonoBehaviour
{
    [SerializeField] AudioSource UiAudio;
    [SerializeField] AudioClip ClickSound;
    [SerializeField] AudioClip HoverSound;
    private PanelRenderer Renderer;

    void Awake()
    {
        Renderer = GetComponent<PanelRenderer>();
        Renderer.RegisterUIReloadCallback(OnUiReload);
    }

    void OnDestroy()
    {
        Renderer.UnregisterUIReloadCallback(OnUiReload);
    }

    private void OnUiReload(PanelRenderer panelRenderer, VisualElement root)
    {
        root.RegisterCallback<ClickEvent>(evt => PlayForButton(evt.target, ClickSound), TrickleDown.TrickleDown);
        root.RegisterCallback<PointerOverEvent>(evt => PlayForButton(evt.target, HoverSound), TrickleDown.TrickleDown);
    }

    private void PlayForButton(IEventHandler target, AudioClip clip)
    {
        if (target is Button button && button.ClassListContains("game-button") && clip != null)
            UiAudio.PlayOneShot(clip);
    }
}