using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LensEffectManager : MonoBehaviour
{
    [Header("镜头设置")]
    public GameObject lensObject; // 你的镜头模型（如一个Quad）
    public Material lensMaskMaterial; // 第一步创建的LensMaskMat
    [Range(0.1f, 5f)]
    public float lensRadius = 1f;

    [Header("渲染设置")]
    public LayerMask captureLayers = -1; // 要捕捉的层级
    public int renderTextureResolution = 512;

    private Camera lensCamera;
    private RenderTexture lensRT;
    private Material lensEffectMaterialInstance;
    private static readonly int s_RenderTexID = Shader.PropertyToID("_LensSceneTex");

    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        // 1. 查找或创建镜头相机
        lensCamera = GetComponentInChildren<Camera>();
        if (lensCamera == null)
        {
            GameObject camObj = new GameObject("LensCaptureCamera");
            camObj.transform.SetParent(transform);
            camObj.transform.localPosition = new Vector3(0, 0, -10);
            lensCamera = camObj.AddComponent<Camera>();
        }

        SetupLensCamera();

        // 2. 创建Render Texture
        lensRT = new RenderTexture(renderTextureResolution, renderTextureResolution, 16, RenderTextureFormat.ARGB32);
        lensRT.Create();
        lensCamera.targetTexture = lensRT;

        // 3. 为镜头物体创建材质实例并传递纹理
        if (lensObject != null && lensMaskMaterial != null)
        {
            Renderer lensRenderer = lensObject.GetComponent<Renderer>();
            if (lensRenderer != null)
            {
                lensEffectMaterialInstance = new Material(lensMaskMaterial);
                lensRenderer.material = lensEffectMaterialInstance;
                lensEffectMaterialInstance.SetTexture(s_RenderTexID, lensRT);
                lensEffectMaterialInstance.SetFloat("_Radius", lensRadius);
            }
        }
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    void SetupLensCamera()
    {
        lensCamera.orthographic = true;
        lensCamera.orthographicSize = lensRadius;
        lensCamera.clearFlags = CameraClearFlags.SolidColor;
        lensCamera.backgroundColor = new Color(0, 0, 0, 0);
        lensCamera.cullingMask = captureLayers;
        lensCamera.depth = GetComponent<Camera>().depth - 1; // 确保在主相机之前渲染
    }

    void LateUpdate()
    {
        if (lensCamera == null || lensRT == null) return;

        // 使镜头相机与镜头物体的位置和大小同步
        if (lensObject != null)
        {
            lensCamera.transform.position = lensObject.transform.position + Vector3.back * 10;
            lensCamera.orthographicSize = lensRadius * lensObject.transform.lossyScale.y;
        }

        // 手动渲染一帧到RenderTexture
        lensCamera.Render();
    }

    void OnDestroy()
    {
        if (lensRT != null) lensRT.Release();
    }
}