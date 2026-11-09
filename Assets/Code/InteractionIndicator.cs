using UnityEngine;

public class InteractionIndicator : MonoBehaviour
{
    [SerializeField] GameObject interactionIndicator;
    [SerializeField] NPCInteractionPoint interactionPoint;
    public ObjectInteractionType interactionType { get; private set; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionType = interactionPoint.objectType;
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
}
