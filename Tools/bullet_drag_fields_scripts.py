import os, re, shutil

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
bak = r'Tools\BeforeBulletDragFields'
os.makedirs(bak, exist_ok=True)

# ============ 1) bulletparent.cs ============
p = os.path.join(root, 'bulletparent.cs')
shutil.copy2(p, os.path.join(bak, 'bulletparent.cs'))
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '    protected SortingGroup sorting_group;\n'
new = '    [SerializeField] protected SortingGroup sorting_group;\n'
assert t.count(old) == 1
t = t.replace(old, new, 1)

old_struct = '''    // 首次创建时的默认值快照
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
'''
new_struct = '''    // 首次创建时的默认值快照：子物体/渲染器/排序组都在 prefab 里拖好，不在代码里 GetComponent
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
'''
assert t.count(old_struct) == 1, ('struct', t.count(old_struct))
t = t.replace(old_struct, new_struct, 1)

old_cap = '''        _pool_children = new List<PoolChildState>();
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
'''
new_cap = '''        _pool_transform_states = new List<PoolTransformState>();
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
'''
assert t.count(old_cap) == 1, ('capture', t.count(old_cap))
t = t.replace(old_cap, new_cap, 1)

old_rest = '''        if (_pool_children != null)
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
'''
new_rest = '''        if (_pool_transform_states != null)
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
'''
assert t.count(old_rest) == 1, ('restore', t.count(old_rest))
t = t.replace(old_rest, new_rest, 1)
assert t.count('{') - b0[0] == t.count('}') - b0[1], (b0, t.count('{'), t.count('}'))
write(p, t, enc, bom, sep)
print('bulletparent.cs patched')

# ============ 2) shootbulletparent.cs / throwbulletparent.cs ============
shiting_old_decl = '''    private SpriteRenderer[] _shiting_srs;
    private Animator[] _shiting_animators;
    private ParticleSystem[] _shiting_ps;
'''
shiting_new_decl = '''    [SerializeField] private SpriteRenderer[] _shiting_srs;
    [SerializeField] private Animator[] _shiting_animators;
    [SerializeField] private ParticleSystem[] _shiting_ps;
'''
shiting_old_body = '''        //时停：粒子动画一并暂停
        if (_shiting_ps == null)
            _shiting_ps = GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < _shiting_ps.Length; i++)
        {
            if (_shiting_ps[i] == null)
                continue;
            if (global.is_shiting > 0)
            {
                if (_shiting_ps[i].isPlaying)
                    _shiting_ps[i].Pause();
            }
            else if (_shiting_ps[i].isPaused)
                _shiting_ps[i].Play();
        }
        //时停：有 Animator 的子弹暂停动画
        if (_shiting_animators == null)
            _shiting_animators = GetComponentsInChildren<Animator>(true);
        for (int i = 0; i < _shiting_animators.Length; i++)
        {
            if (_shiting_animators[i] != null)
                _shiting_animators[i].speed = global.is_shiting > 0 ? 0f : 1f;
        }
        if (_shiting_srs == null)
        {
            _shiting_srs = GetComponentsInChildren<SpriteRenderer>(true);
            _shiting_block = new MaterialPropertyBlock();
        }
        bool gray = global.is_shiting > 0 && is_plant;
        for (int i = 0; i < _shiting_srs.Length; i++)
        {
            var sr = _shiting_srs[i];
            if (sr == null)
                continue;
            sr.GetPropertyBlock(_shiting_block);
            _shiting_block.SetFloat("_isGray", gray ? 1f : 0f);
            if (gray)
            {
                _shiting_block.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                _shiting_block.SetFloat("_Grayscale", 1f);
                _shiting_block.SetFloat("GrayIntensity", 1f);
                _shiting_block.SetFloat("_RValue", 0.299f);
                _shiting_block.SetFloat("_GValue", 0.587f);
                _shiting_block.SetFloat("_BValue", 0.114f);
            }
            sr.SetPropertyBlock(_shiting_block);
        }
'''
shiting_new_body = '''        //时停：粒子动画一并暂停（列表在 prefab 里拖好，不再 GetComponentsInChildren）
        if (_shiting_ps != null)
        {
            for (int i = 0; i < _shiting_ps.Length; i++)
            {
                if (_shiting_ps[i] == null)
                    continue;
                if (global.is_shiting > 0)
                {
                    if (_shiting_ps[i].isPlaying)
                        _shiting_ps[i].Pause();
                }
                else if (_shiting_ps[i].isPaused)
                    _shiting_ps[i].Play();
            }
        }
        //时停：有 Animator 的子弹暂停动画
        if (_shiting_animators != null)
        {
            for (int i = 0; i < _shiting_animators.Length; i++)
            {
                if (_shiting_animators[i] != null)
                    _shiting_animators[i].speed = global.is_shiting > 0 ? 0f : 1f;
            }
        }
        if (_shiting_block == null)
            _shiting_block = new MaterialPropertyBlock();
        if (_shiting_srs != null)
        {
            bool gray = global.is_shiting > 0 && is_plant;
            for (int i = 0; i < _shiting_srs.Length; i++)
            {
                var sr = _shiting_srs[i];
                if (sr == null)
                    continue;
                sr.GetPropertyBlock(_shiting_block);
                _shiting_block.SetFloat("_isGray", gray ? 1f : 0f);
                if (gray)
                {
                    _shiting_block.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                    _shiting_block.SetFloat("_Grayscale", 1f);
                    _shiting_block.SetFloat("GrayIntensity", 1f);
                    _shiting_block.SetFloat("_RValue", 0.299f);
                    _shiting_block.SetFloat("_GValue", 0.587f);
                    _shiting_block.SetFloat("_BValue", 0.114f);
                }
                sr.SetPropertyBlock(_shiting_block);
            }
        }
'''
for f in ('shootbulletparent.cs', 'throwbulletparent.cs'):
    p = os.path.join(root, f)
    shutil.copy2(p, os.path.join(bak, f))
    t, enc, bom, sep = read(p)
    b0 = (t.count('{'), t.count('}'))
    assert t.count(shiting_old_decl) == 1, (f, 'decl', t.count(shiting_old_decl))
    t = t.replace(shiting_old_decl, shiting_new_decl, 1)
    assert t.count(shiting_old_body) == 1, (f, 'body', t.count(shiting_old_body))
    t = t.replace(shiting_old_body, shiting_new_body, 1)
    if f == 'shootbulletparent.cs':
        old = '''    protected Transform main;
    protected Transform shadow_transform;
'''
        new = '''    [SerializeField] protected Transform main;
    [SerializeField] protected Transform shadow_transform;
'''
        assert t.count(old) == 1
        t = t.replace(old, new, 1)
        old = '    protected SpriteRenderer spriteRenderer;\n'
        new = '    [SerializeField] protected SpriteRenderer spriteRenderer;\n'
        assert t.count(old) == 1
        t = t.replace(old, new, 1)
    else:
        old = '''    protected SpriteRenderer main_sprite;
    [HideInInspector] public Transform main;
    protected Transform shadow_transform;
'''
        new = '''    [SerializeField] protected SpriteRenderer main_sprite;
    [SerializeField] public Transform main;
    [SerializeField] protected Transform shadow_transform;
'''
        assert t.count(old) == 1
        t = t.replace(old, new, 1)
    assert t.count('{') - b0[0] == t.count('}') - b0[1]
    write(p, t, enc, bom, sep)
    print(f, 'patched')

