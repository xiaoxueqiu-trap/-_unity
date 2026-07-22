using UnityEngine;

public class SimpleMotionBlurController : MonoBehaviour
{
    [Header("模糊设置")]
    public float blurDuration = 0.3f;        // 模糊持续时间
    public float maxBlurAmount = 0.7f;        // 最大模糊强度
    [Range(2, 8)]
    public int blurSamples = 5;                // 采样数量

    [Header("方向设置")]
    public bool flipWithSprite = true;         // 是否跟随Sprite翻转

    [Header("测试")]
    public KeyCode testKey = KeyCode.Space;    // 测试按键

    private SpriteRenderer spriteRenderer;
    private Material material;
    private bool isBlurring = false;
    private float blurTimer = 0f;
    private Vector2 moveDirection;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("需要SpriteRenderer组件！");
            enabled = false;
            return;
        }

        // 创建材质
        Shader shader = Shader.Find("Custom/SimpleMotionBlur");
        if (shader == null)
        {
            Debug.LogError("找不到SimpleMotionBlur Shader！");
            enabled = false;
            return;
        }

        material = new Material(shader);
        spriteRenderer.material = material;

        // 初始关闭模糊
        SetBlurAmount(0);
    }

    void Update()
    {
        // 测试用：按空格触发模糊
        if (Input.GetKeyDown(testKey))
        {
            TriggerMotionBlur();
        }

        // 更新模糊计时
        if (isBlurring)
        {
            blurTimer -= Time.deltaTime;

            if (blurTimer <= 0)
            {
                StopMotionBlur();
            }
            else
            {
                // 模糊强度逐渐减弱
                float progress = 1f - (blurTimer / blurDuration);
                float blurAmount = Mathf.Lerp(maxBlurAmount, 0f, progress);
                SetBlurAmount(blurAmount);
            }
        }
    }

    // 触发运动模糊（外部调用）
    public void TriggerMotionBlur(Vector2 direction)
    {
        moveDirection = direction.normalized;

        // 如果跟随Sprite翻转，并且Sprite翻转了，就反转方向
        if (flipWithSprite && spriteRenderer != null && spriteRenderer.flipX)
        {
            moveDirection.x *= -1;
        }

        isBlurring = true;
        blurTimer = blurDuration;

        // 设置模糊参数
        material.SetFloat("_BlurAmount", maxBlurAmount);
        material.SetVector("_BlurDirection", new Vector4(moveDirection.x, moveDirection.y, 0, 0));
        material.SetInt("_BlurSamples", blurSamples);
    }

    // 重载：自动判断方向（向右）
    public void TriggerMotionBlur()
    {
        Vector2 defaultDir = Vector2.right;
        if (flipWithSprite && spriteRenderer != null && spriteRenderer.flipX)
        {
            defaultDir = Vector2.left;
        }
        TriggerMotionBlur(defaultDir);
    }

    // 停止运动模糊
    public void StopMotionBlur()
    {
        isBlurring = false;
        SetBlurAmount(0);
    }

    void SetBlurAmount(float amount)
    {
        if (material != null)
        {
            material.SetFloat("_BlurAmount", amount);
            if (amount <= 0)
            {
                material.SetVector("_BlurDirection", Vector4.zero);
            }
        }
    }

    void OnDestroy()
    {
        if (material != null)
        {
            Destroy(material);
        }
    }
}
