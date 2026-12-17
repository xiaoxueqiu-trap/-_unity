using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss7_4_changdiyidong : MonoBehaviour
{
    private List<plantparent> plant_list = new List<plantparent>();
    public void anim_event()
    {
        boss_script.plant_place_set(plant_list, new Vector3Int(1, 1),  new Vector3Int(9, global.fight_data.行数), new Vector3(global.grass_dx, 0), global.grass_dx * 2);
        //这里防止移动后的物体的endpos在另一格子上然后又被移动造成循环，所以用huge_no_move打断令移动过的不参与二次计算
        var num = plant_list.Count;
        if (num > 0)
            for (var i = 0; i < num; i++)
                plant_list[i].huge_no_move = false;
        plant_list.Clear();
    }
}
