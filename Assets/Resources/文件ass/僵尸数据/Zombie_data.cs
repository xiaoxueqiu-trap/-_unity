using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Zombie_data : ScriptableObject
{
	public string 僵尸名称;
	public Sprite 僵尸卡图;
    public int 费用;
    public Sprite 卡底款式;
    public float 总冷却时间;
    public float 初始冷却时间;
    public Vector3 卡牌位置;
    public Vector3 卡牌大小 = new Vector3(1, 1, 1);
    public Vector3 放置显示偏移 = Vector3.zero;
    public Vector3 放置显示大小 = Vector3.one;
    [Range(0f, 1f)] public float vectorX = 0.8f;
    [Range(0f, 1f)] public float vectorY = 1f;
    public Vector2 模仿灰色倍率 => new Vector2(vectorX, vectorY);

    public int 出怪等级;
	public int 出现旗帜;
	public float 僵尸入土深度;
	public GameObject 土特效类型;
	public bool 是否受异变影响;
	public GameObject 僵尸实例;

	[Header("出怪路线")]
	//两个值互相独立：水陆两栖的僵尸两个都勾上
	public bool 是否从正常路出现 = true;
	public bool 是否从水路出现 = false;

	[Header("初始idle设置")]
	public Vector2Int 初始存在数量 = new Vector2Int(1,1);
	public SkeletonDataAsset spineanimation;
    public Vector2 idle_speed_scope = new Vector2(0.3f, 0.4f);
    public bool is_shadow = true;
    public Vector3 shadow_scale = Vector3.one;
}
