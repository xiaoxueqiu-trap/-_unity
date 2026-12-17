using JetBrains.Annotations;
using Spine;
using Spine.Unity;
using Spine.Unity.AttachmentTools;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Reflection;
using Unity.Burst.CompilerServices;
using Unity.Collections;
using Unity.Entities.UniversalDelegates;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class collision_script : MonoBehaviour
{
    public static Dictionary<Collider, gongyuan_parent> collision_all = new();
    public static Dictionary<Collider, obstancleparent> obstancle_all = new();
    // style:-1，返回最左侧的单位；1:同理；0:优先攻击栈位最高的;-2返回数组
    public static gongyuan_parent scr_collision_point_justify(Vector3 pos, Collider[] _buffer, int mask, System.Func<plantparent, bool> plant_judgement_function, System.Func<zombieparent, bool> zombie_judgement_function, int style, GameObject is_self = null, Action<plantparent> actionp = null, Action<zombieparent> actionz = null)
    {
        int count = Physics.OverlapSphereNonAlloc(pos, 0.01f, _buffer, mask);
        gongyuan_parent temp_object = null;
        float closestDistSqr;
        switch (style)
        {
            case -1:
                closestDistSqr = float.MaxValue;

                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p) && component.self_transform.position.x < closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z) && component.self_transform.position.x < closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                    }
                }
                return temp_object;
            case 1:
                closestDistSqr = float.MinValue;

                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p) && component.self_transform.position.x > closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z) && component.self_transform.position.x > closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                    }
                }
                return temp_object;
            case 0:
                closestDistSqr = float.MinValue;

                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p) && component.zhanwei_nowid > closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z) && component.zhanwei_nowid > closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                    }
                }
                return temp_object;
            default:
                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p))
                            {
                                temp_object = component;
                                if (actionp != null)
                                    actionp?.Invoke(p);
                                else
                                    return component;
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z))
                            {
                                temp_object = component;
                                if (actionz != null)
                                    actionz?.Invoke(z);
                                else
                                    return component;
                            }
                        }
                    }
                }
                return temp_object;
        }
    }

    public static gongyuan_parent[] scr_collision_line_justify(Vector3 pos1, Vector3 pos2, bool is_use_portal, Collider[] _buffer, int mask, System.Func<plantparent, bool> plant_judgement_function, System.Func<zombieparent, bool> zombie_judgement_function, int style, GameObject is_self = null, Action<plantparent> actionp = null, Action<zombieparent> actionz = null, System.Func<plantparent, bool> plant_judgement_function2 = null, System.Func<zombieparent, bool> zombie_judgement_function2 = null,bool is_in_scope = true)
    {
        Vector3 pos11;
        Vector3 pos22;
        if(is_in_scope)
            (pos11, pos22) = ClampLineToBounds(pos1, pos2);
        else
        {
            pos11 = pos1;
            pos22 = pos2;
        }
        int count = 0;
        gongyuan_parent[] temp_object = new gongyuan_parent[2];
        gongyuan_parent[] temp_object2 = new gongyuan_parent[2];
        bool use_portal = false;
        Event_portal portal_c = null;
        Vector3 pos = Vector3.zero;

        float[] closestDistSqr = new float[2];
        if (is_use_portal)
        {
            var dir = pos22.x - pos11.x;
            
            count = Physics.OverlapCapsuleNonAlloc(pos11, pos22, 0.05f, _buffer, LayerMask.GetMask("portal"));
            
            if (count > 0)
            {
                switch (dir)
                {
                    case >= 0:
                        var des = float.MaxValue;
                        for (int i = 0; i < count; i++)
                        {
                            if (Event_portal.portal_all.TryGetValue(_buffer[i], out var component))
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
                            if (Event_portal.portal_all.TryGetValue(_buffer[i], out var component))
                                if (_buffer[i].transform.position.x > des)
                                {
                                    des = _buffer[i].transform.position.x;
                                    portal_c = component;
                                }
                        }
                        break;
                }
                if (portal_c)
                {
                    count = Physics.OverlapCapsuleNonAlloc(pos11, portal_c.self_transform.position, 0.05f, _buffer, mask);
                    use_portal = true;
                }
                else
                    count = Physics.OverlapCapsuleNonAlloc(pos11, pos22, 0.05f, _buffer, mask);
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
                closestDistSqr = Enumerable.Repeat(float.MaxValue, 2).ToArray();

                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p))
                            {
                                if (actionp != null)
                                    actionp?.Invoke(p);

                                if (component.self_transform.position.x < closestDistSqr[0])
                                {
                                    closestDistSqr[0] = component.self_transform.position.x;
                                    temp_object[0] = component;
                                }
                                    
                                if(plant_judgement_function2 != null)
                                    if(plant_judgement_function2(p) && component.self_transform.position.x < closestDistSqr[1])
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
                                if (actionz != null)
                                    actionz?.Invoke(z);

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
                closestDistSqr = Enumerable.Repeat(float.MinValue, 2).ToArray();

                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p))
                            {
                                if (actionp != null)
                                    actionp?.Invoke(p);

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
                                if (actionz != null)
                                    actionz?.Invoke(z);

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
                closestDistSqr = Enumerable.Repeat(float.MinValue, 2).ToArray();

                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p))
                            {
                                if (actionp != null)
                                    actionp?.Invoke(p);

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
                                if (actionz != null)
                                    actionz?.Invoke(z);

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
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p))
                            {
                                temp_object[0] = component;
                                if (actionp != null)
                                    actionp?.Invoke(p);
                                else
                                {
                                    if (plant_judgement_function2 != null)
                                    {
                                        if (plant_judgement_function2(p))
                                        {
                                            temp_object[1] = component;
                                            return temp_object;
                                        }
                                    }
                                    else
                                        return temp_object;
                                }
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z))
                            {
                                temp_object[0] = component;
                                if (actionz != null)
                                    actionz?.Invoke(z);
                                else
                                {
                                    if (zombie_judgement_function2 != null)
                                    {
                                        if (zombie_judgement_function2(z))
                                        {
                                            temp_object[1] = component;
                                            return temp_object;
                                        }
                                    }
                                    else
                                    {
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
            pos = pos2 - portal_c.self_transform.position + portal_c.other_portal.self_transform.position;
            temp_object2 = portal_c.other_portal.scr_collision_line_justify(pos, mask,plant_judgement_function,zombie_judgement_function,style, is_self,closestDistSqr,actionp,actionz, plant_judgement_function2, zombie_judgement_function2,is_in_scope);
            if (temp_object2[0])
                temp_object[0] = temp_object2[0];
            if (temp_object2[1])
            {
                temp_object[1] = temp_object2[1];
            }
                
        }
        return temp_object;
    }
    public static gongyuan_parent scr_collision_area_justify(Vector3 pos,Vector3 halfextents, Collider[] _buffer, int mask, System.Func<plantparent, bool> plant_judgement_function, System.Func<zombieparent, bool> zombie_judgement_function, string style, GameObject is_self, Action<plantparent> actionp = null, Action<zombieparent> actionz = null)
    {
        int count = Physics.OverlapBoxNonAlloc(pos, halfextents, _buffer, Quaternion.identity, mask);
        gongyuan_parent temp_object = null;
        float closestDistSqr;
        switch (style)
        {
            case "近":
                closestDistSqr = float.MaxValue;

                for (int i = 0; i < count; i++)
                {
                    if (_buffer[i].gameObject == is_self)
                        continue;

                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            float sqrDist = (component.self_transform.position - is_self.transform.position).sqrMagnitude;
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p) && sqrDist < closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            float sqrDist = (component.self_transform.position - is_self.transform.position).sqrMagnitude;
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z) && sqrDist < closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                    }
                }
                return temp_object;
            case "远":
                closestDistSqr = float.MinValue;
                for (int i = 0; i < count; i++)
                {
                    if (_buffer[i].gameObject == is_self)
                        continue;

                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            float sqrDist = (component.self_transform.position - is_self.transform.position).sqrMagnitude;
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p) && sqrDist > closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            float sqrDist = (component.self_transform.position - is_self.transform.position).sqrMagnitude;
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z) && sqrDist > closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                    }
                }
                return temp_object;
            case "栈位":
                closestDistSqr = float.MinValue;

                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p) && component.zhanwei_nowid > closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z) && component.zhanwei_nowid > closestDistSqr)
                            {
                                closestDistSqr = component.self_transform.position.x;
                                temp_object = component;
                            }
                        }
                    }
                }
                return temp_object;
            default:
                for (int i = 0; i < count; i++)
                {
                    if (is_self != null)
                        if (_buffer[i].gameObject == is_self)
                            continue;
                    if (collision_all.TryGetValue(_buffer[i], out var component))
                    {
                        if (component is plantparent p)
                        {
                            //0子弹，1啃食或投掷，2灰烬
                            if (plant_judgement_function(p))
                            {
                                temp_object = component;
                                if (actionp != null)
                                    actionp?.Invoke(p);
                                else
                                    return component;
                            }
                        }
                        else if (component is zombieparent z)
                        {
                            //0直线，1投掷，2灰烬
                            if (zombie_judgement_function(z))
                            {
                                temp_object = component;
                                if (actionz != null)
                                    actionz?.Invoke(z);
                                else
                                    return component;
                            }
                        }
                    }
                }
                return temp_object;
        }
    }
    public static gongyuan_parent scr_collision_all_justify(System.Func<plantparent, bool> plant_judgement_function, System.Func<zombieparent, bool> zombie_judgement_function, int style, GameObject is_self = null, Action<plantparent> actionp = null, Action<zombieparent> actionz = null)
    {
        gongyuan_parent temp_object = null;
        float closestDistSqr;
        switch (style)
        {
            case -1:
                closestDistSqr = float.MaxValue;

                foreach (var component in collision_all.Values)
                {
                    if (is_self != null)
                        if (component.gameObject == is_self)
                            continue;

                    if(component.boxcollider == null)
                        continue;
                    else if(!component.boxcollider.enabled)
                        continue;

                    if (component is plantparent p)
                    {
                        //0子弹，1啃食或投掷，2灰烬
                        if (plant_judgement_function(p) && component.self_transform.position.x < closestDistSqr)
                        {
                            closestDistSqr = component.self_transform.position.x;
                            temp_object = component;
                        }
                    }
                    else if (component is zombieparent z)
                    {
                        //0直线，1投掷，2灰烬
                        if (zombie_judgement_function(z) && component.self_transform.position.x < closestDistSqr)
                        {
                            closestDistSqr = component.self_transform.position.x;
                            temp_object = component;
                        }
                    }
                }
                return temp_object;
            case 1:
                closestDistSqr = float.MinValue;

                foreach (var component in collision_all.Values)
                {
                    if (is_self != null)
                        if (component.gameObject == is_self)
                            continue;

                    if (component.boxcollider == null)
                        continue;
                    else if (!component.boxcollider.enabled)
                        continue;

                    if (component is plantparent p)
                    {
                        //0子弹，1啃食或投掷，2灰烬
                        if (plant_judgement_function(p) && component.self_transform.position.x > closestDistSqr)
                        {
                            closestDistSqr = component.self_transform.position.x;
                            temp_object = component;
                        }
                    }
                    else if (component is zombieparent z)
                    {
                        //0直线，1投掷，2灰烬
                        if (zombie_judgement_function(z) && component.self_transform.position.x > closestDistSqr)
                        {
                            closestDistSqr = component.self_transform.position.x;
                            temp_object = component;
                        }
                    }
                }
                return temp_object;
            case 0:
                closestDistSqr = float.MinValue;

                foreach (var component in collision_all.Values)
                {
                    if (is_self != null)
                        if (component.gameObject == is_self)
                            continue;

                    if (component.boxcollider == null)
                        continue;
                    else if (!component.boxcollider.enabled)
                        continue;

                    if (component is plantparent p)
                    {
                        //0子弹，1啃食或投掷，2灰烬
                        if (plant_judgement_function(p) && component.zhanwei_nowid > closestDistSqr)
                        {
                            closestDistSqr = component.self_transform.position.x;
                            temp_object = component;
                        }
                    }
                    else if (component is zombieparent z)
                    {
                        //0直线，1投掷，2灰烬
                        if (zombie_judgement_function(z) && component.zhanwei_nowid > closestDistSqr)
                        {
                            closestDistSqr = component.self_transform.position.x;
                            temp_object = component;
                        }
                    }

                }
                return temp_object;
            default:
                foreach (var component in collision_all.Values)
                {
                    if (is_self != null)
                        if (component.gameObject == is_self)
                            continue;

                    if (component.boxcollider == null)
                        continue;
                    else if (!component.boxcollider.enabled)
                        continue;

                    if (component is plantparent p)
                    {
                        //0子弹，1啃食或投掷，2灰烬
                        if (plant_judgement_function(p))
                        {
                            if (actionp != null)
                                actionp?.Invoke(p);
                            else
                                return component;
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
                                return component;
                        }
                    }
                }
                return null;
        }
    }

    /// <summary>
    /// 计算线段与边界框的交点
    /// </summary>
    public static (Vector3 start, Vector3 end) ClampLineToBounds(Vector3 p1, Vector3 p2)
    {
        // 边界范围变量
        float xMin = global.grass_startx;
        var des =  global.is_windowblack_none ? global.grass_dx * 10.5f : global.grass_dx * 9.5f;
        float xMax = global.grass_startx + des;
        float yMin = -6f, 
            yMax = 0f;

        // 两点都在范围内，直接返回
        if (IsInBounds(p1, xMin, xMax, yMin, yMax) && IsInBounds(p2, xMin, xMax, yMin, yMax))
            return (p1, p2);

        float dx = p2.x - p1.x;
        float dy = p2.y - p1.y;

        float tMin = 0f;
        float tMax = 1f;

        // 与左右边界
        if (Mathf.Abs(dx) > 0.0001f)
        {
            float tLeft = (xMin - p1.x) / dx;
            float tRight = (xMax - p1.x) / dx;

            if (dx > 0)
            {
                tMin = Mathf.Max(tMin, tLeft);
                tMax = Mathf.Min(tMax, tRight);
            }
            else
            {
                tMin = Mathf.Max(tMin, tRight);
                tMax = Mathf.Min(tMax, tLeft);
            }
        }
        else if (p1.x < xMin || p1.x > xMax)
        {
            return (ClampPoint(p1, xMin, xMax, yMin, yMax), ClampPoint(p1, xMin, xMax, yMin, yMax));
        }

        // 与上下边界
        if (Mathf.Abs(dy) > 0.0001f)
        {
            float tBottom = (yMin - p1.y) / dy;
            float tTop = (yMax - p1.y) / dy;

            if (dy > 0)
            {
                tMin = Mathf.Max(tMin, tBottom);
                tMax = Mathf.Min(tMax, tTop);
            }
            else
            {
                tMin = Mathf.Max(tMin, tTop);
                tMax = Mathf.Min(tMax, tBottom);
            }
        }
        else if (p1.y < yMin || p1.y > yMax)
        {
            return (ClampPoint(p1, xMin, xMax, yMin, yMax), ClampPoint(p1, xMin, xMax, yMin, yMax));
        }

        if (tMin > tMax)
            return (ClampPoint(p1, xMin, xMax, yMin, yMax), ClampPoint(p1, xMin, xMax, yMin, yMax));

        return (p1 + (p2 - p1) * tMin, p1 + (p2 - p1) * tMax);
    }

    private static bool IsInBounds(Vector2 p, float xMin, float xMax, float yMin, float yMax)
    {
        return p.x >= xMin && p.x <= xMax && p.y >= yMin && p.y <= yMax;
    }

    private static Vector2 ClampPoint(Vector2 p, float xMin, float xMax, float yMin, float yMax)
    {
        p.x = Mathf.Clamp(p.x, xMin, xMax);
        p.y = Mathf.Clamp(p.y, yMin, yMax);
        return p;
    }
}


