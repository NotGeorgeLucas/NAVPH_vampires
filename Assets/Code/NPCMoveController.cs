using UnityEngine;
using UnityEngine.AI;

public class NPCMoveController : MonoBehaviour
{

    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform[] ActivityPoints;


    private int ActivityIndex = 0;
    void Start()
    {
        if (ActivityPoints.Length > 0)
        {
            agent.SetDestination(ActivityPoints[ActivityIndex].position);
        }
    }


    void Update()
    {
        // Only act once the agent has finished its current path
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (ActivityPoints.Length > 0)
            {
                // Pick the next point
                ActivityIndex++;
                if (ActivityIndex >= ActivityPoints.Length)
                {
                    ActivityIndex = 0;
                }

                agent.SetDestination(ActivityPoints[ActivityIndex].position);
            }
        }
    }
}