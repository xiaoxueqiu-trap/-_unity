using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 莉莉卡 技能二「跃动韵律」的发射音符：
/// 播 发射音符 动画，播放到指定帧（动画事件 anim_event）才在目标格生成 音符子弹。
/// </summary>
public class Event_boss7_1fashe : MonoBehaviour
{
    [Header("动画")]
    public string state_name = "发射音符";

    [Header("子弹参数")]
    public float cell_time = 0.8f;
    
    [Header("图偏移")]
    public Vector3 pic_offset = new Vector3(0, 0.22f, 0);

    public GameObject all;
    public Event_boss7_1zidan zidan;
    public int is_ok = 0;

    private Animator animator;
    [HideInInspector] public string layer_id;
    protected SortingGroup sorting_group;
    private void Awake()
    {
        var pos = all.transform.position + new Vector3(global.grass_dx, 1) + pic_offset;
        transform.position = pos + global.terrian_set(pos);

        animator = GetComponentInChildren<Animator>();
        animator.Play(state_name);
        sorting_group = all.GetComponent<SortingGroup>();
        if (zidan != null)
            zidan.Start_Init();
    }

    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        layer_id = global.scr_layer_change_update(all.transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // 动画事件：播到这一帧才产生子弹
    public void anim_even()
    {
        switch (is_ok)
        {
            case 0:
                zidan.gameObject.SetActive(true);
                break;
            case 2:
                zidan.gameObject.SetActive(false);
                break;
        }
    }
    void Update()
    {
        layer_id = global.scr_layer_change_update(all.transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;

        switch (is_ok)
        {
            case 0:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    zidan.re.maskInteraction = SpriteMaskInteraction.None;
                    gameObject.SetActive(false);
                    is_ok = 1;
                }
                break;
            case 2:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    Destroy(all);
                }
                break;
        }
            
    }
}
