using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4bigfire : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss4huodan;
    public Event_boss4qufang qufang;
    private bool is_ok = false;
    public float alltime = 0.5f;

    public float jiange_time = 0.4f;

    private float temp_time = 0.25f;
    [SerializeField] private AudioClip bui;
    // Start is called before the first frame update
    // Update is called once per frame
    void Update()
    {
        alltime -= Time.deltaTime;
        if (alltime <= 0)
        {
            if (is_ok == false)
            {
                is_ok = true;
                qufang.is_bigfire = true;
                qufang.bigfire = this;
            }
            temp_time -= Time.deltaTime;
            if (temp_time < 0)
            {
                temp_time = jiange_time;
                global.instance_create<Event_boss4qufangfire>(obj_boss4huodan, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, item =>
                {
                    item.change_pos_speed = 10f;
                    item.goal_pos = qufang.transform.position + qufang.terrain;
                    item.style = 1;
                }, o => { global.sorting_set(o, "layer_boss", 0); });
            }
        }
    }
}
