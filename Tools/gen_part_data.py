import json, io

d = json.load(open(r'Tools\swapper_parts_by_class.json', encoding='utf-8'))
out = []
out.append('using System.Collections.Generic;\n')
out.append('//自动生成：僵尸各部位的 slot + 附件名表（按类名索引）')
out.append('public static class SwapperPartData')
out.append('{')
out.append('    public class PartSpec')
out.append('    {')
out.append('        public string slot;')
out.append('        public string[] attachments;')
out.append('        public PartSpec(string s, string[] a) { slot = s; attachments = a; }')
out.append('    }\n')
out.append('    public static readonly Dictionary<string, List<PartSpec>> Data = new Dictionary<string, List<PartSpec>>')
out.append('    {')
for cls, slots in d.items():
    items = []
    for slot, atts in slots.items():
        arr = ', '.join('"%s"' % a for a in atts)
        items.append('new PartSpec("%s", new string[] { %s })' % (slot, arr))
    out.append('        { "%s", new List<PartSpec> { %s } },' % (cls, ', '.join(items)))
out.append('    };')
out.append('}')
code = '\n'.join(out)
io.open(r'Assets\Editor\SwapperPartData.cs', 'w', encoding='utf-8', newline='\n').write(code)
print('generated SwapperPartData.cs classes:', len(d))
