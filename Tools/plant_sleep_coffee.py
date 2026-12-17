import re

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

# ============ 1) global.cs：plant_sleep_num ============
p = r'Assets\Resources\物体\world\global.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = '    public static int 是否选择了咖啡豆 = 0;' + nl
new = ('    public static int 是否选择了咖啡豆 = 0;' + nl +
       '    //睡觉中的植物数量 - 已经给出的咖啡豆卡片数量（>0 说明还需要咖啡豆）' + nl +
       '    public static int plant_sleep_num = 0;' + nl)
assert s.count(old) == 1, 'global anchor'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('global patched')

# ============ 2) gongyuan_parent.cs：sleep 改成计数属性 ============
p = r'Assets\Resources\物体\僵尸\gongyuan_parent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = '    [HideInInspector] public bool sleep;' + nl
new = ('    //睡觉状态：只有植物会累计 global.plant_sleep_num，醒来时减回去' + nl +
       '    [SerializeField] [HideInInspector] private bool _sleep;' + nl +
       '    public bool sleep' + nl +
       '    {' + nl +
       '        get { return _sleep; }' + nl +
       '        set' + nl +
       '        {' + nl +
       '            if (_sleep == value)' + nl +
       '                return;' + nl +
       '            _sleep = value;' + nl +
       '            if (this is plantparent)' + nl +
       '            {' + nl +
       '                if (value)' + nl +
       '                    global.plant_sleep_num += 1;' + nl +
       '                else if (global.plant_sleep_num > 0)' + nl +
       '                    global.plant_sleep_num -= 1;' + nl +
       '            }' + nl +
       '        }' + nl +
       '    }' + nl)
assert s.count(old) == 1, 'sleep field'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('gongyuan_parent patched')

# ============ 3) cardfightparent.cs：右键双击删除一次性卡片 ============
p = r'Assets\Resources\物体\卡片\cardfightparent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = '    public bool is_once = false;' + nl
new = ('    public bool is_once = false;' + nl +
       '    //右键双击删除（一次性卡片，比如传送带上多出来的咖啡豆卡）' + nl +
       '    private float last_right_click_time = -10f;' + nl)
assert s.count(old) == 1, 'is_once field'
s = s.replace(old, new, 1)

old_click = ('    public void OnClick()' + nl +
             '    {' + nl +
             '        // 卡槽被 BOSS 锁住时不可响应' + nl +
             '        if ((is_longcard_card && global.boss_7_3_bancard > 0) || is_disappear || is_can_plant)' + nl +
             '            return;' + nl)
new_click = ('    //右键点击：一次性卡片在 0.35 秒内连点两次就删除（腾出传送带位置）' + nl +
             '    public void OnRightClick()' + nl +
             '    {' + nl +
             '        if (!is_once || is_disappear || is_click)' + nl +
             '            return;' + nl +
             nl +
             '        if (Time.unscaledTime - last_right_click_time <= 0.35f)' + nl +
             '        {' + nl +
             '            last_right_click_time = -10f;' + nl +
             '            Destroy(gameObject);' + nl +
             '            return;' + nl +
             '        }' + nl +
             '        last_right_click_time = Time.unscaledTime;' + nl +
             '    }' + nl +
             nl +
             old_click)
assert s.count(old_click) == 1, 'OnClick anchor'
s = s.replace(old_click, new_click, 1)
write(p, s, enc, bom)
print('cardfightparent patched')

# ============ 4) GameWorld.cs：右键分发 ============
p = r'Assets\Resources\物体\world\GameWorld.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('                    // ========== 处理点击 ==========' + nl +
       '                    if (Input.GetMouseButtonDown(0))' + nl +
       '                    {' + nl +
       '                        if (bestHit.clickable != null)' + nl +
       '                        {' + nl +
       '                            bestHit.clickable.OnClick();' + nl +
       '                        }' + nl +
       '                    }' + nl)
new = old + (nl +
             '                    // ========== 处理右键：一次性卡片双击删除 ==========' + nl +
             '                    if (Input.GetMouseButtonDown(1) && bestHit.clickable is cardfightparent right_card)' + nl +
             '                    {' + nl +
             '                        right_card.OnRightClick();' + nl +
             '                    }' + nl)
assert s.count(old) == 1, 'GameWorld click block'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('GameWorld patched')

# ============ 5) Event_conveyorbelt.cs：补咖啡豆卡 ============
p = r'Assets\Resources\物体\杂项\Event_conveyorbelt.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old_fields = ('    [Header("预制体引用")]' + nl +
              '    public GameObject obj_cardfight_conveyor_belt;' + nl)
