using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4qufangfire : boss_bullet_paret
{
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
            var (part, _) = global.instance_create<UnitScript>(global.obj_partical, goal_pos, Quaternion.identity, item => { }, o => { global.sorting_set(o, "layer_boss", 12); });
            part.GetComponent<Event_partical>().Play("Ë®Öù");
            part.transform.localScale = Vector3.one * 1.5f;
            Destroy(gameObject);
        }
    }
}
