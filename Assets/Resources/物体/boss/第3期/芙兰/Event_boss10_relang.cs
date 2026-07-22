using Spine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_relang : MonoBehaviour
{
    protected Collider[] _buffer = new Collider[1000]; // ‘§∑÷≈‰ª∫≥Â«¯
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("ª≤®¿À");
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(gameObject);
        }
    }

    public void event_set()
    {
        Func<plantparent, bool> funcp = c => (!c.is_delete_this);
        Func<zombieparent, bool> funcz = _ => true;
        collision_script.scr_collision_line_justify(transform.position, transform.position + new Vector3(global.grass_dx * 4.5f, 0),false, _buffer, LayerMask.GetMask("plant", "plant2"), funcp, funcz, -2, gameObject,
            c => {c.end_pos += new Vector3(global.grass_dx, 0, 0); });
    }
}
