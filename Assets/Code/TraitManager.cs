using UnityEngine;

public class TraitManager : MonoBehaviour
{
    [SerializeField] bool isVampire = false;
    public bool getIsVampire() { return isVampire; }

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

    void Start()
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
}
