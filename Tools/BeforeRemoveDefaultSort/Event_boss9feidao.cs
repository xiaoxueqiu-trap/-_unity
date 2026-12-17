using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss9feidao : boss_bullet_paret
{
    public float image_angle_speed = 360;
    public Sprite mubiao;
    private GameObject part;
    [SerializeField] private AudioClip star;
    private Transform main;
    private void Awake()
    {
        main = transform.GetChild(0);
    }

    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        part = global.instance_create<UnitScript>(global.obj_partical, goal_pos, Quaternion.identity, item => { }, o => { global.sorting_set(o, "layer_boss", 0); }).return_obj;
        part.GetComponent<Event_partical>().Play(null);
        part.GetComponent<SpriteRenderer>().sprite = mubiao;
    }

    protected override void Update()
    {
        base.Update();
        Vector2 dir = goal_pos - transform.position;
        float angle = Mathf.Atan2(-dir.y, -dir.x) * Mathf.Rad2Deg;
        main.rotation = Quaternion.Euler(0, 0, angle + 90f);
        if(is_throw)
        {
            boss_script.plant_kill(real_pos, real_pos);
            global.instance_create<Event_partical>(global.obj_partical, goal_pos, Quaternion.Euler(new Vector3(0, 0, 90)), item =>
            {
                item.Play("Ä§ÀíÉ³ÐÇÐÇ");
            }, o => { global.sorting_set(o, global.scr_layer_change_update(real_pos, "bullet"), 0); });
            GameWorld.Instance.sound_play(star);
            Destroy(gameObject);
            Destroy(part);
        }
    }
}
