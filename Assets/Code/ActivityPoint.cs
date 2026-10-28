using System;
using UnityEngine;

public class ActivityPoint : MonoBehaviour
{
    [SerializeField] float activityDuration = 1;
    [SerializeField] int NPC_AnimationID = -1;

    public float getActivityDuration()
    {
        return activityDuration;
    }

    public int getNPC_AnimationID(bool isSuspicious)
    {
        return NPC_AnimationID;
    }
}
