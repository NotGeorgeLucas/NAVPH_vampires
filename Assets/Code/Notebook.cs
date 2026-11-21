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
    [SerializeField] VisualTreeAsset SuspectNoteTemplate;
    private VisualElement NotesContainer;
    private InputAction NotebookAction;
    private PanelRenderer Renderer;
    private VisualElement NotebookRoot;
    private bool IsOpen => NotebookRoot != null && NotebookRoot.ClassListContains("open");
    private InputAction InteractAction;
    private InputAction AttackAction;
    private readonly List<NotebookSuspectNote> Notes = new List<NotebookSuspectNote>();
    private Label MessageLabel;
    private IVisualElementScheduledItem HideMessageTask;

    void Awake()
    {
        Renderer = GetComponent<PanelRenderer>();
        Renderer.RegisterUIReloadCallback(OnUiReload);
        NotebookAction = InputActions.FindAction("Notebook", throwIfNotFound: true);
        InteractAction = InputActions.FindAction("Interact", throwIfNotFound: true);
        AttackAction = InputActions.FindAction("Attack", throwIfNotFound: true);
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
        foreach (NotebookSuspectNote note in Notes)
        {
            CreateNoteUi(note);
        }
    }

    private void ToggleNotebook()
    {
        if (NotebookRoot == null) return;
        NotebookRoot.ToggleInClassList("open");

        Cursor.lockState = IsOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = IsOpen;
        CameraInput.enabled = !IsOpen;

        Time.timeScale = IsOpen ? TimeScaleWhenOpen : 1f;

        if (IsOpen)
        {
            InteractAction.Disable();
            AttackAction.Disable();
        }
        else
        {
            InteractAction.Enable();
            AttackAction.Enable();
        }
    }

    private void ClickNpc()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        if (IsPointerOverNotebook(mousePos)) return;
        
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, NpcLayer, QueryTriggerInteraction.Collide))
        {
            TraitManager npc = hit.collider.GetComponentInParent<TraitManager>();
            if (npc != null)
            {
                AddSuspectNote(npc);
            }
        }
    }
    private void AddSuspectNote(TraitManager npc)
    {
        if (FindSuspectNote(npc) != null)
        {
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
        CreateNoteUi(suspectNote);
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
        VisualElement ui = SuspectNoteTemplate.Instantiate();

        ui.Q<VisualElement>("color-strip").style.backgroundColor = Palette[note.ColorIndex];
        ui.Q<Label>("title").text = "Suspect " + (note.ColorIndex + 1);

        VisualElement traits = ui.Q<VisualElement>("traits");
        foreach (Trait trait in System.Enum.GetValues(typeof(Trait)))
        {
            Toggle toggle = new Toggle();
            toggle.text = TraitLabel(trait);
            toggle.focusable = false;
            toggle.value = note.Traits.Contains(trait);
            toggle.RegisterValueChangedCallback(evt =>
            {
                if (evt.newValue) note.Traits.Add(trait);
                else note.Traits.Remove(trait);
            });
            traits.Add(toggle);
        }

        Button deleteButton = ui.Q<Button>("delete-button");
        deleteButton.focusable = false;
        deleteButton.clicked += () => RemoveSuspectNote(note);

        note.Ui = ui;
        NotesContainer.Add(ui);
    }

    private void RemoveSuspectNote(NotebookSuspectNote note)
    {
        Notes.Remove(note);
        note.Ui?.RemoveFromHierarchy();
    }

    private static string TraitLabel(Trait trait) => trait switch
    {
        Trait.Fangs => "Fangs",
        Trait.PaleSkin => "Pale skin",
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
}
