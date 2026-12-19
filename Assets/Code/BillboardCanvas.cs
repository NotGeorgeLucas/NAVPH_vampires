using UnityEngine;

public class BillboardCanvas : MonoBehaviour
{
    private EntityId cameraId;
    private Canvas cnv;

    void Awake()
    {
        cnv = GetComponent<Canvas>();
    }

    void LateUpdate()
    {
        EntityId newCameraId = Camera.main.gameObject.GetEntityId();
        if (newCameraId != cameraId)
        {
            cnv.worldCamera = Camera.main;
            cameraId = newCameraId;
        }
        transform.rotation = Quaternion.LookRotation(
            Camera.main.transform.forward,
            Camera.main.transform.up
        );
    }
}
