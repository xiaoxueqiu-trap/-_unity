using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_jianengpao_bullet : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_jianongpao_boom;
    [SerializeField] private AudioClip fight_sound;

    [Header("速度")]
    public float vsp = 10;
    private bool up = true;
    public Vector3 mubiao_position;
    public Vector3 real_position;
    public float atk;
    public bool is_plant;
    private SpriteRenderer re;

    public LayerMask layer_mask;
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    private void Awake()
    {
        re = GetComponent<SpriteRenderer>();
    }
    // Start is called before the first frame update
    void Start()
    {
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
    }

    // Update is called once per frame
    void Update()
    {
        if (up)
        {
            transform.position += new Vector3(0, vsp) * Time.deltaTime;
            if (transform.position.y > 3)
            {
                up = false;
                transform.position = new Vector3(mubiao_position.x, 1);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, -90));
                re.sortingLayerName = "layer_partical";
            }
        }
        else
        {
            transform.position -= new Vector3(0, vsp) * Time.deltaTime;
            if (transform.position.y <= mubiao_position.y)
            {
                Boom();
                Destroy(gameObject);
            }
        }
    }

    private void Boom()
    {
        GameWorld.Instance.sound_play(fight_sound);
        global.main_camera.shake_camera(0.1f, new Vector4(0.04f, 0.07f, 0f, 0.02f));
        global.instance_create(obj_jianongpao_boom, transform.position, Quaternion.identity, "layer_partical", 1);
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.unhit_rank <= 2 && !c.is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.unhit_rank <= 2);
        collision_script.scr_collision_area_justify(real_position, new Vector3(global.grass_dx, global.grass_dy) * 1.5f, _buffer, layer_mask, funcp, funcz, "", gameObject,
        c => p_and_z_script.scr_hurt_calculate(atk, c,null, 0,1), c => p_and_z_script.scr_hurt_calculate(atk, c,null, 0,1));
    }
}
