using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4huomiao_anim : MonoBehaviour
{
    public float burn_alltime = 8;
    private float burn_time = 0;
    private Animator animator;
    public GameObject all;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.Play("»ðÃç");
        burn_time = burn_alltime;
    }

    // Update is called once per frame
    void Update()
    {
        if(burn_time > 0) 
            burn_time -= Time.deltaTime;
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            Destroy(all.gameObject);
    }

    public void return_frame()
    {
        if(burn_time > 0)
        {
            //Ö¸¶¨Ö¡²¥·Å
            int targetFrame = 10;
            AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
            float frameRate = clip.frameRate;
            float targetTime = targetFrame / frameRate;
            float normalizedRewindTime = targetTime / clip.length;
            animator.Play("»ðÃç", 0, normalizedRewindTime);
        } 
    }
}
