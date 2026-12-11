using UnityEngine;

public class CandleRandomizer : MonoBehaviour
{
    [SerializeField] GameObject[] CandleVariants;
    [SerializeField] Transform CandleOrigin;
    [SerializeField] GameObject GarlicCloud;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(RandomExt.Choice(CandleVariants),CandleOrigin.position, CandleOrigin.rotation);
    }


    public void ReleaseCloud()
    {
        Instantiate(GarlicCloud, transform.position, Quaternion.identity);
    }
}
