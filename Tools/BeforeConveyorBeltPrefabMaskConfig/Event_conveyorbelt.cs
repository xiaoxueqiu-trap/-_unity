using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Event_conveyorbelt : longcardparent
{
    [Header("预制体引用")]
    public GameObject obj_cardfight_conveyor_belt;

    [Header("补位卡（咖啡豆 / 墓碑吞噬者）")]
    //场上有睡觉植物时可能刷出的一次性咖啡豆卡
    public Card_data kafeidou_card;
    //场上有墓碑时可能刷出的一次性墓碑吞噬者卡
    public Card_data mubei_card;
    //补位卡出卡概率：30% 出补位卡，没中则按权重抽本场植物
    [Range(0f, 1f)] public float fix_card_chance = 0.3f;
    [Header("卡片出现时间")] public Vector2 card_create_time_set = new Vector2(2f, 3f);
    public List<Event_cardfight_conveyor_belt> Cardfight_Conveyor_Belts = new List<Event_cardfight_conveyor_belt>();

    private SpriteMask mask;
    private float card_create_time;
    public bool is_down2 = false;
    public float alltime2 = 0.25f;
    private Animator animator;
    private bool is_play = false;
    protected override void Awake()
    {
        base.Awake();
        mask = transform.GetChild(0).GetComponent<SpriteMask>();
        card_create_time = 0;

        animator = transform.GetChild(1).GetComponent<Animator>();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        
        if (!is_down2)
        {
            if (transform.position.y > 0)
                transform.position -= new Vector3(0, 0.87f / alltime2) * Time.deltaTime;
            else
            {
                transform.position = new Vector3(transform.position.x, 0);
                is_down2 = true;
            }         
        }
        
        if(global.process == 6)
        {
            if (!is_play)
            {
                is_play = true;
                animator.Play("ConveyorBelt");
            }

            if (card_create_time <= 0)
            {
                card_create_time = UnityEngine.Random.Range(card_create_time_set.x, card_create_time_set.y);
                if (bossparent.boss_all.Count > 0)
                    card_create_time -= 1.2f;
                
                if (global.choose_nownum < 10)
                {
                    var card = pick_card();
                    if (card != null)
                    {
                        create_card(card);
                    }
                }
            }
            else
                card_create_time -= Time.deltaTime;
        }
    }

    //每次只出一张卡：先判定 30% 的补位卡（咖啡豆 / 墓碑吞噬者），没中再按权重抽本场植物
    private Card_data pick_card()
    {
        bool has_kafeidou = kafeidou_card != null && global.plant_sleep_num > 0;
        bool has_mubei = mubei_card != null && global.tombstone_num > 0;

        if (has_kafeidou || has_mubei)
        {
            if (UnityEngine.Random.value < fix_card_chance)
            {
                //两个都符合就各占 50%，只有一个符合就必出它
                if (has_kafeidou && has_mubei)
                    return UnityEngine.Random.value < 0.5f ? kafeidou_card : mubei_card;
                return has_kafeidou ? kafeidou_card : mubei_card;
            }
        }
        return pick_weighted_card();
    }

    //按"本场战斗"的 出场植物权重 抽卡（下标与出场植物一一对应，没填默认 1；权重全为 0 时退回均匀随机）
    private Card_data pick_weighted_card()
    {
        var pool = global.fight_data != null ? global.fight_data.出场植物 : null;
        if (pool == null || pool.Length == 0)
            return null;

        var weights = global.fight_data.出场植物权重;

        int total = 0;
        for (int i = 0; i < pool.Length; i++)
            if (pool[i] != null)
                total += get_weight(weights, i);

        if (total <= 0)
            return pool[UnityEngine.Random.Range(0, pool.Length)];

        int r = UnityEngine.Random.Range(0, total);
        for (int i = 0; i < pool.Length; i++)
        {
            if (pool[i] == null)
                continue;
            int w = get_weight(weights, i);
            if (r < w)
                return pool[i];
            r -= w;
        }
        return pool[pool.Length - 1];
    }

    //取第 index 个植物的权重：权重表没填或长度不够时按 1 处理
    private int get_weight(int[] weights, int index)
    {
        if (weights == null || index >= weights.Length)
            return 1;
        return Mathf.Max(weights[index], 0);
    }

    //生成一张传送带卡片（is_once: 一次性卡，用掉就没了）
    private Event_cardfight_conveyor_belt create_card(Card_data data)
    {
        if (data == null || global.choose_nownum >= 10)
            return null;

        var a = global.instance_create<Event_cardfight_conveyor_belt>(obj_cardfight_conveyor_belt, transform.position + new Vector3(0.075f + 0.5f * 10f, -0.09f), Quaternion.identity, item =>
            {
                Cardfight_Conveyor_Belts.Add(item);
                item.main = this;
                item.serial_choose_num = global.choose_nownum;
                item.card_data = data;
            }, o =>
        {
            SetupChildrenRenderers(o.transform);
            o.transform.parent = transform;
        }).return_t;
        global.choose_nownum += 1;
        return a;
    }

    void SetupChildrenRenderers(Transform tra)
    {
        SpriteRenderer spriteRenderer = tra.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
        // 获取所有子物体的 Renderer 组件
        Renderer[] childRenderers = tra.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in childRenderers)
        {
            // 跳过遮罩物体本身
            if (renderer.gameObject == mask) continue;

            // 为 SpriteRenderer 设置
            spriteRenderer = renderer as SpriteRenderer;
            if (spriteRenderer != null)
            {
                spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                continue;
            }

            // 为 TextMeshPro 设置（2D模式）
            TMPro.TextMeshPro tmp = renderer.GetComponent<TMPro.TextMeshPro>();
            if (tmp != null)
            {
                // 为 TextMeshPro 创建支持遮罩的材质
                SetupTMPForMask(tmp);
            }
        }
    }

    void SetupTMPForMask(TMPro.TextMeshPro tmp)
    {
        // 获取现有材质
        Material mat = tmp.fontMaterial;

        // 设置模板参数
        mat.SetInt("_Stencil", 1);
        mat.SetInt("_StencilComp", 3); // Equal
        mat.SetInt("_StencilOp", 0);   // Keep
    }
}
