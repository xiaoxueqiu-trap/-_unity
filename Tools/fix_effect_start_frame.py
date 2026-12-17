import os, re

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

# ---------------- 1) Event_partical：加带起始帧的重载，并让 Play 更稳 ----------------
p = r'Assets\Resources\物体\特效\Event_partical.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old_play = ('    public void Play(string anim_name)' + nl +
            '    {' + nl +
            '        if (anim_name == null)' + nl +
            '        {' + nl +
            '            animator.enabled = false;' + nl +
            '            return; ' + nl +
            '        }' + nl +
            '        ' + nl +
            '        if (anim_frame > 0 && animationClip != null)' + nl +
            '        {' + nl +
            '            // 计算回退后的标准化时间' + nl +
            '            AnimationClip clip = animationClip;' + nl +
            '            float frameRate = clip.frameRate;' + nl +
            '            float targetTime = anim_frame / frameRate;' + nl +
            '            float normalizedRewindTime = targetTime / clip.length;' + nl +
            '            animator.Play(anim_name, 0, normalizedRewindTime);' + nl +
            '        }' + nl +
            '        else' + nl +
            '            animator.Play(anim_name);' + nl +
            '    }' + nl)
assert old_play in s, 'old Play not found'

new_play = ('    //带起始帧播放：先设好 anim_frame/animationClip 再 Play，避免顺序写反导致从第0帧开始' + nl +
            '    public void Play(string anim_name, float frame, AnimationClip clip = null)' + nl +
            '    {' + nl +
            '        anim_frame = frame;' + nl +
            '        if (clip != null)' + nl +
            '            animationClip = clip;' + nl +
            '        Play(anim_name);' + nl +
            '    }' + nl +
            nl +
            '    public void Play(string anim_name)' + nl +
            '    {' + nl +
            '        if (anim_name == null)' + nl +
            '        {' + nl +
            '            animator.enabled = false;' + nl +
            '            return;' + nl +
            '        }' + nl +
            nl +
            '        if (anim_frame > 0)' + nl +
            '        {' + nl +
            '            AnimationClip clip = animationClip;' + nl +
            '            if (clip == null && animator.runtimeAnimatorController != null)' + nl +
            '            {' + nl +
            '                var infos = animator.GetCurrentAnimatorClipInfo(0);' + nl +
            '                if (infos != null && infos.Length > 0)' + nl +
            '                    clip = infos[0].clip;' + nl +
            '            }' + nl +
            '            if (clip != null && clip.length > 0f && clip.frameRate > 0f)' + nl +
            '            {' + nl +
            '                // 计算回退后的标准化时间' + nl +
            '                float targetTime = anim_frame / clip.frameRate;' + nl +
            '                float normalizedRewindTime = Mathf.Clamp01(targetTime / clip.length);' + nl +
            '                animator.Play(anim_name, 0, normalizedRewindTime);' + nl +
            '                return;' + nl +
            '            }' + nl +
            '        }' + nl +
            '        animator.Play(anim_name);' + nl +
            '    }' + nl)
s = s.replace(old_play, new_play, 1)
write(p, s, enc, bom)
print('Event_partical patched')

# ---------------- 2) 所有 “Play 之后才设 anim_frame” 的调用改成一次调用 ----------------
pat = re.compile(
    r'(?P<ind>[ \t]*)(?P<v>\w+)\.Play\("(?P<name>[^"]+)"\);\r?\n'
    r'\s*(?P=v)\.anim_frame\s*=\s*(?P<frame>[\d.]+f?);\r?\n'
    r'\s*(?P=v)\.animationClip\s*=\s*(?P<clip>[\w.]+);')
files = [r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs',
         r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_fenshen.cs',
         r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_laiwanting.cs']
for f in files:
    s, enc, bom = read(f)
    total = 0
    def repl(m):
        global total
        total += 1
        return '%s%s.Play("%s", %s, %s);' % (m.group('ind'), m.group('v'), m.group('name'), m.group('frame'), m.group('clip'))
    s2, n = pat.subn(repl, s)
    write(f, s2, enc, bom)
    print('patched', os.path.basename(f), n)
