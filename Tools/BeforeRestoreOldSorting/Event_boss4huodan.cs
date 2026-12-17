using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4huodan : boss_bullet_paret
{
    [Header("预制体引用")]
    public GameObject obj_boss4huomiao;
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
        if(is_throw)
        {
            GameWorld.Instance.sound_play(shao);
            boss_script.plant_kill(real_pos, real_pos);
            global.instance_create<Event_boss4huomiao>(obj_boss4huomiao, real_pos, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(real_pos, "boss"), 0); });
            Destroy(gameObject);
        }
    }
}
