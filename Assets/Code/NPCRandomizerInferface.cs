using UnityEngine;

public enum NPCType
{
    Generic,
    Maid
}

public class NPCRandomizerInferface : MonoBehaviour
{


    [SerializeField] Renderer headRenderer;

    // URP/HDRP Lit uses "_BaseMap"; Built-in Standard uses "_MainTex"
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    MaterialPropertyBlock block;
    public void SetFace(Texture2D tex)
    {
        block ??= new MaterialPropertyBlock();
        headRenderer.GetPropertyBlock(block, 0);
        block.SetTexture(BaseMap, tex);
        headRenderer.SetPropertyBlock(block, 0);
    }
}
