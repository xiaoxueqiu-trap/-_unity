import os, re, sys
import numpy as np
from PIL import Image, ImageFilter

ROOT = r"Assets\Resources\精灵\boss"

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    a = re.search(r'^\s*alignment:\s*(\d+)', txt, re.M)
    return ((float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5)), (int(a.group(1)) if a else 0)

def mask(p, blur=17, floor=1):
    im = Image.open(p).convert('RGBA')
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur))
    m = np.asarray(a, dtype=np.float32) / 255.0
    return m, im.size

def xcorr_offset(ref, ref_size, cand, cand_size, max_shift=220):
    """Return (dx, dy) such that cand content = ref content shifted by (dx, dy)
    in bottom-left image coordinates."""
    H = ref.shape[0] + cand.shape[0] + 2 * max_shift
    W = ref.shape[1] + cand.shape[1] + 2 * max_shift
    A = np.zeros((H, W), np.float32); A[:ref.shape[0], :ref.shape[1]] = ref
    B = np.zeros((H, W), np.float32); B[:cand.shape[0], :cand.shape[1]] = cand
    FA = np.fft.rfft2(A); FB = np.fft.rfft2(B)
    cc = np.fft.irfft2(FA * np.conj(FB), s=(H, W))
    # full correlation: cc[i,j] = sum A[i+u, j+v] * B[u, v]
    # peak at i = dy_top, j = dx where A shifted
    cc = np.fft.fftshift(cc)
    cy, cx = H // 2, W // 2
    win = cc[cy - max_shift:cy + max_shift + 1, cx - max_shift:cx + max_shift + 1]
    iy, ix = np.unravel_index(np.argmax(win), win.shape)
    sy = iy - max_shift
    sx = ix - max_shift
    # A shifted by (sy, sx) in top-down coords matches B at origin:
    # cc peak at sy means A[i+sy] correlates B[i]... => content of A at row r maps to B row r - sy
    # In top-down coords: B = A - (sy, sx) => A = B + (sy, sx)
    # Convert to bottom-left coords (y flips): dy = -sy
    return float(sx), float(-sy), float(win.max())

def clip_frames(folder):
    ps = [f for f in os.listdir(folder) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

if __name__ == '__main__':
    rel = sys.argv[1]
    base = os.path.join(ROOT, rel)
    idle_dir = os.path.join(base, sys.argv[2])
    ref_path = os.path.join(idle_dir, clip_frames(idle_dir)[0])
    pA, _ = read_meta(ref_path + '.meta')
    refm, refsz = mask(ref_path)
    pA_px = (pA[0] * refsz[0], pA[1] * refsz[1])
    print(f'REF {ref_path} size={refsz} pivot=({pA_px[0]:.1f},{pA_px[1]:.1f})')
    for d in sys.argv[3:]:
        folder = os.path.join(base, d)
        print('-' * 90)
        print(d)
        offs = []
        for f in clip_frames(folder):
            p = os.path.join(folder, f)
            pB, al = read_meta(p + '.meta')
            m, sz = mask(p)
            dx, dy, score = xcorr_offset(refm, refsz, m, sz)
            ideal = (pA_px[0] + dx, pA_px[1] + dy)
            cur = (pB[0] * sz[0], pB[1] * sz[1])
            offs.append((dx, dy))
            print(f'  {f:10s} reg=({dx:7.1f},{dy:7.1f})  cur=({cur[0]:7.1f},{cur[1]:7.1f})  '
                  f'ideal=({ideal[0]:7.1f},{ideal[1]:7.1f})  need=({ideal[0]-cur[0]:7.1f},{ideal[1]-cur[1]:7.1f})')
        arr = np.array(offs)
        print(f'  MEDIAN reg=({np.median(arr[:,0]):.1f},{np.median(arr[:,1]):.1f})')
