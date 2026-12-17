using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

public class bulletparent : UnitScript
{
    protected bool is_def = false;
    protected bool is_no_sound = true;
    
    //必需品
    [HideInInspector] public string layer_id;
    [HideInInspector] public Transform self_transform;
    protected SortingGroup sorting_group;
    protected LayerMask layer_mask;
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    
    protected LayerMask plant_mask;
    protected LayerMask zombie_mask;
    
    protected virtual void layer_mask_set()
    {
        plant_mask = LayerMask.GetMask("plant", "baohusan", "huoju", "z_huoju","portal");
        zombie_mask = LayerMask.GetMask("zombie", "z_baohusan", "huoju", "z_huoju", "portal");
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
                if (v is ICollection && !(v is Array))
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
