using System;
using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_heidong : MonoBehaviour
{
    private Animator animator;
    public Transform obstancle;
    public GameObject all;
    private Vector3 real_pos;
    private int rank = 0;
    public int burn_time = 2;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip heidong;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        real_pos = all.transform.position;
        var terrain = global.terrian_set(real_pos);
        transform.localPosition = terrain;
        animator.Play("黑洞");
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(all.gameObject);
        }

        switch(rank)
        {
            case 0:
                boss_script.plant_kill(real_pos, real_pos);
                break;
            case 1:
                //九宫格：scr_grass_reversal 的行号与世界 y 相反（世界 y 越小，行号越大），
                //所以第一个点要取左上角（x 小、世界 y 大），否则 y 循环起止颠倒，循环体一次都不执行
                boss_script.plant_kill(real_pos + new Vector3(-global.grass_dx, global.grass_dy),
                                       real_pos + new Vector3(global.grass_dx, -global.grass_dy));
                break;
        }
    }

    public void event_set(int _event)
    {
        switch (_event)
        {
            case 0:
                obstancle.localScale = new Vector3(3.5f, 4f, 1f);
                rank = 1;
                GameWorld.Instance.sound_play(bui);
                GameWorld.Instance.sound_play(heidong);
                break;
            case 1:
                if(burn_time > 0)
                {
                    burn_time--;
                    //指定帧播放
                    int targetFrame = 44;
                    AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
                    float frameRate = clip.frameRate;
                    float targetTime = targetFrame / frameRate;
                    float normalizedRewindTime = targetTime / clip.length;
                    animator.Play("黑洞", 0, normalizedRewindTime);
                } 
                break;
        }
    }
}
