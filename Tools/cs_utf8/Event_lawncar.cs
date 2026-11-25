using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_lawncar : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip launch_sound;
    [Header("速度")]
    public float hsp;
    [Header("减缓速度倍率")]
    public float dishsp_mul = 0.1f;
    [Header("碰到僵尸后减缓时间")]
    public float dis_time = 0.33f;
    private Transform main;
    private CharacterController cc;
    private Collider potal_co;
    private float temp_time = 0;

    [SpineAnimation]
    public string ani_idle;

    SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    // Start is called before the first frame update
    void Start()
    {
        main = transform.GetChild(0);
        cc = GetComponent<CharacterController>();
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;
        skeletonAnimation = main.GetChild(0).GetComponent<SkeletonAnimation>();
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        GameWorld.Instance.sound_play(launch_sound);
        animation_script.animation_play(spineAnimationState,0, ani_idle, true, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (temp_time > 0)
        {
            temp_time -= Time.deltaTime;
            cc.Move(new Vector3(hsp * dishsp_mul, 0, 0) * Time.deltaTime);
        }
        else
            cc.Move(new Vector3(hsp, 0, 0) * Time.deltaTime);
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;

        if (transform.position.x > global.main_camera_pos.x + 7f)
        {
            Destroy(gameObject);
        }
            
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision_script.collision_all.TryGetValue(collision, out var component))
        {
            if (component is zombie_normal z) 
            {
                z.is_car_death = true;
                temp_time = dis_time;
            }
        }
        else if (Event_portal.portal_all.TryGetValue(collision, out var component2))
        {
            if (potal_co != collision)
            {
                potal_co = component2.other_portal.this_collider;
                Vector3 delta = component2.other_portal.transform.position - transform.position;
                cc.Move(delta);
            }
        }
    }
}
