using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//水上小推车：复制 lawncar 改的
//1. 自身在水的格子上时创建水花并播放 anim_water
//2. 碰到僵尸减速，播放 anim_landsuck / anim_suck，并给僵尸 kill = 2 秒杀
//3. spine 事件触发时播放音效（音效在面板拖）
//4. 吸僵尸过程中地块发生变化（水→陆地），切回当前地块的走路动画
//水花/入水音效/地块判断在父类 xiaotuiche_parent
public class Event_poolcar : xiaotuiche_parent
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip launch_sound;
    [SerializeField] private AudioClip[] suck_sounds;
    [SerializeField] private AudioClip[] spine_event_sounds;

    [Header("速度")]
    public float hsp = 8f;
    [Header("减缓速度倍率")]
    public float dishsp_mul = 0.1f;
    [Header("碰到僵尸后减缓时间")]
    public float dis_time = 0.33f;

    [Header("动画")]
    [SpineAnimation] public string ani_land = "anim_land";
    [SpineAnimation] public string ani_water = "anim_water";
    [SpineAnimation] public string ani_landsuck = "anim_landsuck";
    [SpineAnimation] public string ani_suck = "anim_suck";

    [Header("Spine 事件音效")]
    [SpineEvent(dataField: "skeletonAnimation")] public string event_name = "xi";

    //水路小推车：可以在水上跑
    protected override bool can_swim => true;

    private Transform main;
    private CharacterController cc;
    private Collider potal_co;
    private SkeletonAnimation skeletonAnimation;
    public Spine.AnimationState spineAnimationState;
    private SpriteRenderer shadow_render;
    private Spine.EventData event_data;

    private float temp_time = 0;
    private bool is_suck = false;

    private void Awake()
    {
        main = transform.GetChild(0);
        cc = GetComponent<CharacterController>();
        main.localPosition = global.terrian_set(transform.position);

        skeletonAnimation = main.GetChild(0).GetComponent<SkeletonAnimation>();
        spineAnimationState = skeletonAnimation.AnimationState;

        if (!string.IsNullOrEmpty(event_name))
            event_data = skeletonAnimation.Skeleton.Data.FindEvent(event_name);
        spineAnimationState.Event += HandleSpineEvent;

        //阴影：默认在 main 下
        var shadow = main.Find("obj_shadow");
        if (shadow != null)
            shadow_render = shadow.GetComponent<SpriteRenderer>();

        //初始化地块状态（水花/入水音效由父类处理）
        update_water_state();
        play_walk();
        update_shadow_layer();

        if (launch_sound != null)
            GameWorld.sound_play(launch_sound);
    }

    void Update()
    {
        //地块变化：水/陆地切换，切换走路动画（吸僵尸时也立即切换）
        int before = water_type;
        update_water_state();
        if (water_type != before)
        {
            play_walk();
            update_shadow_layer();
        }

        if (temp_time > 0)
        {
            temp_time -= Time.deltaTime;
            cc.Move(new Vector3(hsp * dishsp_mul, 0, 0) * Time.deltaTime);
        }
        else
        {
            if (is_suck)
                play_walk();
            cc.Move(new Vector3(hsp, 0, 0) * Time.deltaTime);
        }

        main.localPosition = global.terrian_set(transform.position);

        if (transform.position.x > global.main_camera_pos.x + 7f)
            Destroy(gameObject);
    }

    //按当前地块播放走路动画
    private void play_walk()
    {
        is_suck = false;
        string ani = water_type == 2 ? ani_water : ani_land;
        animation_script.animation_play(spineAnimationState, 0, ani, true, 0.5f);
    }

    //水里不显示影子，非水地块才显示
    private void update_shadow_layer()
    {
        if (shadow_render == null)
            return;

        shadow_render.enabled = water_type != 2;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision_script.collision_all.TryGetValue(collision, out var component))
        {
            if (component is zombie_normal z)
            {
                z.kill = 2;            //秒杀
                temp_time = dis_time;
                is_suck = true;
                string ani = water_type == 2 ? ani_suck : ani_landsuck;
                animation_script.animation_play(spineAnimationState, 0, ani, true, 0.5f);

                if (suck_sounds != null && suck_sounds.Length > 0)
                    GameWorld.sound_play(suck_sounds[UnityEngine.Random.Range(0, suck_sounds.Length)]);
            }
        }
        else if (Event_portal.portal_all.TryGetValue(collision, out var component2))
        {
            //进入传送门
            if (potal_co != collision)
            {
                potal_co = component2.other_portal.this_collider;
                Vector3 delta = component2.other_portal.transform.position - transform.position;
                cc.Move(delta);
            }
        }
    }

    private void HandleSpineEvent(TrackEntry trackEntry, Spine.Event e)
    {
        if (event_data != null && e.Data != event_data)
            return;
        if (spine_event_sounds != null && spine_event_sounds.Length > 0)
            GameWorld.sound_play(spine_event_sounds[UnityEngine.Random.Range(0, spine_event_sounds.Length)]);
    }

    private void OnDestroy()
    {
        if (spineAnimationState != null)
            spineAnimationState.Event -= HandleSpineEvent;
    }
}
