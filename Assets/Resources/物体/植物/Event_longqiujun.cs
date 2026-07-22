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
    private SpriteRenderer _renderer;
    private MaterialPropertyBlock _propBlock;

    private Animator animator;
    private float anim_speed;
    private int rank = 0;
    private bool is_part = true;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        main = transform.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        animator = main.GetComponent<Animator>();
        _propBlock = new MaterialPropertyBlock();
        _renderer = main.GetComponent<SpriteRenderer>();

        init();
    }
    protected override void Start()
    {
        base.Start();
        animator.Play("idle");
        anim_speed = 1;

        //»æÖÆ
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
        animator.speed = now_speed * anim_speed;
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8f && is_part && rank > 0)
        {
            var part = global.instance_create(global.obj_partical, transform.position, Quaternion.Euler(new Vector3(0, 0, 90)), "layer_partical", 0).GetComponent<Event_partical>();
            part.anim_name = "longqiujun_boom";
            is_part = false;
        }
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1 && now_speed > 0)
        {
            if (rank > 0)
            {
                for(int i = -1; i <= 1; i++)
                    for(int j = -1; j <= 1; j++)
                    {
                        var pos = new Vector3Int(i,j);

                        global.terrain.make_fuhuo(transform.position + new Vector3(i * global.grass_dx, j * global.grass_dy), grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y) + pos);
                    }
                scr_die(is_fuhuo, is_toumin);
            }
            else
            {
                animator.Play("boom");
                rank++;
            }
        }
        //»æÖÆ
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
}