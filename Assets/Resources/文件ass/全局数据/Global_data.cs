using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

[CreateAssetMenu]
public class Global_data : ScriptableObject
{
    public Sprite[] tomstone;
    public Sprite[] dirt;

    public Card_data[] normal_card;
    public Card_data[] pink_card;
    public Card_data[] white_card;
    [Header("卡片默认随机池")]
    public Card_data[] random_card;
    [Header("模仿者")]
    public GameObject imitate_plant;
    [Header("spine替换文件AtlasAssets")]
    public SpineAtlasAsset[] SpineAtlasAssets;
    [Header("特效物体")]
    public GameObject obj_partical;

    [Header("僵尸初始向下偏移")]
    public float zombie_first_dy = 0.1f;

    [Header("咖啡豆曲线")]
    public AnimationCurve coffeebean_scale;
}
