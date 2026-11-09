using UnityEngine;

public class InteractionIndicator : MonoBehaviour
{
    [SerializeField] GameObject interactionIndicator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionIndicator.SetActive(false);
    }


    void OnTriggerEnter(Collider other)
    {
        interactionIndicator.SetActive(true);
    }


    void OnTriggerExit(Collider other)
    {
        interactionIndicator.SetActive(false);
    }
}
