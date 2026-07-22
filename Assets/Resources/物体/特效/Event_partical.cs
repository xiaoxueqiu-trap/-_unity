using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_partical : MonoBehaviour
{
    Animator animator;
    public string anim_name;
    public AnimationClip animationClip;
    public float anim_frame = 0;
    // Start is called before the first frame update
    private void Awake()
    {
        animator = GetComponent<Animator>();
        
    }
    void Start()
    {
        if (anim_frame > 0 && animationClip != null)
        {
            // 计算回退后的标准化时间
            AnimationClip clip = animationClip;
            float frameRate = clip.frameRate;
            float targetTime = anim_frame / frameRate;
            float normalizedRewindTime = targetTime / clip.length;
            animator.Play(anim_name, 0, normalizedRewindTime);
        }
        else
            animator.Play(anim_name);
    }
}
