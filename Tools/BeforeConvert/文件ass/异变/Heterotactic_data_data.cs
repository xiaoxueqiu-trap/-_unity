using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Heterotactic_data : ScriptableObject
{
    public string 异变名称;
    public GameObject 异变实例;
    public float 出现旗帜;
    [Header("是否有皮肤和动画控制，没有不填")]
    public string 皮肤;
    public string 动画;
    public float 动画速度;
    [Header("spine是否有攻击事件")]
    public bool is_fight;
    [Header("是否有替换的插槽图名称,没有不填")]
    public string 插槽图;
    public Vector2 位置;
}
