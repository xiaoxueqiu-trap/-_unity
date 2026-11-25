using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 蕾拉的音符：随机一个编号(1~3)，先播 出现音符N，再循环 在场音符N，
/// 持续时间到了播 消失音符N，播完销毁。
/// </summary>
public class Event_boss7_4_yinfu : MonoBehaviour
{
    private Animator animator;
    private int num;
    public int rank = 0;

    private Transform main;
    private void Awake()
    {
        main = transform.GetChild(0);
        animator = main.GetComponent<Animator>();
        gameObject.SetActive(false);
    }

    private void Update()
    {
        switch (rank)
        {
            case 0:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    rank = 1;
                    animator.Play("在场音符" + (num + 1).ToString());
                }
                break;
            case 2:
                rank = 3;
                animator.Play("消失音符" + (num + 1).ToString());
                break;
            case 3:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    gameObject.SetActive(false);
                }
                break;
        }
    }

    private void OnEnable()
    {
        transform.position = global.main_camera_pos + new Vector3(Random.Range(-3f, 3f), Random.Range(-2f, 2f), 10);
        main.localPosition = global.terrian_set(transform.position);
        num = UnityEngine.Random.Range(0, 3);
        animator.Play("出现音符" + (num + 1).ToString());
        rank = 0;
    }
}
