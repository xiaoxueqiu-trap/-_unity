P = r'Assets\Resources\脚本\Event_text_fan.cs'
raw = open(P, 'rb').read()
s = raw.decode('utf-8-sig')
bom = raw[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'

old = ('            float t = (center.x - min_x) / width;' + nl +
       '            float a = (t - 0.5f) * arc_rad;' + nl +
       nl +
       '            //圆弧上的目标位置（中间在原点，两端按弧度下垂/上拱）' + nl +
       '            float px = Mathf.Sin(a) * r;' + nl +
       '            float py = (Mathf.Cos(a) - 1f) * r * dir + y_shift;' + nl +
       '            var target = new Vector3(px, py, center.z) + offset;' + nl +
       nl +
       '            //每个字跟着切线转' + nl +
       '            float rot = a * dir;' + nl)
new = ('            float t = (center.x - min_x) / width;' + nl +
       nl +
       '            float px;' + nl +
       '            float py;' + nl +
       '            float rot;' + nl +
       '            if (Mathf.Abs(arc_rad) < 0.0001f)' + nl +
       '            {' + nl +
       '                //不弯曲：保持原来的位置，只加 offset' + nl +
       '                px = center.x;' + nl +
       '                py = 0f;' + nl +
       '                rot = 0f;' + nl +
       '            }' + nl +
       '            else' + nl +
       '            {' + nl +
       '                float a = (t - 0.5f) * arc_rad;' + nl +
       nl +
       '                //圆弧上的目标位置（中间在原点，两端按弧度下垂/上拱）' + nl +
       '                px = Mathf.Sin(a) * r;' + nl +
       '                py = (Mathf.Cos(a) - 1f) * r * dir + y_shift;' + nl +
       nl +
       '                //每个字跟着切线转' + nl +
       '                rot = a * dir;' + nl +
       '            }' + nl +
       nl +
       '            var target = new Vector3(px, py, center.z) + offset;' + nl)
assert s.count(old) == 1, ('block', s.count(old))
s = s.replace(old, new, 1)

d = s.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('patched; braces', s.count('{'), s.count('}'))
