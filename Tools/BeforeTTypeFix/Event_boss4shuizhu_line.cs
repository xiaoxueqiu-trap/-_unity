using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4shuizhu_line : MonoBehaviour
{
    private float jiange_alltime = 0.08f;

    private float jiange_time;

    public Vector2Int pos;
    private int line = 0;
    public int fangxiang = 1;
    [Header("预制体引用")]
    public GameObject obj_shuizhu;
    // Update is called once per frame
    void Update()
    {
        jiange_time -=  Time.deltaTime;
        if (jiange_time <= 0)
        {
            jiange_time = jiange_alltime;
            var _x = pos.x + line;
            if (_x < 1 || _x > 9)
            {
                Destroy(gameObject);
                return;
            }

            var _pos = grass_script.scr_grass(_x, pos.y);
            if (fangxiang == 1)
                line++;
            else
                line--;
            shuizhu_part(_pos);
        }
    }
    private void shuizhu_part(Vector3 pos)
    {
        global.instance_create<UnitScript>(obj_shuizhu, pos, Quaternion.identity, item => { }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 12); });
    }
}
