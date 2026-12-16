using UnityEngine;

public class ActivityPoint : MonoBehaviour
{
    [Header("Default")]
    [SerializeField] float activityDuration = 1;
    [SerializeField] int NPC_AnimationID = -1;


    [Header("Vampire, Tampered")]
    [SerializeField] float vampActivityDuration = 1;
    [SerializeField] int vampAnimationID = -1;

    [SerializeField] NPCInteractionPoint interactionPoint;

    public float getActivityDuration(bool isVampire)
    {
        if (isVampire)
        {
            if(interactionPoint && interactionPoint.IsUsed)
            {
                return vampActivityDuration;
            }
        }
        return activityDuration;
    }

    public int getNPC_AnimationID(bool isVampire)
    {
        if (isVampire)
        {
            if(interactionPoint && interactionPoint.IsUsed)
            {
                return vampAnimationID;
            }
        }
        return NPC_AnimationID;
    }


    public Transform getAnimationViewPoint()
    {
        if (interactionPoint)
        {
            return interactionPoint.transform;
        }
        return null;
    }


    public void MaybeDisableInteractionPoint(float duration)
    {
        if (interactionPoint)
        {
            interactionPoint.DisableInteraction(duration);
        }
    }
}
