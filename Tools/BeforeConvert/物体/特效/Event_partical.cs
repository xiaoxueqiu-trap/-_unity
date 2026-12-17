using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_partical : MonoBehaviour
{
    public Animator animator;
    public AnimationClip animationClip;
    public SpriteRenderer re;
    public float anim_frame = 0;

    //带起始帧播放：先设好 anim_frame/animationClip 再 Play，避免顺序写反导致从第0帧开始
    public void Play(string anim_name, float frame, AnimationClip clip = null)
    {
        anim_frame = frame;
        if (clip != null)
            animationClip = clip;
        Play(anim_name);
    }

    public void Play(string anim_name)
    {
        if (anim_name == null)
        {
            animator.enabled = false;
            return;
        }

        if (anim_frame > 0)
        {
            AnimationClip clip = animationClip;
            if (clip == null && animator.runtimeAnimatorController != null)
            {
                var infos = animator.GetCurrentAnimatorClipInfo(0);
                if (infos != null && infos.Length > 0)
                    clip = infos[0].clip;
            }
            if (clip != null && clip.length > 0f && clip.frameRate > 0f)
            {
                // 计算回退后的标准化时间
                float targetTime = anim_frame / clip.frameRate;
                float normalizedRewindTime = Mathf.Clamp01(targetTime / clip.length);
                animator.Play(anim_name, 0, normalizedRewindTime);
                return;
            }
        }
        animator.Play(anim_name);
    }
}
