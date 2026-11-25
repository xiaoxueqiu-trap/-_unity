using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss7_3fenying : MonoBehaviour
{
    public float fenying_time = 5;
    private Animator animator;
    private bool is_ok = false;

    private Transform main;
    [HideInInspector] public string layer_id;
    protected SortingGroup sorting_group;
    private void Awake()
    {
        main = transform.GetChild(0);
        main.localPosition = global.terrian_set(transform.position);
        animator = main.GetComponent<Animator>();
        animator.Play("锁链（捆植物）");

        sorting_group = GetComponent<SortingGroup>();
        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;
    }

    // Update is called once per frame
    void Update()
    {
        main.localPosition = global.terrian_set(transform.position);
        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;

        if (fenying_time > 0)
        {
            fenyin(true);
            fenying_time -= Time.deltaTime;
        }
        else
        {
            if (!is_ok)
            {
                fenyin(false);
                is_ok = true;
                animator.Play("锁链（捆植物）倒转");
                return;
            }
            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                Destroy(gameObject);
        }
    }

    private void fenyin(bool is_f)
    {
        Vector3Int pos = grass_script.scr_grass_reversal(transform.position.x, transform.position.y,false);
        var plants = global.terrain.terrain_infos[pos.y - 1].boss7_fenyin[pos.x - 1] = is_f;
    }
}
