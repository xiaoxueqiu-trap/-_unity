using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zombieparent : gongyuan_parent
{
    // Start is called before the first frame update
    [HideInInspector] public int flag = 0;

    [HideInInspector] public int kill;//是否强制死亡,1血量归0,2判定直接消失,3直接消失

    [HideInInspector] public bool byboom = false;

    [HideInInspector] public bool unbeatable = false;//是否无敌
    protected bool temp_unbeatable;
    [HideInInspector] public float temp_phyhp;
    protected float temp_hathp;
    protected float temp_defencehp;

    [Header("不被打等级，0会被打，1直线禁止，2直线投掷禁止")]
    //隐匿等级(0:无隐匿;1:不会被子弹打中(除非子弹的bullet_rank大于0),2:子弹和僵尸无视(除非子弹的bullet_rank大于1))
    public int unhit_rank;

    [Header("雷蘑菇buff")]
    public bool is_leimogu_buff = false;

    [Header("被大嘴花吃")]
    public bool is_dazui_buff = true;
    protected override void Awake()
    {
        base.Awake();
        is_plant = false;
        layer_mask = LayerMask.GetMask("plant", "baohusan", "huoju");
        gameObject.layer = zombie_mask;
    }
}
