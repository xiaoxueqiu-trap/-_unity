using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RadialBlurURP : ScriptableRendererFeature
{
    [System.Serializable]
    public class RadialBlurSettings
    {
        public Material radialBlurMaterial;
        public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingTransparents;

        [Header("模糊中心点")]
        [Range(0, 1)] public float centerX = 0.5f;
        [Range(0, 1)] public float centerY = 0.5f;

        [Header("模糊强度")]
        [Range(0, 0.5f)] public float blurStrength = 0.05f;

        [Header("模糊宽度")]
        [Range(0, 2)] public float blurWidth = 1.0f;

        [Header("采样次数")]
        [Range(4, 16)] public int sampleCount = 8;

        [Header("圆形区域控制")]
        [Range(0, 0.5f)] public float blurRadius = 0.1f;
        [Range(0, 0.2f)] public float blurFeather = 0.05f;

        [Header("距离衰减")]
        [Range(0.1f, 1f)] public float maxBlurDistance = 0.5f;
    }

    public RadialBlurSettings settings = new RadialBlurSettings();
    private RadialBlurPass blurPass;

    public override void Create()
    {
        blurPass = new RadialBlurPass(settings);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (settings.radialBlurMaterial == null)
        {
            Debug.LogWarning("径向模糊材质未设置，请指定材质");
            return;
        }

        UpdateMaterialParameters();
        renderer.EnqueuePass(blurPass);
    }

    private void UpdateMaterialParameters()
    {
        if (settings.radialBlurMaterial != null)
        {
            settings.radialBlurMaterial.SetVector("_BlurCenter", new Vector4(settings.centerX, settings.centerY, 0, 0));
            settings.radialBlurMaterial.SetFloat("_BlurStrength", settings.blurStrength);
            settings.radialBlurMaterial.SetFloat("_BlurWidth", settings.blurWidth);
            settings.radialBlurMaterial.SetFloat("_SampleCount", settings.sampleCount);
            settings.radialBlurMaterial.SetFloat("_BlurRadius", settings.blurRadius);
            settings.radialBlurMaterial.SetFloat("_BlurFeather", settings.blurFeather);
            settings.radialBlurMaterial.SetFloat("_MaxBlurDistance", settings.maxBlurDistance);
        }
    }

    class RadialBlurPass : ScriptableRenderPass
    {
        private RadialBlurSettings settings;
        private RenderTargetIdentifier source;
        private int tempTextureID;

        public RadialBlurPass(RadialBlurSettings settings)
        {
            this.settings = settings;
            this.renderPassEvent = settings.renderPassEvent;
            this.tempTextureID = Shader.PropertyToID("_TempRadialBlurTexture");
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
            descriptor.depthBufferBits = 0;
            cmd.GetTemporaryRT(tempTextureID, descriptor, FilterMode.Bilinear);
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (settings.radialBlurMaterial == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get("RadialBlurURP");

            try
            {
                source = renderingData.cameraData.renderer.cameraColorTargetHandle;
                cmd.Blit(source, tempTextureID, settings.radialBlurMaterial);
                cmd.Blit(tempTextureID, source);
            }
            finally
            {
                context.ExecuteCommandBuffer(cmd);
                CommandBufferPool.Release(cmd);
            }
        }

        public override void OnCameraCleanup(CommandBuffer cmd)
        {
            cmd.ReleaseTemporaryRT(tempTextureID);
        }
    }
}