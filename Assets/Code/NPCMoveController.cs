using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPCMoveController : MonoBehaviour, NPCInteractionPoint.IAnimatorProvider
{
    [field: SerializeField] public NPCType type {get; private set;} = NPCType.GenericFem;

    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform[] ActivityPoints;
    Animator _animator = null;
    Animator animator()
    {
        if (_animator != null)
        {
            return _animator;
        } else
        {
            _animator = GetComponentInChildren<Animator>();
            return _animator;
        }
    }

    private AudioSource _audioSource = null;
    private AudioSource audioSource()
    {
        if (_audioSource == null)
        {
            _audioSource = GetComponent<AudioSource>();
        }
        return _audioSource;
    }
    public Animator GetAnimator() => animator();

    private TraitManager _traitManager;
    private TraitManager traitManager()
    {
        if (_traitManager!=null) {return _traitManager;}
        else
        {
            _traitManager = GetComponentInChildren<TraitManager>();
            return _traitManager;
        }
    }
    [SerializeField] GameObject interactionEffect;
    [SerializeField] float deathAnimationDelay = 2f;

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


        animator().SetInteger("ActivityAnimID", 0);
        animator().SetBool("isWalking", true);
    }


    public void RotateToTarget(Quaternion targetRot, float duration)
    {
        StartCoroutine(RotateRoutine(targetRot, duration));
    }

    IEnumerator RotateRoutine(Quaternion targetRot, float duration)
    {
        Quaternion startRot = transform.rotation;

        if (duration <= 0f)
        {
            transform.rotation = targetRot;
            yield break;
        }

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
        transform.rotation = targetRot;
    }


    private float getRotationTargetAngle(Transform targetView)
    {
        return targetView.rotation.y - transform.rotation.y;
    }


    private void onMovementStop()
    {
        GameObject ActivityObject = ActivityPoints[ActivityIndex].gameObject;

        Debug.Log(gameObject.name + " Arrived at " + ActivityObject.name);

        ActivityPoint ap = ActivityObject.GetComponent<ActivityPoint>();
        if (ap != null)
        {
            animator().SetBool("isWalking", false);
            int animID = ap.getNPC_AnimationID(traitManager().isVampire);
            if (animID != -1)
            {
                Transform viewPoint = ap.getAnimationViewPoint();
                if (viewPoint != null)
                {
                    Vector3 dir = viewPoint.position - transform.position;
                    dir.y = 0f;

                    if (dir.sqrMagnitude > 0.0001f)
                    {
                        Quaternion targetRot = Quaternion.LookRotation(dir);
                        RotateToTarget(targetRot, 0.3f);
                    }
                }

                animator().SetInteger("ActivityAnimID", animID);
                animator().SetTrigger("ActivityStart");
                Debug.Log(gameObject.name + " animation set to " + animID.ToString());
            }
            float waitTime = ap.getActivityDuration(traitManager().isVampire);
            ap.MaybeDisableInteractionPoint(waitTime);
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

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Garlic Cloud" && traitManager().isVampire)
        {
            isMoving = false;
            isReadyToMove = false;
            agent.isStopped = true;
            animator().SetBool("isWalking", false);
            animator().SetInteger("ActivityAnimID", 3);
            animator().SetTrigger("ActivityStart");
            StartCoroutine(WaitForGarlicEnd());
        }
    }

    private IEnumerator WaitForGarlicEnd()
    {
        yield return WaitForActivity(5); 
        agent.isStopped = false;
    }

    public void Kill()
    {
        if (GameManager.IsOver) return;

        isDead = true;
        agent.isStopped = true;
        interactionEffect.SetActive(false);
        Debug.Log("I killed em, yeah");

        audioSource().PlayDelayed(0.5f);

        GameManager.EndGame(traitManager().isVampire ? GameResult.VampireKilled : GameResult.InnocentKilled, deathAnimationDelay);
    }
}
