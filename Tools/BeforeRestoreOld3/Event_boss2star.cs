using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss2star : MonoBehaviour
{
    private Transform main;
    private Vector3 terrain;
    [Header("速度")]
    private float hspeed = 6f;
    [Header("子弹向上偏移高度")]
    public float dy = 0.01f;
    private string layer_id;
    private SortingGroup sorting_group;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip kill;
    // Start is called before the first frame update
    private void Awake()
    {
        main = transform.GetChild(0);
        sorting_group = GetComponent<SortingGroup>();
        terrain = global.terrian_set(transform.position);
        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;
        main.localPosition = terrain;
    }

    // Update is called once per frame
    void Update()
    {
        var ter = global.terrian_set(transform.position);
        transform.position -= new Vector3(hspeed,0) * Time.deltaTime;
        if (ter.y - dy > terrain.y)
        {
            destroy();
        }
        if (boss_script.plant_kill(transform.position+ new Vector3(0, global.grass_dy), transform.position,dy,terrain.y))
        {
            destroy();
        }
        global.out_view_to_destroy(gameObject);
    }

    void destroy()
    {
        GameWorld.Instance.sound_play(bui);
        GameWorld.Instance.sound_play(kill);
        global.instance_create<Event_partical>(global.obj_partical, transform.position + new Vector3(0,0.5f), Quaternion.Euler(new Vector3(0, 0, 180)), item =>
        {
            item.Play("魔理沙星星");
            item.transform.localScale = Vector3.one * 2;
        }, o => { global.sorting_set(o, "layer_partical", 0); });
        Destroy(gameObject);
    }
}
