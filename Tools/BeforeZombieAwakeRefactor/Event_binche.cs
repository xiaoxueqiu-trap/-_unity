using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_binche : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_zaboni_ice;
    [SerializeField] private GameObject obj_zaboni_boom;
    [SerializeField] private AudioClip zha_sound;
    [SerializeField] private AudioClip die_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;

    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation2;

    private string ani_idle;
    private string ani_death;
    private string ani_death2;
    private float[] anim_speed;

    private int ani_action;

    [Header("移速")]
    public float normal_speed = 1f;
    [Header("我方判定大小")]
    public Vector2 eat_data2 = new Vector2(0.4f, 0.8f);

    private float phy_hp1;
    private float phy_hp2;
    private float phy_rank;
    private GameObject smoke;
    public Event_zaboni_ice_mask zaboni_ice;

    Spine.EventData eventshootData;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventshootName;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        _propBlock = new MaterialPropertyBlock();
        _renderer = main_child.GetComponent<MeshRenderer>();
        skeletonAnimation = main_child.GetComponent<SkeletonAnimation>();
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        butter_hat = main.Find("Cornpult_butter_splat");
        ice_shadow = main.Find("icetrap");
        smoke = main.Find("obj_zaboni_smoke").gameObject;

        butter_hat.gameObject.SetActive(false);
        ice_shadow.gameObject.SetActive(false);
        smoke.SetActive(false);
        
        ani_idle = "anim_drive";
        ani_death = "anim_wheelie1";
        ani_death2 = "anim_wheelie2";

        anim_speed = new float[] { UnityEngine.Random.Range(0.5f, 0.6f), 0.5f, 0.5f };

        // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[0]);
    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        no_butter = true;
        no_cool = true;
        no_ice = true;
        if (zaboni_ice != null)
        {
            if (zaboni_ice.layer_num != layer_num)
            {
                zaboni_ice.binche.Remove(this);
                zaboni_ice_create();
            }
        }
        else
        {
            zaboni_ice_create();
        }

        var characterSkin = new Skin("yibian");
        var skeletonData = skeleton.Data;
        if (hete_sanxian)
        {
            characterSkin.AddSkin(skeletonData.FindSkin("sanxian"));
            animation_script.animation_play(spineAnimationState, 2, "异变/sanxian_shooting", true, 0.8f);
        }
        
        if (hete_data != null)
        {
            if(hete_data.皮肤 != "")
            {
                characterSkin.AddSkin(skeletonData.FindSkin(hete_data.皮肤));
                if (hete_data.动画 != "")
                {
                    animation_script.animation_play(spineAnimationState, 1, "异变/" + hete_data.插槽图, true, hete_data.动画速度);
                    hete_Entry = spineAnimationState.GetCurrent(1);
                }
            }
            else
            {
                characterSkin.AddSkin(skeletonData.FindSkin("main"));
                if(hete_data.插槽图 != null)
                {
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_head", hete_data.插槽图, hete_data.位置.x, hete_data.位置.y);
                    skeleton.FindSlot("Zombie_head").A = 0;
                    skeleton.FindSlot("Zombie_hair").A = 0;
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                    skeleton.FindSlot("Zombie_jaw").A = 0;
                }
                else
                {
                    Debug.LogWarning("皮肤和插槽图都不存在");
                }
            }
        }
        else
        {
            characterSkin.AddSkin(skeletonData.FindSkin("main"));
        }
        skeleton.SetSkin(characterSkin);
        skinSwapper.Init();

        //动画变量
        ani_action = 0;
        phy_hp1 = phy_allhp * 2 / 3;
        phy_hp2 = phy_allhp / 3;
        phy_rank = -1;
        normal_hsp = normal_speed;

        eat_plant = null;
        eventshootData = skeletonAnimation.Skeleton.Data.FindEvent(eventshootName);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;

        //绘制
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        //被魅惑时不产生冰道，并把自己从已有冰道里摘掉；魅惑解除后会重新生成
        if (is_plant)
        {
            if (zaboni_ice != null)
            {
                zaboni_ice.binche.Remove(this);
                zaboni_ice = null;
            }
        }
        else if (zaboni_ice != null)
        {
            if (zaboni_ice.layer_num != layer_num)
            {
                zaboni_ice.binche.Remove(this);
                zaboni_ice_create();
            }
        }
        else
        {
            zaboni_ice_create();
        }

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        // 计算当前帧（假设动画是30fps）
        var currentFrame = animationTime * global.FPS;

        //被灰烬炸死
        if (byboom)
        {
            if (is_noyinxing == 1)
            {
                var pos = Vector3.zero;
                if (is_water)
                    pos = main_org_pos[0][1];
                global.instance_create<Event_zombieboom>(zombie_prefab_use.obj_zombieboom, view_pos + pos, Quaternion.identity, item =>
                {
                    item.gameObject.transform.localScale = main_child.lossyScale * 0.5f;
                    item.zhanwei_select = zhanwei_select;
                    item.zhanwei_id = zhanwei_id;
                    item.anim_name = "冰车";
                    item.draw_event(is_mask || is_water, view_pos.y - mask_depth);
                }, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
                is_recycle_zhanwei = false;
            }
            Destroy(gameObject);
            return;
        }

        //控制特效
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
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_head").Bone;
                Vector3 butter_wpos = skeletonAnimation.transform.TransformPoint(new Vector3(butter_bone.WorldX, butter_bone.WorldY));
                butter_hat.transform.position = butter_wpos + butter_offset;
                is_butter = true;
            }
        }
        else if (is_butter)
        {
            butter_hat.gameObject.SetActive(false);
            is_butter = false;
        }

        //死亡前才会进行的进程
        if (!is_die)
        {
            currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
            if (hete_Entry != null)
                hete_Entry.TimeScale = now_speed * hete_data.动画速度;

            color_calculate();

            //移动
            if (ani_action == 0 && now_speed > 0)
            {
                //是否在啃植物
                if (is_plant)
                    eat_plant = scr_justify_zombie_eat(transform.position, eat_data2, 2, 0, true);
                else
                    eat_plant = scr_justify_zombie_eat(transform.position, eat_data, 2, 0, true);
                if (eat_plant != null)
                {
                    if (eat_plant is plantparent p)
                    {
                        if (p.is_zache)
                        {
                            GameWorld.Instance.sound_play(zha_sound);
                            p_and_z_script.scr_hurt_calculate(300, eat_plant,this,0);
                            if (boxcollider != null)
                            { 
                                Destroy(boxcollider);
                                hat_hp = 0;
                                defence_hp = 0;
                                phy_hp = 0;

                                butter = 0;
                                ice = 0;
                                dizzy = 0;
                                ani_action = UnityEngine.Random.Range(1, 3);
                                now_speed = cool_speed * global.zombierampage;
                                currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
                                switch (ani_action)
                                {
                                    case 1:
                                        smoke.SetActive(true);
                                        animation_script.animation_play(spineAnimationState, 0, ani_death, false, anim_speed[ani_action]);
                                        break;
                                    case 2:
                                        animation_script.animation_play(spineAnimationState, 0, ani_death2, false, anim_speed[ani_action]);
                                        die_time /= 2;
                                        break;
                                }
                                is_die = true;
                            }
                            return;
                        }
                        p.scr_squash();
                    }
                }
                float the_speed = currentEntry.TimeScale * main.localScale.x;
                normal_hsp = normal_speed * the_speed;
                transform.position -= new Vector3(normal_hsp, 0) * Time.deltaTime;
            }
            else
                normal_hsp = 0;

            //血量展示僵尸形态
            if (phy_hp > phy_allhp)
                phy_hp = phy_allhp;

            if (phy_hp > phy_hp1 && phy_rank != 0)
            {
                phy_rank = 0;
                skinSwapper.SetPartState("Zombie_zamboni_1", 0);
                skinSwapper.SetPartState("Zombie_zamboni_2", 0);
            }

            if (phy_hp <= phy_hp1 && phy_hp > phy_hp2 && phy_rank != 1)
            {
                phy_rank = 1;
                skinSwapper.SetPartState("Zombie_zamboni_1", 1);
                skinSwapper.SetPartState("Zombie_zamboni_2", 1);
            }

            if (phy_hp <= phy_hp2 && phy_rank != 2)
            {
                phy_rank = 2;
                smoke.SetActive(true);
                skinSwapper.SetPartState("Zombie_zamboni_1", 2);
                skinSwapper.SetPartState("Zombie_zamboni_2", 2);
            }
            if (phy_hp <= 80)
            {
                main_reset_rank[0][4] = 2;
                //抖动
                var shake_x = UnityEngine.Random.Range(-0.01f, 0.01f);
                var shake_y = UnityEngine.Random.Range(-0.03f, 0f);
                main_pos[0][4] = new Vector3(shake_x, shake_y);
                phy_hp -= 20 * Time.deltaTime;
            }

            if (phy_hp <= 0)
            {
                boom();
            }
        }
        else
        {
            if (boxcollider != null)
                Destroy(boxcollider); ;

            if (currentEntry.IsComplete)
            {
                if (!is_die_stop)
                {
                    currentEntry.TimeScale = 0;
                    is_die_stop = true;
                }
            }
            if (is_die_stop)
            {
                if (ani_action == 1)
                {
                    main_reset_rank[0][4] = 2;
                    //抖动
                    var shake_x = UnityEngine.Random.Range(-0.01f, 0.01f);
                    var shake_y = UnityEngine.Random.Range(-0.03f, 0f);
                    main_pos[0][4] = new Vector3(shake_x, shake_y);
                }

                die_time -= Time.deltaTime;
                if (die_time <= 0)
                {
                    boom(ani_action == 2);
                }
            }
        }
        //绘制
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        bool eventMatch2 = (eventshootData == e.Data);
        if (eventMatch2 && hete_parent != null && hete_data.is_fight)
        {
            hete_parent.is_fight = true;
        }
    }
    private void zaboni_ice_create()
    {
        //被魅惑的冰车不产生冰道
        if (is_plant)
        {
            if (zaboni_ice != null)
            {
                zaboni_ice.binche.Remove(this);
                zaboni_ice = null;
            }
            return;
        }

        var dy = 0f;
        if (global.process <= 6)
        {
            dy = grass_script.scr_grass(0, layer_num).y;
        }
        else
        {
            dy = self_transform.position.y;
        }
        var x1 = transform.position.x + 0.5f;
        var x2 = transform.position.x + 0.8f;
        var xcenter = x1 + (x2 - x1) / 2;
        var new_pos = new Vector3(xcenter, dy);
        //Physics.SyncTransforms();
        int count = Physics.OverlapSphereNonAlloc(new_pos, 0.01f, _buffer, LayerMask.GetMask("bindao"));
        for (int i = 0; i < count; i++)
        {
            if (Event_zaboni_ice_mask.zaboni_ice_all.TryGetValue(_buffer[i], out var component))
            {
                if (component.temp_time > 0)
                {
                    if(!component.binche.Contains(this))
                        component.binche.Add(this);
                    zaboni_ice = component;
                    return;
                }
            }
        }
        global.instance_create<UnitScript>(obj_zaboni_ice, new Vector3(0, dy), Quaternion.identity, null, o => { var component2 = o.transform.Find("collider").GetComponent<Event_zaboni_ice_mask>();
            component2.binche.Add(this);
            component2.layer_num = layer_num;
            zaboni_ice = component2;
            component2.org_dy = dy;
            component2.ice.transform.position = new Vector3(x1, dy) + global.terrian_set(new Vector3(x1, 0), true);
            component2.right_ice.transform.position = new Vector3(x2, dy) + global.terrian_set(new Vector3(x2, 0), true);
            component2.self_transform.position = new Vector3(xcenter, dy);; global.sorting_set(o, "layer_shadow", -1); });
    }

    public override void change_pos(float posy)
    {
        base.change_pos(posy);
        if (zaboni_ice != null)
        {
            zaboni_ice.binche.Remove(this);
            zaboni_ice_create();
        }
    }

    private void boom(bool is_zha = false)
    {
        GameWorld.Instance.sound_play(die_sound);
        Vector3 pos = Vector3.zero;
        if (is_zha)
        { 
            pos = main.position + new Vector3(1f, 0.5f);
        }
        else
        {
            pos = main.position + new Vector3(0, 0.5f);
        }
        global.instance_create<Event_partical>(global.obj_partical, pos, Quaternion.identity, item =>
        {
            item.Play("冰车爆炸");
            item.transform.localScale = new Vector3(0.7f, 0.7f);
        }, o => { global.sorting_set(o, "layer_partical", 2); });
        global.instance_create<UnitScript>(obj_zaboni_boom, pos + new Vector3(0, 0.5f), Quaternion.identity, null, o => { global.sorting_set(o, "layer_partical", 1); });
        Destroy(gameObject);
    }
}