using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPCMoveController : MonoBehaviour
{

    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform[] ActivityPoints;
    [SerializeField] Animator animator;
    [SerializeField] TraitManager traitManager;
    [SerializeField] GameObject interactionEffect;

    private bool isDead = false;
    private int ActivityIndex = 0;
    void Start()
    {
        if (ActivityPoints.Length > 0)
        {
            StartMovement();
        }
    }


    private IEnumerator WaitForActivity(float t)
    {
        yield return new WaitForSeconds(t); 
        isReadyToMove = true;
    }


    private void StartMovement()
    {
        if (isDead) return;

        agent.SetDestination(ActivityPoints[ActivityIndex].position);
        isMoving = true;
        isReadyToMove = false;


        animator.SetInteger("ActivityAnimID", 0);
        animator.SetBool("isWalking", true);
    }


    private void onMovementStop()
    {
        GameObject ActivityObject = ActivityPoints[ActivityIndex].gameObject;

        Debug.Log(gameObject.name + " Arrived at " + ActivityObject.name);

        ActivityPoint ap = ActivityObject.GetComponent<ActivityPoint>();
        if (ap != null)
        {
            animator.SetBool("isWalking", false);
            int animID = ap.getNPC_AnimationID(traitManager.getIsVampire());
            if (animID != -1)
            {
                animator.SetInteger("ActivityAnimID", animID);
                animator.SetTrigger("ActivityStart");
                Debug.Log(gameObject.name + " animation set to " + animID.ToString());
            }
            float waitTime = ap.getActivityDuration(traitManager.getIsVampire());
            Debug.Log(gameObject.name + " scheduled to wait for " + waitTime.ToString() + " seconds");
            StartCoroutine(WaitForActivity(waitTime));
        } else
        {
            Debug.Log("No wait found at current activity point, skipping wait");
            isReadyToMove = true;
        }

        if (ActivityPoints.Length > 1)
        {
            // Cycle through activity points
            ActivityIndex++;
            if (ActivityIndex >= ActivityPoints.Length)
            {
                ActivityIndex = 0;
            }
            
        }
    }


    private bool isMoving = false;
    private bool isReadyToMove = true;
    void Update()
    {
        // Only act once the agent has finished its current path
        if (isMoving)
        {
            // Check for arrival while travelling
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                isMoving = false;
                onMovementStop();
            }
        }
        else if (isReadyToMove && ActivityPoints.Length > 0)
        {
            // Done waiting, head to the next point
            StartMovement();
        }
    }


    public void Kill()
    {
        isDead = true;
        agent.isStopped = true;
        interactionEffect.SetActive(false);
        Debug.Log("I killed em, yeah");
    }
}