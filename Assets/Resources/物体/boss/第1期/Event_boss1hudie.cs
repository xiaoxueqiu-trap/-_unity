using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss1hudie : boss_bullet_paret
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip bue;

    private SpriteRenderer re;
    private bool is_ok = false;
    bool is_change = false;
    public bool is_sound;
    private void Awake()
    {
        re = GetComponent<SpriteRenderer>();
        var anim =  GetComponent<Animator>();
        anim.Play("anim_hudie");
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (is_throw)
        {
            if (!is_ok)
            {
                is_ok = true;
                if (is_sound)
                {
                    GameWorld.Instance.sound_play(bue);
                }
                boss_script.plant_kill(real_pos, real_pos);
            }
            if (re.color.a > 0)
            {
                re.color -= new Color(0, 0, 0, 2) * Time.deltaTime;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
