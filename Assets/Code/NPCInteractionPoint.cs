using UnityEngine;

public enum ObjectInteractionType
{
    Cutlery,
    None
}

public class NPCInteractionPoint : MonoBehaviour
{
    [SerializeField] GameObject tamperEffectObject;
    [field: SerializeField] ObjectInteractionType objectType { get; set; }
    private bool _isTampered = false;
    public bool IsTampered
    {
        get => _isTampered;
        private set
        {
            if (_isTampered == value) return;
            _isTampered = value;
            OnTamperUpdate();
        }
    }

    private void OnTamperUpdate()
    {
        if(tamperEffectObject != null)
        {
            tamperEffectObject.SetActive(_isTampered);
        }
    }


    void Start()
    {
        OnTamperUpdate();
    }


    public void Tamper() { IsTampered = true; }
}