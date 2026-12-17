using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_dasuan : plantparent
{
    [SpineAnimation]
    public string ani_idle;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float anim_speed;

    private float hp_rank1;
    private float hp_rank2;
    private int rank;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        init();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (carddata != null)
        {
            //绘制
            color_calculate();
            if (_renderer != null)
            {
                _renderer.GetPropertyBlock(_propBlock);
                draw_event(_propBlock);
                _renderer.SetPropertyBlock(_propBlock);
            }
        }
    }

    protected override void On_Start_Init()
    {
        base.On_Start_Init();

        anim_speed = UnityEngine.Random.Range(0.45f, 0.55f);

        //动画变量

        //血量
        hp_rank1 = allhp / 3f * 2f;
        hp_rank2 = allhp / 3f;

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed);

        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
        temp_unbeatable = now_speed != 0 && (unbeatable || unbeatable_time > 0);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (hp > hp_rank1 && rank != 0)
        {
            rank = 0;
            skeleton.SetAttachment("Garlic_body1", "Garlic_body1");
            skeleton.FindSlot("Garlic_stem1").A = 1;
            skeleton.FindSlot("Garlic_stem2").A = 1;
            skeleton.FindSlot("Garlic_stem3").A = 1;
        }
        else if (hp <= hp_rank1 && hp > hp_rank2 && rank != 1)
        {
            rank = 1;
            skeleton.SetAttachment("Garlic_body1", "Garlic_body2");
            skeleton.FindSlot("Garlic_stem1").A = 1;
            skeleton.FindSlot("Garlic_stem2").A = 1;
            skeleton.FindSlot("Garlic_stem3").A = 1;
        }
        else if (hp <= hp_rank2 && rank != 2)
        {
            rank = 2;
            skeleton.SetAttachment("Garlic_body1", "Garlic_body3");
            skeleton.FindSlot("Garlic_stem1").A = 0;
            skeleton.FindSlot("Garlic_stem2").A = 0;
            skeleton.FindSlot("Garlic_stem3").A = 0;
        }

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);

        currentEntry.TimeScale = now_speed * anim_speed;
        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
}