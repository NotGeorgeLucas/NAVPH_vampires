using UnityEngine;

public class ActivityPoint : MonoBehaviour
{
    [SerializeField] float activityDuration = 1;

    public float getActivityDuration()
    {
        return activityDuration;
    }
}
