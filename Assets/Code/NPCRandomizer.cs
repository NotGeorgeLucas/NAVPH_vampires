using UnityEngine;


// Have you used random.choice() in python? Yeah it's that. Works for arrays[] only
public static class RandomExt
{
    public static T Choice<T>(this T[] array)
    {
        if (array == null || array.Length == 0)
            throw new System.ArgumentException("Cannot pick from an empty array.");
        return array[Random.Range(0, array.Length)];
    }

}


public class NPCRandomizer : MonoBehaviour
{
    [SerializeField] GameObject[] NPCs;
    [SerializeField] Texture2D[] Faces;
    [SerializeField] GameObject[] genericBaseModels;
    [SerializeField] GameObject[] maidBaseModels;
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
                    model = Instantiate(RandomExt.Choice(genericBaseModels), npc.transform);
                    break;
                case NPCType.Maid:
                    model = Instantiate(RandomExt.Choice(maidBaseModels), npc.transform);
                    break;
                default:
                    model = Instantiate(RandomExt.Choice(genericBaseModels), npc.transform);
                    break;
            }

            NPCRandomizerInferface ri = model.GetComponent<NPCRandomizerInferface>();

            ri.SetFace(RandomExt.Choice(Faces));
        }
    }
}
