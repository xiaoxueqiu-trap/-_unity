import os, shutil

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

def find_file(name, sub):
    for dp, dn, fs in os.walk(sub):
        if name in fs:
            return os.path.join(dp, name)
    return None

os.makedirs(r'Tools\BeforeBulletOutViewPool', exist_ok=True)

# ===== 1) global.cs：新增出界还池 =====
p = find_file('global.cs', r'Assets\Resources')
shutil.copy2(p, r'Tools\BeforeBulletOutViewPool\global.cs')
t, enc, bom, sep = read(p)
anchor = '''    public static void out_view_to_destroy(GameObject obj, float width = 0.2f)
    {
        Camera mainCamera = Camera.main;
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(obj.transform.position);
        // 简单检查：是否在扩展边界外
        if (viewportPos.x < -width ||
            viewportPos.x > 1 + width ||
            viewportPos.y < -width ||
            viewportPos.y > 1 + width)
        {
            Destroy(obj.gameObject);
        }
    }
'''
assert t.count(anchor) == 1, ('out_view_to_destroy', t.count(anchor))
add = anchor + '''
    //子弹出界：不销毁，归还对象池；不是子弹的退回销毁
    public static void out_view_to_pool(GameObject obj, float width = 0.2f)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
            return;
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(obj.transform.position);
        if (viewportPos.x < -width ||
            viewportPos.x > 1 + width ||
            viewportPos.y < -width ||
            viewportPos.y > 1 + width)
        {
            var bullet = obj.GetComponent<bulletparent>();
            if (bullet != null)
                bullet.Despawn();
            else
                Destroy(obj.gameObject);
        }
    }
'''
t = t.replace(anchor, add, 1)
write(p, t, enc, bom, sep)
print('global.cs patched (enc %s)' % enc)

# ===== 2) shootbulletparent.cs：出界改成还池 =====
p = find_file('shootbulletparent.cs', r'Assets\Resources')
shutil.copy2(p, r'Tools\BeforeBulletOutViewPool\shootbulletparent.cs')
t, enc, bom, sep = read(p)
old = '        global.out_view_to_destroy(gameObject, view_disappear_w);'
new = '        global.out_view_to_pool(gameObject, view_disappear_w);'
assert t.count(old) == 1, ('shootbulletparent', t.count(old))
t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('shootbulletparent.cs patched (enc %s)' % enc)
