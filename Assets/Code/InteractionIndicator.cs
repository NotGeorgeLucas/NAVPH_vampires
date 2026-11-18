using UnityEngine;

public class InteractionIndicator : MonoBehaviour
{
    [SerializeField] GameObject interactionIndicator;
    [SerializeField] NPCInteractionPoint interactionPoint;
    [SerializeField] GameObject NonMainLookIndicator;
    [SerializeField] GameObject MainLookIndicator;
    public ObjectInteractionType interactionType { get; private set; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionType = interactionPoint.InteractionType;
        SetNonMainLookObject();
        interactionIndicator.SetActive(false);
    }


    public void Activate()
    {
        interactionIndicator.SetActive(true);
    }


    public void Deactivate()
    {
        interactionIndicator.SetActive(false);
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
        interactionPoint.Interact();
    }
}
