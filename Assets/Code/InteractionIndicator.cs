using UnityEngine;

public class InteractionIndicator : MonoBehaviour
{
    [SerializeField] GameObject interactionIndicator;
    private NPCInteractionPoint _interactionPoint;
    private NPCInteractionPoint interactionPoint()
    {
        if (_interactionPoint != null) return _interactionPoint;
        _interactionPoint = GetComponentInParent<NPCInteractionPoint>();
        return _interactionPoint;
    }
    [SerializeField] GameObject NonMainLookIndicator;
    [SerializeField] GameObject MainLookIndicator;
    private Collider _col = null;
    private Collider col()
    {
        if (_col == null)
        {
            _col = GetComponent<Collider>();
        }
        return _col;
    }
    public ObjectInteractionType interactionType { get; private set; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionType = interactionPoint().InteractionType;
        SetNonMainLookObject();
        interactionIndicator.SetActive(false);
        interactionPoint().onActiveStateChanged.AddListener(OnInteractionStateChanged);
    }


    private void OnInteractionStateChanged(bool active)
    {
        if (active)
        {
            col().enabled = true;
            if (interactionPoint().im)
            {
                interactionPoint().im.OnTriggerAppear(col());
            }
        } else
        {
            col().enabled = false;
            if (interactionPoint().im)
            {
                interactionPoint().im.OnTriggerDisappear(col());
            }
        }
    }


    public void Activate(InteractionManager im)
    {
        interactionIndicator.SetActive(true);
        interactionPoint().im = im;
    }


    public void Deactivate()
    {
        interactionIndicator.SetActive(false);
        interactionPoint().im = null;
    }


    public void SetMainLookObject()
    {        
        NonMainLookIndicator.SetActive(false);
        MainLookIndicator.SetActive(true);
    }


    public void SetNonMainLookObject()
    {
        NonMainLookIndicator.SetActive(true);
        MainLookIndicator.SetActive(false);
    }


    public void UseInteractionPoint()
    {
        interactionPoint().Interact();
    }
}
