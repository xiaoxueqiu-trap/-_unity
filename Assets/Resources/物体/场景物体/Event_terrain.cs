using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Event_terrain : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private Zombie_data pujiang;
    [SerializeField] private GameObject obj_fog;
    [SerializeField] private Event_plantwillset plantwillset;
    [SerializeField] private GameObject zombiestartidle;
    [SerializeField] private AudioClip inwater_sound;

    [Header("ui")]
    public pause_menu ui;
    public Fight_data fight_Data;
    public GameObject[,] picture_obj;
    public SpriteRenderer[,] picture_spr;
    public float[,] _time;
    private float[,] _timespeed;
    public enum mood
    {
        无,
        水,
        瓦片,
        不可部署,
    }

    [System.Serializable]
    public class terrain_info
    {
        public HashSet<plantparent>[] plants = new HashSet<plantparent>[9]
            .Select(_ => new HashSet<plantparent>())
            .ToArray();
        public HashSet<Event_heye>[] heye = new HashSet<Event_heye>[9]
            .Select(_ => new HashSet<Event_heye>())
            .ToArray();
        public HashSet<Event_huapen>[] huapen = new HashSet<Event_huapen>[9]
            .Select(_ => new HashSet<Event_huapen>())
            .ToArray();
        public GameObject[] toumin_obj;
        public Sprite[] fuhuo_spr;
        public GameObject[] fuhuo_obj;
        [Header("地形")]
        public mood[] terrain;
    }
    public terrain_info[] terrain_infos;

    protected LayerMask layer_mask;
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区

    private void Awake()
    {
        global.FightDefault();
        global.terrain = this;
        global.本关行数 = terrain_infos.Length;
        global.ui = ui;
        global.tomstone_num = new int[9][];
        for (int i = 0; i < 9; i++)
        {
            global.tomstone_num[i] = new int[global.本关行数];
        }
        for (int i = 0; i < global.本关行数; i++)
        {
            for (int j = 0; j < 9; j++)
            {
                if (i == 0)
                {
                    global.tomstone_num[j][i] = Random.Range(0, 5);
                }
                else
                {
                    global.tomstone_num[j][i] = Random.Range(5, 20);
                }
            }
        }

        global.choose_nownum = 0;
        global.choose_space = 0.5f;
        global.ischoose = true;
        global.process = 0;
        global.is_click = 0;
        global.zombierampage = 1;
        global.flag = 0;
        global.wave = 0;
        global.plantwillset = plantwillset;

        global.grass_startx = fight_Data.行列设置.x;
        global.grass_starty = fight_Data.行列设置.y;
        global.grass_dx = fight_Data.行列设置.z;
        global.grass_dy = fight_Data.行列设置.w;

        global.zombie_data_all.AddRange(fight_Data.本关出现的僵尸);
        global.zombie_data_all.Add(pujiang);
        global.fight_data = fight_Data;
        
        global.fight_data.异变出现概率 = Mathf.Clamp(global.fight_data.异变出现概率, 0f, 100f);
        if (global.fight_data.是否有雾)
        {
            global.fog = Instantiate(obj_fog, new Vector3(13.5f, -6, 0), Quaternion.identity).GetComponent<Event_fog>();
        }
        else
            global.fog = null;

        if (global.fight_data.初始阳光 < 0)
        {
            global.无限阳光 = true;
            global.总阳光 = 999975;
        }
        else
            global.总阳光 = global.fight_data.初始阳光;

        if (global.fight_data.总波数 <= 0)
        {
            if(global.fight_data.总波数 == 0)
                global.infinity_flag = 1;
            else if (global.fight_data.总波数 == 1)
                global.infinity_flag = 2;
            global.allflag = 1;
        }
        else
            global.allflag = global.fight_data.总波数;

        if (global.fight_data.可选择卡片的最大数 <= 6)
            global.choose_space = 0.58f;
        else if (global.fight_data.可选择卡片的最大数 > 6 && global.fight_data.可选择卡片的最大数 <= 11)
            global.choose_space = 0.5f;
        else if (global.fight_data.可选择卡片的最大数 > 11)
            global.choose_space = 0.48f;
        GameWorld.Instance.music_play(global.fight_data.choose_card_music,global.fight_data.choose_card_music_volumn);
    }
    private void Start()
    {
        picture_obj = new GameObject[9,global.本关行数];
        picture_spr = new SpriteRenderer[9, global.本关行数];
        _time = new float[9, global.本关行数];

        _timespeed = new float[9, global.本关行数];

        for (int i = 0; i < 9; i++)
        {
            for (int j = 0; j < global.本关行数; j++)
            {
                // Unity 的 Random.Range 更直观
                _timespeed[i, j] = UnityEngine.Random.Range(0.9f, 1.1f);
            }
        }

        for (var i = 0; i < 9; i++)
        {
            for (var j = 0; j < global.本关行数; j++)
            {
                var pos = grass_script.scr_grass(i+1, j+1);
                var a = new GameObject("terrain");
                a.transform.position = pos;
                a.transform.parent = transform;
                picture_obj[i, j] = a;
                picture_spr[i, j] = a.AddComponent<SpriteRenderer>();
                picture_spr[i, j].sortingOrder = -1;
                picture_obj[i, j].SetActive(false);
            }
        }
        zombie_startidle_create(5, 5);
    }
    private void LateUpdate()
    {
        if (global.process != 6)
            return;

        for (var i = 0; i < 9; i++)
        {
            for (var j = 0; j < global.本关行数; j++)
            {
                if (terrain_infos[j].terrain[i] == mood.水)
                {
                     _time[i, j] += _timespeed[i,j] * Time.deltaTime;
                    
                    if (terrain_infos[j].heye[i].Count <= 0)
                    {
                        bool shuihua = true;
                        if (terrain_infos[j].plants[i].Count > 0)
                        {
                            foreach (var a in terrain_infos[j].plants[i])
                            {
                                if (!a.水生 && a.种类 != Card_data.plant_zhonglei.三类)
                                {
                                    if (shuihua)
                                    {
                                        shuihua = false;
                                        GameWorld.Instance.sound_play(inwater_sound);
                                        var str = "layer_fight_line_bullet_" + (j + 1).ToString();
                                        var part = global.instance_create(global.obj_partical, a.view_pos, Quaternion.identity, str, 0).GetComponent<Event_partical>();
                                        part.anim_name = "水花";
                                        part.transform.localScale = Vector3.one * 0.6f;
                                    }
                                    Destroy(a.gameObject);
                                }
                            }
                        }
                        if (terrain_infos[j].huapen[i].Count > 0)
                        {
                            foreach (var a in terrain_infos[j].huapen[i])
                            {
                                if (shuihua)
                                {
                                    shuihua = false;
                                    GameWorld.Instance.sound_play(inwater_sound);
                                    var str = "layer_fight_line_bullet_" + (j + 1).ToString();
                                    var part = global.instance_create(global.obj_partical, a.view_pos, Quaternion.identity, str, 0).GetComponent<Event_partical>();
                                    part.anim_name = "水花";
                                    part.transform.localScale = Vector3.one * 0.6f;
                                }
                                Destroy(a.gameObject);
                            }
                        }
                    }
                    else
                    {
                        if (terrain_infos[j].plants[i].Count > 0)
                        {
                            foreach (var a in terrain_infos[j].heye[i])
                            {
                                a.tuopan_xuwu = true;
                            }
                        }
                        else
                        {
                            foreach (var a in terrain_infos[j].heye[i])
                            {
                                a.tuopan_xuwu = false;
                            }
                        }
                    }
                }
                else
                {
                    _time[i, j] = 0;

                    if (terrain_infos[j].huapen[i].Count <= 0)
                    {
                        if (terrain_infos[j].terrain[i] == mood.瓦片)
                        {
                            if (terrain_infos[j].plants[i].Count > 0)
                            {
                                foreach (var a in terrain_infos[j].plants[i])
                                {
                                    if (!a.瓦片 && a.种类 != Card_data.plant_zhonglei.三类)
                                        Destroy(a.gameObject);
                                }
                            }
                            if (terrain_infos[j].heye[i].Count > 0)
                            {
                                foreach (var a in terrain_infos[j].heye[i])
                                {
                                    Destroy(a.gameObject);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (terrain_infos[j].plants[i].Count > 0)
                        {
                            foreach (var a in terrain_infos[j].huapen[i])
                            {
                                a.tuopan_xuwu = true;
                            }
                        }
                        else
                        {
                            foreach (var a in terrain_infos[j].huapen[i])
                            {
                                a.tuopan_xuwu = false;
                            }
                        }
                    }

                } 
            }
        }
    }

    public void scr_toumin(Vector3Int pos,Sprite spr,GameObject obj)
    {
        picture_obj[pos.x-1,pos.y-1].SetActive(true);
        picture_spr[pos.x-1, pos.y-1].sprite = spr;
        terrain_infos[pos.y - 1].toumin_obj[pos.x - 1] = obj;
    }

    public void scr_fuhuo(Vector3Int pos, Sprite spr, GameObject obj)
    {
        terrain_infos[pos.y - 1].fuhuo_obj[pos.x - 1] = obj;
        terrain_infos[pos.y - 1].fuhuo_spr[pos.x - 1] = spr;
    }

    public void dis_fuhuo(Vector3Int pos)
    {
        terrain_infos[pos.y - 1].fuhuo_obj[pos.x - 1] = null;
        terrain_infos[pos.y - 1].fuhuo_spr[pos.x - 1] = null;
    }

    public void dis_toumin(Vector3Int pos)
    {
        picture_obj[pos.x - 1, pos.y - 1].SetActive(false);
        picture_spr[pos.x - 1, pos.y - 1].sprite = null;
        terrain_infos[pos.y - 1].toumin_obj[pos.x - 1] = null;
    }

    public void make_fuhuo(Vector3 mainpos,Vector3Int pos)
    {
        var can_fuhuo = true;
        if (terrain_infos[pos.y - 1].toumin_obj[pos.x - 1] != null)
        {
            if (terrain_infos[pos.y - 1].toumin_obj[pos.x - 1] != terrain_infos[pos.y - 1].fuhuo_obj[pos.x - 1])
            {
                can_fuhuo = false;
            }
        }
        else
        {
            if (terrain_infos[pos.y - 1].plants[pos.x - 1].Count <= 0)
            {
                can_fuhuo = false;
            }
            else 
            { 
                int count = Physics.OverlapSphereNonAlloc(mainpos, 0.01f, _buffer, layer_mask);
                for (int i = 0; i < count; i++)
                {
                    if (_buffer[i].CompareTag("obstacle"))
                    {
                        can_fuhuo = false;
                        break;
                    }
                }
            }
        }
        if (can_fuhuo && terrain_infos[pos.y - 1].fuhuo_obj[pos.x - 1] != null)
        {
            var a = Instantiate(terrain_infos[pos.y - 1].fuhuo_obj[pos.x - 1], transform.position, Quaternion.identity).GetComponent<plantparent>();
            a.plant_self_obj = terrain_infos[pos.y - 1].fuhuo_obj[pos.x - 1];
            a.plant_self_card = terrain_infos[pos.y - 1].fuhuo_spr[pos.x - 1];
            a.is_fuhuo = false;
            a.longqiujun_skill = true;
            dis_fuhuo(pos);
        }
    }

    private void zombie_startidle_create(int line,int row)
    {
        int TOTAL_CELLS = line * row;
        // 1. 创建索引数组：存储 0~24 的数字
        int[] indices = new int[TOTAL_CELLS];
        for (int i = 0; i < TOTAL_CELLS; i++)
        {
            indices[i] = i;
        }

        // 2. Fisher-Yates 洗牌算法打乱索引
        for (int i = TOTAL_CELLS - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);  // 注意这里 i+1 是上限（不包含）

            // 交换 indices[i] 和 indices[randomIndex]
            int temp = indices[i];
            indices[i] = indices[randomIndex];
            indices[randomIndex] = temp;
        }

        // 3. 按顺序分配物体到打乱后的位置
        int currentIndex = 0;  // 记录当前使用到第几个位置
        var all_zombie = global.zombie_data_all;
        var all_num = all_zombie.Count;
        var grass_startx = 11.3f;
        var grass_starty = -2.1f;
        var grass_dx = 0.55f;
        var grass_dy = 0.9f;
        var grass_offsety = 0.15f;
        var grass_smalloffset = 0.1f;
        for (int ii = 0; ii < all_num; ii++)
        {
            var zombie = all_zombie[ii];
            var random_num = Random.Range(zombie.初始存在数量.x,zombie.初始存在数量.y + 1);
            var zombie_num = random_num;
            if (ii == all_num - 1)
                zombie_num = Mathf.Max(Mathf.Min(zombie_num, TOTAL_CELLS - currentIndex),1);
            var pos = Vector3.zero;
            for (int i = 0; i < zombie_num; i++)
            {
                if (currentIndex >= TOTAL_CELLS)
                {
                    pos = new Vector3(Random.Range(grass_startx,grass_startx + grass_dx * row), Random.Range(grass_starty, grass_starty - grass_dy * line));
                }
                else
                {
                    int posIndex = indices[currentIndex];

                    int temp_line = posIndex / line;    // 行（0~4）
                    int temp_row = posIndex % line;    // 列（0~4）

                    // 假设每个格子大小为1，中心点在整数位置
                    pos = new Vector3(grass_startx + temp_row * grass_dx, grass_starty + -temp_line * grass_dy);
                    if (temp_row % 2 == 0)
                        pos.y += grass_offsety;
                    else
                        pos.y -= grass_offsety;
                    pos += new Vector3(Random.Range(-grass_smalloffset, grass_smalloffset), Random.Range(-grass_smalloffset, grass_smalloffset));
                    currentIndex++;
                }
                Instantiate(zombiestartidle, pos, Quaternion.identity).GetComponent<Event_zombiestart_idle>().zombie_data = zombie;
            }
        }
    }
}
