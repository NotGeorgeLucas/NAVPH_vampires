using UnityEngine;

public class ModelSwitcher : MonoBehaviour
{
    [SerializeField] GameObject baseModel;
    [SerializeField] bool hideBaseModel;
    [SerializeField] GameObject showModel;


    public void Switch()
    {
        if (hideBaseModel && baseModel != null)
        {
            baseModel.SetActive(false);
        }
        if (showModel != null)
        {
           showModel.SetActive(true);    
        }
    }
}
