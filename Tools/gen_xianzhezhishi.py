import os, re, uuid
import numpy as np
from PIL import Image

BASE = r'Assets\Resources\精灵\boss\芙兰\贤者之石'
ELEMENTS = ['金', '木', '水', '火', '土']
KINDS = ['idle', '出现', '消失']
NL = '\n'


# ---------------- 工具 ----------------
def load_alpha(p):
    return np.array(Image.open(p).convert('RGBA').getchannel('A'), dtype=np.float32) / 255.0


def frames(folder):
    d = os.path.join(BASE, folder)
    fs = sorted([f for f in os.listdir(d) if f.endswith('.png')], key=lambda x: int(x[:-4]))
    return [os.path.join(d, f) for f in fs]


def stone_topleft(tpl, tgt):
    h1, w1 = tpl.shape
    h2, w2 = tgt.shape
    H, W = h1 + h2, w1 + w2
    A = np.zeros((H, W), np.float32); A[:h1, :w1] = tpl
    B = np.zeros((H, W), np.float32); B[:h2, :w2] = tgt
    corr = np.fft.irfft2(np.fft.rfft2(A) * np.conj(np.fft.rfft2(B)), s=(H, W))
    peak = np.unravel_index(np.argmax(corr), corr.shape)
    dy, dx = peak
    if dy > H // 2: dy -= H
    if dx > W // 2: dx -= W
    return -dx, -dy


def pivot_px(p):
    m = open(p + '.meta', encoding='utf-8', errors='replace').read()
    pv = re.search(r'spritePivot:\s*\{x:\s*([-\d.eE]+),\s*y:\s*([-\d.eE]+)\}', m)
    w, h = Image.open(p).size
    return float(pv.group(1)) * w, float(pv.group(2)) * h


def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)


def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)


def sprite_guid(png):
    s = open(png + '.meta', encoding='utf-8', errors='replace').read()
    return re.search(r'guid:\s*(\w+)', s).group(1)


def u16(s):
    return '"' + ''.join('\\u%04X' % ord(c) if ord(c) > 127 else c for c in s) + '"'


# ---------------- 1) 计算并写入轴心 ----------------
pivots = {}
for el in ELEMENTS:
    idle0 = os.path.join(BASE, el + 'idle', '0.png')
    a0 = load_alpha(idle0)
    hi, wi = a0.shape
    ys, xs = np.where(a0 > 0.78)
    x0, y0 = int(xs.min()), int(ys.min())
    tpl = a0[y0:ys.max() + 1, x0:xs.max() + 1]
    px1, py1 = pivot_px(idle0)

    for kind in ['出现', '消失']:
        fs = frames(el + kind)
        fp = fs[-1] if kind == '出现' else fs[0]
        a = load_alpha(fp)
        ht, wt = a.shape
        sx, sy = stone_topleft(tpl, a)
        px = sx + (px1 - x0)
        py = (ht - sy) + (py1 - (hi - y0))
        fx, fy = px / wt, py / ht
        pivots[(el, kind)] = (fx, fy)
        for f in fs:
            mp = f + '.meta'
            s, enc, bom = read(mp)
            nl = '\r\n' if '\r\n' in s else '\n'
            s = re.sub(r'alignment:\s*\d+', 'alignment: 9', s, count=1)
            s = re.sub(r'spritePivot:\s*\{x:\s*[-\d.eE]+,\s*y:\s*[-\d.eE]+\}',
                       'spritePivot: {x: %.7f, y: %.7f}' % (fx, fy), s, count=1)
            write(mp, s, enc, bom)
        print('pivot %s%s = (%.7f, %.7f)' % (el, kind, fx, fy))

