using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10_xianzhezhishi_anim : MonoBehaviour
{
    private string[] stone_animation;
    private string now_animation;
    private float burn_time = 0;
    private bool is_appear = true;   //正在播“出现”
    private bool is_vanish = false;  //正在播“消失”
    [Header("存在时间")]
    public float alltime;
    private Animator animator;
    public GameObject all;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        stone_animation = new string[] { "水", "火" };
        now_animation = stone_animation[UnityEngine.Random.Range(0,stone_animation.Length)];
        animator.Play(now_animation + "出现");
        burn_time = alltime;

        switch (now_animation)
        {
            case "水":
                global.boss_ignore_plant += 1;
                break;
            case "火":
                global.boss_speedup += 1;
                break;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (burn_time > 0)
            burn_time -= Time.deltaTime;

        if (is_appear)
        {
            //出现播完 → 进入循环 idle
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            {
                animator.Play(now_animation + "idle");
                is_appear = false;
            }
        }
        else if (!is_vanish)
        {
            //存在时间结束 → 播消失
            if (burn_time <= 0)
            {
                animator.Play(now_animation + "消失");
                is_vanish = true;
                switch (now_animation)
                {
                    case "水":
                        global.boss_ignore_plant = Mathf.Max(global.boss_ignore_plant - 1, 0);
                        break;
                    case "火":
                        global.boss_speedup = Mathf.Max(global.boss_speedup - 1, 0);
                        break;
                }
            }
        }
        else if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(all.gameObject);
        }
    }
}
