using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4huomiao : MonoBehaviour
{
    public float burn_alltime = 8;
    private float burn_time = 0;
    private Animator animator;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        burn_time = burn_alltime;
    }

    // Update is called once per frame
    void Update()
    {
        if(burn_time > 0) 
            burn_time -= Time.deltaTime;
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            Destroy(gameObject);
        boss_script.plant_kill(transform.position, transform.position);
    }

    public void return_frame()
    {
        if(burn_time > 0)
        {
            //指定帧播放
            int targetFrame = 11;
            AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
            float frameRate = clip.frameRate;
            float targetTime = targetFrame / frameRate;
            float normalizedRewindTime = targetTime / clip.length;
            animator.Play("火苗", 0, normalizedRewindTime);
        } 
    }
}
