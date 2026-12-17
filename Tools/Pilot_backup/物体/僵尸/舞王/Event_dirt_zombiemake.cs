using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_dirt_zombiemake : MonoBehaviour
{
    public Zombie_data zombie_data;
    public Heterotactic_data hete_data;
    public float dirt_time = 0.5f;
    [Header("僵尸升起时间")]
    public float rise_time = 1;
    private int is_ok = 0;
    public int number;
    public Event_wuwang wuwang;
    private Vector3 real_pos;
    private Vector3 terrain;

    public int zhanwei_select;
    public int zhanwei_id;
    private SortingGroup sorting_group;
    [HideInInspector] public int zhanwei_nowid;
    public string layer_id;
    public bool is_plant;
    public bool is_imitate;

    protected Transform main;
    public int layer_num = 1;
    [Header("main下移距离")]
    public float main_depth = 0.05f;
    protected Vector3 main_org_pos;
    protected Vector3 main_change_pos;
    protected float main_change_pos_time;
    protected float main_change_pos_alltime;
    // Start is called before the first frame update
    private void Awake()
    {
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_zombie_" + layer_num.ToString();
        sorting_group = GetComponent<SortingGroup>();

        real_pos = transform.position;
        terrain = global.terrian_set(real_pos);
        transform.position += terrain;

        zhanwei_id = global.zhanwei_add(zhanwei_select);
        zhanwei_set();
    }
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        global.instance_create(zombie_data.土特效类型, transform.position, Quaternion.identity, global.scr_layer_change_update(real_pos, "bullet"), layer_num);
        main = transform.GetChild(0);
        main_org_pos = -new Vector3(0, zombie_data.僵尸入土深度);
        main_change_pos =  Vector3.zero;
        main_change_pos_time = 0;
        main_change_pos_alltime = rise_time;
        main.localPosition = main_org_pos;
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        switch(is_ok)
        {
            case 0:
                if (dirt_time <= 0)
                {
                    var spr = main.GetComponent<SpriteRenderer>();
                    spr.sprite = zombie_data.僵尸卡图;
                    main.localScale = Vector3.Scale(main.localScale,new Vector3(is_plant ? -1 : 1, 1, 1));

                    MaterialPropertyBlock _propBlock = new MaterialPropertyBlock();
                    spr.GetPropertyBlock(_propBlock);
                    if (is_imitate)
                    {
                        _propBlock.SetFloat("_isGray", 1);
                        _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                        _propBlock.SetFloat("_Grayscale", zombie_data.模仿灰色倍率.x);
                        _propBlock.SetFloat("GrayIntensity", zombie_data.模仿灰色倍率.y);
                        _propBlock.SetFloat("_RValue", 0.7f);
                        _propBlock.SetFloat("_GValue", 0.7f);
                        _propBlock.SetFloat("_BValue", 0.2f);
                    }
                    else
                    {
                        _propBlock.SetFloat("_isGray", 0);
                        if (is_plant)
                        {
                            var tempcolor = new Color(1f, 0f, 1f);
                            _propBlock.SetFloat("RedMult", tempcolor.r);
                            _propBlock.SetFloat("GreenMult", tempcolor.g);
                            _propBlock.SetFloat("BlueMult", tempcolor.b);
                        }
                    }
                    spr.SetPropertyBlock(_propBlock);

                    is_ok = 1;
                }
                else
                {
                    dirt_time -= Time.deltaTime;
                }
                break;
            case 1:
                //main归位
                if (main.localPosition != main_change_pos)
                {
                    float t = Mathf.Clamp01(main_change_pos_time / main_change_pos_alltime);
                    main_change_pos_time += Time.deltaTime;
                    main.localPosition = Vector3.Lerp(main_org_pos, main_change_pos, t);
                }
                else
                {
                    var zombie1 = p_and_z_script.scr_zombie_create(zombie_data, hete_data, real_pos.x, layer_num,is_plant,is_imitate,zombie_data.模仿灰色倍率,new int[] {zhanwei_select,zhanwei_id});
                    if (wuwang != null)
                        wuwang.banwu[number] = zombie1.gameObject;
                    is_ok = 2;
                }
                break;
            case 2:
                Destroy(gameObject);
                break;
        }
    }
    public virtual void zhanwei_set()
    {
        zhanwei_nowid = global.zhanwei_calculate(zhanwei_select, zhanwei_id);
        sorting_group.sortingLayerName = layer_id;
        sorting_group.sortingOrder = zhanwei_nowid;
    }
}
