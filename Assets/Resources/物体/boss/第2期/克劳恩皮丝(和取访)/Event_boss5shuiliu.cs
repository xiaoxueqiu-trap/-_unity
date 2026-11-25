using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss5shuiliu : MonoBehaviour
{
    private Animator animator;

    private Transform main;
    public GameObject huomiao;
    protected Collider[] _buffer = new Collider[1000]; // ‘§∑÷≈‰ª∫≥Â«¯
    // Start is called before the first frame update
    private void Awake()
    {
        main = transform.parent;
        transform.localPosition = global.terrian_set(main.position);
        animator =  GetComponent<Animator>();
        animator.Play("ÀÆ÷˘√ª");
    }

    private void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(main.gameObject);
        }
    }

    public void anim_event()
    {
        if(huomiao != null)
            Destroy(huomiao.gameObject);
        else
        {
            var count = Physics.OverlapSphereNonAlloc(main.position, 0.1f, _buffer,
                LayerMask.GetMask("obstancle"));
            for (var i = 0; i < count; i++)
            {
                if (collision_script.obstancle_all.TryGetValue(_buffer[i], out var component))
                {
                    if(component.√˚≥∆ == "ª")
                        Destroy(component.gameObject);
                }
            }
        }
    }
}
