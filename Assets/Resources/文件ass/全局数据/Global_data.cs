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
    public Zombie_data[] zombie_card;
    [Header("全局碰撞图层设置")]
    public LayerMask plant_layer_mask_use;
    public LayerMask zombie_layer_mask_use;
    [Header("卡片默认随机池")]
    public Card_data[] random_card;
    [Header("僵尸卡片默认随机池")]
    public Zombie_data[] random_zombie_card;
    [Header("模仿者")]
    public GameObject imitate_plant;
    [Header("僵尸模仿者")]
    public GameObject imitate_zombie;
    public Card_data hulu_card;
    [Header("spine替换文件AtlasAssets")]
    public SpineAtlasAsset[] SpineAtlasAssets;
    [Header("特效物体")]
    public GameObject obj_partical;

    [Header("僵尸初始向下偏移")]
    public float zombie_first_dy = 0.1f;

    [Header("咖啡豆曲线")]
    public AnimationCurve coffeebean_scale;
}
