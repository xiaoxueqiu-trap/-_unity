using UnityEngine;
using UnityEngine.Rendering;

public class MaskAllChildren : MonoBehaviour
{
    private SpriteMask mask;
    void Start()
    {
        mask = transform.GetChild(0).GetComponent<SpriteMask>();

        // 3. 为所有子物体设置渲染器属性
        SetupChildrenRenderers();
    }

    void SetupChildrenRenderers()
    {
        // 获取所有子物体的 Renderer 组件
        Renderer[] childRenderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in childRenderers)
        {
            // 跳过遮罩物体本身
            if (renderer.gameObject == mask) continue;

            // 为 SpriteRenderer 设置
            SpriteRenderer spriteRenderer = renderer as SpriteRenderer;
            if (spriteRenderer != null)
            {
                spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                continue;
            }

            // 为 TextMeshPro 设置（2D模式）
            TMPro.TextMeshPro tmp = renderer.GetComponent<TMPro.TextMeshPro>();
            if (tmp != null)
            {
                // 为 TextMeshPro 创建支持遮罩的材质
                SetupTMPForMask(tmp);
            }

            // 为其他 Renderer 添加支持遮罩的材质
            SetupGenericRendererForMask(renderer);
        }
    }

    void SetupTMPForMask(TMPro.TextMeshPro tmp)
    {
        // 获取现有材质
        Material mat = tmp.fontMaterial;


        // 设置模板参数
        mat.SetInt("_Stencil", 1);
        mat.SetInt("_StencilComp", 3); // Equal
        mat.SetInt("_StencilOp", 0);   // Keep

    }

    void SetupGenericRendererForMask(Renderer renderer)
    {
        // 创建支持遮罩的材质
        Material originalMat = renderer.sharedMaterial;
        Material maskedMat = new Material(originalMat);

        // 设置模板测试
        maskedMat.SetInt("_StencilRef", 1);
        maskedMat.EnableKeyword("_STENCIL_TEST");

        renderer.material = maskedMat;
    }
}