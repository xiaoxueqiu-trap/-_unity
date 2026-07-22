using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_laiwanting : MonoBehaviour
{
    [Header("Ô¤ÖÆÌåÒýÓÃ")]
    
    public AnimationClip clip_»ð±¬Õ¨;

    private Animator animator;
    private bool is_disappear = false;
    private SpriteRenderer sr;
    public float all_time = 0.75f;

    protected Collider[] _buffer = new Collider[1000]; // Ô¤·ÖÅä»º³åÇø
    // Start is called before the first frame update
    void Start()
    {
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
        var grass_pos = grass_script.scr_grass_reversal(transform.position.x, transform.position.y);
        Vector3 pos;
        for (int i = 0; i < 9; i++)
        {
            pos = grass_script.scr_grass(1 + i, grass_pos.y);
            var part = global.instance_create(global.obj_partical, pos, Quaternion.identity, global.scr_layer_change_update(pos, "boss"), 0).GetComponent<Event_partical>();
            part.anim_name = "»ð±¬Õ¨";
            part.anim_frame = 11;
            part.animationClip = clip_»ð±¬Õ¨;
            boss_script.plant_kill(pos, pos);
        }
        for (int j = 0; j < global.±¾¹ØÐÐÊý; j++)
        {
            pos = grass_script.scr_grass(grass_pos.x, 1 + j);
            var part = global.instance_create(global.obj_partical, pos, Quaternion.identity, global.scr_layer_change_update(pos, "boss"), 0).GetComponent<Event_partical>();
            part.anim_name = "»ð±¬Õ¨";
            part.anim_frame = 11;
            part.animationClip = clip_»ð±¬Õ¨;
            boss_script.plant_kill(pos, pos);
        }
    }
}
