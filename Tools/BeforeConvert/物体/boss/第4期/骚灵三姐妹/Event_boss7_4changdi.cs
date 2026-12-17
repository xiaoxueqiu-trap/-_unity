using Spine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 蕾拉的音符：随机一个编号(1~3)，先播 出现音符N，再循环 在场音符N，
/// 持续时间到了播 消失音符N，播完销毁。
/// </summary>
public class Event_boss7_4changdi : MonoBehaviour
{
    private Animator animator;
    public int rank = -1;
    private int yinfu_rank = 0;
    private Transform main;
    private Transform yinfu;
    [Header("音符间隔")]
    public float yinfu_time = 0.1f;
    private float temp_time = 0;
    private List<Event_boss7_4_yinfu> xiaoyinfu = new List<Event_boss7_4_yinfu>();
    private void Awake()
    {
        main = transform.GetChild(0);
        animator = main.GetComponent<Animator>();
        yinfu = transform.GetChild(1);
        main.gameObject.SetActive(false);
        foreach (Transform child in yinfu)
        {
            xiaoyinfu.Add(child.GetComponent<Event_boss7_4_yinfu>());
        }
    }

    private void Update()
    {
        switch (rank)
        {
            case 0:
                temp_time -= Time.deltaTime;
                if (temp_time <= 0)
                {
                    xiaoyinfu[yinfu_rank].gameObject.SetActive(true);
                    yinfu_rank++;
                    if (yinfu_rank >= xiaoyinfu.Count)
                    {
                        rank = 1;
                    }
                    else
                        temp_time = yinfu_time;
                }
                break;
            case 2:
                main.gameObject.SetActive(true);
                animator.Play("拖动全屏",0,0);
                for (var i = 0; i < xiaoyinfu.Count; i++)
                {
                    xiaoyinfu[i].rank = 2;
                }
                rank = 3;
                break;
            case 3:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    rank = 4;
                    yinfu_rank = 0;
                    main.gameObject.SetActive(false);
                }
                break;
        }
    }
}
