using UnityEngine;
using System.Collections.Generic;

// python-esque functions for choosing random array and list elements. Mostly just helpers in the code
public static class RandomExt
{
    // random.choice() for arrays[]
    public static T Choice<T>(this T[] array)
    {
        if (array == null || array.Length == 0)
            throw new System.ArgumentException("Cannot pick from an empty array.");
        return array[Random.Range(0, array.Length)];
    }

    // Same as above for Lists
    public static T Choice<T>(this List<T> list)
    {
        if (list == null || list.Count == 0)
            throw new System.ArgumentException("Cannot pick from an empty list.");
        return list[Random.Range(0, list.Count)];
    }

    // Picks a random element and removes it from the list
    public static T PopChoice<T>(this List<T> list)
    {
        if (list == null || list.Count == 0)
            throw new System.ArgumentException("Cannot pick from an empty list.");
        int idx = Random.Range(0, list.Count);
        T item = list[idx];
        list.RemoveAt(idx);
        return item;
    }
}


[DefaultExecutionOrder(-100)] // run early to avoid any bugs just in case
public class NPCRandomizer : MonoBehaviour
{
    [SerializeField] int vampireBudget = 1;
    [SerializeField] int redHerringBudget = 1;

    private List<GameObject> NPCs = new List<GameObject>();
    [SerializeField] Texture2D[] Faces;
    [SerializeField] GameObject[] genericFemBaseModels;
    [SerializeField] GameObject[] genericMascBaseModels;
    [SerializeField] GameObject[] maidBaseModels;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject npc in GameObject.FindGameObjectsWithTag("NPC"))
        {
            NPCs.Add(npc);
        }

        List<TraitManager> traitManagers = new List<TraitManager>();

        foreach (GameObject npc in NPCs)
        {

            NPCMoveController mc = npc.GetComponent<NPCMoveController>();
            GameObject model;
            switch (mc.type)
            {
                case NPCType.GenericFem:
                    model = Instantiate(RandomExt.Choice(genericFemBaseModels), npc.transform);
                    break;
                case NPCType.GenericMasc:
                    model = Instantiate(RandomExt.Choice(genericMascBaseModels), npc.transform);
                    break;
                case NPCType.Maid:
                    model = Instantiate(RandomExt.Choice(maidBaseModels), npc.transform);
                    break;
                default:
                    model = Instantiate(RandomExt.Choice(genericFemBaseModels), npc.transform);
                    break;
            }

            NPCRandomizerInferface ri = model.GetComponent<NPCRandomizerInferface>();
            TraitManager tm = model.GetComponent<TraitManager>();
            traitManagers.Add(tm);

            ri.SetClothes();
            ri.SetFace(RandomExt.Choice(Faces));
        }

        // Pick vampires, then red herrings
        List<TraitManager> available = new List<TraitManager>(traitManagers);

        for (int i = 0; i < vampireBudget && available.Count > 0; i++)
        {
            available.PopChoice().isVampire = true;
        }

        for (int i = 0; i < redHerringBudget && available.Count > 0; i++)
        {
            available.PopChoice().GiveRandomTells();
        }


        // Apply the traits at the end
        foreach (TraitManager tm in traitManagers)
            tm.ApplyTraits();
    }
}
