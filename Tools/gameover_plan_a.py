import os

NL = '\r\n'

def rd(p):
    b = open(p, 'rb').read()
    try:
        b.decode('utf-8-sig'); return b.decode('utf-8-sig'), 'utf-8-sig', b
    except Exception:
        return b.decode('gb18030'), 'gb18030', b

def wr(p, s, enc, bom):
    data = s.encode('utf-8') if enc == 'utf-8-sig' else s.encode('gb18030')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

# ---------- 1) zombie_normal：进家时冻结全场 ----------
P = r'Assets\Resources\物体\僵尸\zombie_normal.cs'
s, enc, raw = rd(P)
old = '                            global.process = 7;' + NL
new = ('                            global.process = 7;' + NL +
       '                            //冻结全场（单位逻辑/动画/粒子），后续只做进家演出' + NL +
       '                            Time.timeScale = 0f;' + NL)
assert s.count(old) == 1, ('zombie', s.count(old))
s = s.replace(old, new)
wr(P, s, enc, raw.startswith(b'\xef\xbb\xbf'))
print('patched zombie_normal')

# ---------- 2) Event_controller：镜头移动/倒计时改用不受 timeScale 影响的时间 ----------
P = r'Assets\Resources\物体\控制\Event_controller.cs'
s, enc, raw = rd(P)
old = '            elapsedTime += Time.deltaTime;' + NL
new = '            elapsedTime += Time.unscaledDeltaTime;   //进家冻结后镜头仍然要能动' + NL
assert s.count(old) == 1, ('ctrl elapsed', s.count(old))
s = s.replace(old, new)
old = '                        gameovertime -= Time.deltaTime;' + NL
new = '                        gameovertime -= Time.unscaledDeltaTime;   //冻结时死亡倒计时照常走' + NL
assert s.count(old) == 1, ('ctrl gameover', s.count(old))
s = s.replace(old, new)
wr(P, s, enc, raw.startswith(b'\xef\xbb\xbf'))
print('patched Event_controller')

# ---------- 3) Event_gameover_ui：淡入淡出/倒计时用 unscaled ----------
P = r'Assets\Resources\物体\输与赢\Event_gameover_ui.cs'
s, enc, raw = rd(P)
assert s.count('Time.deltaTime') == 4, ('ui dt', s.count('Time.deltaTime'))
s = s.replace('Time.deltaTime', 'Time.unscaledDeltaTime')
wr(P, s, enc, raw.startswith(b'\xef\xbb\xbf'))
print('patched Event_gameover_ui')

# ---------- 4) global：每关开始重置 timeScale ----------
P = r'Assets\Resources\物体\world\global.cs'
s, enc, raw = rd(P)
old = '        no_win = 0;' + NL + '        is_win = 0;' + NL
new = ('        no_win = 0;' + NL +
       '        is_win = 0;' + NL +
       '        Time.timeScale = 1f;   //避免上一局进家冻结后残留' + NL)
assert s.count(old) == 1, ('global', s.count(old))
s = s.replace(old, new)
wr(P, s, enc, raw.startswith(b'\xef\xbb\xbf'))
print('patched global')

# ---------- 5) 重写 Event_gameover_screen：不再截图/禁用 ----------
P = r'Assets\Resources\物体\输与赢\Event_gameover_screen.cs'
s, enc, raw = rd(P)
content = '''using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Event_gameover_screen : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip death_sound;

    public GameObject gameover_zombie;

    private int rank = 0;

    private void Awake()
    {
        global.ui.nomusic();
        GameWorld.Instance.sound_play(death_sound);
    }

    void Update()
    {
        if (global.process != 7)
            return;

        switch (rank)
        {
            case 0:
                //隐藏长卡
                GameObject[] objs = SceneManager.GetActiveScene().GetRootGameObjects();
                foreach (GameObject obj in objs)
                {
                    if (obj.tag == "longcard")
                        obj.SetActive(false);
                }
                rank = 1;
                break;
            case 1:
                //不再截图/禁用：全场已经由 Time.timeScale = 0 冻结，这里直接推进到"僵尸走到门口"
                global.process = 8;
                rank = 2;
                break;
        }
    }
}
'''
content = content.replace('\n', NL)
open(P, 'wb').write(content.encode('gb18030'))
print('rewrote Event_gameover_screen')
