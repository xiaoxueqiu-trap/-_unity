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
    private SpriteRenderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float anim_speed;
    private int ani_action;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        _propBlock = new MaterialPropertyBlock();
        
        _renderer = main_child.GetComponent<SpriteRenderer>();

        init();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        //»æÖÆ
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            if (longqiujun_skill)
            {
                _propBlock.SetFloat("_EnableEffect", 1f);
                _propBlock.SetFloat("_Fade", 0.5f);
            }
            else
            {
                _propBlock.SetFloat("_Fade", 1f);
                _propBlock.SetFloat("_EnableEffect", 0f);
            }
            _renderer.SetPropertyBlock(_propBlock);
        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        //»æÖÆ
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            if (longqiujun_skill)
            {
                _propBlock.SetFloat("_EnableEffect", 1f);
                _propBlock.SetFloat("_Fade", 0.5f);
            }
            else
            {
                _propBlock.SetFloat("_Fade", 1f);
                _propBlock.SetFloat("_EnableEffect", 0f);
            }
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
}