using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_portal : MonoBehaviour
{
    public Event_portal other_portal;

    HashSet<Collider> currentFrame = new();
    public HashSet<Collider> lastFrame = new();
    public static Dictionary<Collider, Event_portal> portal_all = new();
    public Collider this_collider;
    public Transform self_transform;
    public LayerMask layer_mask;

    public bool is_use = false;
    private Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    private Collider[] temp_collider_list;

    private Transform main;
    private Animator animator;
    private SortingGroup sorting_group;
    private string layer_id;
    public enum mood
    {
        方,
        圆,
    }
    public mood portal_style = mood.方;
    
    private void Awake()
    {
        main = transform.GetChild(0);
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;

        this_collider = GetComponent<Collider>();
        portal_all[this_collider] = this;
        self_transform = transform;
        animator = main.GetComponent<Animator>();
        sorting_group = GetComponent<SortingGroup>();
    }

    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        switch(portal_style)
        {
            case mood.方:
                animator.Play("方出现");
                break;
            case mood.圆:
                animator.Play("圆出现");
                break;
        }
        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    void Update()
    {
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;

        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;

        var count = Physics.OverlapBoxNonAlloc(transform.position, new Vector3(0.2f,0.2f), _buffer, Quaternion.identity, layer_mask);

        // 1. 记录当前帧
        currentFrame.Clear();
        for (int i = 0; i < count; i++)
            currentFrame.Add(_buffer[i]);

        // 2. 找新进入的（当前有，上一帧没有）
        foreach (var col in currentFrame)
        {
            if (!lastFrame.Contains(col) && !other_portal.lastFrame.Contains(col))
            {
                if (collision_script.collision_all.TryGetValue(col, out var component))
                {
                    if (component is not plantparent && component is not Event_bengji)
                    {
                        other_portal.lastFrame.Add(col);
                        col.transform.position = other_portal.transform.position;
                        Physics.SyncTransforms();
                        if (component is zombie_normal z)
                        {
                            z.change_pos(other_portal.transform.position.y);
                        }
                    }
                }
            }
        }

        // 4. 交换：当前帧变成下一帧的“上一帧”
        var temp = lastFrame;
        lastFrame = currentFrame;
        currentFrame = temp;
        //Debug.Log(name + " ★传送★ "+other_portal.name+" 到 {other_portal.transform.position}");
    }

    private void OnDestroy()
    {
        portal_all.Remove(this_collider);
    }
    public gongyuan_parent[] scr_collision_line_justify(Vector3 des_pos, int mask, System.Func<plantparent, bool> plant_judgement_function, System.Func<zombieparent, bool> zombie_judgement_function, int style, GameObject is_self, float[] dis,Action<plantparent> actionp, Action<zombieparent> actionz, System.Func<plantparent, bool> plant_judgement_function2, System.Func<zombieparent, bool> zombie_judgement_function2,bool is_in_scope = true)
    {
        gongyuan_parent[] temp_object = new gongyuan_parent[2];
        if (!is_use)
        {
            Vector3 pos = Vector3.zero;
            Vector3 pos11;
            Vector3 pos22;
            if (is_in_scope)
                (pos11, pos22) = collision_script.ClampLineToBounds(transform.position, des_pos);
            else
            {
                pos11 = transform.position;
                pos22 = des_pos;
            }
            var dir = des_pos.x - transform.position.x;
            int count = 0;
            gongyuan_parent[] temp_object2 = new gongyuan_parent[2];
            bool use_portal = false;
            Event_portal portal_c = null;
            is_use = true;
            float[] closestDistSqr = new float[2];

            count = Physics.OverlapCapsuleNonAlloc(pos11, pos22, 0.05f, _buffer, LayerMask.GetMask("portal"));
            if (count > 0)
            {
                switch (dir)
                {
                    case >= 0:
                        var des = float.MaxValue;
                        for (int i = 0; i < count; i++)
                        {
                            if (_buffer[i].gameObject == gameObject)
                                continue;

                            if (portal_all.TryGetValue(_buffer[i], out var component))
                                if (_buffer[i].transform.position.x < des)
                                {
                                    des = _buffer[i].transform.position.x;
                                    portal_c = component;
                                }
                        }
                        break;
                    case < 0:
                        des = float.MinValue;
                        for (int i = 0; i < count; i++)
                        {
                            if (_buffer[i].gameObject == gameObject)
                                continue;

                            if (portal_all.TryGetValue(_buffer[i], out var component))
                                if (_buffer[i].transform.position.x > des)
                                {
                                    des = _buffer[i].transform.position.x;
                                    portal_c = component;
                                }
                        }
                        break;
                }
                if(portal_c)
                {
                    count = Physics.OverlapCapsuleNonAlloc(pos11, portal_c.self_transform.position, 0.05f, _buffer, mask);
                    use_portal = true;
                }
                else
                {
                    count = Physics.OverlapCapsuleNonAlloc(pos11, pos22, 0.05f, _buffer, mask);
                }
                    
            }
            else
            {
                count = Physics.OverlapCapsuleNonAlloc(pos11, pos22, 0.05f, _buffer, mask);
            }

            switch (style)
            {
                case -1:
                    closestDistSqr = dis;

                    for (int i = 0; i < count; i++)
                    {
                        if (is_self != null)
                            if (_buffer[i].gameObject == is_self)
                                continue;
                        if (collision_script.collision_all.TryGetValue(_buffer[i], out var component))
                        {
                            if (component is plantparent p)
                            {
                                //0子弹，1啃食或投掷，2灰烬
                                if (plant_judgement_function(p))
                                {
                                    if (component.self_transform.position.x < closestDistSqr[0])
                                    {
                                        closestDistSqr[0] = component.self_transform.position.x;
                                        temp_object[0] = component;
                                    }

                                    if (plant_judgement_function2 != null)
                                        if (plant_judgement_function2(p) && component.self_transform.position.x < closestDistSqr[1])
                                        {
                                            closestDistSqr[1] = component.self_transform.position.x;
                                            temp_object[1] = component;
                                        }
                                }
                            }
                            else if (component is zombieparent z)
                            {
                                //0直线，1投掷，2灰烬
                                if (zombie_judgement_function(z))
                                {
                                    if (component.self_transform.position.x < closestDistSqr[0])
                                    {
                                        closestDistSqr[0] = component.self_transform.position.x;
                                        temp_object[0] = component;
                                    }

                                    if (zombie_judgement_function2 != null)
                                        if (zombie_judgement_function2(z) && component.self_transform.position.x < closestDistSqr[1])
                                        {
                                            closestDistSqr[1] = component.self_transform.position.x;
                                            temp_object[1] = component;
                                        }
                                }
                            }
                        }
                    }
                    break;
                case 1:
                    closestDistSqr = dis;

                    for (int i = 0; i < count; i++)
                    {
                        if (is_self != null)
                            if (_buffer[i].gameObject == is_self)
                                continue;
                        if (collision_script.collision_all.TryGetValue(_buffer[i], out var component))
                        {
                            if (component is plantparent p)
                            {
                                //0子弹，1啃食或投掷，2灰烬
                                if (plant_judgement_function(p))
                                {
                                    if (component.self_transform.position.x > closestDistSqr[0])
                                    {
                                        closestDistSqr[0] = component.self_transform.position.x;
                                        temp_object[0] = component;
                                    }

                                    if (plant_judgement_function2 != null)
                                        if (plant_judgement_function2(p) && component.self_transform.position.x > closestDistSqr[1])
                                        {
                                            closestDistSqr[1] = component.self_transform.position.x;
                                            temp_object[1] = component;
                                        }
                                }
                            }
                            else if (component is zombieparent z)
                            {
                                //0直线，1投掷，2灰烬
                                if (zombie_judgement_function(z))
                                {
                                    if (component.self_transform.position.x > closestDistSqr[0])
                                    {
                                        closestDistSqr[0] = component.self_transform.position.x;
                                        temp_object[0] = component;
                                    }

                                    if (zombie_judgement_function2 != null)
                                        if (zombie_judgement_function2(z) && component.self_transform.position.x > closestDistSqr[1])
                                        {
                                            closestDistSqr[1] = component.self_transform.position.x;
                                            temp_object[1] = component;
                                        }
                                }
                            }
                        }
                    }
                    break;
                case 0:
                    closestDistSqr = dis;

                    for (int i = 0; i < count; i++)
                    {
                        if (is_self != null)
                            if (_buffer[i].gameObject == is_self)
                                continue;
                        if (collision_script.collision_all.TryGetValue(_buffer[i], out var component))
                        {
                            if (component is plantparent p)
                            {
                                //0子弹，1啃食或投掷，2灰烬
                                if (plant_judgement_function(p))
                                {
                                    if (component.zhanwei_nowid > closestDistSqr[0])
                                    {
                                        closestDistSqr[0] = component.zhanwei_nowid;
                                        temp_object[0] = component;
                                    }

                                    if (plant_judgement_function2 != null)
                                        if (plant_judgement_function2(p) && component.zhanwei_nowid > closestDistSqr[1])
                                        {
                                            closestDistSqr[1] = component.zhanwei_nowid;
                                            temp_object[1] = component;
                                        }
                                }
                            }
                            else if (component is zombieparent z)
                            {
                                //0直线，1投掷，2灰烬
                                if (zombie_judgement_function(z))
                                {
                                    if (component.zhanwei_nowid > closestDistSqr[0])
                                    {
                                        closestDistSqr[0] = component.zhanwei_nowid;
                                        temp_object[0] = component;
                                    }

                                    if (zombie_judgement_function2 != null)
                                        if (zombie_judgement_function2(z) && component.zhanwei_nowid > closestDistSqr[1])
                                        {
                                            closestDistSqr[1] = component.zhanwei_nowid;
                                            temp_object[1] = component;
                                        }
                                }
                            }
                        }
                    }
                    break;
                default:
                    for (int i = 0; i < count; i++)
                    {
                        if (is_self != null)
                            if (_buffer[i].gameObject == is_self)
                                continue;
                        if (collision_script.collision_all.TryGetValue(_buffer[i], out var component))
                        {
                            if (component is plantparent p)
                            {
                                //0子弹，1啃食或投掷，2灰烬
                                if (plant_judgement_function(p))
                                {
                                    if (actionp != null)
                                        actionp?.Invoke(p);
                                    else
                                    {
                                        temp_object[0] = component;
                                        if (plant_judgement_function2 != null)
                                        {
                                            if (plant_judgement_function2(p))
                                            {
                                                temp_object[1] = component;
                                                is_use = false;
                                                return temp_object;
                                            }
                                        }
                                        else
                                        {
                                            is_use = false;
                                            return temp_object;
                                        } 
                                    }
                                }
                            }
                            else if (component is zombieparent z)
                            {
                                //0直线，1投掷，2灰烬
                                if (zombie_judgement_function(z))
                                {
                                    if (actionz != null)
                                        actionz?.Invoke(z);
                                    else
                                    {
                                        temp_object[0] = component;
                                        if (zombie_judgement_function2 != null)
                                        {
                                            if (zombie_judgement_function2(z))
                                            {
                                                temp_object[1] = component;
                                                is_use = false;
                                                return temp_object;
                                            }
                                        }
                                        else
                                        {
                                            is_use = false;
                                            return temp_object;
                                        }
                                            
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
            if (use_portal)
            {
                pos = des_pos - portal_c.self_transform.position + portal_c.other_portal.self_transform.position;
                temp_object2 = portal_c.other_portal.scr_collision_line_justify(pos, mask, plant_judgement_function, zombie_judgement_function, style, is_self, closestDistSqr, actionp, actionz, plant_judgement_function2, zombie_judgement_function2,is_in_scope);
                if (temp_object2[0])
                    temp_object[0] = temp_object2[0];
                if (temp_object2[1])
                    temp_object[1] = temp_object2[1];
            }
        }
        is_use = false;
        return temp_object;
    }
}
