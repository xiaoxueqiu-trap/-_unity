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
    [SerializeField] private AudioClip awooga_sound;
    [SerializeField] private AudioClip wave_sound;
    [SerializeField] private AudioClip wave_set_sound;
    [SerializeField] private AudioClip lastwave_sound;
    [SerializeField] private AudioClip binche_sound;
    [SerializeField] private AudioClip qiqiu_sound;
    [SerializeField] private AudioClip haitun_sound;
    [SerializeField] private AudioClip[] groan_sound;
    [SerializeField] private AudioClip[] jurengroan_sound;

    private Transform main;
    public AudioSource xiaochou_audio;
    public AudioSource kuanggong_audio;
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
        xiaochou_audio = transform.Find("小丑").GetComponent<AudioSource>();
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
        suntime = (Mathf.Min(sun * 10 + 425, 950) + UnityEngine.Random.Range(0f, 275f));
        groan = UnityEngine.Random.Range(3, 23); ;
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
        suntime -= Time.deltaTime;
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
            if (groan <= 0)
            {
                if (z is Event_juren)
                {
                    is_juren = 1;
                }
                else
                    is_juren = 0;

                if(is_juren == 1)
                {
                    is_juren = UnityEngine.Random.Range(0, 2);
                    if (groan == 1)
                    {
                        GameWorld.Instance.sound_play(jurengroan_sound[UnityEngine.Random.Range(0, jurengroan_sound.Length)]);
                    }
                    else
                    {
                        GameWorld.Instance.sound_play(groan_sound[UnityEngine.Random.Range(0, groan_sound.Length)]);
                    }
                    groan = UnityEngine.Random.Range(10, 23);
                }
                else
                {
                    GameWorld.Instance.sound_play(groan_sound[UnityEngine.Random.Range(0, groan_sound.Length)]);
                    groan = UnityEngine.Random.Range(10, 23);
                }
            }

            if(!z.head_is_throw && z.hp > 0 && z.now_speed > 0)
            {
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
                    GameWorld.Instance.sound_play(lastwave_sound);
                if(global.flag != 1)
                    GameWorld.Instance.sound_play(wave_set_sound);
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
                GameWorld.Instance.sound_play(awooga_sound);
            }

        if (time <= 0 && (global.flag < global.allflag || global.infinity_flag != 0))
        {
            if (wave)
                zombie_create();
            else if (is_wave)
            {
                global.instance_create<UnitScript>(obj_bigwave, global.main_camera_pos + new UnityEngine.Vector3(0, 0, 10), UnityEngine.Quaternion.identity, null, o => { global.sorting_set(o, "layer_ui", 0); });
                GameWorld.Instance.sound_play(wave_sound);
                wavetime = 7.5f;
                wavestream = true;
                is_wave = false;
                global.wave += 10;
            }
        }

        if (wavetime <= 0 && wavestream)
        {
            zombie_create();
            wavestream = false;
            if(is_last_wave)
                GameWorld.Instance.sound_play(wave_set_sound);
        }

        if (wave)
        {
            if (now_zombie_hp < all_zombie_hp * random_edge_hp && time > 2f && time < alltime - 4f && uncontrol)
                time = 2f;
        }
        else if (now_zombie_hp <= 0 && time > 2f && time < alltime - 4f && uncontrol)
            time = 2f;

        /*
        if (!global.night and global.n = 7 and!suntime and !global.endless_sun and!instance_exists(obj_winfake))
        {
            instance_create_layer(random_range(global.cam.view_x + 100 + global.black_window_width, global.cam.view_x + 700 + global.black_window_width), 75, "layer_ins_sun", obj_smallsun_skydown)
            sun += 1;
            suntime = (min(sun * 10 + 425, 950) + random(275)) * (6 / 10);
        }
        */
        /*
        if (global.next_room = r_settlement or global.next_room = r_thanks_for_playing){
            timestep += 2;
            var time = timestep div(2 * room_speed);
            var hour = time div 3600;
            var atime = time mod 3600;
            var muni = atime div 60;
            var sec = atime mod 60;
            //msec=global.timestep-time*2*room_speed;
            game_time = string(hour) + ":"
                + string(muni) + ":" + string(sec)//+"."+string(round(msec));
}
        */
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

        global.comes = (1 + (global.flag / 3)) * global.fight_data.初始出怪点数;

        if (global.comes > global.fight_data.出怪点数上限)
            global.comes = global.fight_data.出怪点数上限;

        random_edge_hp = UnityEngine.Random.Range(0.5f, 0.65f);
    }

    private void zombiecount_calculate()
    {
        List<Zombie_data> save_z = new List<Zombie_data>();
        var zamboni = false;
        var qiqiu = false;

        //每一行都会尽量排到一次（"每条路至少一个僵尸"）
        var line = new List<int>();
        for (var r = 1; r <= global.fight_data.行数; r++)
            line.Add(r);
        line = line.OrderBy(x => UnityEngine.Random.value).ToList();

        var _line = 0;
        var line_now = 0;
        while (global.comes > 0)
        {
            for (var i = 0; i < global.zombie_data_all.Count; i++)
            {
                var _data = global.zombie_data_all[i];
                if (global.comes >= _data.出怪等级 && global.flag >= _data.出现旗帜)
                {
                    save_z.Add(_data);
                }
            }
            if (save_z.Count == 0)
            {
                Debug.Log("出怪等级有减不掉的");
                Application.Quit();
            }

            var _grass_x = UnityEngine.Random.Range(10.7f, 11.2f);

            var grass_pos = grass_script.scr_grass(_grass_x, 0, false);

            var zombiedata = save_z[(UnityEngine.Random.Range(0, save_z.Count))];
            if (zombiedata.僵尸名称 == "冰车僵尸")
                zamboni = true;
            if (zombiedata.僵尸名称 == "气球僵尸")
                qiqiu = true;
            var hete_data = hete_calculate(zombiedata);

            line_now = pick_zombie_lane(zombiedata, line, ref _line);
            var zombie1 = p_and_z_script.scr_zombie_create(zombiedata, hete_data, grass_pos.x, line_now,
                action: a =>
                {
                    a.flag = global.flag;
                    if(global.fight_data.每行特殊类型.Length >= line_now)
                        a.is_in_waterline = global.fight_data.每行特殊类型[line_now - 1] == 1;
                });
            all_zombie_hp += zombie1.allhp;

            global.comes -= zombiedata.出怪等级;
            save_z.Clear();
        }
        if(global.fight_data.是否出现蹦极)
        {
            var bengi_num = Random.Range(1, 3);
            List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), bengi_num);
            for (int i = 0; i < pos.Count; i++)
            {
                global.instance_create<Event_bengji>(obj_bengji, pos[i], Quaternion.identity);
            }
        }
        if (zamboni)
        {
            GameWorld.Instance.sound_play(binche_sound);
        }

        if (qiqiu)
        {
            GameWorld.Instance.sound_play(qiqiu_sound);
        }
    }
    //第 row 行（从 1 开始）的特殊类型：0 无特殊 / 1 水路 / 2 岩浆
    private int lane_type(int row)
    {
        var types = global.fight_data != null ? global.fight_data.每行特殊类型 : null;
        if (types == null || row - 1 < 0 || row - 1 >= types.Length)
            return 0;
        return types[row - 1];
    }

    //这一行当前允不允许这只僵尸出现
    private bool lane_allowed(int row, bool allow_normal, bool allow_water)
    {
        switch (lane_type(row))
        {
            case 0: return allow_normal;
            case 1: return allow_water;
            default: return false;      //2 岩浆等特殊地形：目前没有僵尸能走，后面加类型时再开
        }
    }

    //给一只僵尸挑路：先按"每条路都排一次"的顺序找，实在没有就随机，最后兜底任意一行
    private int pick_zombie_lane(Zombie_data data, List<int> line, ref int cursor)
    {
        var rows = global.fight_data.行数;

        //这条僵尸本身能走哪些路（两个都不勾时按正常路处理，免得出不来）
        var can_normal = data.是否从正常路出现;
        var can_water = data.是否从水路出现;
        if (!can_normal && !can_water)
            can_normal = true;

        bool allow_normal;
        bool allow_water;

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
        else if (global.flag < water_start_wave)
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

        //先按顺序取一条还没排过、且符合条件的路
        for (var i = cursor; i < line.Count; i++)
        {
            var row = line[i];
            if (!lane_allowed(row, allow_normal, allow_water))
                continue;

            var tmp = line[cursor];
            line[cursor] = line[i];
            line[i] = tmp;
            cursor++;
            return row;
        }

        //剩下的路都不符合：从所有符合条件（包括已经排过的）里随机
        var candidates = new List<int>();
        for (var row = 1; row <= rows; row++)
            if (lane_allowed(row, allow_normal, allow_water))
                candidates.Add(row);

        if (candidates.Count > 0)
            return candidates[UnityEngine.Random.Range(0, candidates.Count)];

        //一条都不符合（比如只有水路僵尸但本关没有水路）：兜底随机一行
        return UnityEngine.Random.Range(1, rows + 1);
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
                if(global.flag >= hete.出现旗帜)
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
}