# ---------------- 2) 生成 15 个 .anim ----------------
anim_guids = {}
for el in ELEMENTS:
    for kind in KINDS:
        folder = el + kind
        fs = frames(folder)
        guids = [sprite_guid(f) for f in fs]
        n = len(fs)
        loop = 1 if kind == 'idle' else 0
        name = folder
        lines = ['%YAML 1.1', '%TAG !u! tag:unity3d.com,2011:', '--- !u!74 &7400000', 'AnimationClip:',
                 '  m_ObjectHideFlags: 0', '  m_CorrespondingSourceObject: {fileID: 0}',
                 '  m_PrefabInstance: {fileID: 0}', '  m_PrefabAsset: {fileID: 0}',
                 '  m_Name: ' + u16(name), '  serializedVersion: 7',
                 '  m_Legacy: 0', '  m_Compressed: 0', '  m_UseHighQualityCurve: 1']
        for k in ['m_RotationCurves', 'm_CompressedRotationCurves', 'm_EulerCurves', 'm_PositionCurves',
                  'm_ScaleCurves', 'm_FloatCurves']:
            lines.append('  %s: []' % k)
        lines += ['  m_PPtrCurves:', '  - serializedVersion: 2', '    curve:']
        for i, g in enumerate(guids):
            lines.append('    - time: %g' % (i / 12.0))
            lines.append('      value: {fileID: 21300000, guid: %s, type: 3}' % g)
        lines += ['    attribute: m_Sprite', '    path: ', '    classID: 212', '    script: {fileID: 0}', '    flags: 2',
                  '  m_SampleRate: 12', '  m_WrapMode: 0', '  m_Bounds:',
                  '    m_Center: {x: 0, y: 0, z: 0}', '    m_Extent: {x: 0, y: 0, z: 0}',
                  '  m_ClipBindingConstant:', '    genericBindings:', '    - serializedVersion: 2',
                  '      path: 0', '      attribute: 0', '      script: {fileID: 0}', '      typeID: 212',
                  '      customType: 23', '      isPPtrCurve: 1', '      isIntCurve: 0',
                  '      isSerializeReferenceCurve: 0', '    pptrCurveMapping:']
        for g in guids:
            lines.append('    - {fileID: 21300000, guid: %s, type: 3}' % g)
        lines += ['  m_AnimationClipSettings:', '    serializedVersion: 2',
                  '    m_AdditiveReferencePoseClip: {fileID: 0}', '    m_AdditiveReferencePoseTime: 0',
                  '    m_StartTime: 0', '    m_StopTime: %g' % (n / 12.0),
                  '    m_OrientationOffsetY: 0', '    m_Level: 0', '    m_CycleOffset: 0',
                  '    m_HasAdditiveReferencePose: 0', '    m_LoopTime: %d' % loop]
        for k in ['m_LoopBlend', 'm_LoopBlendOrientation', 'm_LoopBlendPositionY', 'm_LoopBlendPositionXZ',
                  'm_KeepOriginalOrientation', 'm_KeepOriginalPositionXZ', 'm_HeightFromFeet', 'm_Mirror']:
            lines.append('    %s: 0' % k)
        lines += ['    m_KeepOriginalPositionY: 1', '  m_EditorCurves: []', '  m_EulerEditorCurves: []',
                  '  m_HasGenericRootTransform: 0', '  m_HasMotionFloatCurves: 0', '  m_Events: []']
        anim_path = os.path.join(BASE, folder, folder + '.anim')
        open(anim_path, 'w', encoding='utf-8', newline='\n').write(NL.join(lines) + NL)
        meta = anim_path + '.meta'
        if os.path.exists(meta):
            g = re.search(r'guid:\s*(\w+)', open(meta, encoding='utf-8', errors='replace').read()).group(1)
        else:
            g = uuid.uuid4().hex
            open(meta, 'w', encoding='utf-8', newline='\n').write(
                'fileFormatVersion: 2\nguid: %s\nNativeFormatImporter:\n  externalObjects: {}\n'
                '  mainObjectFileID: 7400000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % g)
        anim_guids[(el, kind)] = g
        print('clip %-8s frames=%-3d loop=%d guid=%s' % (folder, n, loop, g))

# ---------------- 3) 重建 controller：15 个状态 ----------------
states = []
sid = -700000000000000000
for el in ELEMENTS:
    for kind in KINDS:
        sid -= 7
        states.append((sid, el + kind, anim_guids[(el, kind)]))

def state_block(sid, name, motion):
    return ('--- !u!1102 &%d\nAnimatorState:\n'
            '  serializedVersion: 6\n  m_ObjectHideFlags: 1\n'
            '  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n'
            '  m_Name: %s\n  m_Speed: 1\n  m_CycleOffset: 0\n  m_Transitions: []\n'
            '  m_StateMachineBehaviours: []\n  m_Position: {x: 260, y: 120, z: 0}\n'
            '  m_IKOnFeet: 0\n  m_WriteDefaultValues: 1\n  m_Mirror: 0\n'
            '  m_SpeedParameterActive: 0\n  m_MirrorParameterActive: 0\n  m_CycleOffsetParameterActive: 0\n'
            '  m_TimeParameterActive: 0\n  m_Motion: {fileID: 7400000, guid: %s, type: 2}\n'
            '  m_Tag: \n  m_SpeedParameter: \n  m_MirrorParameter: \n  m_CycleOffsetParameter: \n  m_TimeParameter: \n'
            % (sid, u16(name), motion))

sm_id = -8669608716248220757
parts = ['%YAML 1.1', '%TAG !u! tag:unity3d.com,2011:']
for s, name, motion in states:
    parts.append(state_block(s, name, motion))

parts.append('--- !u!1107 &%d\nAnimatorStateMachine:\n'
             '  serializedVersion: 6\n  m_ObjectHideFlags: 1\n'
             '  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n'
             '  m_Name: Base Layer\n  m_ChildStates:\n' % sm_id)
for i, (s, name, motion) in enumerate(states):
    parts.append('  - serializedVersion: 1\n    m_State: {fileID: %d}\n    m_Position: {x: %d, y: %d, z: 0}\n'
                 % (s, 300 + (i // 3) * 240, 120 + (2 - i % 3) * 80))
parts.append('  m_ChildStateMachines: []\n  m_AnyStateTransitions: []\n  m_EntryTransitions: []\n'
             '  m_StateMachineTransitions: {}\n  m_StateMachineBehaviours: []\n'
             '  m_AnyStatePosition: {x: 50, y: 20, z: 0}\n  m_EntryPosition: {x: 50, y: 120, z: 0}\n'
             '  m_ExitPosition: {x: 800, y: 120, z: 0}\n  m_ParentStateMachinePosition: {x: 800, y: 20, z: 0}\n'
             '  m_DefaultState: {fileID: %d}\n' % states[ELEMENTS.index('水') * 3][0])
parts.append('--- !u!91 &9100000\nAnimatorController:\n  m_ObjectHideFlags: 0\n'
             '  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n'
             '  m_Name: anim_xianzhezhishi\n  serializedVersion: 5\n  m_AnimatorParameters: []\n'
             '  m_AnimatorLayers:\n  - serializedVersion: 5\n    m_Name: Base Layer\n'
             '    m_StateMachine: {fileID: %d}\n    m_Mask: {fileID: 0}\n    m_Motions: []\n'
             '    m_Behaviours: []\n    m_BlendingMode: 0\n    m_SyncedLayerIndex: -1\n'
             '    m_DefaultWeight: 0\n    m_IKPass: 0\n    m_SyncedLayerAffectsTiming: 0\n'
             '    m_Controller: {fileID: 9100000}\n' % sm_id)
ctrl = os.path.join(BASE, 'anim_xianzhezhishi.controller')
open(ctrl, 'w', encoding='utf-8', newline='\n').write(NL.join(parts) + NL)
print('controller rebuilt:', ctrl, '| states', len(states))
