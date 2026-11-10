using System.Collections.Generic;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] Transform cameraLookSource;
    [SerializeField] Transform cameraLookTarget;
    private Dictionary<EntityId, (InteractionIndicator ind, ObjectInteractionType type)> loadedInteractionPoints = new();

    private ObjectInteractionType _interactionType = ObjectInteractionType.None;
    [HideInInspector] public ObjectInteractionType interactionType {
        get => _interactionType;
        
        set
        {
            if (value == _interactionType) return;
            _interactionType = value;
            onInteractionTypeChange();
        }
    }


    void OnTriggerEnter(Collider other)
    {
        InteractionIndicator indicator = other.GetComponent<InteractionIndicator>();
        if (indicator != null)
        {
            EntityId id = indicator.gameObject.GetEntityId();
            ObjectInteractionType type = indicator.interactionType;

            loadedInteractionPoints[id] = (indicator, type);
            if (type == interactionType) { indicator.Activate(); }
            else { indicator.Deactivate(); }
        }
    }


    void OnTriggerExit(Collider other)
    {
        InteractionIndicator indicator = other.GetComponent<InteractionIndicator>();
        if (indicator != null)
        {
            EntityId id = indicator.gameObject.GetEntityId();
            loadedInteractionPoints.Remove(id);
            indicator.Deactivate();
        }
    }


    void Start()
    {
        onInteractionTypeChange();
    }


    private void onInteractionTypeChange()
    {
        foreach(var indicator in loadedInteractionPoints.Values)
        {
            // Special case: can kill with no held tools
            if (indicator.type == ObjectInteractionType.Kill && interactionType == ObjectInteractionType.None) { indicator.ind.Activate(); }
            
            if (indicator.type == interactionType) { indicator.ind.Activate(); }
            else { indicator.ind.Deactivate(); }
        }
    }


    private InteractionIndicator lookedAtObject = null;
    void FixedUpdate()
    {
        List<InteractionIndicator> possibleInteractions = new();
        foreach(var indicator in loadedInteractionPoints.Values)
        {
            if (indicator.type == interactionType)
            {
                possibleInteractions.Add(indicator.ind);
            }
        }

        if (possibleInteractions.Count > 0)
        {
            Vector3 camLookVector = (cameraLookTarget.position - cameraLookSource.position).normalized;
            InteractionIndicator bestCandidate = null;
            float bestCandidateValue = float.MinValue;
            foreach(var indicator in possibleInteractions)
            {
                Vector3 camObjectVector = (indicator.transform.position - cameraLookSource.position).normalized;
                float dot = Vector3.Dot(camLookVector, camObjectVector);

                if (dot > bestCandidateValue)
                {
                    bestCandidateValue = dot;
                    bestCandidate = indicator;
                }
            }

            if (bestCandidate != null)
            {
                lookedAtObject = bestCandidate;
                lookedAtObject.SetMainLookObject();
                possibleInteractions.Remove(bestCandidate);
                foreach(var indicator in possibleInteractions)
                {
                    indicator.SetNonMainLookObject();
                }
            }
        } else
        {
            lookedAtObject = null;
        }
    }


    public void AttemptToolUse()
    {
        if (lookedAtObject != null)
        {
            lookedAtObject.UseInteractionPoint();
        }
    }
}
