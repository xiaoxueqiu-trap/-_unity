using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Card_data : ScriptableObject
{
    public string 植物名字;
    public plant_zhonglei 植物类型;
    public Sprite 图案;
    public int 费用;
    public Sprite 卡底款式;
    public float 总冷却时间;
    public float 初始冷却时间;
    public GameObject 对应实例;
    public Vector3 卡牌位置;
    public Vector3 卡牌大小 = new Vector3(1,1,1);
    public Vector3 放置显示偏移 = Vector3.zero;
    public Vector3 放置显示大小 = Vector3.one;
    [Range(0f, 1f)] public float vectorX = 0.8f;
    [Range(0f, 1f)] public float vectorY = 1f;
    public Vector2 模仿灰色倍率 => new Vector2(vectorX, vectorY);
    [Header("不能种在某种植物上")]
    [Header("填单体或群体名称（如：一类），没有不填")]
    public plant_zhonglei 不能种在某种类型上 = plant_zhonglei.一类;
    [Header("填植物名称")]
    public string 不能种在某种植物上;

    [Header("前提更换的植物")]
    [Header("填单体或群体名称（如：一类）,没有不填")]
    public plant_zhonglei 前提更换的类型 = plant_zhonglei.无;
    [Header("填植物名称")]
    public string 前提更换的植物;

    public bool 更换的植物是否消失;
    public bool 夜间植物;
    public bool 水上植物;
    public bool 瓦片上植物;
    [Header("占格偏移（相对种植格，如加农炮填 (1,0) 表示占本格 + 右格）")]
    public Vector2Int[] 占用格偏移 = new Vector2Int[0];
    public bool 生产阳光的植物;
    public enum plant_zhonglei
    {
        无,
        单体,
        零类,
        一类,
        二类,
        三类,
        障碍物,
    }
}
