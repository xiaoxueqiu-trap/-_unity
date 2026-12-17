import os, re, uuid
import numpy as np
from PIL import Image

BASE = r'Assets\Resources\精灵\boss\咲夜'
NL = '\n'

def load(p):
    return Image.open(p).convert('RGBA')

def stats(im):
    a = np.array(im.getchannel('A'))
    m = a > 128
    ys, xs = np.where(m)
    ybot = int(ys.max())
    band = m[max(0, ybot - 20):ybot + 1, :]
    yy, xx = np.where(band)
    return im.size[0], im.size[1], ybot, float(xx.mean())

# ---------- 1) idle 作为基准 ----------
iw, ih, ibot, ifeet = stats(load(os.path.join(BASE, 'idle', '0.png')))
PIV_X = 0.5450135 * iw
PIV_Y = 0.2971907 * ih

ANIMS = [('idle', ['%d.png' % i for i in range(3)], 1),
         ('响指', ['%d.png' % i for i in range(5)], 0),
         ('扔刀', ['%d.png' % i for i in range(8)], 0),
         ('时停', ['%d.png' % i for i in range(10)], 0)]

pivots = {}
for name, frames, loop in ANIMS:
    f0 = os.path.join(BASE, name, frames[0])
    w, h, bot, feet = stats(load(f0))
    dx = feet - ifeet
    dy = bot - ibot
    px = PIV_X + dx
    py = PIV_Y - dy
    pivots[name] = (w, h, px / w, py / h)

# ---------- 2) 写回 meta ----------
for name, frames, loop in ANIMS:
    frac_x, frac_y = pivots[name][2], pivots[name][3]
    for f in frames:
        mp = os.path.join(BASE, name, f + '.meta')
        s = open(mp, encoding='utf-8', errors='replace').read()
        s = re.sub(r'alignment:\s*\d+', 'alignment: 9', s, count=1)
        s = re.sub(r'spritePivot:\s*\{x:\s*[-\d.eE]+,\s*y:\s*[-\d.eE]+\}',
                   'spritePivot: {x: %.7f, y: %.7f}' % (frac_x, frac_y), s, count=1)
        open(mp, 'w', encoding='utf-8', newline='\r\n').write(s)
    print('%-4s pivot=(%.7f, %.7f)' % (name, frac_x, frac_y))

# ---------- 3) 生成 .anim + meta ----------
def sprite_guid(png):
    s = open(png + '.meta', encoding='utf-8', errors='replace').read()
    return re.search(r'guid:\s*(\w+)', s).group(1)

