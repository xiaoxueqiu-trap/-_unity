using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss7_4_changdiyidong : MonoBehaviour
{
    public void anim_event()
    {
        boss_script.plant_place_set(new Vector3Int(1, 1),  new Vector3Int(9, global.本关行数), new Vector3(global.grass_dx, 0), global.grass_dx * 2);
    }
}
