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

public class Event_heye : plantparent
{
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    [SerializeField] private SpriteRenderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float anim_speed;
    private int ani_action;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        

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
        temp_unbeatable = now_speed != 0 && (unbeatable || unbeatable_time > 0);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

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