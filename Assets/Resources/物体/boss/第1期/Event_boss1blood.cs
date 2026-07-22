using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss1blood : boss_blood_parent
{
    private float boss_allhp;
    private Transform mask;

    private SpriteRenderer xuetiao_sr;
    private SpriteRenderer xuekuang_sr;
    private Animator animator;

    private bool is_default = false;
    private bool is_xuekuang_appear = false;

    private float alpha = 0;
    private bool is_alpha = false;
    // Start is called before the first frame update
    void Start()
    {
        var main = transform.Find("main");
        mask = main.Find("mask");

        xuetiao_sr = main.Find("xuetiao").GetComponent<SpriteRenderer>();
        xuekuang_sr = main.Find("xuekuang").GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        xuetiao_sr.color = new Color(1, 1, 1, alpha);
        xuekuang_sr.color = new Color(1, 1, 1, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (!is_default)
        {
            if (boss != null)
            {
                boss_allhp = boss.allhp;
                is_default = true;
            }
        }

        if (is_default)
        {
            if (boss == null)
            {
                Destroy(gameObject);
            }
            else
            {
                if(!is_alpha)
                {
                    if (alpha < 1)
                    {
                        alpha += Time.deltaTime * 3f;
                    }
                    else
                    {
                        alpha = 1;
                        is_alpha = true;
                    }
                    xuetiao_sr.color = new Color(1, 1, 1, alpha);
                }
                mask.localScale = new Vector3(boss.hp / boss_allhp, 1, 1);
            }
        }

        if (!is_xuekuang_appear)
        {
            if (xuekuang_sr.color.a < 1)
                xuekuang_sr.color += new Color(0, 0, 0, 2 * Time.deltaTime);
            else
            {
                xuekuang_sr.color = Color.white;
                is_xuekuang_appear = true;
            }
        }
    }
}
