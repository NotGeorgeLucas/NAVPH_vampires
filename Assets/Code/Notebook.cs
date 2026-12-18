using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using Cursor = UnityEngine.Cursor;
using System.Collections.Generic;


public class Notebook : MonoBehaviour
{
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] CinemachineInputAxisController CameraInput;
    [SerializeField] LayerMask NpcLayer;
    [SerializeField, Range(0f, 1f)] float TimeScaleWhenOpen = 0f;
    [SerializeField] Color[] Palette = {
        new Color(0.90f, 0.20f, 0.20f),
        new Color(1.00f, 0.60f, 0.10f),
        new Color(1.00f, 0.90f, 0.20f),
        new Color(0.30f, 0.80f, 0.30f),
        new Color(0.20f, 0.80f, 0.90f),
        new Color(0.25f, 0.40f, 1.00f),
        new Color(0.70f, 0.30f, 0.90f),
    };
    private static readonly string[] RomanNumbers = { "I", "II", "III", "IV", "V", "VI", "VII" };
    [SerializeField] VisualTreeAsset SuspectNoteTemplate;
    [SerializeField] GameObject MarkerPrefab;
    [SerializeField] float MarkerHeight = 2.2f;
    [SerializeField] AudioSource UiAudio;
    [SerializeField] AudioClip OpenSound;
    [SerializeField] AudioClip FlipSound;
    [SerializeField] AudioClip AddSound;
    [SerializeField] AudioClip TraitSound;
    [SerializeField] AudioClip DeleteSound;
    public bool IsOpen => NotebookRoot != null && NotebookRoot.ClassListContains("open");
    private VisualElement NotesContainer;
    private InputAction NotebookAction;
    private PanelRenderer Renderer;
    private VisualElement NotebookRoot;
    private InputAction InteractAction;
    private InputAction AttackAction;
    private InputAction LookAction;
    private InputAction SwitchCameraAction;
    private readonly List<NotebookSuspectNote> Notes = new List<NotebookSuspectNote>();
    private Label MessageLabel;
    private IVisualElementScheduledItem HideMessageTask;
    private VisualElement BookmarksContainer;
    private NotebookSuspectNote SelectedNote;

    void Awake()
    {
        Renderer = GetComponent<PanelRenderer>();
        Renderer.RegisterUIReloadCallback(OnUiReload);
        NotebookAction = InputActions.FindAction("Notebook", throwIfNotFound: true);
        InteractAction = InputActions.FindAction("Interact", throwIfNotFound: true);
        AttackAction = InputActions.FindAction("Attack", throwIfNotFound: true);
        LookAction = InputActions.FindAction("Look", throwIfNotFound: true);
        SwitchCameraAction = InputActions.FindAction("SwitchCameraPov", throwIfNotFound: true);
    }

    void Update()
    {
        if (NotebookAction.WasPressedThisFrame())
        {
            ToggleNotebook();
        }
        if (IsOpen && Mouse.current.leftButton.wasPressedThisFrame)
        {
            ClickNpc();
        }
    }

    void OnDestroy()
    {
        Renderer.UnregisterUIReloadCallback(OnUiReload);
        Time.timeScale = 1f;
    }

    private void OnUiReload(PanelRenderer panelRenderer, VisualElement root)
    {
        NotebookRoot = root.Q<VisualElement>("notebook");

        Button tab = root.Q<Button>("notebook-tab");
        tab.focusable = false;
        tab.clicked += ToggleNotebook;
        MessageLabel = root.Q<Label>("notebook-message");

        NotesContainer = root.Q<VisualElement>("notebook-notes");
        BookmarksContainer = root.Q<VisualElement>("notebook-bookmarks");

        foreach (NotebookSuspectNote note in Notes)
        {
            CreateNoteUi(note);
        }

        SelectNote(SelectedNote);
    }

    private void ToggleNotebook()
    {
        if (NotebookRoot == null) return;
        NotebookRoot.ToggleInClassList("open");
        PlaySound(OpenSound);

        Cursor.lockState = IsOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = IsOpen;
        CameraInput.enabled = !IsOpen;

        Time.timeScale = IsOpen ? TimeScaleWhenOpen : 1f;

        if (IsOpen)
        {
            InteractAction.Disable();
            AttackAction.Disable();
            LookAction.Disable();
            SwitchCameraAction.Disable();
        }
        else
        {
            InteractAction.Enable();
            AttackAction.Enable();
            LookAction.Enable();
            SwitchCameraAction.Enable();
        }
    }

    private void ClickNpc()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        if (IsPointerOverNotebook(mousePos)) return;

        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, NpcLayer, QueryTriggerInteraction.Collide))
        {
            TraitManager npc = hit.collider.GetComponentInChildren<TraitManager>();
            if (npc != null)
            {
                AddSuspectNote(npc);
            }
        }
    }
    private void AddSuspectNote(TraitManager npc)
    {
        NotebookSuspectNote existing = FindSuspectNote(npc);
        if (existing != null)
        {
            SelectNote(existing);
            ShowMessage("This person is already in the notebook");
            return;
        }

        int colorIndex = GetFreeColorIndex();
        if (colorIndex == -1)
        {
            ShowMessage("Notebook is full. Remove someone first");
            return;
        }

        NotebookSuspectNote suspectNote = new NotebookSuspectNote{ Npc = npc, ColorIndex = colorIndex };
        Notes.Add(suspectNote);
        PlaySound(AddSound);
        suspectNote.Marker = CreateMarker(npc, colorIndex);
        CreateNoteUi(suspectNote);
        SelectNote(suspectNote);
        Debug.Log("Added " + npc.name + ", color " + colorIndex + ", notes: " + Notes.Count);
    }

    private NotebookSuspectNote FindSuspectNote(TraitManager npc)
    {
        foreach (NotebookSuspectNote suspectNote in Notes)
        {
            if (suspectNote.Npc == npc) return suspectNote;
        }
        return null;
    }

    private int GetFreeColorIndex()
    {
        for (int i = 0; i < Palette.Length; i++)
        {
            bool used = false;
            foreach (NotebookSuspectNote suspectNote in Notes)
            {
                if (suspectNote.ColorIndex == i)
                { 
                    used = true;
                    break;
                }
            }
            if (!used) return i;
        }
        return -1;
    }

    private void ShowMessage(string text)
    {
        if (MessageLabel == null) return;
        MessageLabel.text = text;
        MessageLabel.AddToClassList("visible");

        HideMessageTask?.Pause();
        HideMessageTask = MessageLabel.schedule
            .Execute(() => MessageLabel.RemoveFromClassList("visible"))
            .StartingIn(2000);
    }

    private void CreateNoteUi(NotebookSuspectNote note)
    {
        VisualElement ui = SuspectNoteTemplate.Instantiate().Q<VisualElement>(className: "suspect-note");

        ui.Q<Label>("title").text = "Suspect " + RomanNumbers[note.ColorIndex];

        VisualElement traits = ui.Q<VisualElement>("traits");
        foreach (Trait trait in System.Enum.GetValues(typeof(Trait)))
        {
            Toggle toggle = new Toggle();
            toggle.text = TraitLabel(trait);
            toggle.focusable = false;
            toggle.value = note.Traits.Contains(trait);
            toggle.RegisterValueChangedCallback(evt =>
            {
                PlaySound(TraitSound);
                if (evt.newValue) note.Traits.Add(trait);
                else note.Traits.Remove(trait);
            });
            traits.Add(toggle);
        }

        Button deleteButton = ui.Q<Button>("delete-button");
        deleteButton.focusable = false;
        deleteButton.clicked += () => RemoveSuspectNote(note);

        Button bookmark = new Button();
        bookmark.AddToClassList("notebook-bookmark");
        bookmark.focusable = false;
        bookmark.style.backgroundColor = Palette[note.ColorIndex];
        bookmark.clicked += () =>
        {
            PlaySound(FlipSound);
            SelectNote(note);
        };
        note.Bookmark = bookmark;
        BookmarksContainer.Add(bookmark);
        bookmark.text = RomanNumbers[note.ColorIndex];

        note.Ui = ui;
        NotesContainer.Add(ui);
    }

    private void RemoveSuspectNote(NotebookSuspectNote note)
    {
        PlaySound(DeleteSound);
        Notes.Remove(note);
        note.Ui?.RemoveFromHierarchy();
        note.Bookmark?.RemoveFromHierarchy();
        if (note.Marker != null) Destroy(note.Marker);

        if (SelectedNote == note)
        {
            SelectedNote = null;
            SelectNote(Notes.Count > 0 ? Notes[Notes.Count - 1] : null);
        }
    }

    private static string TraitLabel(Trait trait) => trait switch
    {
        Trait.Fangs => "Fangs",
        Trait.PaleSkin => "Pale skin",
        Trait.RedEyes => "Red eyes",
        Trait.NoReflection => "No reflection",
        Trait.GarlicReaction => "Reacts to garlic",
        Trait.SilverReaction => "Reacts to silver",
        _ => trait.ToString()
    };

    private bool IsPointerOverNotebook(Vector2 screenPos)
    {
        IPanel panel = NotebookRoot.panel;
        if (panel == null) return false;

        Vector2 flipped = new Vector2(screenPos.x, Screen.height - screenPos.y);
        Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(panel, flipped);

        VisualElement picked = panel.Pick(panelPos);
        return picked != null && (picked == NotebookRoot || NotebookRoot.Contains(picked));
    }
    private GameObject CreateMarker(TraitManager npc, int colorIndex)
    {
        GameObject marker = Instantiate(MarkerPrefab, npc.transform);
        marker.transform.localPosition = Vector3.up * MarkerHeight;
        marker.GetComponent<NotebookMarker>().Setup(Palette[colorIndex], RomanNumbers[colorIndex]);
        return marker;
    }
    private void SelectNote(NotebookSuspectNote note)
    {
        if (SelectedNote != null)
        {
            SelectedNote.Ui.RemoveFromClassList("selected");
            SelectedNote.Bookmark.RemoveFromClassList("selected");
        }

        SelectedNote = note;

        if (note != null)
        {
            note.Ui.AddToClassList("selected");
            note.Bookmark.AddToClassList("selected");
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null) UiAudio.PlayOneShot(clip);
    }

    public void Close()
    {
        if (IsOpen) ToggleNotebook();
    }
}
