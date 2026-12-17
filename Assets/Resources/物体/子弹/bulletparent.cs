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
    [SerializeField] protected SortingGroup sorting_group;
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

    // 首次创建时的默认值快照：子物体/渲染器/排序组都在 prefab 里拖好，不在代码里 GetComponent
    [SerializeField] private Transform[] _pool_transforms;
    [SerializeField] private SpriteRenderer[] _pool_srs;
    [SerializeField] private SortingGroup[] _pool_sgs;

    private struct PoolTransformState
    {
        public Transform tr;
        public Vector3 localPos;
        public Quaternion localRot;
        public Vector3 localScale;
        public bool active;
    }
    private struct PoolSpriteState
    {
        public SpriteRenderer sr;
        public Color color;
        public string layer;
        public int order;
    }
    private struct PoolSortingState
    {
        public SortingGroup sg;
        public string layer;
        public int order;
    }
    [System.NonSerialized] private Dictionary<FieldInfo, object> _pool_fields;
    [System.NonSerialized] private List<PoolTransformState> _pool_transform_states;
    [System.NonSerialized] private List<PoolSpriteState> _pool_sprite_states;
    [System.NonSerialized] private List<PoolSortingState> _pool_sorting_states;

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

        _pool_transform_states = new List<PoolTransformState>();
        if (_pool_transforms != null)
        {
            for (int i = 0; i < _pool_transforms.Length; i++)
            {
                var tr = _pool_transforms[i];
                if (tr == null)
                    continue;
                _pool_transform_states.Add(new PoolTransformState
                {
                    tr = tr,
                    localPos = tr.localPosition,
                    localRot = tr.localRotation,
                    localScale = tr.localScale,
                    active = tr.gameObject.activeSelf,
                });
            }
        }

        _pool_sprite_states = new List<PoolSpriteState>();
        if (_pool_srs != null)
        {
            for (int i = 0; i < _pool_srs.Length; i++)
            {
                var sr = _pool_srs[i];
                if (sr == null)
                    continue;
                _pool_sprite_states.Add(new PoolSpriteState
                {
                    sr = sr,
                    color = sr.color,
                    layer = sr.sortingLayerName,
                    order = sr.sortingOrder,
                });
            }
        }

        _pool_sorting_states = new List<PoolSortingState>();
        if (_pool_sgs != null)
        {
            for (int i = 0; i < _pool_sgs.Length; i++)
            {
                var sg = _pool_sgs[i];
                if (sg == null)
                    continue;
                _pool_sorting_states.Add(new PoolSortingState
                {
                    sg = sg,
                    layer = sg.sortingLayerName,
                    order = sg.sortingOrder,
                });
            }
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

        if (_pool_transform_states != null)
        {
            for (int i = 0; i < _pool_transform_states.Count; i++)
            {
                var st = _pool_transform_states[i];
                if (st.tr == null)
                    continue;

                if (st.tr != transform)
                    st.tr.localPosition = st.localPos;
                st.tr.localRotation = st.localRot;
                st.tr.localScale = st.localScale;

                if (st.tr != transform)
                    st.tr.gameObject.SetActive(st.active);
            }
        }
        if (_pool_sprite_states != null)
        {
            for (int i = 0; i < _pool_sprite_states.Count; i++)
            {
                var st = _pool_sprite_states[i];
                if (st.sr == null)
                    continue;
                st.sr.color = st.color;
                st.sr.sortingLayerName = st.layer;
                st.sr.sortingOrder = st.order;
            }
        }
        if (_pool_sorting_states != null)
        {
            for (int i = 0; i < _pool_sorting_states.Count; i++)
            {
                var st = _pool_sorting_states[i];
                if (st.sg == null)
                    continue;
                st.sg.sortingLayerName = st.layer;
                st.sg.sortingOrder = st.order;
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
