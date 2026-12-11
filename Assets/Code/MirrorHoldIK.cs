using UnityEngine;

public class MirrorHoldIK : MonoBehaviour
{
    [SerializeField] Transform holdPoint;
    [SerializeField] ToolUsage toolUsage;
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void OnAnimatorIK(int layerIndex)
    {
        bool holding = toolUsage.SelectedItemIndex == 0;
        float weight = holding ? 1f : 0f;

        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, weight);
        animator.SetIKRotationWeight(AvatarIKGoal.RightHand, weight);

        if (holding)
        {
            animator.SetIKPosition(AvatarIKGoal.RightHand, holdPoint.position);
            animator.SetIKRotation(AvatarIKGoal.RightHand, holdPoint.rotation);
        }
    }
}