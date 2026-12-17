using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss3bottle : boss_bullet_paret
{
    private float new_angle = 0;
    public float image_angle_speed = 360;
    [SerializeField] private AudioClip bot;
    [SerializeField] private AudioClip bui;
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
            Vector3[] vector3s = { real_pos, real_pos + new Vector3(-global.grass_dx, 0), real_pos + new Vector3(global.grass_dx, 0), real_pos + new Vector3(0, -global.grass_dy), real_pos + new Vector3(0, global.grass_dy) };
            for (int i = 0; i < vector3s.Length; i++)
            {
                boss_script.plant_kill(vector3s[i], vector3s[i]);
                global.instance_create<Event_partical>(global.obj_partical, vector3s[i] + global.terrian_set(vector3s[i]), Quaternion.Euler(new Vector3(0, 0, 90)), item =>
                {
                    item.Play("Ä§ÀíÉ³ÐÇÐÇ");
                }, o => { global.sorting_set(o, global.scr_layer_change_update(vector3s[i], "bullet"), 0); });
            }

            global.instance_create<Event_partical>(global.obj_partical, goal_pos, Quaternion.identity, item =>
            {
                item.Play("Æ¿×Ó±¬ÁÑ");
            }, o => { global.sorting_set(o, global.scr_layer_change_update(real_pos, "bullet"), 1); });
            GameWorld.Instance.sound_play(bot);
            GameWorld.Instance.sound_play(bui);
            Destroy(gameObject);
        }
    }
}
