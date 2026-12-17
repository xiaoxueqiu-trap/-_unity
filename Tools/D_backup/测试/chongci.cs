using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;

    private SimpleMotionBlurController blurController;
    private Rigidbody2D rb;
    private bool isDashing = false;

    void Start()
    {
        blurController = GetComponent<SimpleMotionBlurController>();
        rb = GetComponent<Rigidbody2D>();

        if (blurController == null)
        {
            blurController = gameObject.AddComponent<SimpleMotionBlurController>();
        }
    }

    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)) && !isDashing)
        {
            StartDash();
        }
    }

    void StartDash()
    {
        isDashing = true;

        // 获取输入方向
        float horizontal = Input.GetAxisRaw("Horizontal");
        Vector2 dashDir = Vector2.zero;
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            dashDir = horizontal != 0 ?
            new Vector2(horizontal, 0).normalized :
            Vector2.left;
        if(Input.GetKeyDown(KeyCode.RightArrow))
            dashDir = horizontal != 0 ?
            new Vector2(horizontal, 0).normalized :
            Vector2.right;

        // 触发运动模糊（方向取反，产生反向拖尾）
        blurController.TriggerMotionBlur(-dashDir);

        // 执行冲刺移动
        if (rb != null)
        {
            rb.velocity = dashDir * dashSpeed;
        }

        // 冲刺结束后恢复
        Invoke(nameof(EndDash), dashDuration);
    }

    void EndDash()
    {
        isDashing = false;
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }
}
