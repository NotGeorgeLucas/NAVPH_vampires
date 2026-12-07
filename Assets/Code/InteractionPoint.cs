using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public enum ObjectInteractionType
{
    Cutlery,
    Kill,
    None,
    GarlicPerfume,
    Incence,
    Unset,
}

public class NPCInteractionPoint : MonoBehaviour
{
    [SerializeField] bool TriggerAnimation = false;


    // Overly complicated way to make the reference to an animator accept either e reference or a function
    public interface IAnimatorProvider { Animator GetAnimator(); }
    public Object animatorSource;
    Animator ResolveAnimator()
    {
        if (animatorSource is Animator animator)
            return animator;
        if (animatorSource is IAnimatorProvider provider)
            return provider.GetAnimator();
        return null;
    }
    // This whole thing just returns an animator from either a function or an object reference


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


    private bool _isActive = true;

    [HideInInspector] public bool IsActive
    {
        get => _isActive;
        private set
        {
            if (_isActive == value) return;

            _isActive = value;
            onActiveStateChanged?.Invoke(_isActive);
        }
    }
    [HideInInspector] public UnityEvent<bool> onActiveStateChanged;
    [HideInInspector] public InteractionManager im;



    private void OnUsageUpdate()
    {

        if (TriggerAnimation && animatorSource != null && _isUsed)
        {
            Animator a = ResolveAnimator();
            if (a != null) a.SetTrigger("OnInteraction");
        }
        if (_isUsed)
        {
            onUsageCall?.Invoke();
            DisableInteraction();
        }
    }


    void Start()
    {
        OnUsageUpdate();
    }


    public void Interact() { IsUsed = true; }


    private Coroutine interactionCoroutine;

    public void DisableInteraction(float duration)
    {
        if (interactionCoroutine != null) StopCoroutine(interactionCoroutine);

        interactionCoroutine = StartCoroutine(DisableInteractionCoroutine(duration));
    }


    public void DisableInteraction()
    {
        if (interactionCoroutine != null) StopCoroutine(interactionCoroutine);
        IsActive = false;
    }


    private IEnumerator DisableInteractionCoroutine(float duration)
    {
        IsActive = false;

        yield return new WaitForSeconds(duration);

        IsActive = true;
        interactionCoroutine = null;
    }
}
