using UnityEngine;

public class NPCRandomizer : MonoBehaviour
{
    [SerializeField] GameObject[] NPCs;
    [SerializeField] Texture2D[] Faces;
    [SerializeField] GameObject genericBaseModel;
    [SerializeField] GameObject maidBaseModel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject npc in NPCs)
        {
            TraitManager tm = npc.GetComponent<TraitManager>();

            NPCMoveController mc = npc.GetComponent<NPCMoveController>();
            GameObject model;
            switch (mc.type)
            {
                case NPCType.Generic:
                    model = Instantiate(genericBaseModel, npc.transform);
                    break;
                case NPCType.Maid:
                    model = Instantiate(maidBaseModel, npc.transform);
                    break;
                default:
                    model = Instantiate(genericBaseModel, npc.transform);
                    break;
            }

            NPCRandomizerInferface ri = model.GetComponent<NPCRandomizerInferface>();

            ri.SetFace(Faces[Random.Range(0, Faces.Length)]);
        }
    }
}
