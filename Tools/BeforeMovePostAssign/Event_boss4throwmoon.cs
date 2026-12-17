using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss4throwmoon : boss_bullet_paret
{
    [Header("Ô¤ÖÆÌåÒýÓÃ")]
    public GameObject obj_boss4huomiao;
    [Header("Í¼Æ«ÒÆ")]
    public Vector3 pic_offset = new Vector3(0, 0.8f, 0);
    private float new_angle = 0;
    public float image_angle_speed = -180;
    public int jump = 0;
    private Vector3 temp_pos;
    private Transform main;
    public int zhuan_fangxiang = 1;
    [SerializeField] private AudioClip suilie;
    [SerializeField] private AudioClip zhuang;
    [SerializeField] private AudioClip gun;
    
    HashSet<Collider> currentFrame = new();
    HashSet<Collider> lastFrame = new();
    List<Collider> currentColliders = new List<Collider>();
    protected Collider[] _buffer = new Collider[1000]; // Ô¤·ÖÅä»º³åÇø
    private void Awake()
    {
        main = transform.GetChild(0);
        var terrian = global.terrian_set(transform.position);
        main.localPosition = terrian + pic_offset;
    }

    protected override void Update()
    {
        base.Update();
        var terrian = global.terrian_set(transform.position);
        main.localPosition = terrian + pic_offset;
        new_angle -= image_angle_speed * zhuan_fangxiang * Time.deltaTime;
        main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
        if(jump > 1 && jump < 4)
        {
            var pos = grass_script.scr_grass_setup(transform.position.x, goal_pos.y);
            if (temp_pos != pos)
            {
                temp_pos = pos;
                global.instance_create<Event_boss4huomiao>(obj_boss4huomiao, pos, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(goal_pos, "boss"), 0); });
            }
        }
        else if (jump > 4)
        {
            var count = Physics.OverlapBoxNonAlloc(new Vector3(transform.position.x,goal_pos.y), new Vector3(0.6f, 0.1f, 0), _buffer, Quaternion.identity, global.zombie_layer_mask_use);

            currentFrame.Clear();
            for(int i = 0; i < count; i++)
                currentFrame.Add(_buffer[i]);

            foreach (var col in currentFrame)
            {
                if (!lastFrame.Contains(col))
                {
                    if (collision_script.collision_all.TryGetValue(col, out var component))
                    {
                        if (component is zombie_normal z)
                        {
                            GameWorld.Instance.sound_play(zhuang);
                            z.kill = 1;
                        }
                    }
                }
            }

            for (int i = 0; i < currentColliders.Count; i++)
                currentFrame.Add(currentColliders[i]);
            currentColliders.Clear();

            var temp = lastFrame;
            lastFrame = currentFrame;
            currentFrame = temp;
        }
        
        if (is_throw)
        {
            switch (jump)
            {
                case 0:
                    is_throw = false;
                    global.instance_create<Event_boss4huomiao>(obj_boss4huomiao, goal_pos, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(goal_pos, "boss"), 0); });
                    goal_pos += new Vector3(-global.grass_dx * 2, 0);
                    change_pos_speed = 10f;
                    top = 1f;
                    jump += 1;
                    GameWorld.Instance.sound_play(suilie);
                    phy_calculate();
                    break;
                case 1:
                    is_throw = false;
                    goal_pos += new Vector3(-global.grass_dx * 2, 0);
                    change_pos_speed = 10f;
                    top = 0.5f;
                    jump += 1;
                    GameWorld.Instance.sound_play(suilie);
                    phy_calculate();
                    break;
                case 2:
                    is_throw = false;
                    goal_pos += new Vector3(-global.grass_dx * 2, 0);
                    change_pos_speed = 10f;
                    top = 0.25f;
                    jump += 1;
                    GameWorld.Instance.sound_play(suilie);
                    phy_calculate();
                    break;
                case 3:
                    is_throw = false;
                    goal_pos += new Vector3(-global.grass_dx * 2, 0);
                    change_pos_speed = 10f;
                    top = 0.25f;
                    jump += 1;
                    GameWorld.Instance.sound_play(suilie);
                    phy_calculate();
                    break;
                case 4:
                    Destroy(gameObject);
                    break;
                //ÄëÑ¹½©Ê¬
                case 5:
                    is_throw = false;
                    style = 0;
                    is_change_pos = false;
                    goal_pos = new Vector3(12, goal_pos.y);
                    change_pos_speed = 4f;
                    jump++;
                    GameWorld.Instance.sound_play(suilie);
                    break;
                case 6:
                    Destroy(gameObject);
                    GameWorld.Instance.sound_play(gun);
                    break;
            }
        }
    }
}
