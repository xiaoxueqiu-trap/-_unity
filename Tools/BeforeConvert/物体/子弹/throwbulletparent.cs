using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class throwbulletparent : bulletparent
{
    [HideInInspector] public Vector3 y_position_offset;
    
    [Header("默认伤害")]
    public float atk = 20;
    [Header("是否为飞行子弹")]
    public int is_fly = 0;

    [HideInInspector] public gongyuan_parent obj_self;
    [HideInInspector] public bool is_plant = true;
    protected bool is_tankai = false;
    protected SpriteRenderer main_sprite;
    [HideInInspector] public Transform main;
    protected Transform shadow_transform;
    protected float tankai_time;
    [HideInInspector] public float hsp = 0;
    [HideInInspector] public float vsp = 0;
    [HideInInspector] public float vsp_shuiping = 0;
    [Header("重力大小")]
    public float gravity = 12f;

    //必需品
    [HideInInspector] public int zombie_layer_num = -1;
    [HideInInspector] public int layer_num;
    protected override void On_Start_Init()
    {
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_bullet_" + layer_num.ToString();
        sorting_group.sortingLayerName = layer_id;

        var terrain = global.terrian_set(transform.position);
        shadow_transform.localPosition = terrain;

        tankai_time = 0.3f;

        layer_mask_set();
        if (is_plant)
            layer_mask = zombie_mask;
        else
            layer_mask = plant_mask;
    }

    //兜底：还没加显式调用的创建点靠 Start 在下一帧初始化（幂等，不影响已显式初始化的）
    protected virtual void Start()
    {
        Start_Init();
    }
    //时停：植物子弹降饱和（配合 mat_hunse 的 _isGray）
    private MaterialPropertyBlock _shiting_block;
    private SpriteRenderer[] _shiting_srs;
    private Animator[] _shiting_animators;
    private ParticleSystem[] _shiting_ps;
    //时停：冻结瞬间的位置快照，防止任何东西在时停中把子弹挪走
    private bool _shiting_pos_cached = false;
    private Vector3 _shiting_main_pos;
    private Vector3 _shiting_root_pos;
    protected void shiting_gray_update()
    {
        //时停：粒子动画一并暂停
        if (_shiting_ps == null)
            _shiting_ps = GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < _shiting_ps.Length; i++)
        {
            if (_shiting_ps[i] == null)
                continue;
            if (global.is_shiting > 0)
            {
                if (_shiting_ps[i].isPlaying)
                    _shiting_ps[i].Pause();
            }
            else if (_shiting_ps[i].isPaused)
                _shiting_ps[i].Play();
        }
        //时停：有 Animator 的子弹暂停动画
        if (_shiting_animators == null)
            _shiting_animators = GetComponentsInChildren<Animator>(true);
        for (int i = 0; i < _shiting_animators.Length; i++)
        {
            if (_shiting_animators[i] != null)
                _shiting_animators[i].speed = global.is_shiting > 0 ? 0f : 1f;
        }
        if (_shiting_srs == null)
        {
            _shiting_srs = GetComponentsInChildren<SpriteRenderer>(true);
            _shiting_block = new MaterialPropertyBlock();
        }
        bool gray = global.is_shiting > 0 && is_plant;
        for (int i = 0; i < _shiting_srs.Length; i++)
        {
            var sr = _shiting_srs[i];
            if (sr == null)
                continue;
            sr.GetPropertyBlock(_shiting_block);
            _shiting_block.SetFloat("_isGray", gray ? 1f : 0f);
            if (gray)
            {
                _shiting_block.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                _shiting_block.SetFloat("_Grayscale", 1f);
                _shiting_block.SetFloat("GrayIntensity", 1f);
                _shiting_block.SetFloat("_RValue", 0.299f);
                _shiting_block.SetFloat("_GValue", 0.587f);
                _shiting_block.SetFloat("_BValue", 0.114f);
            }
            sr.SetPropertyBlock(_shiting_block);
        }
    }

    protected virtual void Update()
    {
        shiting_gray_update();
        if (global.is_shiting > 0)
        {
            if (!_shiting_pos_cached)
            {
                _shiting_pos_cached = true;
                _shiting_main_pos = main.localPosition;
                _shiting_root_pos = transform.position;
            }
            main.localPosition = _shiting_main_pos;
            transform.position = _shiting_root_pos;
            return;   //时停：位置/旋转/动画冻结，碰撞在子类里照常
        }
        _shiting_pos_cached = false;
        var terrain = global.terrian_set(transform.position);
        shadow_transform.localPosition = terrain;

        if (is_plant)
            layer_mask = zombie_mask;
        else
            layer_mask = plant_mask;
        if (!is_tankai)
        {
            layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
            layer_id = "layer_fight_line_bullet_" + layer_num.ToString();
            sorting_group.sortingLayerName = layer_id;
        }
        transform.position += new Vector3(hsp, vsp_shuiping) * Time.deltaTime;
        main.localPosition += new Vector3(0, vsp) * Time.deltaTime;
        vsp -= gravity * Time.deltaTime;

        if (main.position.y < shadow_transform.position.y)
        {
            main.position = new Vector3(main.position.x, shadow_transform.position.y);
            Destroy(gameObject);
        }
    }
    //时停：Animator 在 Update 之后才更新，这里再锁一次位置
    protected virtual void LateUpdate()
    {
        if (global.is_shiting > 0 && _shiting_pos_cached)
        {
            main.localPosition = _shiting_main_pos;
            transform.position = _shiting_root_pos;
        }
    }

    protected virtual void Awake()
    {
        self_transform = transform;
    }
}
