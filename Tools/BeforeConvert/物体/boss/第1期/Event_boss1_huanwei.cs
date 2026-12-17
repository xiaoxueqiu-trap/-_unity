using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_huanwei : UnitScript
{
    private Animator animator;
    private Vector3 real_pos;
    public Vector3 des_pos;
    public int layer_num;
    private List<plantparent> plant_list = new List<plantparent>();
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        animator = GetComponent<Animator>();
        animator.Play("appear");
        real_pos = transform.position;
        var terrain = global.terrian_set(transform.position);
        transform.position += terrain;

        var _layer_num = grass_script.scr_grass_reversal(0, des_pos.y).y;
        var _layer_id = "layer_fight_line_boss_" + _layer_num.ToString();
        var child = transform.GetChild(0);
        var spr = child.GetComponent<SpriteRenderer>();
        spr.sortingLayerName = _layer_id;
        spr.sortingOrder = _layer_num;
        child.GetComponent<Animator>().Play("appear2");
        terrain = global.terrian_set(des_pos);
        child.transform.position = des_pos + terrain;
    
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
        boss_script.plant_change_pos(plant_list,real_pos,des_pos);
        var num = plant_list.Count;
        if (num > 0)
            for (var i = 0; i < num; i++)
                plant_list[i].huge_no_move = false;
        plant_list.Clear();
    }
}
