using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss3star : boss_bullet_paret
{
    private float new_angle = 0;
    public float image_angle_speed = 360;
    [SerializeField] private AudioClip star;
    // Start is called before the first frame update
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        new_angle -= image_angle_speed * Time.deltaTime;
        transform.GetChild(0).rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
        if(is_throw)
        {
            boss_script.plant_kill(real_pos, real_pos);
            var part = global.instance_create(global.obj_partical, goal_pos, Quaternion.Euler(new Vector3(0, 0, 90)), global.scr_layer_change_update(real_pos, "bullet"), 0).GetComponent<Event_partical>();
            part.anim_name = "Ä§ÀíÉ³ÐÇÐÇ";
            GameWorld.Instance.sound_play(star);
            Destroy(gameObject);
        }
    }
}
