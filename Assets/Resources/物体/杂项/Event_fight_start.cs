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
    void Start()
    {
        GameWorld.Instance.sound_play( snd_readysetplant);
        animation_script.animation_play(spineAnimationState, 0, ani_idle, false, 0.33f);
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
            global.instance_create(obj_shovel_back, global.main_camera_pos + new Vector3(4 - 0.948f,  3-0.36f, 10), Quaternion.identity, "layer_menu", 0);
        }
    }
}
