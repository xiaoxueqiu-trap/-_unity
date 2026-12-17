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

public class Event_longqiujun : plantparent
{
    [SerializeField] private SpriteRenderer _renderer;
    private MaterialPropertyBlock _propBlock;
    [SerializeField] private AudioClip bao1;
    [SerializeField] private AudioClip bao2;

    private Animator animator;
    private float anim_speed;
    private int rank = 0;
    private bool is_part = true;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        animator =  main_child.GetComponent<Animator>();
        _propBlock = new MaterialPropertyBlock();
        init();
        unbeatable = true;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (carddata != null)
        {
            animator.Play("idle");
            rank = 0;
            this_collider.enabled = true;
            is_part = true;
            GameWorld.sound_play(bao1);

            //绘制
            color_calculate();
            if (_renderer != null)
            {
                _renderer.GetPropertyBlock(_propBlock);
                draw_event(_propBlock);
                if (longqiujun_skill)
                {
                    _propBlock.SetFloat("_EnableEffect", 1f);
                }
                else
                {
                    _propBlock.SetFloat("_EnableEffect", 0f);
                }
                //透明度改由 SpriteRenderer.color 控制（shader 已不再使用 _Fade）
                _renderer.color = new Color(_renderer.color.r, _renderer.color.g, _renderer.color.b, longqiujun_skill ? 0.5f : 1f);
                _renderer.SetPropertyBlock(_propBlock);
            }
        }
    }

    protected override void On_Start_Init()
    {
        base.On_Start_Init();

        is_part = true;
        animator.Play("idle");
        anim_speed = 1;
        this_collider.enabled = true;
        rank = 0;
        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            if (longqiujun_skill)
            {
                _propBlock.SetFloat("_EnableEffect", 1f);
            }
            else
            {
                _propBlock.SetFloat("_EnableEffect", 0f);
            }
            //透明度改由 SpriteRenderer.color 控制（shader 已不再使用 _Fade）
            _renderer.color = new Color(_renderer.color.r, _renderer.color.g, _renderer.color.b, longqiujun_skill ? 0.5f : 1f);
            _renderer.SetPropertyBlock(_propBlock);
        }
        GameWorld.sound_play(bao1);
        temp_unbeatable = now_speed != 0 && (unbeatable || unbeatable_time > 0);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        animator.speed = now_speed * anim_speed;
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8f && is_part && rank > 0)
        {
            global.instance_create<Event_partical>(global.obj_partical, transform.position, Quaternion.Euler(new Vector3(0, 0, 90)), item =>
            {
                item.Play("longqiujun_boom");
            }, o => { global.sorting_set(o, "layer_partical", 0); });
            is_part = false;
            GameWorld.sound_play(bao2);
            this_collider.enabled = false;
            delete_this();
            global.zhanwei_remove(zhanwei_select, zhanwei_id);
            return;
        }
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1 && now_speed > 0)
        {
            switch (rank)
            {
                case 0:
                    animator.Play("boom");
                    rank++;
                    break;
                case 1:
                    //自己正在发动复活：判定时忽略自己（龙球菌自身也是植物，会挡住自己所在格）
                    global.terrain.fuhuo_caster = this;
                    for(int i = -1; i <= 1; i++)
                    for(int j = -1; j <= 1; j++)
                    {
                        var pos = new Vector3Int(i,j);
                        global.terrain.make_fuhuo(grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y) + pos);
                    }
                    global.terrain.fuhuo_caster = null;

                    rank++;
                    break;
                case 2:
                    scr_die(is_fuhuo, is_toumin);
                    break;
            }
        }
        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            if (longqiujun_skill)
            {
                _propBlock.SetFloat("_EnableEffect", 1f);
            }
            else
            {
                _propBlock.SetFloat("_EnableEffect", 0f);
            }
            //透明度改由 SpriteRenderer.color 控制（shader 已不再使用 _Fade）
            _renderer.color = new Color(_renderer.color.r, _renderer.color.g, _renderer.color.b, longqiujun_skill ? 0.5f : 1f);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
}