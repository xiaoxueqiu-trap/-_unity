p = r'Assets\Resources\物体\控制\Event_setcar.cs'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

old = '''            global.instance_create<UnitScript>(obj_lawncarcreate, new Vector3(2f, grassy), Quaternion.identity, null, o =>
            {
                o.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>().sortingLayerName = "layer_fight_line_plant_" + i.ToString();
                o.transform.GetComponent<Event_lawncarcreate>().i = i;
            });'''

new = '''            //按这条路的 line_style 决定小推车类型：0草地 / 1屋顶 / 2水路
            var style = 0;
            if (global.terrain != null && global.terrain.terrain_infos != null &&
                i - 1 >= 0 && i - 1 < global.terrain.terrain_infos.Length)
                style = global.terrain.terrain_infos[i - 1].line_style;

            global.instance_create<UnitScript>(obj_lawncarcreate, new Vector3(2f, grassy), Quaternion.identity, null, o =>
            {
                o.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>().sortingLayerName = "layer_fight_line_plant_" + i.ToString();
                var create = o.transform.GetComponent<Event_lawncarcreate>();
                create.i = i;
                create.style = style;
            });'''

assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)
assert t.count('{') == t.count('}')

out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('setcar patched')
i = t.find('line_style')
print(t[max(0, i - 260):i + 700])
