using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst.CompilerServices;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_lianzou : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip[] die_sound;
    [SerializeField] private AudioClip wupu;

    [Header("移速")]
    public float normal_speed = 0.5f;

    [Header("转速")]
    public float zhuan_speed = 180f;

    [Header("转植物间隔")]
    public float zhuan_time;
    private float temp_time;
    private Animator animator;
    private Animator animator2;
    private SpriteRenderer re;
    private MaterialPropertyBlock _propBlock;
    private float anim_speed;
    private Transform jianxi;
    private int rank = 0;
    private Vector3 jianxi_now_pos;
    private Vector3 mask_now_pos;
    private bool can_hit = false;
    private Transform zhuan;
    private Transform mask;
    private Transform shadow_mask;
    private List<plantparent> plant_list = new List<plantparent>();

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        animator = main_child.GetComponent<Animator>();
        re = main_child.GetComponent<SpriteRenderer>();
        _propBlock = new MaterialPropertyBlock();

        butter_hat = main.Find("Cornpult_butter_splat");
        ice_shadow = main.Find("icetrap");
        jianxi = main.Find("obj_boss1_jianxi");
        mask = jianxi.GetChild(0);
        shadow_mask = shadow.Find("mask");
        zhuan = shadow.GetChild(0);

        animator2 = jianxi.GetComponent<Animator>();

        butter_hat.gameObject.SetActive(false);
        ice_shadow.gameObject.SetActive(false);

        boxcollider.enabled = false;

        global.boss1_lian = true;
    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        animator2.Play("出现");
        anim_speed = 1;
        jianxi_now_pos = jianxi.position;
        mask_now_pos = mask.position;
        temp_time = zhuan_time;
        //插槽图
        if (re != null)
        {
            re.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            re.SetPropertyBlock(_propBlock);
        }
    }
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        animator.speed = now_speed * anim_speed;
        if (zhuan != null)
        {
            zhuan.eulerAngles += new Vector3(0, 0, zhuan_speed) * Time.deltaTime;
        }
        //被灰烬炸死
        if (byboom)
        {
            if (is_noyinxing == 1)
            {
                global.instance_create<Event_zombieboom>(zombie_prefab_use.obj_zombieboom, main_child.position, Quaternion.identity, item =>
                {
                    item.gameObject.transform.localScale = main_child.lossyScale * 0.5f;
                    item.zhanwei_select = zhanwei_select;
                    item.zhanwei_id = zhanwei_id;
                    item.anim_name = "普僵";
                    item.draw_event(is_mask, view_pos.y - mask_depth);
                }, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
                is_recycle_zhanwei = false;
            }
            Destroy(gameObject);
            return;
        }
        if (kill == 2)
            return;

        //插槽图��Ч
        if (ice > 0)
        {
            if (!is_ice)
            {
                ice_shadow.gameObject.SetActive(true);
                ice_shadow.transform.position = shadow.position;
                is_ice = true;
            }
        }
        else if (is_ice)
        {
            ice_shadow.gameObject.SetActive(false);
            global.instance_create<UnitScript>(zombie_prefab_use.obj_ice_break, shadow.position + new Vector3(0, 0.5f), Quaternion.identity, null, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
            is_ice = false;
        }

        if (butter > 0)
        {
            if (!is_butter)
            {
                butter_hat.gameObject.SetActive(true);
                butter_hat.transform.position = main.position + butter_offset;
                is_butter = true;
            }
        }
        else if (is_butter)
        {
            butter_hat.gameObject.SetActive(false);
            is_butter = false;
        }

        color_calculate();

        switch(rank)
        {
            case 0:
                if (animator2.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    animator2.Play("进行");
                    animator.Play("恋");
                    rank = 1;
                }
                break;
            case 1:
                if(transform.position.x < jianxi_now_pos.x && !can_hit)
                {
                    can_hit = true;
                    boxcollider.enabled = true;
                }
                if(transform.position.x + 1 < jianxi_now_pos.x)
                {
                    butter_hat.GetComponent<SpriteRenderer>().maskInteraction = SpriteMaskInteraction.None;
                    ice_shadow.GetComponent<SpriteRenderer>().maskInteraction = SpriteMaskInteraction.None;
                    main_child.GetComponent<SpriteRenderer>().maskInteraction = SpriteMaskInteraction.None;
                    if(shadow_sprrenderer)
                        shadow_sprrenderer.maskInteraction = SpriteMaskInteraction.None;
                    if(zhuan)
                        zhuan.GetComponent<SpriteRenderer>().maskInteraction = SpriteMaskInteraction.None;

                    animator2.Play("列车结束");
                    rank = 2;
                }
                break;
            case 2:
                if (animator2 != null)
                {
                    if (animator2.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                    {
                        rank = 3;
                        Destroy(jianxi.gameObject);
                        Destroy(shadow_mask.gameObject);
                    }
                }
                break;
        }
        if (rank > 0)
        {
            float the_speed = now_speed * main.localScale.x;
            normal_hsp = normal_speed * the_speed;
            transform.position -= new Vector3(normal_hsp, 0) * Time.deltaTime;
            if(jianxi)
                jianxi.transform.position = jianxi_now_pos;
            if (mask)
                mask.transform.position = mask_now_pos;
            if(shadow_mask)
                shadow_mask.transform.position = mask_now_pos;

            if (can_hit && now_speed > 0)
            {
                if (temp_grasspos.x >= 2 && temp_grasspos.x <= 8 && temp_grasspos.y >= 2 && temp_grasspos.y <= global.本关行数 - 1)
                {
                    temp_time -= Time.deltaTime * now_speed;
                    if (temp_time <= 0)
                    {
                        temp_time = zhuan_time;
                        boss_script.plant_place_set(plant_list,temp_grasspos + new Vector3Int(0, -1), temp_grasspos + new Vector3Int(1, -1),new Vector3(-global.grass_dx, 0), global.grass_dx * 2);
                        boss_script.plant_place_set(plant_list, temp_grasspos + new Vector3Int(-1, -1), temp_grasspos + new Vector3Int(-1, 0),new Vector3(0, -global.grass_dy), global.grass_dx * 2);
                        boss_script.plant_place_set(plant_list, temp_grasspos + new Vector3Int(-1, 1), temp_grasspos + new Vector3Int(0, 1),new Vector3(global.grass_dx, 0), global.grass_dx * 2);
                        boss_script.plant_place_set(plant_list, temp_grasspos + new Vector3Int(1, 0), temp_grasspos + new Vector3Int(1, 1),new Vector3(0, global.grass_dy), global.grass_dx * 2);
                        //这里防止移动后的物体的endpos在另一格子上然后又被移动造成循环，所以用huge_no_move打断令移动过的不参与二次计算
                        var num = plant_list.Count;
                        if (num > 0)
                            for (var i = 0; i < num; i++)
                                plant_list[i].huge_no_move = false;
                        plant_list.Clear();
                    }
                }
            }
        }

        if (phy_hp <= 0)
        {
            GameWorld.Instance.sound_play(die_sound[0]);
            GameWorld.Instance.sound_play(die_sound[UnityEngine.Random.Range(1, die_sound.Length)]);
            Destroy(gameObject);
        }

        if (re != null)
        {
            re.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            re.SetPropertyBlock(_propBlock);
        }

    }
    protected override void draw_event(MaterialPropertyBlock _propBlock)
    {
        _propBlock.SetFloat("Intensity", 1 + white_alpha);
        _propBlock.SetFloat("RedMult", tempcolor.r);
        _propBlock.SetFloat("GreenMult", tempcolor.g);
        _propBlock.SetFloat("BlueMult", tempcolor.b);
        _propBlock.SetColor("_Color", new Color(1, 1, 1, phy_hp/phy_allhp));

        //半边绘制
        if (is_mask)
        {
            _propBlock.SetFloat("_EnableClip", 1);
            _propBlock.SetFloat("_ClipBottomY", view_pos.y - mask_depth);
        }
        else
            _propBlock.SetFloat("_EnableClip", 0);
        _propBlock.SetFloat("_IsEnable", is_noyinxing);
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        global.boss1_lian = false;
    }
}