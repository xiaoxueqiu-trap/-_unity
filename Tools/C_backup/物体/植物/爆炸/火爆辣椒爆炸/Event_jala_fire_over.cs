using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_jala_fire_over : MonoBehaviour
{
    Animator animator;
    public string anim_name = "»ð±¬À±½·»ð";
    private SpriteRenderer spriteRenderer;
    [Header("»ðÑæ´æÔÚÊ±¼ä")]
    public float burn_time;
    private bool is_over = false;
    // Start is called before the first frame update
    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        var terrain = global.terrian_set(transform.position);
        transform.localPosition += terrain;
    }
    void Start()
    {
        animator.Play(anim_name);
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
                animator.Play("»ðµ¯»ð");
                transform.localScale = Vector3.one * 0.25f;
                return;
            }
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                Destroy(transform.parent.gameObject);
        }
    }
}
