using System.Collections.Generic;
using UnityEngine;

public class PlateController : MonoBehaviour
{
    [SerializeField] List<GameObject> tamperEffectEnable;
    [SerializeField] List<GameObject> tamperEffectDisable;

    public void OnUsage()
    {
        if (tamperEffectDisable != null)
        {
            foreach (var obj in tamperEffectDisable)
            {
                if (obj) obj.SetActive(false);
            }
        }
        if (tamperEffectEnable != null)
        {
            foreach (var obj in tamperEffectEnable)
            {
                if (obj) obj.SetActive(true);
            }
        }
    }
}