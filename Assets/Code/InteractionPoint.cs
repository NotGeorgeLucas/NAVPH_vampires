using UnityEngine;
using UnityEngine.Events;

public enum ObjectInteractionType
{
    Cutlery,
    Kill,
    None
}

public class NPCInteractionPoint : MonoBehaviour
{
    [SerializeField] GameObject interactEffectObject;
    [SerializeField] bool TriggerAnimation = false;
    [SerializeField] bool hideOnUsage = true;

    [SerializeField] Animator animator; 
    [field: SerializeField] public ObjectInteractionType InteractionType { get; private set; } = ObjectInteractionType.None;

    public UnityEvent onUsageCall;

    private bool _isUsed = false;
    public bool IsUsed
    {
        get => _isUsed;
        private set
        {
            if (_isUsed == value) return;
            _isUsed = value;
            OnUsageUpdate();
        }
    }

    private void OnUsageUpdate()
    {
        if(interactEffectObject != null && hideOnUsage)
        {
            interactEffectObject.SetActive(_isUsed);
        }

        if (TriggerAnimation && animator != null && _isUsed)
        {
            animator.SetTrigger("OnInteraction");
        }
        if (_isUsed)
        {
            onUsageCall?.Invoke();
        }
    }


    void Start()
    {
        OnUsageUpdate();
    }


    public void Interact() { IsUsed = true; }
}