new_fields = (old_fields + nl +
              '    [Header("咖啡豆")]' + nl +
              '    //场上有睡觉植物时，额外概率刷出的一次性咖啡豆卡' + nl +
              '    public Card_data kafeidou_card;' + nl +
              '    [Range(0f, 1f)] public float kafeidou_chance = 0.6f;' + nl)
assert s.count(old_fields) == 1, 'belt fields'
s = s.replace(old_fields, new_fields, 1)

old_spawn = ('                if (global.choose_nownum < 10)' + nl +
             '                {' + nl +
             '                    var a = global.instance_create(obj_cardfight_conveyor_belt, transform.position + new Vector3(0.075f + 0.5f * 10f, -0.09f), Quaternion.identity, "Default", 2, transform).GetComponent<Event_cardfight_conveyor_belt>();' + nl +
             '                    SetupChildrenRenderers(a.transform);' + nl +
             '                    Cardfight_Conveyor_Belts.Add(a);' + nl +
             '                    a.main = this;' + nl +
             '                    a.serial_choose_num = global.choose_nownum;' + nl +
             '                    global.choose_nownum += 1;' + nl +
             '                    a.card_data = global.fight_data.出场植物[UnityEngine.Random.Range(0, global.fight_data.出场植物.Length)];' + nl +
             '                    ' + nl +
             '                }' + nl)
new_spawn = ('                if (global.choose_nownum < 10)' + nl +
             '                {' + nl +
             '                    create_card(global.fight_data.出场植物[UnityEngine.Random.Range(0, global.fight_data.出场植物.Length)], false);' + nl +
             nl +
             '                    //场上还有没被唤醒的植物：按概率额外补一张一次性咖啡豆卡' + nl +
             '                    if (kafeidou_card != null && global.plant_sleep_num > 0 && global.choose_nownum < 10 &&' + nl +
             '                        UnityEngine.Random.value < kafeidou_chance)' + nl +
             '                    {' + nl +
             '                        var c = create_card(kafeidou_card, true);' + nl +
             '                        if (c != null && c.is_once)' + nl +
             '                            global.plant_sleep_num = Mathf.Max(global.plant_sleep_num - 1, 0);' + nl +
             '                    }' + nl +
             '                }' + nl)
assert s.count(old_spawn) == 1, 'belt spawn block'
s = s.replace(old_spawn, new_spawn, 1)

# helper 插到 SetupChildrenRenderers 前面
anchor = '    void SetupChildrenRenderers(Transform tra)' + nl
helper = ('    //生成一张传送带卡片（is_once: 一次性卡，用掉就没了）' + nl +
          '    private Event_cardfight_conveyor_belt create_card(Card_data data, bool is_once)' + nl +
          '    {' + nl +
          '        if (data == null || global.choose_nownum >= 10)' + nl +
          '            return null;' + nl +
          nl +
          '        var a = global.instance_create(obj_cardfight_conveyor_belt,' + nl +
          '            transform.position + new Vector3(0.075f + 0.5f * 10f, -0.09f),' + nl +
          '            Quaternion.identity, "Default", 2, transform).GetComponent<Event_cardfight_conveyor_belt>();' + nl +
          '        SetupChildrenRenderers(a.transform);' + nl +
          '        Cardfight_Conveyor_Belts.Add(a);' + nl +
          '        a.main = this;' + nl +
          '        a.serial_choose_num = global.choose_nownum;' + nl +
          '        global.choose_nownum += 1;' + nl +
          '        a.card_data = data;' + nl +
          '        a.is_once = is_once;' + nl +
          '        return a;' + nl +
          '    }' + nl +
          nl)
assert s.count(anchor) == 1, 'helper anchor'
s = s.replace(anchor, helper + anchor, 1)
write(p, s, enc, bom)
print('Event_conveyorbelt patched; braces', s.count('{'), s.count('}'))

# ============ 6) obj_conveyorbelt.prefab：接线咖啡豆卡 ============
p = r'Assets\Resources\物体\杂项\obj_conveyorbelt.prefab'
s = open(p, encoding='utf-8', errors='ignore').read()
if 'kafeidou_card' in s:
    print('prefab already wired')
else:
    old = '  alltime: 0.25'
    assert s.count(old) == 1, ('prefab anchor', s.count(old))
    s = s.replace(old, old + '\n  kafeidou_card: {fileID: 11400000, guid: 38dbb7401f939ba4593b9acff0896db2, type: 2}\n  kafeidou_chance: 0.6', 1)
    open(p, 'w', encoding='utf-8', newline='').write(s)
    print('prefab wired')
