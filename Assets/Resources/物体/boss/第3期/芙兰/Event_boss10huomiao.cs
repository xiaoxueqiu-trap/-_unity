using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10huomiao : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AnimationClip clip_持续火;

    public float burn_alltime = 8;
    private float burn_time = 0;
    private Animator animator;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("持续火", 0, animation_script.scr_frame_to_time(11, clip_持续火));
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
            animator.Play("持续火", 0, animation_script.scr_frame_to_time(21, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
        } 
    }
}