# ============ 3) 11 个具体子弹：Awake 里删掉查找赋值 ============
concrete = ['Event_baozi.cs', 'Event_basketball.cs', 'Event_bean.cs', 'Event_boss_bean.cs',
            'Event_butter.cs', 'Event_corn.cs', 'Event_jianci_bullet.cs', 'Event_juanxincai.cs',
            'Event_melom.cs', 'Event_star.cs', 'Event_wintermelom.cs']
rm_patterns = [
    re.compile(r'^[ \t]*main = transform\.GetChild\(\d+\);[ \t]*$', re.M),
    re.compile(r'^[ \t]*sorting_group = main\.GetComponent<SortingGroup>\(\);[ \t]*$', re.M),
    re.compile(r'^[ \t]*(spriteRenderer|main_sprite) = [^\n]*GetComponent<SpriteRenderer>\(\);[ \t]*$', re.M),
    re.compile(r'^[ \t]*bullet_(list\[\d+\]|part) = [^\n]*;[ \t]*$', re.M),
    re.compile(r'^[ \t]*shadow_transform = transform\.Find\("[^"]*"\);[ \t]*$', re.M),
]

def method_span(t, sig_re):
    m = re.search(sig_re, t)
    if not m:
        return None
    ob = t.index('{', m.end())
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return (m.start(), ob, k)
    raise Exception('brace')

for f in concrete:
    p = os.path.join(root, f)
    shutil.copy2(p, os.path.join(bak, f))
    t, enc, bom, sep = read(p)
    m = method_span(t, r'(?:private|protected)\s+(?:override\s+)?void\s+Awake\s*\(\s*\)')
    ob, cb = m[1], m[2]
    body = t[ob + 1:cb]
    nb = body
    removed = 0
    for rx in rm_patterns:
        nb, n = rx.subn('', nb)
        removed += n
    # 压掉多余空行
    nb = re.sub(r'\n[ \t]*\n[ \t]*\n+', '\n\n', nb)
    t = t[:ob + 1] + nb + t[cb:]
    write(p, t, enc, bom, sep)
    print('%-26s removed %d lines' % (f, removed))
