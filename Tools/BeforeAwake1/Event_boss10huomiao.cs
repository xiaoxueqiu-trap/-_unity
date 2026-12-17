using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10huomiao : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AnimationClip clip_持续火;
    public GameObject all;
    public float burn_alltime = 8;
    private float burn_time = 0;
    private Animator animator;

    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        animator = GetComponent<Animator>();
        animator.Play("持续火", 0, animation_script.scr_frame_to_time(11, clip_持续火));
        burn_time = burn_alltime;
    
    }

    void Start()
    {
        Event_Init_Set();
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
            //指定帧播放
            animator.Play("持续火", 0, animation_script.scr_frame_to_time(21, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
        } 
    }
}
