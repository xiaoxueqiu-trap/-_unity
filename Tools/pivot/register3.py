import os, re, sys
import numpy as np
from PIL import Image

ROOT = r"Assets\Resources\精灵\boss"

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    a = re.search(r'^\s*alignment:\s*(\d+)', txt, re.M)
    return ((float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5)), (int(a.group(1)) if a else 0)

def bl_mask(p, thr=128):
    """mask array with origin at bottom-left."""
    im = Image.open(p).convert('RGBA')
    a = np.asarray(im.split()[3], dtype=np.uint8)
    m = (a > thr).astype(np.float32)
    return m[::-1, :], im.size

def best_offset(A, B, max_shift=220):
    """Return (dx, dy) such that content_B = content_A + (dx, dy) in bottom-left pixels."""
    H = max(A.shape[0], B.shape[0]) + 2 * max_shift
    W = max(A.shape[1], B.shape[1]) + 2 * max_shift
    PA = np.zeros((H, W), np.float32); PA[:A.shape[0], :A.shape[1]] = A
    PB = np.zeros((H, W), np.float32); PB[:B.shape[0], :B.shape[1]] = B
    FA = np.fft.rfft2(PA); FB = np.fft.rfft2(PB)
    cc = np.fft.irfft2(FA * np.conj(FB), s=(H, W))
    cc = np.fft.fftshift(cc)
    cy, cx = H // 2, W // 2
    win = cc[cy - max_shift:cy + max_shift + 1, cx - max_shift:cx + max_shift + 1]
    iy, ix = np.unravel_index(np.argmax(win), win.shape)
    sy = iy - max_shift
    sx = ix - max_shift
    return float(-sx), float(-sy), float(win.max())

def clip_frames(folder):
    ps = [f for f in os.listdir(folder) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

def run(char, idle_folder, folders, limit_frames=8):
    base = os.path.join(ROOT, char)
    idle_dir = os.path.join(base, idle_folder)
    ref_path = os.path.join(idle_dir, clip_frames(idle_dir)[0])
    pA, _ = read_meta(ref_path + '.meta')
    A, szA = bl_mask(ref_path)
    pA_px = (pA[0] * szA[0], pA[1] * szA[1])
    print(f'REF {os.path.basename(ref_path)} {szA} pivot=({pA_px[0]:.1f},{pA_px[1]:.1f})')
    for d in folders:
        folder = os.path.join(base, d)
        print('-' * 100)
        print(d)
        offs = []
        fr = clip_frames(folder)
        pick = fr if len(fr) <= limit_frames else [fr[i] for i in np.linspace(0, len(fr) - 1, limit_frames).astype(int)]
        for f in pick:
            p = os.path.join(folder, f)
            pB, al = read_meta(p + '.meta')
            B, sz = bl_mask(p)
            dx, dy, score = best_offset(A, B)
            ideal = (pA_px[0] + dx, pA_px[1] + dy)
            cur = (pB[0] * sz[0], pB[1] * sz[1])
            offs.append((dx, dy))
            n = 100.0 * score / (A.sum() + B.sum() - score)
            print(f'  {f:10s} {sz[0]}x{sz[1]} reg=({dx:7.1f},{dy:7.1f}) IoU={n:5.1f}%  '
                  f'cur=({cur[0]:7.1f},{cur[1]:7.1f}) need=({ideal[0]-cur[0]:6.1f},{ideal[1]-cur[1]:6.1f})')
        arr = np.array(offs)
        print(f'  MED reg=({np.median(arr[:,0]):.1f},{np.median(arr[:,1]):.1f})')

if __name__ == '__main__':
    char = sys.argv[1]
    idle = sys.argv[2]
    run(char, idle, sys.argv[3:])
