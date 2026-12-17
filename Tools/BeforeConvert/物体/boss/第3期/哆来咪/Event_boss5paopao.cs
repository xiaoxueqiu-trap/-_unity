using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss5paopao : MonoBehaviour
{
    [SerializeField] private AudioClip bao;
    [SerializeField] private AudioClip shui;
    
    public Animator animator;
    public int style = 0;
    private Vector3 real_pos;
    private int rank = 0;
    private float paopao_time = 0.5f;
    private void Awake()
    {
        animator.Play("paopao_chuxian");
        real_pos = transform.position;
        var terrain = global.terrian_set(real_pos);
        transform.position += terrain;
    }

    private void Update()
    {
        switch (rank)
        {
            case 0:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    animator.Play("paopao_idle");
                    rank++;
                }
                break;
            case 1:
                paopao_time -= Time.deltaTime;
                if (paopao_time <= 0)
                {
                    animator.Play("paopao_bao");
                    rank++;
                }
                break;
            case 2:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    Destroy(gameObject);
                }
                break;
        }
        
    }

    public void anim_event()
    {
        switch (style)
        {
            case 0:
                GameWorld.Instance.sound_play(bao);
                boss_script.plant_kill(real_pos, real_pos);
                break;
            case 1:
                GameWorld.Instance.sound_play(shui);
                boss_script.plant_kill(real_pos, real_pos,-1,-1,c => c.sleep = true);
                break;
        }
    }
}
