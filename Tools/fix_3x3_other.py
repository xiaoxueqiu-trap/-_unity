NL = chr(13) + chr(10)

def patch(path, old, new):
    b = open(path, 'rb').read()
    s = b.decode('gb18030')
    assert s.count(old) == 1, (path, s.count(old))
    s = s.replace(old, new)
    open(path, 'wb').write(s.encode('gb18030'))
    print('patched', path)

# 1) 钟表：pos - (dx,dy) / pos + (dx,dy) -> 左上角 / 右下角
patch(r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_zhongbiao.cs',
      '                boss_script.plant_kill(pos - new Vector3(global.grass_dx, global.grass_dy), pos + new Vector3(global.grass_dx, global.grass_dy));' + NL,
      '                //九宫格：行号与世界 y 反向，第一个点取左上角（x 小、世界 y 大），否则 y 循环起止颠倒' + NL +
      '                boss_script.plant_kill(pos + new Vector3(-global.grass_dx, global.grass_dy), pos + new Vector3(global.grass_dx, -global.grass_dy));' + NL)

# 2) 蕾咪的枪：竖着的三格，第一个点要取上面一格（世界 y 大）
patch(r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_qiang.cs',
      '                boss_script.plant_kill(real_pos - new Vector3(global.grass_dx * 4, global.grass_dy), real_pos - new Vector3(global.grass_dx * 4, -global.grass_dy));' + NL,
      '                //竖排三格：行号与世界 y 反向，第一个点取上面一格（世界 y 大），否则 y 循环起止颠倒' + NL +
      '                boss_script.plant_kill(real_pos - new Vector3(global.grass_dx * 4, -global.grass_dy), real_pos - new Vector3(global.grass_dx * 4, global.grass_dy));' + NL)
