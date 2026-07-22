using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10blood : boss_blood_parent
{
    private float boss_allhp;
    private Transform mask;
    private GameObject jieduan;
    private Transform gunzi;

    private SpriteRenderer gunzi_sr;
    private SpriteRenderer xuetiao_sr;
    private SpriteRenderer xuekuang_sr;
    private SpriteRenderer huawen_sr;
    private SpriteRenderer chibang_sr;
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
        jieduan = main.Find("jieduan").gameObject;
        gunzi = jieduan.transform.Find("gunzi");

        gunzi_sr = gunzi.GetComponent<SpriteRenderer>();
        xuetiao_sr = main.Find("xuetiao").GetComponent<SpriteRenderer>();
        xuekuang_sr = main.Find("xuekuang").GetComponent<SpriteRenderer>();
        huawen_sr = main.Find("huawen").GetComponent<SpriteRenderer>();
        chibang_sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        scr_alpha_change(alpha);

        xuekuang_sr.color = new Color(1, 1, 1, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (!is_default)
        {
            if (boss != null)
            {
                var stage = boss.allstage;
                switch (stage)
                {
                    case 0:
                        Destroy(gunzi.gameObject);
                        break;
                    case 1:
                        gunzi.localPosition = new UnityEngine.Vector3(0f, 0f);
                        break;
                    default:
                        for (var i = 1; i < stage; i++)
                        {
                            var f = global.instance_create(gunzi.gameObject, jieduan.transform.position + new UnityEngine.Vector3(-2.49f + 4.98f / stage * i, 0), UnityEngine.Quaternion.identity, "Default", 0, jieduan.transform);
                        }
                        Destroy(gunzi.gameObject);
                        break;
                }
                animator.Play("³á°ò");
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
                    scr_alpha_change(alpha);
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

    void scr_alpha_change(float alpha)
    {
        if (alpha > 0f)
            jieduan.SetActive(true);
        else
            jieduan.SetActive(false);
        xuetiao_sr.color = new Color(1, 1, 1, alpha);
        huawen_sr.color = new Color(1, 1, 1, alpha);
        chibang_sr.color = new Color(1, 1, 1, alpha);
    }
}
