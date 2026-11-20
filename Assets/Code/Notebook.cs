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
            TryClickNpc();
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

    private void TryClickNpc()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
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
}
