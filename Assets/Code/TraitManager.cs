using UnityEngine;

public class TraitManager : MonoBehaviour
{
    [SerializeField] bool isVampire = false;

    [Header("Fangs")]
    [SerializeField] bool hasFangs = false;
    [SerializeField] GameObject Fangs;

    void Start()
    {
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
