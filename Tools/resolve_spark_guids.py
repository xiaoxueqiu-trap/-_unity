import glob, re, os

targets = ['9541d86e2fd84c1d9990edf0852d74ab', 'c076f754dbf24224a96447cd7ad49a99',
           'a97c105638bdf8b4a8650670310a4cd3', 'fcdfdeb50c879d544b084b0630f795e7']
found = {}
for p in glob.glob('Assets/**/*.meta', recursive=True):
    try:
        s = open(p, encoding='utf-8', errors='replace').read(500)
    except Exception:
        continue
    m = re.search(r'guid:\s*(\w+)', s)
    if m and m.group(1) in targets and m.group(1) not in found:
        found[m.group(1)] = p[:-5]
for t in targets:
    print(t, '->', found.get(t))
