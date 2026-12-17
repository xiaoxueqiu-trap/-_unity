using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Event_ladder : MonoBehaviour
{
    HashSet<Collider> currentFrame = new();
    HashSet<Collider> lastFrame = new();

    private Collider[] _buffer = new Collider[1000]; // 预分配缓冲区

    public bool is_use = true;

    public static Dictionary<Collider, Event_ladder> ladder_all = new();
    private Transform main;
    public SpriteRenderer main_child;
    protected Collider this_collider;
    public Transform self_transform;
    public LayerMask layer_mask;
    public plantparent plant;
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        main = transform.GetChild(0);
        main_child = main.GetChild(0).GetComponent<SpriteRenderer>();
        if (plant != null)
            main.localPosition = plant.terrain;
    
    }


    // Update is called once per frame
    void Update()
    {
        main.localPosition = plant.terrain;

        if (is_use)
        {
            var count = Physics.OverlapBoxNonAlloc(transform.position, new Vector3(global.grass_dx, global.grass_dy) * 0.4f, _buffer, Quaternion.identity, layer_mask);

            // 1. 记录当前帧
            currentFrame.Clear();
            for (int i = 0; i < count; i++)
                currentFrame.Add(_buffer[i]);

            // 2. 找新进入的（当前有，上一帧没有）
            foreach (var col in currentFrame)
            {
                if (col.gameObject == gameObject)
                    continue;

                if (!lastFrame.Contains(col))
                {
                    if (collision_script.collision_all.TryGetValue(col, out var component))
                    {
                        if (component is plantparent ladder_list)
                            ladder_list.ladder_list.Add(this);   // 进入
                        if (component is zombie_normal z)
                        {
                            if (z.self_transform.position.x >= self_transform.position.x && z.is_use_ladder)
                            { 
                                z.is_main_change_pos[0][2] = false;
                                z.main_end_pos[0][2] = new Vector3(0, z.ladder_height, 0);
                            }
                        }
                    }
                    if (ladder_all.TryGetValue(col, out var component2))
                    {
                        if (component2 is Event_ladder ladder)
                        {
                            ladder.is_use = false;
                        }
                    }
                }
            }

            // 3. 找新离开的（上一帧有，当前没有）
            foreach (var col in lastFrame)
            {
                if (col != null)
                {
                    if(!currentFrame.Contains(col))
                    {
                        if (collision_script.collision_all.TryGetValue(col, out var component))
                        {
                            if (component is plantparent ladder_list)
                                ladder_list.ladder_list.Remove(this);   // 进入
                        }
                        if (ladder_all.TryGetValue(col, out var component2))
                        {
                            if (component2 is Event_ladder ladder)
                            {
                                ladder.is_use = true;
                            }
                        }
                    }
                }
            }

            // 4. 交换：当前帧变成下一帧的“上一帧”
            var temp = lastFrame;
            lastFrame = currentFrame;
            currentFrame = temp;
        }
    }

    private void Awake()
    {
        this_collider = GetComponent<Collider>();
        ladder_all[this_collider] = this;
        self_transform = transform;
    
        Event_Init_Set();
    }

    private void OnDestroy()
    {
        ladder_all.Remove(this_collider);
    }

    public void OnDisable()
    {
        foreach (var col in lastFrame)
        {
            if (col != null)
            {
                if (collision_script.collision_all.TryGetValue(col, out var component))
                {
                    if (component is plantparent ladder_list)
                        ladder_list.ladder_list.Remove(this);   // 进入
                }
                if (ladder_all.TryGetValue(col, out var component2))
                {
                    if (component2 is Event_ladder ladder)
                    {
                        ladder.is_use = true;
                    }
                }
            }
        }
        lastFrame.Clear();
    }
}
