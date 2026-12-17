using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss3star : boss_bullet_paret
{
    private float new_angle = 0;
    public float image_angle_speed = 360;
    [SerializeField] private AudioClip star;

    private Transform main;
    // Start is called before the first frame update
    // Update is called once per frame
    private void Awake()
    {
        main = transform.GetChild(0);
    }

    protected override void Update()
    {
        base.Update();
        new_angle -= image_angle_speed * Time.deltaTime;
        main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
        if(is_throw)
        {
            boss_script.plant_kill(real_pos, real_pos);
            global.instance_create<Event_partical>(global.obj_partical, goal_pos, Quaternion.Euler(new Vector3(0, 0, 90)), item =>
            {
                item.Play("Ä§ÀíÉ³ÐÇÐÇ");
            }, o => { global.sorting_set(o, global.scr_layer_change_update(real_pos, "bullet"), 0); });
            GameWorld.Instance.sound_play(star);
            Destroy(gameObject);
        }
    }
}
