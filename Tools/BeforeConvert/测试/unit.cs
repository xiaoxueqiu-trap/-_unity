using UnityEngine;
using System.Collections.Generic;
using Spine.Unity.Examples;
using Spine.Unity;
using Spine;
using UnityEngine.Rendering;

public class UnitAttackSystem : MonoBehaviour
{
    [SerializeField] private SpineSkinSwapper skinSwapper;  // Inspector 里拖进来
    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation;

    private string ani_idle;
    private string ani_walk;
    private string ani_death;
    private float[] anim_speed;

    private int ani_action;

    public bool yibian = true;

    // Start is called before the first frame update
    private void Awake()
    {
        skeletonAnimation = transform.GetComponent<SkeletonAnimation>();
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;
    }
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        if (yibian)
        {
            var characterSkin = new Skin("yibian");
            var skeletonData = skeleton.Data;
            // Note that the result Skin returned by calls to skeletonData.FindSkin()
            // could be cached once in Start() instead of searching for the same skin
            // every time. For demonstration purposes we keep it simple here.
            characterSkin.AddSkin(skeletonData.FindSkin("sanxian"));
            characterSkin.AddSkin(skeletonData.FindSkin("jianguo"));
            characterSkin.AddSkin(skeletonData.FindSkin("flag"));
            skeleton.SetSkin(characterSkin);
            // 2. 再初始化换图
            skinSwapper.Init();
            animation_script.animation_play(spineAnimationState, 1, "异变/jianguo_idle", true, 0.8f);
            animation_script.animation_play(spineAnimationState, 2, "异变/sanxian_shooting", true, 0.8f);
            animation_script.animation_play(spineAnimationState, 3, "anim_flag", true, 1f);
        }

        string[] _walk = { "anim_walk2" };
        string[] _idle = { "anim_idle", "anim_idle2" };
        string[] _death = { "anim_death", "anim_death2" };
        ani_idle = _idle[UnityEngine.Random.Range(0, _idle.Length)];
        ani_walk = _walk[UnityEngine.Random.Range(0, _walk.Length)];
        ani_death = _death[UnityEngine.Random.Range(0, _death.Length)];

        anim_speed = new float[] { UnityEngine.Random.Range(0.4f, 0.6f), 1f, 0.7f, 0f };

        // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
        animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[0]);
        bool[] is_tongue = { false, true };
        skeleton.FindSlot("Zombie_cone1").Attachment = null;
        skeleton.FindSlot("Zombie_outerarm_screendoor").A = 0;
        skeleton.FindSlot("Zombie_innerarm_screendoor_hand").A = 0;
        skeleton.FindSlot("Zombie_screendoor1").A = 0;
        skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
        //skeleton.FindSlot("Zombie_flaghand").Attachment = null;
        skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
        skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
        skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
        if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
            skeleton.FindSlot("Zombie_tongue").A = 0;

        animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_bucket1", "Zombie_bucket2", 0f, 0f);
    
    }

    public void Start()
    {
        Event_Init_Set();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 血量低于阈值 → 状态 1（破损），否则状态 0（完好）
            skinSwapper.SetPartState("gaojianguo/Tallnut_body", 1);
            skinSwapper.SetPartState("Zombie_outerarm_upper", 1);
        }
    }
}