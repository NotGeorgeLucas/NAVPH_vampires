using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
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
            if (indicator.type == interactionType) { indicator.ind.Activate(); }
            else { indicator.ind.Deactivate(); }
        }
    }
}
