using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class IconInteractionDisplay : MonoBehaviour
{
    private InputAction triggerAction;
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] string InputName;
    [SerializeField] bool isHoldMode = false;
    private float currImageFill = 0f;

    private Image img;
    void Awake()
    {
        img = GetComponent<Image>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        img.fillMethod = Image.FillMethod.Radial360;
        img.fillAmount = 0f;
        triggerAction = InputActions.FindAction(InputName);
    }


    void OnDisable()
    {
        img.fillAmount = 0f;
    }


    // Setting isHoldMode to false turned out useless because the buttons in our case disappear afterwards either way...
    // Oh well, this is being written a day before the deadline so fuck it, we ball!
    void Update()
    {
        if (triggerAction.IsPressed())
        {
            if (!isHoldMode)
            {
                img.fillAmount = 1f;
            } else
            {
                currImageFill += Time.deltaTime;
                img.fillAmount = currImageFill;
            }
        }
        if (triggerAction.WasReleasedThisFrame())
        {
            img.fillAmount = 0f;
            currImageFill = 0f;
        }
    }
}
