using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using UnityEngine;
using UnityEngine.Rendering;

public class bossparent : zombieparent
{
    [Header("预制体引用")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [SerializeField] protected boss_prefab_use boss_prefab;

    public static HashSet<bossparent> boss_all = new HashSet<bossparent>();
    [HideInInspector] public GameObject[] obj_scene_bac;
    [HideInInspector] public GameObject[] obj_scene_windowbla;
    [HideInInspector] public GameObject[] obj_scene_mus;
    [HideInInspector] public GameObject obj_blood;
    protected MaterialPropertyBlock _propBlock;
    [Header("第一次释放技能cd")]
    public float skill_time = 2f;
    [HideInInspector] public int skill = 0;
    public int is_set_skill = 0;
    [HideInInspector] public bool is_make_skill = false;
    [HideInInspector] public int skill_rank = 0;

    protected Vector3 temp_pos;
    protected Color tempcolor;
    [HideInInspector] public int event_num = 0;
    protected List<int> skill_pool = new List<int>();
    protected List<int> main_skill_pool = new List<int>();
    [HideInInspector] public int last_skill = -1;
    protected int skill_pool_num = 0;
    protected int currentIndex = 0;
    protected int temp_currentIndex = 0;
    [HideInInspector] public int temp_sortingOrder;
    //排序由创建它的boss统一管理（自己不走 zhanwei_set）
    [HideInInspector] public bool no_zhanwei_set = false;
    protected float cool_speed;
    protected float ice_speed;
    [HideInInspector] public float now_speed;
    protected float speed_up;

    [Header("总阶段")]
    public int allstage = 1;
    [HideInInspector] public int now_stage = 0;
    protected int temp_stage = 0;
    protected float[] boss_stagehp;

    [Header("是否在战场上(计算深度)")]
    public bool is_in_war = false;
    //隐形
    protected float is_noyinxing = 0;

    //消失与出现
    [HideInInspector] public int boss_now_rank = 0;
    [HideInInspector] public int flag_persistent = -1;
    protected bool infinity_flag = false;
    [HideInInspector] public float time_persistent = -1;
    protected bool infinity_time = false;
    protected bool infinity_hp = false;

    //移动
    [HideInInspector] public Vector3 main_pos;
    protected Vector3 start_pos;
    protected bool is_change_pos;
    protected float change_pos_time;
    protected float change_pos_alltime;

    [Header("立绘放出")]
    public Sprite[] boss_picture_spr;
    [Header("最后一波是否等钱袋才消失")]
    public bool is_win_to_disappear = true;
    protected GameObject boss_picture_obj;
    protected bool is_picture_create = false;

    //残影
    protected float afterimage_time = 0;

    //是否占两行
    [HideInInspector] public bool is_two_line = false;
    private void OnValidate()
    {
        allhp = hp;
        if (allstage < 1)
            allstage = 1;
    }
    protected override void Awake()
    {
        base.Awake();
        boss_all.Add(this);
        _propBlock = new MaterialPropertyBlock();
        main_pos = transform.position;
        if (sorting_group == null)
            sorting_group = GetComponent<SortingGroup>();
        if (main == null)
            main = transform.GetChild(0);
        main.localPosition = terrain;
        if (animator == null)
            animator = main.GetComponent<Animator>();
        if (spriteRenderer == null)
            spriteRenderer = main.GetComponent<SpriteRenderer>();
        skill_pool_num = 0;
    }
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        if (flag_persistent == -1)
            infinity_flag = true;
        if (time_persistent == -1)
            infinity_time = true;
        if (hp == -1)
        {
            if (boxcollider != null)
            {
                boxcollider.enabled = false;
            }
            infinity_hp = true;
        }
        else
        {
            allhp = hp;
            boss_stagehp = new float[allstage - 1];
            for (int i = 1; i < allstage; i++)
            {
                boss_stagehp[i - 1] = allhp / allstage * (allstage - i);
            }
        }
        temp_sortingOrder = sorting_group.sortingOrder;
        layer_id = "layer_fight_line_boss_" + layer_num.ToString();
        zhanwei_set();
        
        boss_now_rank = 0;
        speed_up = 1;
        if (is_two_line)
        {
            boxcollider.size = new Vector3(0.64f, 1.52f, 0);
            boxcollider.center = new Vector3(0, 0.29f, 0);
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (main)
            main.localPosition = terrain;

        if (is_in_war)
        {
            layer_num = grass_script.scr_grass_reversal(0, self_transform.position.y).y;
            layer_id = "layer_fight_line_boss_" + layer_num.ToString();
        }

        switch (boss_now_rank)
        {
            case 0:
                if (!infinity_hp)
                    hp = allhp;
                if (is_appear())
                {
                    boss_now_rank = 1;
                }
                break;
            case 1:
                //连体
                if (other_gongyuan != null)
                    hp = other_gongyuan.hp;
                else if (is_lianty)
                    hp = 0;

                if (!infinity_hp)
                {
                    if (allstage > 1)
                    {
                        for (int i = 0; i < allstage - 1; i++)
                        {
                            if (hp <= boss_stagehp[i] && now_stage < i + 1)
                            {
                                hp = boss_stagehp[i];
                                if (!is_make_skill)
                                    now_stage = i + 1;
                            }
                        }
                    }
                }

                if (!is_make_skill)
                {
                    if (!infinity_flag)
                    {
                        if (flag_persistent <= global.flag || flag_persistent <= global.wave)
                        {
                            if (is_win_to_disappear)
                            {
                                //消失点正好是最后一波时，等僵尸全部清空、胜利结算（钱袋 obj_win）出现后再消失
                                bool last_wave_disappear = global.allflag > 0 &&
                                flag_persistent >= global.allflag && global.infinity_flag == 0;
                                if (!last_wave_disappear || global.is_win > 0)
                                    boss_now_rank = 2;
                            }
                            else
                            {
                                boss_now_rank = 2;
                            }
                        }
                    }

                    if (!infinity_time)
                        if (time_persistent <= 0)
                            boss_now_rank = 2;
                        else
                            time_persistent -= Time.deltaTime;

                    if (!infinity_hp)
                    {
                        if (hp <= 0)
                        {
                            if (boxcollider)
                                boxcollider.enabled = false;
                            boss_now_rank = 2;
                        }
                    }
                    if (kill != 0)
                        boss_now_rank = 2;
                }
                break;
            case 2:
                is_disaappear();
                break;
        }
        //受伤发光
        if (hit)
        {
            white_alpha = 1f;
            hit = false;
        }
        else
        {
            if (white_alpha > 0)
                white_alpha -= 3.5f * Time.deltaTime;
            else
                white_alpha = 0f;
        }
        if (global.process == 6)
        {
            //buff影响
            if (cool > 0 && !no_cool)
                cool -= Time.deltaTime;
            else
                cool = 0;

            if (green > 0 && !no_green)
                green -= Time.deltaTime;
            else
                green = 0;

            if (butter > 0 && !no_butter)
                butter -= Time.deltaTime;
            else
                butter = 0;

            if (ice > 0 && !no_ice)
                ice -= Time.deltaTime;
            else
                ice = 0;

            if (dizzy > 0 && !no_dizzy)
                dizzy -= Time.deltaTime;
            else
                dizzy = 0;

            if (rampage > 0 && !no_rampage)
                rampage -= Time.deltaTime;
            else
                rampage = 0;

            if (yinxing > 0)
                yinxing -= Time.deltaTime;
            else
                yinxing = 0;

            //速度计算
            if (cool > 0)
                cool_speed = 0.5f;
            else
                cool_speed = 1;

            if (ice > 0 || butter > 0 || dizzy > 0)
                ice_speed = 0;
            else
                ice_speed = 1;

            if (green > 0)
                hp -= 10 * Time.deltaTime;

            if (rampage > 0)
                speed_up = 2;
            else
                speed_up = 1;

            now_speed = cool_speed * ice_speed * speed_up;
        }
        //隐形
        if (yinxing > 0)
        {
            is_noyinxing = 0;
        }
        else
        {
            is_noyinxing = 1;
        }
        //无敌
        if (unbeatable)
        {
            temp_unbeatable = true;
        }
        else
            temp_unbeatable = false;

        draw_event();
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        boss_all.Remove(this);
    }
    public override void zhanwei_set()
    {
        if (no_zhanwei_set)
            return;

        if (is_in_war)
        {
            zhanwei_nowid = global.zhanwei_calculate(zhanwei_select, zhanwei_id);
            sorting_group.sortingLayerName = layer_id;
            sorting_group.sortingOrder = zhanwei_nowid;
        }
        else
        {
            sorting_group.sortingLayerName = "layer_boss";
            sorting_group.sortingOrder = temp_sortingOrder;
        }
    }
    //直接设置排序（给由其它boss创建、排序由创建者统一管理的boss用）
    public void set_sorting(string layer, int order)
    {
        if (sorting_group == null)
            return;

        sorting_group.sortingLayerName = layer;
        sorting_group.sortingOrder = order;
    }
    protected virtual bool is_appear()
    {
        if (spriteRenderer.color.a < 1)
            spriteRenderer.color += new Color(0, 0, 0, 2 * Time.deltaTime);
        else
        {
            spriteRenderer.color = Color.white;
            return true;
        }

        return false;
    }
    protected virtual void is_disaappear()
    {
        if (spriteRenderer.color.a > 0)
            spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
        else
            Destroy(gameObject);
    }
    protected void color_calculate()
    {
        tempcolor = new Color(1f, 1f, 1f);
        if (temp_unbeatable)
            tempcolor = new Color(1.38f, 0.92f, 0.06f);
        else if (cool > 0 || ice > 0)
            tempcolor = new Color(0.5f, 0.5f, 2f);
        else if (green > 0)
            tempcolor = new Color(0f, 1f, 0f);
        else if (rampage > 0)
            tempcolor = new Color(2f, 0.5f, 0.5f);
    }
    protected void draw_event()
    {
        color_calculate();

        // 获取当前属性块
        spriteRenderer.GetPropertyBlock(_propBlock);
        // 设置强度值
        _propBlock.SetFloat("Intensity", 1 + white_alpha);

        _propBlock.SetFloat("RedMult", tempcolor.r);
        _propBlock.SetFloat("GreenMult", tempcolor.g);
        _propBlock.SetFloat("BlueMult", tempcolor.b);

        _propBlock.SetFloat("_IsEnable", is_noyinxing);
        // 颜色（含 alpha）改由 shader 的顶点色负责，这里置白避免二次相乘
        _propBlock.SetColor("_Color", Color.white);
        // 应用修改
        spriteRenderer.SetPropertyBlock(_propBlock);
    }

    protected virtual bool scr_change_pos(float change_pos_speed, Vector3 end_pos, bool is_smooth = false)
    {
        if (end_pos != transform.position)
        {
            if (!is_change_pos)
            {
                is_change_pos = true;
                start_pos = transform.position;
                change_pos_time = 0;
                change_pos_alltime = Vector3.Distance(end_pos, transform.position) / change_pos_speed;
            }
            else
            {
                float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                change_pos_time += Time.deltaTime;
                float smoothT = t;
                if (is_smooth)
                    smoothT = Mathf.SmoothStep(0f, 1f, t);
                transform.position = Vector3.Lerp(start_pos, end_pos, smoothT);
            }
            return false;
        }
        else
        {
            is_change_pos = false;
            return true;
        }
    }
    protected virtual bool scr_boss_picture_create(int pic_num, float scale = 1,bool is_right = true,bool is_sound = true)
    {
        if (!is_picture_create)
        {
            is_picture_create = true;
            if(is_sound)
                GameWorld.Instance.sound_play(boss_prefab.dazhao);
            if (boss_picture_obj == null)
            {
                if (is_right)
                {
                    boss_picture_obj = global.instance_create<UnitScript>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x + 5, global.main_camera_pos.y), Quaternion.identity, item => { }, o => { global.sorting_set(o, "layer_boss", 0); }).return_obj;
                    boss_picture_obj.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];
                    boss_picture_obj.transform.localScale = new Vector3(scale, scale, scale);
                }
                else
                {
                    boss_picture_obj = global.instance_create<UnitScript>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x - 5, global.main_camera_pos.y), Quaternion.identity, item => { }, o => { global.sorting_set(o, "layer_boss", 0); }).return_obj;
                    boss_picture_obj.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];
                    boss_picture_obj.GetComponent<Event_boss_image>().is_right = false;
