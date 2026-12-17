using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_jala_fire_over : MonoBehaviour
{
    public string anim_name = "火爆辣椒火";
    [Header("火焰存在时间")]
    public float burn_time;
    private bool is_over = false;
    // Start is called before the first frame update
    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        var terrain = global.terrian_set(transform.position);
        transform.localPosition += terrain;
    }
    [Header("预制体引用")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        animator.Play(anim_name);
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        if (burn_time > 0)
        {
            burn_time -= Time.deltaTime;
        }
        else
        {
            if (!is_over)
            {
                is_over = true;
                animator.Play("火弹火");
                transform.localScale = Vector3.one * 0.25f;
                return;
            }
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                Destroy(transform.parent.gameObject);
        }
    }
}
