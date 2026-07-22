using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Zombie_data : ScriptableObject
{
	public string 僵尸名称;
	public Sprite 僵尸卡图;
	public int 出怪等级;
	public int 出现旗帜;
	public float 僵尸入土深度;
	public GameObject 土特效类型;
	public bool 是否受异变影响;
	public GameObject 僵尸实例;

	[Header("初始idle设置")]
	public Vector2Int 初始存在数量 = new Vector2Int(1,1);
	public SkeletonDataAsset spineanimation;
    public Vector2 idle_speed_scope = new Vector2(0.3f, 0.4f);
    public bool is_shadow = true;
    public Vector3 shadow_scale = Vector3.one;
}