def make_anim(name, frames, loop):
    guids = [sprite_guid(os.path.join(BASE, name, f)) for f in frames]
    n = len(frames)
    lines = []
    lines.append('%YAML 1.1')
    lines.append('%TAG !u! tag:unity3d.com,2011:')
    lines.append('--- !u!74 &7400000')
    lines.append('AnimationClip:')
    lines.append('  m_ObjectHideFlags: 0')
    lines.append('  m_CorrespondingSourceObject: {fileID: 0}')
    lines.append('  m_PrefabInstance: {fileID: 0}')
    lines.append('  m_PrefabAsset: {fileID: 0}')
    lines.append('  m_Name: ' + name)
    lines.append('  serializedVersion: 7')
    lines.append('  m_Legacy: 0')
    lines.append('  m_Compressed: 0')
    lines.append('  m_UseHighQualityCurve: 1')
    for k in ['m_RotationCurves', 'm_CompressedRotationCurves', 'm_EulerCurves',
              'm_PositionCurves', 'm_ScaleCurves', 'm_FloatCurves']:
        lines.append('  %s: []' % k)
    lines.append('  m_PPtrCurves:')
    lines.append('  - serializedVersion: 2')
    lines.append('    curve:')
    for i, g in enumerate(guids):
        lines.append('    - time: %g' % (i / 12.0))
        lines.append('      value: {fileID: 21300000, guid: %s, type: 3}' % g)
    lines.append('    attribute: m_Sprite')
    lines.append('    path: ')
    lines.append('    classID: 212')
    lines.append('    script: {fileID: 0}')
    lines.append('    flags: 2')
    lines.append('  m_SampleRate: 12')
    lines.append('  m_WrapMode: 0')
    lines.append('  m_Bounds:')
    lines.append('    m_Center: {x: 0, y: 0, z: 0}')
    lines.append('    m_Extent: {x: 0, y: 0, z: 0}')
    lines.append('  m_ClipBindingConstant:')
    lines.append('    genericBindings:')
    lines.append('    - serializedVersion: 2')
    lines.append('      path: 0')
    lines.append('      attribute: 0')
    lines.append('      script: {fileID: 0}')
    lines.append('      typeID: 212')
    lines.append('      customType: 23')
    lines.append('      isPPtrCurve: 1')
    lines.append('      isIntCurve: 0')
    lines.append('      isSerializeReferenceCurve: 0')
    lines.append('    pptrCurveMapping:')
    for g in guids:
        lines.append('    - {fileID: 21300000, guid: %s, type: 3}' % g)
    lines.append('  m_AnimationClipSettings:')
    lines.append('    serializedVersion: 2')
    lines.append('    m_AdditiveReferencePoseClip: {fileID: 0}')
    lines.append('    m_AdditiveReferencePoseTime: 0')
    lines.append('    m_StartTime: 0')
    lines.append('    m_StopTime: %g' % (n / 12.0))
    lines.append('    m_OrientationOffsetY: 0')
    lines.append('    m_Level: 0')
    lines.append('    m_CycleOffset: 0')
    lines.append('    m_HasAdditiveReferencePose: 0')
    lines.append('    m_LoopTime: %d' % loop)
    for k in ['m_LoopBlend', 'm_LoopBlendOrientation', 'm_LoopBlendPositionY',
              'm_LoopBlendPositionXZ', 'm_KeepOriginalOrientation',
              'm_KeepOriginalPositionXZ', 'm_HeightFromFeet', 'm_Mirror']:
        lines.append('    %s: 0' % k)
    lines.append('    m_KeepOriginalPositionY: 1')
    lines.append('  m_EditorCurves: []')
    lines.append('  m_EulerEditorCurves: []')
    lines.append('  m_HasGenericRootTransform: 0')
    lines.append('  m_HasMotionFloatCurves: 0')
    lines.append('  m_Events: []')
    body = NL.join(lines) + NL
    anim_path = os.path.join(BASE, name + '.anim')
    open(anim_path, 'w', encoding='utf-8', newline='\n').write(body)
    guid = uuid.uuid4().hex
    meta = ('fileFormatVersion: 2\n'
            'guid: %s\n'
            'NativeFormatImporter:\n'
            '  externalObjects: {}\n'
            '  mainObjectFileID: 7400000\n'
            '  userData: \n'
            '  assetBundleName: \n'
            '  assetBundleVariant: \n' % guid)
    open(anim_path + '.meta', 'w', encoding='utf-8', newline='\n').write(meta)
    return guid

anim_guids = {name: make_anim(name, frames, loop) for name, frames, loop in ANIMS}
print('anim guids', anim_guids)

# ---------- 4) 生成 controller ----------
def state_block(sid, name, motion_guid, pos):
    return ("""--- !u!1102 &%d
AnimatorState:
  serializedVersion: 6
  m_ObjectHideFlags: 1
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_Name: %s
  m_Speed: 1
  m_CycleOffset: 0
  m_Transitions: []
  m_StateMachineBehaviours: []
  m_Position: {x: %g, y: %g, z: 0}
  m_IKOnFeet: 0
  m_WriteDefaultValues: 1
  m_Mirror: 0
  m_SpeedParameterActive: 0
  m_MirrorParameterActive: 0
  m_CycleOffsetParameterActive: 0
  m_TimeParameterActive: 0
  m_Motion: {fileID: 7400000, guid: %s, type: 2}
  m_Tag: 
  m_SpeedParameter: 
  m_MirrorParameter: 
  m_CycleOffsetParameter: 
  m_TimeParameter: 
""" % (sid, name, pos[0], pos[1], motion_guid))

