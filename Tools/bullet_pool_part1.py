import os, re

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

root = r'Assets\Resources\物体\子弹'

# ============ 1) 新建 bullet_pool.cs ============
pool_src = '''using System;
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

        // Start_Init 是幂等的，复用时要手动再走一次 On_Start_Init
        unit.Pool_StartInit();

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
'''
p = os.path.join(root, 'bullet_pool.cs')
open(p, 'w', encoding='utf-8-sig', newline='').write(pool_src.replace('\n', '\r\n'))
print('created bullet_pool.cs')

# ============ 2) bulletparent.cs：对象池基础设施 ============
p = os.path.join(root, 'bulletparent.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
'''
new = '''using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
'''
assert t.count(old) == 1
t = t.replace(old, new, 1)

tail_old = '''        zombie_mask = LayerMask.GetMask("zombie", "z_baohusan", "huoju", "z_huoju", "portal");
    }
}
'''
tail_new = '''        zombie_mask = LayerMask.GetMask("zombie", "z_baohusan", "huoju", "z_huoju", "portal");
    }

    //==================== 对象池 ====================
    // 是否正在对象池里（复用时还原为 false）
    [HideInInspector] public bool in_pool = false;
    // 归还后要回到的 prefab（由 bullet_pool.create 设置）
    [System.NonSerialized] public GameObject pool_prefab;

    // 首次创建时的默认值快照
    private struct PoolChildState
    {
        public Transform tr;
        public Vector3 localPos;
        public Quaternion localRot;
        public Vector3 localScale;
        public bool active;
        public SpriteRenderer sr;
        public Color srColor;
        public string srLayer;
        public int srOrder;
        public SortingGroup sg;
        public string sgLayer;
        public int sgOrder;
    }
    [System.NonSerialized] private Dictionary<FieldInfo, object> _pool_fields;
    [System.NonSerialized] private List<PoolChildState> _pool_children;

    //首次创建后调用一次（Awake 之后、t_init 之前）：快照 prefab 默认值
    public void Pool_CaptureDefaults()
    {
        _pool_fields = new Dictionary<FieldInfo, object>();
        for (var t = GetType(); t != null && typeof(bulletparent).IsAssignableFrom(t); t = t.BaseType)
        {
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (f.IsInitOnly || f.IsNotSerialized)
                    continue;
                _pool_fields[f] = f.GetValue(this);
            }
        }

        _pool_children = new List<PoolChildState>();
        foreach (var tr in GetComponentsInChildren<Transform>(true))
        {
            var st = new PoolChildState
            {
                tr = tr,
                localPos = tr.localPosition,
                localRot = tr.localRotation,
                localScale = tr.localScale,
                active = tr.gameObject.activeSelf,
                sr = tr.GetComponent<SpriteRenderer>(),
                sg = tr.GetComponent<SortingGroup>(),
            };
            if (st.sr != null)
            {
                st.srColor = st.sr.color;
                st.srLayer = st.sr.sortingLayerName;
                st.srOrder = st.sr.sortingOrder;
            }
            if (st.sg != null)
            {
                st.sgLayer = st.sg.sortingLayerName;
                st.sgOrder = st.sg.sortingOrder;
            }
            _pool_children.Add(st);
        }
    }

    //复用时：还原到首次创建时的默认状态（字段 + 子物体位置/旋转/缩放/显隐/颜色/排序）
    public void Pool_RestoreDefaults()
    {
        if (_pool_fields != null)
        {
            foreach (var kv in _pool_fields)
            {
                var v = kv.Value;
                // HashSet/List 这类集合字段：清空内容（数组跳过）
                if (v is ICollection col && !(v is Array))
                {
                    var clear = v.GetType().GetMethod("Clear", Type.EmptyTypes);
                    if (clear != null)
                        clear.Invoke(v, null);
                }
                kv.Key.SetValue(this, v);
            }
        }

        if (_pool_children != null)
        {
            for (int i = 0; i < _pool_children.Count; i++)
            {
                var st = _pool_children[i];
                if (st.tr == null)
                    continue;

                if (st.tr != transform)
                    st.tr.localPosition = st.localPos;
                st.tr.localRotation = st.localRot;
                st.tr.localScale = st.localScale;

                if (st.sr != null)
                {
                    st.sr.color = st.srColor;
                    st.sr.sortingLayerName = st.srLayer;
                    st.sr.sortingOrder = st.srOrder;
                }
                if (st.sg != null)
                {
                    st.sg.sortingLayerName = st.sgLayer;
                    st.sg.sortingOrder = st.sgOrder;
                }

                if (st.tr != transform)
                    st.tr.gameObject.SetActive(st.active);
            }
        }
    }

    //复用时：重新走一遍 On_Start_Init（Start_Init 是幂等的，不会重复执行）
    public void Pool_StartInit()
    {
        On_Start_Init();
    }

    //归还对象池前的表现（音效/特效等）；子类重写
    protected virtual void On_Despawn()
    {
    }

    //结束使用：不销毁，归还对象池
    public void Despawn()
    {
        if (in_pool)
            return;

        in_pool = true;
        On_Despawn();
        bullet_pool.release(this);
    }
}
'''
assert t.count(tail_old) == 1, ('bulletparent tail', t.count(tail_old))
t = t.replace(tail_old, tail_new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('bulletparent.cs patched', b0, '->', b1)
