using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_fightcontrol : UnitScript
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_bengji;
    [SerializeField] private GameObject obj_bigwave;
    [SerializeField] private GameObject obj_lastwave;
    [SerializeField] private GameObject obj_win;
    [SerializeField] private GameObject obj_sun;
    [SerializeField] private AudioClip awooga_sound;
    [SerializeField] private AudioClip wave_sound;
    [SerializeField] private AudioClip wave_set_sound;
    [SerializeField] private AudioClip lastwave_sound;
    [SerializeField] private AudioClip binche_sound;
    [SerializeField] private AudioClip qiqiu_sound;
    [SerializeField] private AudioClip haitun_sound;
    [SerializeField] private AudioClip[] groan_sound;
    [SerializeField] private AudioClip[] jurengroan_sound;

    [Header("大波额外僵尸")]
    [SerializeField] private Zombie_data 旗帜僵尸数据;

    //丢车保护：每条路剩余保护的波数（>0 表示这条接下来的波次不刷僵尸）
    private int[] mower_protect;

    [Header("水路突袭")]
    [SerializeField] private float 水突袭延迟 = 5f;

    private bool water_tuxi_done;       //时机为0（最后一波）时只触发一次
    private bool water_tuxi_running;    //正在计时
    private float water_tuxi_time;
    private int water_tuxi_wave = -1;   //已经为哪一波开过突袭计时

    private Transform main;
    public AudioSource xiaochou_audio;
    public AudioSource kuanggong_audio;
    //当前战斗控制器：音效音量控制时同步这两个发声器
    public static Event_fightcontrol instance;
    public bool is_kuanggong_soundplay = false;
    public bool is_xiaochou_soundplay = false;

    private float time;
    private float alltime = 0;
    private float wavetime = 0;
    private bool wavestream = false;
    private bool wave;
    private float pos1 = -0.11f;
    private float nowpos = 0;
    private float flagdes = 0;
    private int flagmod = 0;
    private int flagnum;
    private float nowflagdes = -1;
    private List<Transform> fup;
    private int sun;
    private float suntime;
    private float groan;
    private bool uncontrol;
    private float random_edge_hp;
    private Transform findflag;
    private Transform findflag2;
    private Transform findhead;
    private SpriteRenderer[] sr;
    private bool is_fight;
    public bool is_last_wave_active;
    private bool last_wave_set = false;

    private bool is_last_wave;
    private bool is_first_flag;
    private bool is_wave;
    private Vector3 win_pos;
    private int is_zombie_last_appear = 0;
    private float now_zombie_hp;
    private float all_zombie_hp;
    private float all_now_zombie_hp;
    private bool is_no_music = false;

    [Header("水路出怪")]
    //第几波之后僵尸开始可能走水路
    [SerializeField] private int water_start_wave = 7;

    private void Awake()
    {
        main = transform.GetChild(0);
        instance = this;
        if (xiaochou_audio == null)
            xiaochou_audio = transform.Find("小丑").GetComponent<AudioSource>();
        if (kuanggong_audio == null)
            kuanggong_audio = transform.Find("矿工").GetComponent<AudioSource>();
        xiaochou_audio.volume = GameWorld.Instance.globalsound_volumn;
        kuanggong_audio.volume = GameWorld.Instance.globalsound_volumn;
        kuanggong_audio.Stop();
        xiaochou_audio.Stop();

        fup = new List<Transform>();
        global.comes = global.fight_data.初始出怪点数;
        findflag = main.Find("obj_gunzi");
        findhead = main.Find("obj_head");
        findflag2 = findflag.Find("obj_flag");

        flagdes = (float)global.allflag / 10;
        flagnum = global.allflag / 10;
        flagmod = global.allflag % 10;
        switch (flagnum)
        {
            case 0:
                Destroy(findflag.gameObject);
                break;
            case 1:
                fup.Add(findflag2);
                findflag.localPosition = new UnityEngine.Vector3(-1.4f / flagdes, 0.15f);
                break;
            default:
                for (var i = 0; i < flagnum; i++)
                {
                    var f = global.instance_create<UnitScript>(findflag.gameObject, transform.position + new UnityEngine.Vector3(-1.4f / flagdes * (i + 1), 0.15f), UnityEngine.Quaternion.identity, null, o => { o.transform.SetParent(main);; global.sorting_set(o, "Default", 0); }).return_obj;
                    fup.Add(f.transform.Find("obj_flag"));
                }
                Destroy(findflag.gameObject);
                break;
        }
        main.gameObject.SetActive(false);
        wave = true;
        is_fight = false;
        time = global.fight_data.初始僵尸刷新时间;
        sun = 0;
        suntime = (Mathf.Min(sun * 10 + 425, 950) + UnityEngine.Random.Range(0f, 275f)) / 100f;
        groan = UnityEngine.Random.Range(3f, 23f); ;
        uncontrol = true;
        random_edge_hp = UnityEngine.Random.Range(0.5f, 0.65f);

        is_last_wave = true;
        is_first_flag = true;
        is_wave = false;

        now_zombie_hp = 0;
        GameWorld.Instance.music_play(global.fight_data.fight_music, global.fight_data.fight_music_volumn);

    }
    // Update is called once per frame
    void Update()
    {
        if (!global.no_zombie_create)
        {
            wavetime -= Time.deltaTime;
            time -= Time.deltaTime;
        }

        now_zombie_hp = 0;
        all_now_zombie_hp = 0;

        //遍历所有僵尸
        var c = zombie_normal.zombie_all;
        if(c.Count > 0 )
            groan -= Time.deltaTime;
        zombie_normal zombie = null;
        int is_juren = 0;
        is_xiaochou_soundplay = false;
        is_kuanggong_soundplay = false;
        foreach (var z in c)
        {
            if(!z.head_is_throw && z.hp > 0 && z.now_speed > 0)
            {
                if (groan <= 0)
                {
                    if (z is Event_juren)
                    {
                        is_juren = 1;
                    }
                }
                if(z is Event_kuanggong k)
                {
                    if(k.kuanggong_sound)
                        is_kuanggong_soundplay = true;
                }
                if(z is Event_xiaochou x)
                {
                    if (x.xiaochou_sound)
                        is_xiaochou_soundplay = true;
                }
            }

            if (!z.is_plant)
            {
                if (z.flag == global.flag)
                {
                    all_now_zombie_hp += z.hp;
                    now_zombie_hp += z.hp;
                }
                zombie = z;
            }
        }

        if (groan <= 0)
        {
            if (is_juren == 1)
                is_juren = UnityEngine.Random.Range(0, 2);

            if (is_juren == 1)
            {
                GameWorld.sound_play(jurengroan_sound[UnityEngine.Random.Range(0, jurengroan_sound.Length)]);
                groan = UnityEngine.Random.Range(10f, 23f);
            }
            else
            {
                GameWorld.sound_play(groan_sound[UnityEngine.Random.Range(0, groan_sound.Length)]);
                groan = UnityEngine.Random.Range(10f, 23f);
            }
        }

        //循环音效
        if (is_kuanggong_soundplay)
        {
            if (!kuanggong_audio.isPlaying && pause_menu.game_is_pause == 0)
            {
                kuanggong_audio.Play();
            }
        }
        else
        {
            if (kuanggong_audio.isPlaying)
            {
                kuanggong_audio.Stop();
            }
        }

        if (is_xiaochou_soundplay)
        {
            if (!xiaochou_audio.isPlaying && pause_menu.game_is_pause == 0)
            {
                xiaochou_audio.Play();
            }
        }
        else
        {
            if (xiaochou_audio.isPlaying)
            {
                xiaochou_audio.Stop();
            }
        }
        //最后一波
        if (!last_wave_set)
        {
            last_wave_set = true;
            is_last_wave_active = global.fight_data.last_wave_active;
        }

        if (global.flag >= global.allflag && global.infinity_flag == 0)
        {
            if (is_last_wave && is_last_wave_active)
            {
                global.instance_create<UnitScript>(obj_lastwave, global.main_camera_pos + new UnityEngine.Vector3(0, 0, 10), UnityEngine.Quaternion.identity, null, o => { global.sorting_set(o, "layer_ui", 0); });
                    GameWorld.sound_play(lastwave_sound);
                if(global.flag != 1)
                    GameWorld.sound_play(wave_set_sound);
                is_last_wave = false;
            }

            if(zombie != null && all_now_zombie_hp > 0)
            {
                is_zombie_last_appear = 1;
                win_pos = zombie.transform.position;
            }
            else if(is_zombie_last_appear == 1)
            {
                if (global.no_win <= 0)
                {
                    global.is_win = 2;
                    var pos = win_pos + new Vector3(0, 0.5f, 0);
                    global.instance_create<UnitScript>(obj_win, new Vector3(Mathf.Clamp(pos.x, 2.45f, 9.9f), Mathf.Clamp(pos.y, -5.9f, -1f)), UnityEngine.Quaternion.identity, null, o => { global.sorting_set(o, "layer_win", 0); });
                }
                else
                    global.is_win = 1;
                is_zombie_last_appear = 2;
            }
        }

        //水路突袭：按 Fight_data 设置触发（突袭时机 0=最后一波，N=每隔 N 波）
        if (global.fight_data != null && global.fight_data.是否有水地形 &&
            global.fight_data.突袭僵尸数量 > 0 && global.fight_data.突袭时机 >= 0)
        {
            bool tuxi_trigger = false;

            if (global.fight_data.突袭时机 == 0)
            {
                //最后一波：只触发一次
                if (global.infinity_flag == 0 && global.flag >= global.allflag && !water_tuxi_done)
                    tuxi_trigger = true;
            }
            else
            {
                //每隔 N 波触发一次
                if (global.flag > 0 && global.flag % global.fight_data.突袭时机 == 0)
                    tuxi_trigger = true;
            }

            if (tuxi_trigger && water_tuxi_wave != global.flag)
            {
                water_tuxi_wave = global.flag;
                water_tuxi_running = true;
                water_tuxi_time = 水突袭延迟;
            }
        }

        if (water_tuxi_running)
        {
            water_tuxi_time -= Time.deltaTime;
            if (water_tuxi_time <= 0)
            {
                water_tuxi_running = false;
                if (global.fight_data != null && global.fight_data.突袭时机 == 0)
                    water_tuxi_done = true;
                water_tuxi_create();
            }
        }

        if (global.is_win == 2 && global.fight_data.is_end_no_music)
        {
            if (!is_no_music)
            {
                if (GameWorld.Instance.music_volume_change(2, -1))
                {
                    is_no_music = true;
                }
            }
        }
        //
        if (global.flag == 1)
            if (is_first_flag)
            {
                is_first_flag = false;
                GameWorld.sound_play(awooga_sound);
            }

        if (time <= 0 && (global.flag < global.allflag || global.infinity_flag != 0))
        {
            if (wave)
                zombie_create();
            else if (is_wave)
            {
                global.instance_create<UnitScript>(obj_bigwave, global.main_camera_pos + new UnityEngine.Vector3(0, 0, 10), UnityEngine.Quaternion.identity, null, o => { global.sorting_set(o, "layer_ui", 0); });
                GameWorld.sound_play(wave_sound);
                wavetime = 7.5f;
                wavestream = true;
                is_wave = false;
                global.wave += 10;
            }
        }

        if (wavetime <= 0 && wavestream)
        {
            zombie_create();
            //一大波：额外固定 1 旗帜 + 6~8 普通僵尸（独立计算，不消耗出怪点数）
            big_wave_extra_create();
            wavestream = false;
            if(is_last_wave)
                GameWorld.sound_play(wave_set_sound);
        }

        if (wave)
        {
            if (now_zombie_hp < all_zombie_hp * random_edge_hp && time > 2f && time < alltime - 4f && uncontrol)
                time = 2f;
        }
        else if (now_zombie_hp <= 0 && time > 2f && time < alltime - 4f && uncontrol)
            time = 2f;

        //白天掉阳光
        if (suntime <= 0)
        {
            if (!global.fight_data.是否为夜晚 && global.process == 6 && !global.无限阳光 && global.is_win != 2)
            {
                global.instance_create<Event_sun_down>(obj_sun,
                    global.main_camera_pos + new Vector3(Random.Range(-3f, 3f), Random.Range(2.2f, 2.6f), 10),
                    Quaternion.identity);
                sun += 1;
                suntime = (Mathf.Min(2f * sun * sun + 425f, 3600f)
                           + Random.value * 500f) / 100f;
            }
        }
        else
        {
            suntime -= Time.deltaTime;
        }

        draw_event();
    }

    private void draw_event()
    {
        if (!boss_blood_parent.blood_is_appear)
        {
            if (global.flag > 0 && !is_fight)
            {
                main.gameObject.SetActive(true);
                is_fight = true;
            }

            nowpos = 0;
            if (flagnum > 0)
            {
                for (int i = 0; i < flagnum; i++)
                {
                    if (global.flag >= (i + 1) * 10)
                    {
                        if (fup[i].localPosition.y < 0.13f)
                        {
                            fup[i].localPosition += new UnityEngine.Vector3(0, 0.06f) * Time.deltaTime;
                        }
                        else
                            fup[i].localPosition = new UnityEngine.Vector3(fup[i].transform.localPosition.x, 0.13f);

                        if (i > 0)
                        {
                            nowpos += (fup[i].position.x - fup[i - 1].position.x);
                        }
                        else
                        {
                            nowpos += (fup[i].position.x - transform.position.x - 0.03f);
                        }
                    }
                    else
                    {
                        int modflag = global.flag - i * 10;
                        if (i > 0)
                        {
                            nowpos += (fup[i].position.x - fup[i - 1].position.x) / 10 * modflag;
                        }
                        else
                        {
                            nowpos += (fup[i].position.x - transform.position.x - 0.03f) / 10 * modflag;
                        }

                        break;
                    }
                }
            }

            if (flagmod > 0 && global.flag > flagnum * 10)
            {
                if (nowflagdes == -1)
                {
                    nowflagdes = nowpos;
                }
                nowpos += (-1.43f - nowflagdes) / flagmod * (Mathf.Min(global.flag, global.allflag) - 10 * flagnum);
            }

            if (pos1 > nowpos)
                pos1 -= 0.06f * Time.deltaTime;
            else
                pos1 = nowpos;
            findhead.localPosition = new UnityEngine.Vector3(pos1, 0.15f);
        }
        else if(is_fight)
        {
            main.gameObject.SetActive(false);
            is_fight = false;
        }
    }

    private void zombie_create()
    {
        global.flag += 1;
        is_wave = true;
        all_zombie_hp = 0;

        zombiecount_calculate();

        uncontrol = true;

        if (global.infinity_flag == 1)
            wave = true;
        else
        {
            if ((global.flag + 1) % 10 == 0)
                wave = false;
            else
                wave = true;
        }

        if (!wave)
            time = 45;
        else
            time = 25 + UnityEngine.Random.Range(0, 6);
        alltime = time;

        global.comes = global.fight_data.初始出怪点数 + (global.flag / 3) * global.fight_data.出怪点数增长值;

        if (global.comes > global.fight_data.出怪点数上限)
            global.comes = global.fight_data.出怪点数上限;

        random_edge_hp = UnityEngine.Random.Range(0.5f, 0.65f);

        //这一波已经放完，丢车保护的剩余波数 -1
        mower_protect_tick();
    }

    private void zombiecount_calculate()
    {
        List<Zombie_data> save_z = new List<Zombie_data>();
        var zamboni = false;
        var qiqiu = false;
        var haitun = false;

        //每一行都会尽量排到一次（"每条路至少一个僵尸"）
        var line = new List<int>();
        for (var r = 1; r <= global.本关行数; r++)
            line.Add(r);
        line = line.OrderBy(x => UnityEngine.Random.value).ToList();

        var _line = 0;
        while (global.comes > 0)
        {
            //抽取池：只看等级/旗帜（能不能出由随到之后的挑路逻辑决定）
            for (var i = 0; i < global.zombie_data_all.Count; i++)
            {
                var _data = global.zombie_data_all[i];
                if (global.comes >= _data.出怪等级 && (global.fight_data.出怪是否无限制 || global.flag >= _data.出现旗帜))
                {
                    save_z.Add(_data);
                }
            }

            if (save_z.Count == 0)
            {
                Debug.Log("出怪等级有减不掉的");
                break;   //没有能出的僵尸，跳过这一波
            }

            var zombiedata = save_z[(UnityEngine.Random.Range(0, save_z.Count))];
            if (zombiedata.僵尸名称 == "冰车僵尸")
                zamboni = true;
            if (zombiedata.僵尸名称 == "气球僵尸")
                qiqiu = true;
            if (zombiedata.僵尸名称 == "海豚僵尸")
                haitun = true;
            spawn_zombie(zombiedata, line, ref _line);

            //至少扣 1 点，防止某个僵尸的出怪等级是 0 导致死循环
            global.comes -= Mathf.Max(1, zombiedata.出怪等级);
            save_z.Clear();
        }
        if(global.fight_data.是否出现蹦极)
        {
            var bengi_num = Random.Range(1, 3);
            List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), bengi_num);
            for (int i = 0; i < pos.Count; i++)
            {
                global.instance_create<Event_bengji>(obj_bengji, pos[i], Quaternion.identity);
            }
        }
        if (zamboni)
        {
            GameWorld.sound_play(binche_sound);
        }

        if (qiqiu)
        {
            GameWorld.sound_play(qiqiu_sound);
        }
        
        if (haitun)
        {
            GameWorld.sound_play(haitun_sound);
        }
    }
    //水路突袭：从随机水格刷新，数量取 Fight_data.突袭僵尸数量（水格不足时按实际水格数）
    private void water_tuxi_create()
    {
        if (global.fight_data == null)
            return;
        int tuxi_count = global.fight_data.突袭僵尸数量;
        var data = global.fight_data.突袭僵尸种类;
        if (tuxi_count <= 0 || data == null || data.Count == 0)
            return;

        var terrain = global.terrain;
        if (terrain == null || terrain.terrain_infos == null)
            return;

        //收集所有水格（水路突袭属于中途加入，不受丢车保护影响）
        var cells = new List<Vector2Int>();
        for (int row = 1; row <= global.本关行数 && row - 1 < terrain.terrain_infos.Length; row++)
        {
            var info = terrain.terrain_infos[row - 1];
            if (info == null || info.terrain == null)
                continue;
            //只取 5~9 列，避免僵尸出现在太靠前、离终点太近的位置
            for (int col = 5; col <= 9 && col - 1 < info.terrain.Length; col++)
            {
                if (info.terrain[col - 1] == Event_terrain.mood.水)
                    cells.Add(new Vector2Int(col, row));
            }
        }

        //本关没有水格：本次不突袭
        if (cells.Count == 0)
            return;

        //随机取最多 tuxi_count 个水格
        cells = cells.OrderBy(x => UnityEngine.Random.value).ToList();
        int num = Mathf.Min(tuxi_count, cells.Count);
        for (int i = 0; i < num; i++)
        {
            var cell = cells[i];
            var zombiedata = data[UnityEngine.Random.Range(0, data.Count)];
            if (zombiedata == null)
                continue;

            var pos = grass_script.scr_grass(cell.x, cell.y);
            var hete_data = hete_calculate(zombiedata);
            int row = cell.y;
            p_and_z_script.scr_zombie_create(zombiedata, hete_data, pos.x, row,
                action: a =>
                {
                    a.flag = global.flag;
                    a.tuxi = true;
                    a.is_in_waterline = true;
                });
        }
    }

    //按正常出怪算法生成一只僵尸（选行、水路标记、异变都一致），但不扣出怪点数
    private zombie_normal spawn_zombie(Zombie_data zombiedata, List<int> line, ref int _line, bool ignore_protect = false)
    {
        var _grass_x = UnityEngine.Random.Range(10.7f, 11.2f);
        var grass_pos = grass_script.scr_grass(_grass_x, 0, false);
        var hete_data = hete_calculate(zombiedata);
        int line_now = pick_zombie_lane(zombiedata, line, ref _line, ignore_protect);
        var zombie1 = p_and_z_script.scr_zombie_create(zombiedata, hete_data, grass_pos.x, line_now,
            action: a =>
            {
                a.flag = global.flag;
                if (global.terrain != null && global.terrain.terrain_infos != null &&
                    line_now - 1 >= 0 && line_now - 1 < global.terrain.terrain_infos.Length)
                    a.is_in_waterline = global.terrain.terrain_infos[line_now - 1].line_style == 2;
            });
        all_zombie_hp += zombie1.allhp;
        return zombie1;
    }

    //一大波僵尸：额外固定 1 个旗帜 + 6~8 个普通僵尸，和正常出怪算法一致但独立计算
    private void big_wave_extra_create()
    {
        var line = new List<int>();
        for (var r = 1; r <= global.本关行数; r++)
            line.Add(r);
        line = line.OrderBy(x => UnityEngine.Random.value).ToList();
        var _line = 0;

        //旗帜僵尸：优先用面板指定的数据，否则在关卡僵尸表里按名字找
        var flag = 旗帜僵尸数据;
        if (flag == null)
        {
            for (int i = 0; i < global.zombie_data_all.Count; i++)
            {
                var d = global.zombie_data_all[i];
                if (d != null && !string.IsNullOrEmpty(d.僵尸名称) && d.僵尸名称.Contains("旗帜"))
                {
                    flag = d;
                    break;
                }
            }
        }
        if (flag != null)
            spawn_zombie(flag, line, ref _line);

        //6~8 个普通僵尸
        var normal = global.terrain != null ? global.terrain.普通僵尸数据 : null;
        if (normal == null)
            return;
        int num = UnityEngine.Random.Range(6, 9);
        for (int i = 0; i < num; i++)
            spawn_zombie(normal, line, ref _line);
    }

    //第 row 行（从 1 开始）的特殊类型：0 正常路 / 2 水路
    private int lane_type(int row)
    {
        if (global.terrain == null || global.terrain.terrain_infos == null)
            return 0;
        if (row - 1 < 0 || row - 1 >= global.terrain.terrain_infos.Length)
            return 0;
        return global.terrain.terrain_infos[row - 1].line_style;
    }

    //小推车被触发时调用：这条路接下来两波不刷僵尸
    public void mower_used(int row)
    {
        if (global.本关行数 <= 0)
            return;

        if (mower_protect == null || mower_protect.Length != global.本关行数)
            mower_protect = new int[global.本关行数];

        if (row >= 1 && row <= mower_protect.Length)
            mower_protect[row - 1] = 2;
    }

    //这条路是不是还在丢车保护中
    private bool lane_protected(int row)
    {
        if (mower_protect == null)
            return false;
        if (row < 1 || row > mower_protect.Length)
            return false;
        return mower_protect[row - 1] > 0;
    }

    //这条路当前剩余的保护波数（没有保护返回 0）
    private int protect_value(int row)
    {
        if (mower_protect == null || row < 1 || row > mower_protect.Length)
            return 0;
        return mower_protect[row - 1];
    }

    private void set_protect_value(int row, int value)
    {
        if (mower_protect == null || row < 1 || row > mower_protect.Length)
            return;
        mower_protect[row - 1] = value < 0 ? 0 : value;
    }

    //所有路的保护剩余波数 -1（只减到 0）
    private void mower_protect_tick()
    {
        if (mower_protect == null)
            return;

        for (int i = 0; i < mower_protect.Length; i++)
            if (mower_protect[i] > 0)
                mower_protect[i]--;
    }

    //这条路现在能不能出怪：地形允许 + 不在丢车保护中
    private bool lane_available(int row, bool allow_normal, bool allow_water)
    {
        return lane_allowed(row, allow_normal, allow_water) && !lane_protected(row);
    }

    //这只僵尸还有没有路可出（从源头上过滤抽取池）
    private bool zombie_has_lane(Zombie_data data)
    {
        get_allow(data, out var allow_normal, out var allow_water);
        for (var row = 1; row <= global.本关行数; row++)
            if (lane_available(row, allow_normal, allow_water))
                return true;
        return false;
    }

    //这一行当前允不允许这只僵尸出现
    private bool lane_allowed(int row, bool allow_normal, bool allow_water)
    {
        switch (lane_type(row))
        {
            case 0: return allow_normal;   //正常路
            case 1: return allow_normal;   //屋顶路：按普通路处理
            case 2: return allow_water;    //水路
            default: return false;         //其它特殊地形：目前没有僵尸能走，后面加类型时再开
        }
    }

    //这只僵尸能走哪些路
    private void get_allow(Zombie_data data, out bool allow_normal, out bool allow_water)
    {
        //这条僵尸本身能走哪些路（两个都不勾时按正常路处理，免得出不来）
        var can_normal = data.是否从正常路出现;
        var can_water = data.是否从水路出现;
        if (!can_normal && !can_water)
            can_normal = true;

        if (!can_normal)
        {
            //只会走水路：不管第几波都只能上水路（特殊路）
            allow_normal = false;
            allow_water = true;
        }
        else if (!can_water)
        {
            //只会走正常路
            allow_normal = true;
            allow_water = false;
        }
        else if (!global.fight_data.出怪是否无限制 && global.flag < water_start_wave)
        {
            //水陆两栖，但还没到第七波：先走正常路
            allow_normal = true;
            allow_water = false;
        }
        else
        {
            //水陆两栖，第七波之后：正常路和水路都算，每条路概率相同
            allow_normal = true;
            allow_water = true;
        }
    }

    //给一只僵尸挑路：
    //先随僵尸 -> 再看它能走哪几种路 -> 这些路全在丢车保护里时，只减这些路里"保护波数的最小值"，再重试
    private int pick_zombie_lane(Zombie_data data, List<int> line, ref int cursor, bool ignore_protect = false)
    {
        var rows = global.本关行数;

        get_allow(data, out var allow_normal, out var allow_water);

        //这条僵尸按地形能走的所有路
        var allowed = new List<int>();
        for (var row = 1; row <= rows; row++)
            if (lane_allowed(row, allow_normal, allow_water))
                allowed.Add(row);

        //一条都不符合地形（比如只有水路僵尸但本关没水路）：兜底随机一行
        if (allowed.Count == 0)
            return UnityEngine.Random.Range(1, rows + 1);

        //它能走的路全被保护：只减这些路里保护波数的最小值（不动其它路）
        if (!ignore_protect)
        {
            for (int guard = 0; guard < 4; guard++)
            {
                bool has_free = false;
                for (int i = 0; i < allowed.Count; i++)
                {
                    if (!lane_protected(allowed[i]))
                    {
                        has_free = true;
                        break;
                    }
                }
                if (has_free)
                    break;

                int min_protect = int.MaxValue;
                for (int i = 0; i < allowed.Count; i++)
                {
                    var v = protect_value(allowed[i]);
                    if (v > 0 && v < min_protect)
                        min_protect = v;
                }
                if (min_protect == int.MaxValue)
                    break;

                for (int i = 0; i < allowed.Count; i++)
                {
                    var v = protect_value(allowed[i]);
                    if (v > 0)
                        set_protect_value(allowed[i], v - min_protect);
                }
            }
        }

        //先按顺序取一条还没排过、且可走的路（"每条路至少一个僵尸"）
        for (var i = cursor; i < line.Count; i++)
        {
            var row = line[i];
            var ok = ignore_protect
                ? lane_allowed(row, allow_normal, allow_water)
                : lane_available(row, allow_normal, allow_water);
            if (!ok)
                continue;

            var tmp = line[cursor];
            line[cursor] = line[i];
            line[i] = tmp;
            cursor++;
            return row;
        }

        //都排过了：从它能走的路里随机，优先没被保护的
        var candidates = new List<int>();
        for (int i = 0; i < allowed.Count; i++)
            if (ignore_protect || !lane_protected(allowed[i]))
                candidates.Add(allowed[i]);

        if (candidates.Count == 0)
            candidates = allowed;

        return candidates[UnityEngine.Random.Range(0, candidates.Count)];
    }

    private Heterotactic_data hete_calculate(Zombie_data zombiedata)
    {
        if(!zombiedata.是否受异变影响)
            return null;

        var probability = UnityEngine.Random.Range(0f, 100f);
        if (probability < global.fight_data.异变出现概率)
        {
            List<Heterotactic_data> heterotactic = new List<Heterotactic_data> ();
            foreach(Heterotactic_data hete in global.fight_data.本关出现的异变)
            {
                if(global.fight_data.出怪是否无限制 || global.flag >= hete.出现旗帜)
                {
                    heterotactic.Add(hete);
                }
            }
            if (heterotactic.Count > 0)
            {
                return heterotactic[(UnityEngine.Random.Range(0, heterotactic.Count))];
            }
        }
        return null;
    }

    //把当前音效音量同步到小丑/矿工的发声器
    public void sound_volume_apply()
    {
        if (xiaochou_audio != null) xiaochou_audio.volume = GameWorld.Instance.globalsound_volumn;
        if (kuanggong_audio != null) kuanggong_audio.volume = GameWorld.Instance.globalsound_volumn;
    }
    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }
}
