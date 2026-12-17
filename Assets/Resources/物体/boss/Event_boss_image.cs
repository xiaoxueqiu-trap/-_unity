using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss_image : UnitScript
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
    protected override void On_Start_Init()
    {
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