boss_picture_obj.GetComponent<Event_boss_image>().Start_Init();
                    boss_picture_obj.transform.localScale = new Vector3(scale, scale, scale);
                }
            }
        }
        else if (boss_picture_obj == null)
        {
            is_picture_create = false;
            return true;
        }
        return false;
    }

    protected void spark_create(string spark_str,int shang, int you)
    {
       var a = global.instance_create<UnitScript>(boss_prefab.obj_spark_obj,transform.position,Quaternion.identity).return_obj.GetComponent<Event_boss_spark>();
       a.tmp.text =  spark_str;
       a.set_pos(shang,you);
    }
    protected virtual void scr_afterimage_create(float _time)
    {
        if (afterimage_time <= 0)
        {
var a = global.instance_create<UnitScript>(boss_prefab.obj_afterimage, main.position, Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", -1); }).return_obj;
            a.GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            a.transform.localScale = main.localScale;
            afterimage_time = _time;
        }
        else
            afterimage_time -= Time.deltaTime;
    }
    protected virtual void scr_boss_picture_create_no_bool(int pic_num, bool is_right = true,bool is_sound = true)
    {
        if(is_sound)
            GameWorld.Instance.sound_play(boss_prefab.dazhao);
        GameObject obj;
        if (is_right)
        {
            obj = global.instance_create<UnitScript>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x + 5, global.main_camera_pos.y), Quaternion.identity, item => { }, o => { global.sorting_set(o, "layer_boss", 0); }).return_obj;
            obj.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];
        }
        else
        {
            obj = global.instance_create<UnitScript>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x - 5, global.main_camera_pos.y), Quaternion.identity, item => { }, o => { global.sorting_set(o, "layer_boss", 0); }).return_obj;
            obj.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];
            var a = obj.GetComponent<Event_boss_image>();
            a.is_right = false;
            a.Start_Init();
        }
    }
    protected virtual int skill_set()
    {
        return main_skill_pool
        .Where(item => item != last_skill)
        .OrderBy(x => Random.value)  // 随机排序
        .First();
    }

    public virtual void anim_event()
    {

    }
    public virtual void idle_anim_set()
    {
    }
}
