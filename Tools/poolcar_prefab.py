p = r'Assets\Resources\物体\杂项\obj_poolcar.prefab'
NEW_GUID = '3a1c9f7d2b8e4c5f9d6a0b1c2d3e4f50'
OLD_GUID = 'c0620b3b88cad3f4d922bdfdd41f8705'

b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
s = b.decode('utf-8-sig' if bom else 'utf-8')
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

old_block = '''  m_Script: {fileID: 11500000, guid: %s, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  launch_sound: {fileID: 8300000, guid: d4c6c38b9e0b53d41bddb0b09b9e10ca, type: 3}
  hsp: 6
  dishsp_mul: 0.4
  dis_time: 0.5
  ani_idle: anim_land''' % OLD_GUID

new_block = '''  m_Script: {fileID: 11500000, guid: %s, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  launch_sound: {fileID: 8300000, guid: d4c6c38b9e0b53d41bddb0b09b9e10ca, type: 3}
  suck_sounds: []
  spine_event_sounds: []
  hsp: 6
  dishsp_mul: 0.4
  dis_time: 0.5
  ani_land: anim_land
  ani_water: anim_water
  ani_landsuck: anim_landsuck
  ani_suck: anim_suck
  event_name: xi''' % NEW_GUID

assert t.count(old_block) == 1, t.count(old_block)
t = t.replace(old_block, new_block, 1)

out = t.replace('\n', sep)
open(p, 'wb').write(out.encode('utf-8'))
print('prefab patched')
i = t.find(NEW_GUID)
print(t[max(0, i - 200):i + 520])
