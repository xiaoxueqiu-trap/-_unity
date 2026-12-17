using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_background_controller : UnitScript
{
    //时停：背景降饱和（背景材质已换成 mat_hunse）
    private MaterialPropertyBlock _bgBlock;
    public SpriteRenderer _bgRenderer;
    [Header("是否是水")]
    public bool is_water = false;
    [Header("播放器，没有不放")]
    public Animator animator;

    [Header("动画名称")] public string anim_name;
    [Header("水面整体色调")]
    public Color baseColor = Color.white;                       // 整体色调（_BaseColor）
    public Color waterColor = new Color(0.2f, 0.55f, 0.85f, 1f); // 水体颜色（_WaterColor）
    public float waterColorStrength = 0.3f;                     // 水色混合强度（_WaterColorStrength）

    [Header("扰动 / 水波扭曲")]
    public Texture distortTex;                                  // 扰动图（可留空）（_DistortTex）
    public float distortStrength = 0.03f;                       // 扭曲强度（_DistortStrength）
    public float distortTiling = 3f;                            // 扰动密度（_DistortTiling）
    public float distortTexWeight = 0f;                         // 扰动图权重（_DistortTexWeight）
    public Vector2 scrollA = new Vector2(0.03f, 0.02f);         // A 层滚动（_ScrollA）
    public Vector2 scrollB = new Vector2(-0.025f, 0.03f);       // B 层滚动（_ScrollB）

    [Header("边缘 Alpha")]
    public float edgeAlphaRemap = 0f;                           // 边缘 Alpha 重映射（_EdgeAlphaRemap）

    [Header("波光高光")]
    public bool causticEnabled = true;                          // 是否启用波光
    public float causticScale = 8f;                             // 波光密度（_CausticScale）
    public float causticSpeed = 0.6f;                           // 波光速度（_CausticSpeed）
    public float causticIntensity = 0.25f;                      // 波光强度（_CausticIntensity）
    // Start is called before the first frame update
    private void Awake()
    {
        _bgBlock = new MaterialPropertyBlock();
        if(animator)
            animator.Play(anim_name);
    }

    // Update is called once per frame
    void Update()
    {
        //时停：背景降饱和
        if (_bgRenderer != null)
        {
            _bgRenderer.GetPropertyBlock(_bgBlock);
            bool gray = global.is_shiting > 0;
            _bgBlock.SetFloat("_isGray", gray ? 1f : 0f);
            if (gray)
            {
                _bgBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                _bgBlock.SetFloat("_Grayscale", 1f);
                _bgBlock.SetFloat("GrayIntensity", 1f);
                _bgBlock.SetFloat("_RValue", 0.299f);
                _bgBlock.SetFloat("_GValue", 0.587f);
                _bgBlock.SetFloat("_BValue", 0.114f);
            }
            _bgRenderer.SetPropertyBlock(_bgBlock);
        }
    }
    private Material _mat;

    protected override void On_Start_Init()
    {
        // 获取实例化材质，只会修改当前 Sprite 的 Shader 参数
        _mat = _bgRenderer.material;
        Apply();
    }

    public void Apply()
    {
        if (_mat == null || !is_water) return;

        // 注意：这里不修改 _MainTex，它由 _bgRenderer 自动提供 Sprite 的图
        _mat.SetColor("_BaseColor", baseColor);
        _mat.SetColor("_WaterColor", waterColor);
        _mat.SetFloat("_WaterColorStrength", waterColorStrength);

        if (distortTex != null) 
            _mat.SetTexture("_DistortTex", distortTex);
        else 
            _mat.SetTexture("_DistortTex", null); // 为空则使用 Shader 默认的 gray
            
        _mat.SetFloat("_DistortStrength", distortStrength);
        _mat.SetFloat("_DistortTiling", distortTiling);
        _mat.SetFloat("_DistortTexWeight", distortTexWeight);
        _mat.SetVector("_ScrollA", scrollA);
        _mat.SetVector("_ScrollB", scrollB);

        _mat.SetFloat("_EdgeAlphaRemap", edgeAlphaRemap);

        _mat.SetFloat("_CausticScale", causticScale);
        _mat.SetFloat("_CausticSpeed", causticSpeed);
        _mat.SetFloat("_CausticIntensity", causticIntensity);

        // 波光开关：必须同时修改 Float 和 Keyword
        _mat.SetFloat("_CausticEnabled", causticEnabled ? 1f : 0f);
        if (causticEnabled) 
            _mat.EnableKeyword("_CAUSTIC_ON");
        else 
            _mat.DisableKeyword("_CAUSTIC_ON");
    }

    // 让你在 Unity 面板里拖拽参数时，立刻能在 Scene 视图看到效果
    private void OnValidate()
    {
        if (Application.isPlaying && _bgRenderer != null && is_water)
        {
            if (_mat == null) 
                _mat = _bgRenderer.material;
            Apply();
        }
    }
}
