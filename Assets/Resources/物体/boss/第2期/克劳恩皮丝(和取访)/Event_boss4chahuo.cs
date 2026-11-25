using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4chahuo : boss_bullet_paret
{
    [Header("预制体引用")]
    public GameObject obj_boss4huomiao;
    private float new_angle = 0;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip shao;
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (velocity != Vector3.zero)
        {
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            transform.GetChild(0).rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
        if (is_throw)
        {
            Vector3[] vector3s = { real_pos, real_pos + new Vector3(-global.grass_dx, -global.grass_dy), real_pos + new Vector3(global.grass_dx, global.grass_dy), real_pos + new Vector3(global.grass_dx, -global.grass_dy), real_pos + new Vector3(-global.grass_dx, global.grass_dy) };
            for (int i = 0; i < vector3s.Length; i++)
            {
                boss_script.plant_kill(vector3s[i], vector3s[i]);
                global.instance_create(obj_boss4huomiao, vector3s[i], Quaternion.identity, global.scr_layer_change_update(vector3s[i], "boss"), 0);
            }

            var a = global.instance_create(global.obj_partical, goal_pos, Quaternion.identity, "layer_partical", 0).GetComponent<Event_partical>();
            a.anim_name = "叉字火";
            a.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            GameWorld.Instance.sound_play(shao);
            GameWorld.Instance.sound_play(bui);
            Destroy(gameObject);
        }
    }
}
