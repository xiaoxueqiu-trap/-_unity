using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Event_jianongpao : plantparent, Event_mouseclick.normalobject_click
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_jianongpao_bullet;
    [SerializeField] private GameObject obj_jianongpao_mubiao;
    [SerializeField] private AudioClip ready_sound;
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_idle;
    [SpineAnimation]
    public string ani_getbullet;
    [SpineAnimation]
    public string ani_idle2;
    [SpineAnimation]
    public string ani_fight;

    SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;

    private Vector3Int temp_grasspos2;
    public Transform mouseclick;
    public Vector3 mubiao_position;
    public bool fight = false;
    [Header("伤害")]
    public float atk = 1800;
    [Header("炮弹装填时间")]
    public float all_time = 15f;
    [Header("炮弹装填初始时间")]
    public float now_time = 5f;

    Spine.EventData eventData;
    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventName;

    Spine.EventData eventsoundData;
    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventsoundName;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();

        temp_grasspos2 = grass_script.scr_grass_reversal(self_transform.position.x + global.grass_dx, self_transform.position.y, false);
        if (temp_grasspos2.x >= 1 && temp_grasspos2.y <= 9 && temp_grasspos2.y >= 1 && temp_grasspos2.y <= global.本关行数)
            global.terrain.terrain_infos[temp_grasspos2.y - 1].plants[temp_grasspos2.x - 1].Add(this);

        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        _propBlock = new MaterialPropertyBlock();
        
        _renderer = main_child.GetComponent<MeshRenderer>();
        skeletonAnimation = main_child.GetComponent<SkeletonAnimation>();
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        init();
        mouseclick = main.Find("obj_mouseclick");
        mouseclick.GetComponent<Event_mouseclick>().main = this;

        mouseclick.gameObject.SetActive(false);
    }
    protected override void Start()
    {
        base.Start();
        var random_num = UnityEngine.Random.Range(0.45f, 0.55f);
        //                         idle,get,idle2,fight
        anim_speed = new float[] { random_num, 1f, random_num, 0.5f};

        //动画变量
        ani_action = 0;

        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);

        eventData = skeletonAnimation.Skeleton.Data.FindEvent(eventName);
        eventsoundData = skeletonAnimation.Skeleton.Data.FindEvent(eventsoundName);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;

        //绘制
        color_calculate();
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

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed[ani_action];

        switch (ani_action)
        {
            case 0:
                if (now_time > 0)
                {
                    now_time -= Time.deltaTime;
                }
                else
                {
                    GameWorld.Instance.sound_play(ready_sound);
                    ani_action = 1;
                    animation_script.animation_play(spineAnimationState, 0, ani_getbullet, false, anim_speed[ani_action]);
                }
                break;
            case 1:
                if (currentEntry.IsComplete)
                {
                    ani_action = 2;
                    animation_script.animation_play(spineAnimationState, 0, ani_idle2, true, anim_speed[ani_action]);
                    mouseclick.gameObject.SetActive(true);
                }
                break;
            case 2:
                if (fight)
                {
                    fight = false;
                    ani_action = 3;
                    animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[ani_action]);
                }
                break;
            case 3:
                if (currentEntry.IsComplete)
                {
                    ani_action = 0;
                    animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                    now_time = all_time;
                }
                break;
        }
        
        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }

    public override plantparent place_set(Vector3 new_pos, float speed)
    {
        if (is_delete_this)
            return null;

        if (!huge_no_move)
        {
            huge_no_move = true;
        }
        else
        {
            return null;
        }

        end_pos = new_pos;
        if (speed > 0)
        {
            change_pos_speed = speed;
            is_change_pos = false;
        }
        else
        {
            self_transform.position = new_pos;
            layer_set();
            zhanwei_set();
        }

        var grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);
        var grasspos2 = grass_script.scr_grass_reversal(end_pos.x + global.grass_dx, end_pos.y, false);

        Vector3Int _temp_grasspos = temp_grasspos;
        Vector3Int _temp_grasspos2 = temp_grasspos2;
        if (grasspos != _temp_grasspos)
        {
            if (grasspos != _temp_grasspos2)
            {
                if (grasspos.x >= 1 && grasspos.x <= 9 && grasspos.y >= 1 && grasspos.y <= global.本关行数)
                    global.terrain.terrain_infos[grasspos.y - 1].plants[grasspos.x - 1].Add(this);
            }
            if (grasspos2 != _temp_grasspos)
            {
                if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
                    global.terrain.terrain_infos[temp_grasspos.y - 1].plants[temp_grasspos.x - 1].Remove(this);
            }
            temp_grasspos = grasspos;
        }

        
        if (grasspos2 != _temp_grasspos2)
        {
            if (grasspos2 != _temp_grasspos)
            {
                if (grasspos2.x >= 1 && grasspos2.x <= 9 && grasspos2.y >= 1 && grasspos2.y <= global.本关行数)
                    global.terrain.terrain_infos[grasspos2.y - 1].plants[grasspos2.x - 1].Add(this);
            }
            if (grasspos != _temp_grasspos2)
            {
                if (temp_grasspos2.x >= 1 && temp_grasspos2.y <= 9 && temp_grasspos2.y >= 1 && temp_grasspos2.y <= global.本关行数)
                    global.terrain.terrain_infos[temp_grasspos2.y - 1].plants[temp_grasspos2.x - 1].Remove(this);
            }
            temp_grasspos2 = grasspos2;
        }
        return this;
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        var grasspos = grass_script.scr_grass_reversal(self_transform.position.x + global.grass_dx, self_transform.position.y);
        if (grasspos.x >= 1 && grasspos.x <= 9 && grasspos.y >= 1 && grasspos.y <= global.本关行数)
            global.terrain.terrain_infos[grasspos.y - 1].plants[grasspos.x - 1].Remove(this);
        if (grasspos != temp_grasspos2)
            if (temp_grasspos2.x >= 1 && temp_grasspos2.y <= 9 && temp_grasspos2.y >= 1 && temp_grasspos2.y <= global.本关行数)
                global.terrain.terrain_infos[temp_grasspos2.y - 1].plants[temp_grasspos2.x - 1].Remove(this);
    }

    public void OnClick()
    {
        if(ani_action == 2 && !fight)
        {
            global.is_click = 1;
            var temp = global.instance_create(obj_jianongpao_mubiao, transform.position, Quaternion.identity, "layer_ui", 1).GetComponent<Event_jianongpao_mubiao>();
            temp.obj = this;
        }
    }
    private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        //bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        bool eventMatch = (eventData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Play();
        }
        eventMatch = (eventsoundData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            GameWorld.Instance.sound_play(fight_sound);
        }
    }
    private void Play()
    {
        var bullet = global.instance_create(obj_jianongpao_bullet, main_child.position + new Vector3(0.021f, 2.595f, 0), Quaternion.identity, layer_id, zhanwei_nowid);
        var bulletmask = bullet.transform.GetComponent<Event_jianengpao_bullet>();
        bulletmask.is_plant = is_plant;
        bulletmask.atk = atk;
        bulletmask.layer_mask = layer_mask;
        bulletmask.mubiao_position = mubiao_position;
        bulletmask.real_position = mubiao_position - global.terrian_set(mubiao_position);
    }
}