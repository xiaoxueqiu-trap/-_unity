using System;
using System.Collections.Generic;
using UnityEngine;

// 子弹对象池：子弹用完不销毁，归还池中；下次创建时直接复用
// 用法：把原来的 global.instance_create<Event_xxx>(prefab, pos, rot, t_init, obj_init)
//      换成 bullet_pool.create<Event_xxx>(prefab, pos, rot, t_init, obj_init)
public static class bullet_pool
{
    // 每种 prefab 一个栈
    private static readonly Dictionary<GameObject, Stack<bulletparent>> _pool = new Dictionary<GameObject, Stack<bulletparent>>();

    public static (T return_t, GameObject return_obj) create<T>(GameObject prefab, Vector3 position, Quaternion rotation,
        Action<T> t_init = null, Action<GameObject> obj_init = null) where T : bulletparent
    {
        bulletparent unit = null;
        bool fresh = false;

        if (prefab == null)
            return (null, null);

        if (_pool.TryGetValue(prefab, out var stack))
        {
            while (stack.Count > 0)
            {
                var b = stack.Pop();
                if (b == null)
                    continue;
                var typed = b.GetComponent<T>();
                if (typed == null)
                {
                    // 类型不对：放回去，继续找
                    stack.Push(b);
                    break;
                }
                unit = typed;
                break;
            }
        }

        if (unit == null)
        {
            var go = UnityEngine.Object.Instantiate(prefab, position, rotation);
            unit = go.GetComponent<T>();
            if (unit == null)
                unit = go.GetComponent<bulletparent>();
            if (unit == null)
            {
                UnityEngine.Object.Destroy(go);
                return (null, null);
            }
            fresh = true;
        }

        var obj = unit.gameObject;
        unit.pool_prefab = prefab;

        if (fresh)
        {
            // Awake 已跑完、还没套用本次的赋值：把 prefab 默认值快照下来
            unit.Pool_CaptureDefaults();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
        }
        else
        {
            // 复用：先还原默认值，再套用本次赋值
            unit.Pool_RestoreDefaults();
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
        }

        obj_init?.Invoke(obj);
        t_init?.Invoke(unit as T);

        if (fresh)
            unit.Start_Init();          // 首次：走幂等入口，标记 start_inited
        else
            unit.Pool_StartInit();      // 复用：Start_Init 已幂等不会重跑，手动再走一次 On_Start_Init

        return (unit as T, obj);
    }

    // 归还：不销毁，放进池子
    public static void release(bulletparent unit)
    {
        if (unit == null)
            return;

        var key = unit.pool_prefab;
        if (key == null)
        {
            UnityEngine.Object.Destroy(unit.gameObject);
            return;
        }

        unit.gameObject.SetActive(false);

        if (!_pool.TryGetValue(key, out var stack))
        {
            stack = new Stack<bulletparent>();
            _pool[key] = stack;
        }
        stack.Push(unit);
    }

    // 清空对象池（切关卡/重开时调用）
    public static void Clear()
    {
        foreach (var kv in _pool)
        {
            foreach (var b in kv.Value)
            {
                if (b != null)
                    UnityEngine.Object.Destroy(b.gameObject);
            }
        }
        _pool.Clear();
    }
}
