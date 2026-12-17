using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu]
public class Fight_data : ScriptableObject
{
    public List<Zombie_data> 本关出现的僵尸;
    public Heterotactic_data[] 本关出现的异变;
    [Header("0到100之间")]
    public float 异变出现概率;
    public int 初始出怪点数;
    [Header("每隔3波，出怪点数增加这个值")]
    public int 出怪点数增长值;
    public int 出怪点数上限 = 50;
    [Header("勾选后出怪不受波数限制（任意波都满足出现旗帜条件）")]
    public bool 出怪是否无限制;
    [Header("0为无尽波，-1无尽波并正常有大波提示")]
    public int 总波数;
    [Header("-1为无限阳光")]
    public int 初始阳光;
    public float 初始僵尸刷新时间;
    public bool 是否出现蹦极;
    [Header("-2无墓碑，-1只初始有,0只最后波创建,正数:隔多少波创建")]
    public int 墓碑出现类型 = -2;
    public int 初始墓碑数量;
    [Header("0最后一波召唤，正数:隔多少波召唤")]
    public int 墓碑召唤类型;
    public Zombie_data[] 墓碑召唤的僵尸;
    public bool 是否有雾;
    public float 雾气x位置;
    public bool 是否为夜晚;
    public bool 是否有水地形;
    [Header("水路突袭僵尸数量（0不突袭，1以上为数量）")]
    public int 突袭僵尸数量 = 0;
    [Header("水路突袭时机（-1不突袭，0最后一波突袭，1及以上每隔多少波突袭一次）")]
    public int 突袭时机 = -1;
    [Header("水路突袭僵尸种类（从随机水格刷新，随机取其中一个）")]
    public List<Zombie_data> 突袭僵尸种类 = new List<Zombie_data>();

    [Header("每行的特殊类型（0无特殊 / 1水路 / 2岩浆），数组大小 = 本关行数")]
    //下标 0 对应第 1 行；后面新增特殊类型继续往后加数字就行
    public bool 是否有瓦片地形;
    public bool 所有卡牌是否可用;
    [Header("是否显示最后一波字体")]
    public bool last_wave_active = true;
    [Header("选卡音乐")]
    public AudioClip choose_card_music;
    [Header("选卡音乐音量")]
    public float choose_card_music_volumn = 0.3f;
    [Header("初始战斗音乐")]
    public AudioClip fight_music;
    [Header("初始战斗音乐音量")]
    public float fight_music_volumn = 0.3f;
    [Header("结束后音量是否消失")]
    public bool is_end_no_music = false;
    [Header("结束后下一个房间")]
    public int next_room = 4;
    //草地
    //2.2;0.5;0.8;1
    //屋顶
    //2.2;0.55;0.8;0.85
    //后院
    //2.2;0.65;0.8;0.85
    [Header("行列设置0:startx,1:starty,2:dx,3dy")]
    public Vector4 行列设置 = new Vector4(2.2f,0,0.8f,1f);
    public bool 是否有小推车;
    public string 本关标题;
    public int 难度系数;
    public Card_data[] 出场植物;
    [Header("出场植物权重（下标与出场植物一一对应，不填默认 1）")]
    public int[] 出场植物权重;
    public int 可选择卡片的最大数;

    [Header("地形曲线")]
    public AnimationCurve terrain;
    [Header("冰道类型")]
    public int ice_num = 0;
    public enum mood
    {
        自选,
        传送带,
        自动选择,
    }

    public mood 本关模式;
}
