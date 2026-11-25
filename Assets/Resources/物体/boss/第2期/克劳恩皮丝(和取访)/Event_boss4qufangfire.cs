using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4qufangfire : boss_bullet_paret
{
    private float new_angle = 0;
    [SerializeField] private AudioClip shui_sou;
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
            GameWorld.Instance.sound_play(shui_sou);
            var part = global.instance_create(global.obj_partical, goal_pos,
                Quaternion.identity, "layer_boss", 12);
            part.GetComponent<Event_partical>().anim_name = "Ë®Öù";
            part.transform.localScale = Vector3.one * 1.5f;
            Destroy(gameObject);
        }
    }
}
