using UnityEngine;
using UnityEngine.InputSystem;

public class MirrorHoldIK : MonoBehaviour
{
    [SerializeField] Transform holdPoint;
    [SerializeField] ToolUsage toolUsage;
    [SerializeField] SuspicionManager suspicionManager;
    [SerializeField] InputActionAsset InputActions;
    [SerializeField] float suspicionPerSecond = 2f;
    [SerializeField] float raiseSpeed = 0.5f;

    private Animator animator;
    private InputAction lookAction;
    private float weight = 0f;

    void Awake()
    {
        animator = GetComponent<Animator>();
        lookAction = InputActions.FindAction("Interact", throwIfNotFound: true);
    }

    void Update()
    {
        bool holding = toolUsage.SelectedItemIndex == 0;
        bool raised = holding && lookAction.IsPressed() && !GameManager.IsOver;

        float target = raised ? 1f : 0f;
        weight = Mathf.MoveTowards(weight, target, raiseSpeed * Time.deltaTime);

        if (raised)
        {
            suspicionManager.increaseSuspicion(suspicionPerSecond * Time.deltaTime);
        }
    }

    void OnAnimatorIK(int layerIndex)
    {
        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, weight);
        animator.SetIKRotationWeight(AvatarIKGoal.RightHand, weight);
        animator.SetIKPosition(AvatarIKGoal.RightHand, holdPoint.position);
        animator.SetIKRotation(AvatarIKGoal.RightHand, holdPoint.rotation);
    }
}