using Spine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_relang : MonoBehaviour
{
    private Animator animator;
    private Vector3 real_pos;
    private List<plantparent> plant_list = new List<plantparent>();

    private void Awake()
    {
        real_pos = transform.position;
        var terrain = global.terrian_set(real_pos);
        transform.position += terrain;
    }

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("火波浪");
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(gameObject);
        }
    }

    public void event_set()
    {
        var _y = grass_script.scr_grass_reversal(0, real_pos.y).y;
        boss_script.plant_place_set(plant_list, new Vector3Int(1,_y), new Vector3Int(9,_y), new Vector3(global.grass_dx, 0),global.grass_dx * 2);
        //这里防止移动后的物体的endpos在另一格子上然后又被移动造成循环，所以用huge_no_move打断令移动过的不参与二次计算
        var num = plant_list.Count;
        if (num > 0)
            for (var i = 0; i < num; i++)
                plant_list[i].huge_no_move = false;
        plant_list.Clear();
    }
}
