using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss4pressmoon : boss_bullet_paret
{
    [Header("预制体引用")]
    public GameObject obj_boss4huomiao;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip za;
    [SerializeField] private AudioClip zizi;
    public int moon_alltimes;
    public int rank = 0;
    [Header("月球移动等待时间")]
    private float allt = 0.5f;
    private float t = 0f;

    public float moon_allheight = 1.5f;
    private float moon_height;

    public int moon_times;
    private SortingGroup sortingGroup;
    private Transform main;
    private SpriteRenderer re;
    public bool is_dizzy = false;
    public bool is_shenying = false;
    public bool is_zizi = false;
    // Start is called before the first frame update
    private void Awake()
    {
        moon_height = moon_allheight;
        moon_times = 0;
        t = allt;
        sortingGroup = GetComponent<SortingGroup>();
        main = transform.GetChild(0);
        re =  main.GetComponent<SpriteRenderer>();
        var layer_id = global.scr_layer_change_update(transform.position, "boss");
        sortingGroup.sortingLayerName = layer_id;
        var terrian = global.terrian_set(transform.position);
        main.localPosition = new Vector3(-0.1f, moon_height + 0.6f) + terrian;
    }
    
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        var layer_id = global.scr_layer_change_update(transform.position, "boss");
        sortingGroup.sortingLayerName = layer_id;
        main = transform.GetChild(0);
        var terrian = global.terrian_set(transform.position);
        main.localPosition = new Vector3(-0.1f, moon_height + 0.6f) + terrian;
        if(is_dizzy)
        {
            if(re.color.a > 0)
                re.color -= new Color(0, 0, 0, 2) * Time.deltaTime;
            else
                Destroy(gameObject);
        }
        if (is_throw)
        {
            switch(rank)
            {
                case 0:
                    t = allt;
                    rank += 1;
                    break;
                case 1:
                    t -= Time.deltaTime;
                    if(t < 0)
                    {
                        if(moon_height > 0)
                        {
                            moon_height -= moon_allheight * 15f * Time.deltaTime;
                        }
                        else
                        {
                            moon_height = 0;
                            if (is_shenying)
                            {
                                GameWorld.Instance.sound_play(bui);
                                GameWorld.Instance.sound_play(za);
                            }

                            global.instance_create<Event_boss4huomiao>(obj_boss4huomiao, goal_pos, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(transform.position, "boss"), 0); });
                            t = allt;
                            rank += 1;
                        }
                    }
                    break;
                case 2:
                    t -= Time.deltaTime;
                    if (t < 0)
                    {
                        if (moon_height < moon_allheight)
                        {
                            moon_height += moon_allheight * 6f * Time.deltaTime;
                        }
                        else if(moon_times < moon_alltimes - 1)
                        {
                            moon_height = moon_allheight;
                            t = allt;
                            rank += 1;
                        }
                        else
                        {
                            if (!is_zizi && is_shenying)
                            {
                                GameWorld.Instance.sound_play(zizi);
                                is_zizi = true;
                            }
                            transform.position += new Vector3(0, moon_allheight * 4 * Time.deltaTime);
                            if(transform.position.y > 1)
                                Destroy(gameObject);
                        }
                    }
                    break;
                case 3:
                    t -= Time.deltaTime;
                    if (t < 0)
                    {
                        moon_times += 1;
                        rank = 4;
                    }
                    break;
            }
        }
    }
}
