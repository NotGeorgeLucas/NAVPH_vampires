using UnityEngine;

public enum NPCType
{
    GenericFem,
    GenericMasc,
    Maid
}



public class NPCRandomizerInferface : MonoBehaviour
{


    [SerializeField] Renderer HeadRenderer;
    [SerializeField] Renderer MainClothesRenderer;
    [SerializeField] Renderer SleeveRenderer;
    [SerializeField] Renderer HairRenderer;
    [SerializeField] Texture2D[] MainTex;
    [SerializeField] Texture2D[] SleeveTex;
    [SerializeField] Texture2D[] FaceTex;
    [SerializeField] Texture2D[] HairTex;
    [HideInInspector] public int ClothesVariantID {get; private set;} = -1; 

    // URP/HDRP Lit uses "_BaseMap"; Built-in Standard uses "_MainTex"
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    public void SetFace()
    {
        Texture2D tex = RandomExt.Choice(FaceTex);
        HeadRenderer.material.mainTexture = tex;
    }


    public void SetHair()
    {
        Texture2D tex = RandomExt.Choice(HairTex);
        HairRenderer.material.mainTexture = tex;
    }


    private void SetMainBody(int texID)
    {
        MainClothesRenderer.material.mainTexture = MainTex[texID];
        // MainClothesRenderer.material.color = Color.white;
    }

    private void SetSleeves(int texID)
    {
        SleeveRenderer.material.mainTexture = SleeveTex[texID];
        // SleeveRenderer.material.color = Color.white;
    }


    public void SetClothes()
    {
        int maxClothesSize = Mathf.Min(MainTex.Length, SleeveTex.Length);

        ClothesVariantID = Random.Range(0, maxClothesSize);
        SetMainBody(ClothesVariantID);
        SetSleeves(ClothesVariantID);
    }
}
