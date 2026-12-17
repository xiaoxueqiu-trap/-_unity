import glob

count = 0
for p in glob.glob('Assets/**/*.shader', recursive=True):
    try:
        s = open(p, encoding='utf-8', errors='ignore').read()
    except Exception:
        continue
    for l in s.split(chr(10)):
        if '#include' in l and '"Assets/' in l:
            print(p, '|', l.strip()[:120])
            count += 1
print('count', count)
