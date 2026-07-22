using Spine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_huimieguexplosion : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8f)
        {
            spriteRenderer.color -= new Color(0, 0, 0, 10f) * Time.deltaTime; // 每帧减少透明度
        }

        if(spriteRenderer.color.a <= 0f)
            Destroy(gameObject); // 当完全透明时销毁对象
    }
}
