using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10star : boss_bullet_paret
{
    [SerializeField] private GameObject obj_boss10bianfu;
    [Header("是否召唤")] public bool is_zhaohuan = false;
    private float new_angle = 0;
    public float image_angle_speed = 360;
    [SerializeField] private AudioClip star;
    [SerializeField] private AudioClip bianfu;
    
    public Transform main;
    public Transform trail;   //拖尾（子物体1），朝向要跟移动方向相反

    protected override void Update()
    {
        base.Update();
        new_angle -= image_angle_speed * Time.deltaTime;
        main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));

        //拖尾朝向 = 移动方向的反方向（拖尾精灵的尾巴朝 +X，所以用 -velocity 作为 +X 方向）
        if (trail != null)
        {
            var _v = velocity;
            if (_v.sqrMagnitude < 0.0001f)
                _v = goal_pos - transform.position;
            if (_v.sqrMagnitude > 0.0001f)
                trail.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(-_v.y, -_v.x) * Mathf.Rad2Deg);
        }
        if(is_throw)
        {
            var _layer_id = global.scr_layer_change_update(real_pos, "bullet");
            if (boss_script.plant_kill(real_pos, real_pos) && is_zhaohuan)
            {
                GameWorld.Instance.sound_play(bianfu);
                global.instance_create<UnitScript>(obj_boss10bianfu, real_pos, Quaternion.identity, item => { }, o => { global.sorting_set(o, _layer_id, 0); });
            }
            global.instance_create<Event_partical>(global.obj_partical, goal_pos, Quaternion.Euler(new Vector3(0, 0, 90)), item =>
            {
                item.Play("魔理沙星星");
                item.re.color = new Color(1, 86f / 255f, 0, 1);
            }, o => { global.sorting_set(o, _layer_id, 0); });
            GameWorld.Instance.sound_play(star);
            Destroy(gameObject);
        }
    }
}
