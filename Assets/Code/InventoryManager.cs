using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;

#nullable enable annotations

public class ToolUsage : MonoBehaviour
{
    [SerializeField] InteractionManager interactionManager;
    [SerializeField] SuspicionManager suspicionManager;
    [SerializeField] Animator animator;

    public int? SelectedItemIndex {get; private set; } = null;
    [SerializeField] List<Item> Items = new List<Item> {
	new Item("Mirror", "Select Mirror", null, null, ObjectInteractionType.Unset, 3f),
	new Item("Garlic Perfume", "Select Garlic Perfume", 10, null, ObjectInteractionType.GarlicPerfume, 30f),
	new Item("Silver Cutlery", "Select Silver Cutlery", 5, null, ObjectInteractionType.Cutlery, 15f),
	new Item("Stake", "Select Stake", null, null, ObjectInteractionType.Kill, 100f),
    };


    void Start()
    {
        interactionManager.interactionType = ObjectInteractionType.None;
    }


    private Item? SelectedItem
    {
        get {
            if (SelectedItemIndex is int Item)
	    {
		return Items[Item];
            }
            return null;
        }

    }

    private GameObject SpawnedItem;

    [Header("Config")]
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] GameObject Hand;
    [SerializeField] GameObject Stake;

    private InputAction useItemAction;
    private InputAction attackAction;
    private float holdTime = 0f;

    private AudioSource _audioSource = null;
    private AudioSource audioSource()
    {
        if (_audioSource == null)
        {
            _audioSource = GetComponent<AudioSource>();
        }
        return _audioSource;
    }
    [SerializeField] AudioClip swingAudio;

    void Awake()
    {
        useItemAction = InputActions.FindAction("Interact");
        attackAction = InputActions.FindAction("Attack");

        for (int i = 1; i < Items.Count; i++)
        {
            Items[i].MaxUses = Loadout.Counts[i];
            Items[i].UsesLeft = Loadout.Counts[i];
        }
    }


    // Update is called once per frame
    void Update()
    {

        // Attempt To Use Item In Hand
        if (useItemAction.WasPressedThisFrame() && SelectedItem is Item item && !item.IsEmpty)
        {
            bool success = interactionManager.AttemptToolUse();
            if (success)
            {
                if (SelectedItem.OnUseAudio != null)
                {
                    audioSource().PlayOneShot(SelectedItem.OnUseAudio);
                }
                animator.SetTrigger("interact");
                item.Decrease();
                suspicionManager.increaseSuspicion(item.SuspicionOnUse);
            }
        } else
        {
            if (attackAction.IsPressed())
            {
                holdTime += Time.deltaTime;
                if (holdTime >= 1f)
                {
                    interactionManager.AttemptToolUse();
                    SelectedItemIndex = null;
                    SpawnedItem = Instantiate(Stake, Hand.transform);
                    animator.SetTrigger("kill");
                    audioSource().PlayOneShot(swingAudio);
                    interactionManager.interactionType = ObjectInteractionType.Kill;
                    holdTime = 0f;
                }
            } else
            {
                holdTime = 0f;
            }
        }

        
        // Manage Inventory Item Selection
        int? toSelect = GetItemToSelect();
        if (toSelect is null || toSelect < 0 || toSelect > 3 || Loadout.Counts[toSelect.Value] == 0)
	    {
            return;
        }

        if (toSelect == SelectedItemIndex)
	    {
            SelectedItemIndex = null;
            SpawnItem();
            return;
        }

        SelectedItemIndex = toSelect;
	    SpawnItem();
    }

    int? GetItemToSelect()
    {
        int index = 0;
        foreach (var Item in Items)
	    {
            if (InputActions.FindAction(Item.Action).WasPressedThisFrame())
	        {
                return index;
            }
            index++;
        }
        var scroll = InputActions.FindAction("Tool Scroll").ReadValue<float>();
        if (scroll > 0)
	    {
            return SelectedItemIndex + 1;
        }
        if (scroll < 0)
        {
            return SelectedItemIndex - 1;
        }
        return null;
    }

    private void SpawnItem()
    {
        if (SpawnedItem is not null)
        {
            Destroy(SpawnedItem);
            SpawnedItem = null;
        }

        // Always reset first, so empty hands => None
        interactionManager.interactionType = ObjectInteractionType.None;

        if (SelectedItem is Item Selected)
        {
            SpawnedItem = Instantiate(Selected.ItemObject, Hand.transform);
            interactionManager.interactionType = Selected.objectInteractionType;
        }
    }

    public List<Item> GetItems()
    {
        return Items;
    }

    [Serializable]
    public class Item {
        [SerializeField] public string Name;
        [SerializeField] public string Action;
        [SerializeField] public int MaxUses;
        [SerializeField] public int UsesLeft;
        [SerializeField] public GameObject ItemObject;
        [SerializeField] public AudioClip OnUseAudio;
        [field: SerializeField] public ObjectInteractionType objectInteractionType { get; private set; }

        // This is percentages!!!
        [SerializeField] float _suspicionOnUse = 20f;
        public float SuspicionOnUse => _suspicionOnUse;

        public bool IsEmpty => MaxUses == 0 || UsesLeft < 1;

        public Item(string name, string action, int? maxUses, GameObject item, ObjectInteractionType oit, float suspicion) {
            Name = name;
            Action = action;
            MaxUses = maxUses ?? 0;
            UsesLeft = maxUses ?? 0;
            ItemObject = item;
            objectInteractionType = oit;
            _suspicionOnUse = suspicion;
        }

        public void Decrease()
	    {
            UsesLeft -= 1;
        }


    };
}
