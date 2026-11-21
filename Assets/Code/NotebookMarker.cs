using TMPro;
using UnityEngine;

[DefaultExecutionOrder(1000)]
public class NotebookMarker : MonoBehaviour
{
    [SerializeField] Renderer Ball;
    [SerializeField] TMP_Text Number;

    public void Setup(Color color, string number)
    {
        Ball.material.color = color;
        Number.text = number;
    }

    void LateUpdate()
    {
        Vector3 cameraPos = Camera.main.transform.position;
        transform.rotation = Quaternion.LookRotation(transform.position - cameraPos);
    }
}