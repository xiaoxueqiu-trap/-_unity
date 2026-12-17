import os, glob, re

NL = chr(13) + chr(10)
HUNSE = '{fileID: 2100000, guid: 3a3151e3630d4ea40b2256118a72d392, type: 2}'
DEFAULT_MAT = '{fileID: 10754, guid: 0000000000000000f000000000000000, type: 0}'

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e
        except Exception:
            pass
    raise RuntimeError('decode fail ' + p)

def write(p, s, enc):
    open(p, 'wb').write(s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030'))

HELPER = (
'    //时停：植物子弹降饱和（配合 mat_hunse 的 _isGray）' + NL +
'    private MaterialPropertyBlock _shiting_block;' + NL +
'    private SpriteRenderer[] _shiting_srs;' + NL +
'    protected void shiting_gray_update()' + NL +
'    {' + NL +
'        if (_shiting_srs == null)' + NL +
'        {' + NL +
'            _shiting_srs = GetComponentsInChildren<SpriteRenderer>(true);' + NL +
'            _shiting_block = new MaterialPropertyBlock();' + NL +
'        }' + NL +
'        bool gray = global.is_shiting && is_plant;' + NL +
'        for (int i = 0; i < _shiting_srs.Length; i++)' + NL +
'        {' + NL +
'            var sr = _shiting_srs[i];' + NL +
'            if (sr == null)' + NL +
'                continue;' + NL +
'            sr.GetPropertyBlock(_shiting_block);' + NL +
'            _shiting_block.SetFloat("_isGray", gray ? 1f : 0f);' + NL +
'            if (gray)' + NL +
'            {' + NL +
'                _shiting_block.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));' + NL +
'                _shiting_block.SetFloat("_Grayscale", 1f);' + NL +
'                _shiting_block.SetFloat("GrayIntensity", 1f);' + NL +
'                _shiting_block.SetFloat("_RValue", 0.299f);' + NL +
'                _shiting_block.SetFloat("_GValue", 0.587f);' + NL +
'                _shiting_block.SetFloat("_BValue", 0.114f);' + NL +
'            }' + NL +
'            sr.SetPropertyBlock(_shiting_block);' + NL +
'        }' + NL +
'    }' + NL)

# ---------- 1) shootbulletparent.cs ----------
p = r'Assets\Resources\物体\子弹\shootbulletparent.cs'
s, enc = read(p)
old = '    protected virtual void Update()' + NL + '    {' + NL
assert s.count(old) == 1, ('shoot update', s.count(old))
s = s.replace(old, HELPER + NL + old + '        shiting_gray_update();' + NL)
write(p, s, enc)
print('patched shootbulletparent')

# ---------- 2) throwbulletparent.cs ----------
p = r'Assets\Resources\物体\子弹\throwbulletparent.cs'
s, enc = read(p)
old = '    protected virtual void Update()' + NL + '    {' + NL
assert s.count(old) == 1, ('throw update', s.count(old))
s = s.replace(old, HELPER + NL + old + '        shiting_gray_update();' + NL)
write(p, s, enc)
print('patched throwbulletparent')

# ---------- 3) 子弹 prefab 材质换成 mat_hunse ----------
n = 0
for pf in glob.glob(r'Assets/Resources/物体/子弹/**/*.prefab', recursive=True):
    raw = open(pf, 'rb').read()
    s = raw.decode('utf-8', 'surrogateescape')
    if DEFAULT_MAT not in s:
        continue
    s2 = s.replace(DEFAULT_MAT, HUNSE)
    open(pf, 'wb').write(s2.encode('utf-8', 'surrogateescape'))
    n += 1
print('swapped bullet prefab materials:', n)

# ---------- 4) 场景背景材质换成 mat_hunse ----------
p = r'Assets\Resources\房间\r_roof.unity'
s = open(p, 'rb').read().decode('utf-8', 'surrogateescape')
assert s.count(DEFAULT_MAT) >= 1, s.count(DEFAULT_MAT)
s = s.replace(DEFAULT_MAT, HUNSE)
open(p, 'wb').write(s.encode('utf-8', 'surrogateescape'))
print('swapped scene background material')
