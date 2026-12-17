using System;
using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_laiwanting : MonoBehaviour
{
    [Header("Ô¤ÖÆÌåÒýÓÃ")]
    public AnimationClip clip_»ð±¬Õ¨;
    private Vector3 real_pos;
    private Animator animator;
    private bool is_disappear = false;
    private SpriteRenderer sr;
    public float all_time = 0.75f;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip jian;

    private void Awake()
    {
        real_pos = transform.position;
        var terrain = global.terrian_set(real_pos);
        transform.position += terrain;

        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        animator.Play("µô½£");

    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            //Ö¸¶¨Ö¡²¥·Å
            int targetFrame = 13;
            AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
            float frameRate = clip.frameRate;
            float targetTime = targetFrame / frameRate;
            float normalizedRewindTime = targetTime / clip.length;
            animator.Play("µô½£", 0, normalizedRewindTime);
            is_disappear = true;
        }

        if (is_disappear)
        {
            all_time -= Time.deltaTime;
            if (all_time <= 0)
            {
                if (sr.color.a > 0)
                {
                    sr.color -= new Color(0f, 0f, 0f, 3f) * Time.deltaTime;
                }
                else
                    Destroy(gameObject);
            }
        }
    }

    public void event_set()
    {
        GameWorld.Instance.sound_play(bui);
        GameWorld.Instance.sound_play(jian);
        var grass_pos = grass_script.scr_grass_reversal(real_pos.x, real_pos.y);
        Vector3 pos;
        for (int i = 0; i < 9; i++)
        {
            pos = grass_script.scr_grass(1 + i, grass_pos.y);
            global.instance_create<Event_partical>(global.obj_partical, pos + global.terrian_set(pos), Quaternion.identity, item =>
            {
                item.Play("»ð±¬Õ¨", 11, clip_»ð±¬Õ¨);
                item.transform.localScale = Vector3.one * 0.5f;
            }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 0); });
            boss_script.plant_kill(pos, pos);
        }
        for (int j = 0; j < global.fight_data.ÐÐÊý; j++)
        {
            pos = grass_script.scr_grass(grass_pos.x, 1 + j);
            global.instance_create<Event_partical>(global.obj_partical, pos+ global.terrian_set(pos), Quaternion.identity, item =>
            {
                item.Play("»ð±¬Õ¨", 11, clip_»ð±¬Õ¨);
                item.transform.localScale = Vector3.one * 0.5f;
            }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 0); });
            boss_script.plant_kill(pos, pos);
        }
    }
}
