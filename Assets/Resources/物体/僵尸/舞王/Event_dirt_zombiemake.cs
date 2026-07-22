using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_dirt_zombiemake : MonoBehaviour
{
    public Zombie_data zombie_data;
    public Heterotactic_data hete_data;
    public float dirt_time = 0.5f;
    [Header("僵尸升起时间")]
    public float rise_time = 1;
    private int is_ok = 0;
    public int number;
    public Event_wuwang wuwang;

    protected Transform main;
    public int layer_num = 1;
    [Header("main下移距离")]
    public float main_depth = 0.05f;
    protected Vector3 main_org_pos;
    protected Vector3 main_change_pos;
    protected float main_change_pos_time;
    protected float main_change_pos_alltime;
    // Start is called before the first frame update
    void Start()
    {
        global.instance_create(zombie_data.土特效类型, transform.position, Quaternion.identity, global.scr_layer_change_update(transform.position, "zombie"), 1);
        main = transform.GetChild(0);
        main_org_pos = -new Vector3(0, zombie_data.僵尸入土深度);
        main_change_pos =  Vector3.zero;
        main_change_pos_time = 0;
        main_change_pos_alltime = rise_time;
        main.localPosition = main_org_pos;
    }

    // Update is called once per frame
    void Update()
    {
        switch(is_ok)
        {
            case 0:
                if (dirt_time <= 0)
                {
                    main.GetComponent<SpriteRenderer>().sprite = zombie_data.僵尸卡图;
                    is_ok = 1;
                }
                else
                {
                    dirt_time -= Time.deltaTime;
                }
                break;
            case 1:
                //main归位
                if (main.localPosition != main_change_pos)
                {
                    float t = Mathf.Clamp01(main_change_pos_time / main_change_pos_alltime);
                    main_change_pos_time += Time.deltaTime;
                    main.localPosition = Vector3.Lerp(main_org_pos, main_change_pos, t);
                }
                else
                {
                    var zombie1 = p_and_z_script.scr_zombie_create(zombie_data, hete_data, transform.position.x, layer_num);
                    if (wuwang != null)
                        wuwang.banwu[number] = zombie1.gameObject;
                    is_ok = 2;
                }
                break;
            case 2:
                Destroy(gameObject);
                break;
        }
    }
}
