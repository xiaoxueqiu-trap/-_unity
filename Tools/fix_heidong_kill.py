import io

NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_heidong.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

old = ('            case 1:' + NL +
       '                boss_script.plant_kill(real_pos - new Vector3(global.grass_dx, global.grass_dy), real_pos + new Vector3(global.grass_dx, global.grass_dy));' + NL +
       '                break;' + NL)

new = ('            case 1:' + NL +
       '                //九宫格：scr_grass_reversal 的行号与世界 y 相反（世界 y 越小，行号越大），' + NL +
       '                //所以第一个点要取左上角（x 小、世界 y 大），否则 y 循环起止颠倒，循环体一次都不执行' + NL +
       '                boss_script.plant_kill(real_pos + new Vector3(-global.grass_dx, global.grass_dy),' + NL +
       '                                       real_pos + new Vector3(global.grass_dx, -global.grass_dy));' + NL +
       '                break;' + NL)

assert s.count(old) == 1, s.count(old)
s = s.replace(old, new)
open(p, 'wb').write(s.encode('gb18030'))
print('patched', p)
