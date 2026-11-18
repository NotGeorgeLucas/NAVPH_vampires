using UnityEngine;

public class TraitManager : MonoBehaviour
{
    [SerializeField] bool isVampire = false;
    public bool getIsVampire() { return isVampire; }

    [Header("Fangs")]
    [SerializeField] bool hasFangs = false;
    [SerializeField] GameObject Fangs;

    void Start()
    {
        // Vamp should have all properties
        if (isVampire)
        {
            hasFangs = true;
        }

        // Enable or disable all objects tied to a trait
        if (Fangs != null)
        {
            if (hasFangs)
            {
                Fangs.SetActive(true);
            } else
            {
                Fangs.SetActive(false);
            }
        } 
    }
}
