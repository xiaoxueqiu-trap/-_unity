using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RadialBlurDemo : MonoBehaviour
{
    public RadialBlurURP radialBlurFeature;
    public Camera mainCamera;
    public Transform followTarget;

    [Header("效果控制")]
    [Range(0, 1)] public float centerX = 0.5f;
    [Range(0, 1)] public float centerY = 0.5f;
    [Range(0, 0.5f)] public float blurStrength = 0.05f;

    private bool isActive = true;
    private float originalStrength;

    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        // 保存原始强度
        if (radialBlurFeature != null)
        {
            originalStrength = radialBlurFeature.settings.blurStrength;
        }
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    void Update()
    {
        // 按1键：设置模糊中心到左上角
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SetBlurCenter(0.1f, 0.1f);
        }

        // 按2键：设置模糊中心到中心
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SetBlurCenter(0.5f, 0.5f);
        }

        // 按3键：设置模糊中心到右下角
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetBlurCenter(0.9f, 0.9f);
        }

        // 按+键：增加模糊强度
        if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.Plus))
        {
            IncreaseBlurStrength(0.01f);
        }

        // 按-键：减少模糊强度
        if (Input.GetKeyDown(KeyCode.Minus))
        {
            DecreaseBlurStrength(0.01f);
        }

        // 按空格键：开关效果
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToggleEffect();
        }

        // 按F键：跟随物体
        if (Input.GetKeyDown(KeyCode.F))
        {
            StartFollowTarget(followTarget);
        }
    }

    // 设置模糊中心
    public void SetBlurCenter(float x, float y)
    {
        if (radialBlurFeature != null)
        {
            radialBlurFeature.settings.centerX = Mathf.Clamp01(x);
            radialBlurFeature.settings.centerY = Mathf.Clamp01(y);
            Debug.Log($"设置模糊中心: ({x:F2}, {y:F2})");
        }
    }

    // 增加模糊强度
    public void IncreaseBlurStrength(float amount)
    {
        if (radialBlurFeature != null)
        {
            radialBlurFeature.settings.blurStrength =
                Mathf.Min(radialBlurFeature.settings.blurStrength + amount, 0.5f);
            Debug.Log($"当前模糊强度: {radialBlurFeature.settings.blurStrength:F3}");
        }
    }

    // 减少模糊强度
    public void DecreaseBlurStrength(float amount)
    {
        if (radialBlurFeature != null)
        {
            radialBlurFeature.settings.blurStrength =
                Mathf.Max(radialBlurFeature.settings.blurStrength - amount, 0);
            Debug.Log($"当前模糊强度: {radialBlurFeature.settings.blurStrength:F3}");
        }
    }

    // 开关效果
    public void ToggleEffect()
    {
        if (radialBlurFeature != null)
        {
            isActive = !isActive;
            radialBlurFeature.SetActive(isActive);
            Debug.Log($"径向模糊效果: {(isActive ? "开启" : "关闭")}");
        }
    }

    // 临时禁用效果（比如过场动画时）
    public void TemporaryDisable(float duration)
    {
        if (radialBlurFeature != null)
        {
            StartCoroutine(TemporaryDisableCoroutine(duration));
        }
    }

    private System.Collections.IEnumerator TemporaryDisableCoroutine(float duration)
    {
        // 保存当前强度
        float currentStrength = radialBlurFeature.settings.blurStrength;

        // 设置为0（相当于禁用）
        radialBlurFeature.settings.blurStrength = 0;

        // 等待
        yield return new WaitForSeconds(duration);

        // 恢复
        radialBlurFeature.settings.blurStrength = currentStrength;
    }

    // 开始跟随目标
    public void StartFollowTarget(Transform target)
    {
        if (target != null && mainCamera != null)
        {
            StartCoroutine(FollowTargetCoroutine(target));
        }
    }

    private System.Collections.IEnumerator FollowTargetCoroutine(Transform target)
    {
        while (target != null)
        {
            Vector3 viewportPos = mainCamera.WorldToViewportPoint(target.position);

            if (radialBlurFeature != null)
            {
                radialBlurFeature.settings.centerX = Mathf.Clamp01(viewportPos.x);
                radialBlurFeature.settings.centerY = Mathf.Clamp01(viewportPos.y);
            }

            yield return null;
        }
    }
}
