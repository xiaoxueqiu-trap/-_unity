import os, re, sys

def load(p):
    b = open(p, 'rb').read()
    s = None
    for enc in ('utf-8-sig', 'gb18030'):
        try:
            s = b.decode(enc)
            break
        except Exception:
            pass
    if s is None:
        s = b.decode('utf-8', errors='replace')
    return s.replace('\r\n', '\n').replace('\r', '\n')

def show(path, pattern, ctx=0):
    s = load(path)
    lines = s.split('\n')
    rx = re.compile(pattern)
    print('=' * 25, path, f'({len(lines)} lines)')
    for i, l in enumerate(lines):
        if rx.search(l):
            for k in range(max(0, i - ctx), min(len(lines), i + ctx + 1)):
                mark = '>>' if k == i else '  '
                print(f'{mark}{k+1:5d}: {lines[k].rstrip()}')
            if ctx:
                print('  ' + '-' * 40)

if __name__ == '__main__':
    path = sys.argv[1]
    pattern = sys.argv[2]
    ctx = int(sys.argv[3]) if len(sys.argv) > 3 else 0
    show(path, pattern, ctx)
