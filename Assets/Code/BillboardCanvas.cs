using UnityEngine;

public class BillboardCanvas : MonoBehaviour
{
    void LateUpdate()
    {
        transform.rotation = Quaternion.LookRotation(
            Camera.main.transform.forward,
            Camera.main.transform.up
        );
    }
}
