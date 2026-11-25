using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss7_3fenyin_card : MonoBehaviour
{
    public float fenying_time = 5;
    private Animator animator;
    private int _event = 0;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.Play("锁链");
        global.卡牌信息.Hide();
    }

    private void Start()
    {
        global.boss_7_3_bancard += 1;
    }

    private void Update()
    {
        switch (_event)
        {
            case 0:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    _event = 1;
                }
                break;
            case 1:
                fenying_time -= Time.deltaTime;
                if (fenying_time <= 0)
                {
                    global.boss_7_3_bancard = Mathf.Max(global.boss_7_3_bancard - 1, 0);
                    _event = 2;
                    animator.Play("锁链倒转");
                }
                break;
            case 2:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    Destroy(gameObject);
                }
                break;
        }
    }
}
