using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // void Start()
    // {
        
    // }

    [SerializeField] int speed = 20;

    private float directionForward = 0;
    private float directionSides = 0;
    // Update is called once per frame
    void Update()
    {
        directionForward = Input.GetAxis("Vertical");
        directionSides = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        transform.position = transform.position + transform.forward * speed * directionForward * Time.fixedDeltaTime;
        transform.position = transform.position + transform.right * speed * directionSides * Time.fixedDeltaTime;
    }
}
