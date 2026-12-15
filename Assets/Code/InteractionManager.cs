using System.Collections.Generic;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] PlayerController controller;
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

    [Header("Gameplay Options")]
    [SerializeField] float GarlicCloudDistance = 1.3f;

    [Header("Config")]
    [SerializeField] GameObject GarlicCloud;


    private bool IsUsable(ObjectInteractionType indicatorType)
    {
        return indicatorType == interactionType
            || (indicatorType == ObjectInteractionType.Kill && interactionType == ObjectInteractionType.None);
    }


    void OnTriggerEnter(Collider other)
    {
        InteractionIndicator indicator = other.GetComponent<InteractionIndicator>();
        if (indicator != null)
        {
            EntityId id = indicator.gameObject.GetEntityId();
            ObjectInteractionType type = indicator.interactionType;

            loadedInteractionPoints[id] = (indicator, type);
            if (IsUsable(type)) { indicator.Activate(this); }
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


    public void OnTriggerAppear(Collider c) {OnTriggerEnter(c);}
    public void OnTriggerDisappear(Collider c) {OnTriggerExit(c);}


    void Start()
    {
        onInteractionTypeChange();
    }


    private void onInteractionTypeChange()
    {
        foreach (var indicator in loadedInteractionPoints.Values)
        {
            if (IsUsable(indicator.type)) { indicator.ind.Activate(this); }
            else { indicator.ind.Deactivate(); }
        }
    }


    private InteractionIndicator lookedAtObject = null;
    void Update()
    {
        List<InteractionIndicator> possibleInteractions = new();
        foreach (var indicator in loadedInteractionPoints.Values)
        {
            if (IsUsable(indicator.type))
            {
                possibleInteractions.Add(indicator.ind);
            }
        }

        if (possibleInteractions.Count > 0)
        {
            Vector3 camLookVector = (controller.GetActiveCameraLookPos().position - controller.GetActiveCameraPos().position).normalized;
            InteractionIndicator bestCandidate = null;
            float bestCandidateValue = float.MinValue;
            foreach(var indicator in possibleInteractions)
            {
                Vector3 camObjectVector = (indicator.transform.position - controller.GetActiveCameraPos().position).normalized;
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


    public bool AttemptToolUse()
    {
        if (interactionType == ObjectInteractionType.GarlicPerfume)
	    {
            Vector3 position = gameObject.transform.position + (gameObject.transform.forward * GarlicCloudDistance);
            Instantiate(GarlicCloud, position, Quaternion.identity);
            return true;
        }
        else if (lookedAtObject != null)
        {
            lookedAtObject.UseInteractionPoint();
            return true;
        }
        return false;
    }
}
