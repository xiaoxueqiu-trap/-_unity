using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_tombstone : obstancleparent
{
    [Header("预制体引用")]
    public GameObject obj_dirt_rise;
    public SortingGroup SortingGroup;
    public float dirt_time;

    public Vector2Int pos;
    private int is_ok = 0;

    private int layer_num;
    private string layer_id;
    
    private Transform[] main_child;
    [Header("main_child下移距离")]
    public float[] main_child_depth;
    private Vector3[] main_child_org_pos;
    private Vector3[] main_child_change_pos;
    private float []main_child_change_pos_speed;
    private float[] main_child_change_pos_time;
    private float[] main_child_change_pos_alltime;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_mubei_" + layer_num.ToString();
        SortingGroup.sortingLayerName = layer_id;

        global.instance_create<UnitScript>(obj_dirt_rise, main.position, Quaternion.identity, null,o => global.sorting_set(o,"layer_fight_line_bullet_" + layer_num.ToString(),0));
        main_child = new Transform[] { main.transform.GetChild(0).GetChild(0), main.transform.GetChild(1).GetChild(0) };
        main_child_org_pos = new Vector3[] { -new Vector3(0, main_child_depth[0]), -new Vector3(0, main_child_depth[1]) };
        main_child_change_pos_speed = new float[]{global.grass_dy * 2 , global.grass_dy };
        main_child_change_pos = Enumerable.Repeat(Vector3.zero, 2).ToArray(); 
        main_child_change_pos_time = Enumerable.Repeat(0f, 2).ToArray(); 
        main_child_change_pos_alltime = new float[] { main_child_depth[0] / main_child_change_pos_speed[0], main_child_depth[1] / main_child_change_pos_speed[1] };
        for (int i = 0; i < main_child.Length; i++)
            main_child[i].localPosition = main_child_org_pos[i];
        dirt_time = Random.Range(0.5f, 0.7f);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_mubei_" + layer_num.ToString();
        SortingGroup.sortingLayerName = layer_id;

        switch (is_ok)
        {
            case 0:
                if (dirt_time <= 0)
                {
                    main_child[0].GetComponent<SpriteRenderer>().sprite = global.tomstone[global.tomstone_num[pos.x - 1][pos.y - 1]];
                    main_child[1].GetComponent<SpriteRenderer>().sprite = global.dirt[global.tomstone_num[pos.x - 1][pos.y - 1]];
                    is_ok = 1;
                }
                else
                {
                    dirt_time -= Time.deltaTime;
                }
                break;
            case 1:
                //main_child归位
                for (int i = 0; i < main_child.Length; i++)
                {
                    if (main_child[i].localPosition != main_child_change_pos[i])
                    {
                        float t = Mathf.Clamp01(main_child_change_pos_time[i] / main_child_change_pos_alltime[i]);
                        var smoothT = Mathf.SmoothStep(0f, 1f, t);
                        main_child_change_pos_time[i] += Time.deltaTime;
                        main_child[i].localPosition = Vector3.Lerp(main_child_org_pos[i], main_child_change_pos[i], smoothT);
                    }
                }
                if(main_child[0].localPosition == main_child_change_pos[0] && main_child[1].localPosition == main_child_change_pos[1])
                    is_ok = 2;
                break;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        //墓碑被吞噬者吃掉 / 被清掉：需求 -1（计数允许为负，不能 clamp，否则会像咖啡豆那样漂移）
        global.tombstone_num -= 1;
    }
}
