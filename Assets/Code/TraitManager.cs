using UnityEngine;

public class TraitManager : MonoBehaviour
{
    public bool isVampire = false;

    [Header("Fangs")]
    public bool hasFangs = false;
    [SerializeField] GameObject FangsObj;
    [SerializeField] Transform FangsRoot;

    [Header("Head & Face")]
    public bool hasPaleSkin = false;
    public bool hasRedEyes = false;
    [SerializeField] Renderer headRenderer;
    [SerializeField] Material paleMat;
    [SerializeField] Texture2D redEyeTex;

    public void ApplyTraits()
    {
        // Vamp should have all properties
        if (isVampire)
        {
            hasFangs = true;
            hasPaleSkin = true;
            hasRedEyes = true;
        }

        if (hasFangs)
        {
            Instantiate(FangsObj, FangsRoot);
        } 
        if (hasRedEyes)
        {
            SetFace(redEyeTex);
        }

        if (hasPaleSkin)
        {
            headRenderer.material = paleMat;
        }
    }


    MaterialPropertyBlock block;
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
    private void SetFace(Texture2D tex)
    {
        block ??= new MaterialPropertyBlock();
        headRenderer.GetPropertyBlock(block, 0);
        block.SetTexture(BaseMap, tex);
        headRenderer.SetPropertyBlock(block, 0);
    }


    // Gives 2-3 of the 3 vampire tells, without setting isVampire
    public void GiveRandomTells()
    {
        int tellCount = Random.Range(2, 4); // 2 or 3
        int skipped = Random.Range(0, 3);   // only used when tellCount == 2 - this is the trait we skip

        for (int i = 0; i < 3; i++)
        {
            if (tellCount == 2 && i == skipped) continue;

            switch (i)
            {
                case 0: hasFangs = true; break;
                case 1: hasPaleSkin = true; break;
                case 2: hasRedEyes = true; break;
            }
        }
    }
}
