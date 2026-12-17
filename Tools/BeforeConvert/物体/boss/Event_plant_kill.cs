using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_plant_kill : MonoBehaviour
{
    public Vector2Int des_grass_pos1 = Vector2Int.zero;
    public Vector2Int des_grass_pos2 = Vector2Int.zero;
    void Update()
    {
        boss_script.plant_kill(transform.position + new Vector3(global.grass_dx * des_grass_pos1.x,global.grass_dy * des_grass_pos1.y), transform.position + new Vector3(global.grass_dx * des_grass_pos2.x,global.grass_dy * des_grass_pos2.y));
    }
}