state_ids = {
    'idle': -372273017424602584,
    '响指': -7750085635767087063,
    '扔刀': -1070372627856245549,
    '时停': -7155382492205511060,
}
positions = {'idle': (300, 100), '响指': (600, 60), '扔刀': (600, 150), '时停': (600, 240)}

parts = ['%YAML 1.1', '%TAG !u! tag:unity3d.com,2011:']
for name, frames, loop in ANIMS:
    parts.append(state_block(state_ids[name], name, anim_guids[name], positions[name]))

parts.append("""--- !u!91 &9100000
AnimatorController:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_Name: anim_xiaoye
  serializedVersion: 5
  m_AnimatorParameters: []
  m_AnimatorLayers:
  - serializedVersion: 5
    m_Name: Base Layer
    m_StateMachine: {fileID: 7770408485638845689}
    m_Mask: {fileID: 0}
    m_Motions: []
    m_Behaviours: []
    m_BlendingMode: 0
    m_SyncedLayerIndex: -1
    m_DefaultWeight: 0
    m_IKPass: 0
    m_SyncedLayerAffectsTiming: 0
    m_Controller: {fileID: 9100000}
""")

parts.append("""--- !u!1107 &7770408485638845689
AnimatorStateMachine:
  serializedVersion: 6
  m_ObjectHideFlags: 1
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_Name: Base Layer
  m_ChildStates:
  - serializedVersion: 1
    m_State: {fileID: -372273017424602584}
    m_Position: {x: 300, y: 100, z: 0}
  - serializedVersion: 1
    m_State: {fileID: -7750085635767087063}
    m_Position: {x: 600, y: 60, z: 0}
  - serializedVersion: 1
    m_State: {fileID: -1070372627856245549}
    m_Position: {x: 600, y: 150, z: 0}
  - serializedVersion: 1
    m_State: {fileID: -7155382492205511060}
    m_Position: {x: 600, y: 240, z: 0}
  m_ChildStateMachines: []
  m_AnyStateTransitions: []
  m_EntryTransitions: []
  m_StateMachineTransitions: {}
  m_StateMachineBehaviours: []
  m_AnyStatePosition: {x: 50, y: 20, z: 0}
  m_EntryPosition: {x: 50, y: 120, z: 0}
  m_ExitPosition: {x: 820, y: 120, z: 0}
  m_ParentStateMachinePosition: {x: 800, y: 20, z: 0}
  m_DefaultState: {fileID: -372273017424602584}
""")

ctrl_path = os.path.join(BASE, 'anim_xiaoye.controller')
open(ctrl_path, 'w', encoding='utf-8', newline='\n').write(NL.join(parts) + NL)
ctrl_guid = uuid.uuid4().hex
open(ctrl_path + '.meta', 'w', encoding='utf-8', newline='\n').write(
    'fileFormatVersion: 2\n'
    'guid: %s\n'
    'NativeFormatImporter:\n'
    '  externalObjects: {}\n'
    '  mainObjectFileID: 9100000\n'
    '  userData: \n'
    '  assetBundleName: \n'
    '  assetBundleVariant: \n' % ctrl_guid)
print('controller', ctrl_path, ctrl_guid)

# ---------- 5) 把 boss9 prefab 的 Animator 指到新 controller ----------
pf = r'Assets\Resources\物体\boss\第3期\咲夜\obj_boss9.prefab'
s = open(pf, encoding='utf-8', errors='ignore').read()
old = 'm_Controller: {fileID: 9100000, guid: 9a99ed2be0c4a9547a1a44d382bcee3a, type: 2}'
new = 'm_Controller: {fileID: 9100000, guid: %s, type: 2}' % ctrl_guid
assert old in s, 'controller ref not found'
s = s.replace(old, new)
open(pf, 'w', encoding='utf-8', newline='\n').write(s)
print('prefab animator controller updated')
