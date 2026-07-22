using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10buyechen : MonoBehaviour
{
    private Animator animator;
    private bool is_idle = false;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("start");
    }

    // Update is called once per frame
    void Update()
    {
        if(!is_idle)
        {
            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            {
                animator.Play("idle");
                is_idle = true;
            }
        }
    }
}
