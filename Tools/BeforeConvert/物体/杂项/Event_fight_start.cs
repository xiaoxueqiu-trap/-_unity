using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
public class Event_fight_start : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_fightcontrol;
    public GameObject obj_shovel_back;
    public AudioClip snd_readysetplant;

    [SpineAnimation]
    public string ani_idle;

    SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;

    private void Awake()
    {
        skeletonAnimation = transform.GetChild(0).GetComponent<SkeletonAnimation>();

        spineAnimationState = skeletonAnimation.AnimationState;
    }
    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        GameWorld.Instance.sound_play( snd_readysetplant);
        animation_script.animation_play(spineAnimationState, 0, ani_idle, false, 0.33f);
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);

        if (currentEntry.IsComplete)
        {
            Destroy(gameObject);
            global.process = 6;
            var a = global.instance_create(obj_fightcontrol, global.main_camera_pos + new Vector3(4, -3, 10), Quaternion.identity, "layer_ui", 0).GetComponent<Event_fightcontrol>();
            global.choose_nownum = 0;
            global.ui.fightcontrol = a;

            var pos = global.main_camera_pos + new Vector3(4 - 0.948f, 3 - 0.36f, 10);
            if (global.longcard)
            {
                if (global.fight_data.本关模式 == Fight_data.mood.传送带)
                {
                    pos = global.longcard.transform.position + new Vector3(5.16f + 0.35f, - 0.36f);
                }
                else
                {
                    var a2 = global.longcard.transform.Find("SeedBank");
                    if (a2)
                    {
                        pos = a2.position + new Vector3(0.35f, - 0.36f);
                    }
                }
            }    
            global.instance_create(obj_shovel_back, pos, Quaternion.identity, "layer_longcard2", -100);
        }
    }
}
