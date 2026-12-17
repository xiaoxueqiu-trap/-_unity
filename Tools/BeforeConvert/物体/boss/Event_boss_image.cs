using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss_image : MonoBehaviour
{
    private Rigidbody2D Rigidbody;
    private SpriteRenderer spriteRenderer;
    public bool is_right = true;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Rigidbody = GetComponent<Rigidbody2D>();
        spriteRenderer.color = new Color(1, 1, 1, 0.75f);
    }

    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        if (is_right )
        {
            Rigidbody.velocity = new Vector2(-7.5f, 0);
        }
        else
        {
            Rigidbody.velocity = new Vector2(7.5f, 0);
            transform.localScale = Vector3.Scale(transform.localScale,new Vector3(-1,1,1)) ;
        }
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        if (is_right)
        {
            if (Rigidbody.velocity.x < 0)
                Rigidbody.velocity += new Vector2(15f, 0) * Time.deltaTime;
            else
            {
                Rigidbody.velocity += new Vector2(0, 1);
            }
        }
        else
        {
            if (Rigidbody.velocity.x > 0)
                Rigidbody.velocity -= new Vector2(15f, 0) * Time.deltaTime;
            else
            {
                Rigidbody.velocity += new Vector2(0, 1);
            }
        }

        if (transform.position.y > 1)
            Destroy(gameObject);
    }
}
