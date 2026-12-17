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
    public List<plantparent> fuhuo_plants_now = new List<plantparent>();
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
        public List<plantparent>[] plants = new List<plantparent>[9]
            .Select(_ => new List<plantparent>())
            .ToArray();
        public List<Event_heye>[] heye = new List<Event_heye>[9]
            .Select(_ => new List<Event_heye>())
            .ToArray();
        public List<Event_huapen>[] huapen = new List<Event_huapen>[9]
            .Select(_ => new List<Event_huapen>())
            .ToArray();
        public List<plantparent>[] teshu_plant = new List<plantparent>[9]
            .Select(_ => new List<plantparent>())
            .ToArray();
        public GameObject[] toumin_obj = new GameObject[9];
        public List<plantparent>[] fuhuo_obj = new List<plantparent>[9]
            .Select(_ => new List<plantparent>())
            .ToArray();
        [Header("地形")]
        public mood[] terrain;

        //格子上的buff
        public bool[] boss7_fenyin = Enumerable.Repeat(false, 9).ToArray();
    }
    public terrain_info[] terrain_infos;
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
            global.fog.Start_Init();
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

        //场景里挂载的 UnitScript 统一初始化（Start 一定在所有 Awake 之后）
        init_scene_units();
    }

    //obj_terrain 相当于所有场景物体的开端，由它批量调用场景内 UnitScript 的初始化
    private void init_scene_units()
    {
        //场景里挂着的 UnitScript：激活的立即初始化，未激活的等它第一次被启用时由 OnEnable 初始化
        foreach (var unit in FindObjectsByType<UnitScript>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            unit.mark_scene_object();
    }
    private void LateUpdate()
    {
        if (global.process != 6)
            return;

        fuhuo_plants_now.RemoveAll(x => x == null || x.longqiujun_skill == false);
        
        for (var i = 0; i < 9; i++)
        {
            for (var j = 0; j < global.本关行数; j++)
            {
                if (terrain_infos[j].terrain[i] == mood.水)
                {
                     _time[i, j] += _timespeed[i,j] * Time.deltaTime;
                    
                    if (terrain_infos[j].heye[i].Count <= 0)
                    {
                        if (terrain_infos[j].teshu_plant[i].Count <= 0)
                        {
                            bool shuihua = true;
                            if (terrain_infos[j].plants[i].Count > 0)
                            {
                                foreach (var a in terrain_infos[j].plants[i])
                                {
                                    if (a.carddata.植物类型 != Card_data.plant_zhonglei.三类)
                                    {
                                        if (shuihua)
                                        {
                                            shuihua = false;
                                            GameWorld.Instance.sound_play(inwater_sound);
                                            var str = "layer_fight_line_bullet_" + (j + 1).ToString();
                                            var (part, _) = global.instance_create<UnitScript>(global.obj_partical, a.view_pos, Quaternion.identity, item => { }, o => { global.sorting_set(o, str, 0); }).return_t.GetComponent<Event_partical>();
                                            part.Play("水花");
                                            part.transform.localScale = Vector3.one * 0.6f;
                                        }

                                        a.kill = true;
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
                                        var part = global.instance_create<UnitScript>(global.obj_partical, a.view_pos, Quaternion.identity,
                                            null, o => global.sorting_set(o, str, 0)).return_obj
                                            .GetComponent<Event_partical>();
                                        part.Play("水花");
                                        part.transform.localScale = Vector3.one * 0.6f;
                                    }

                                    a.kill = true;
                                }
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
                                    if (!a.carddata.瓦片上植物 && a.carddata.植物类型 != Card_data.plant_zhonglei.三类)
                                        a.kill = true;
                                }
                            }
                            if (terrain_infos[j].heye[i].Count > 0)
                            {
                                foreach (var a in terrain_infos[j].heye[i])
                                {
                                    a.kill = true;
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

    public void scr_fuhuo(Vector3Int pos, plantparent obj)
    {
        var ter = terrain_infos[pos.y - 1].fuhuo_obj[pos.x - 1];
        
        if(ter.Count <= 0)
            for(var i = 0; i < 3; i++)
                ter.Add(null);
        // 地形植物
        if (obj.carddata.水上植物 && obj.carddata.植物类型 != Card_data.plant_zhonglei.零类)
        {
            var heye = ter[0];
            ter[0] = obj;
            if (heye != null)
            {
                heye.is_fuhuo = true; // 让它的 OnDestroy 不走 dis_fuhuo
                Destroy(heye.gameObject);
            }

            obj.fuhuo_pos = pos;
            return;
        }
        
        // 零类：固定放索引 0，已有就替换
        if (obj.carddata.植物类型 == Card_data.plant_zhonglei.零类)
        {
            var heye = ter[1];
            ter[1] = obj;
            if (heye != null)
            {
                heye.is_fuhuo = true;        // 让它的 OnDestroy 不走 dis_fuhuo
                Destroy(heye.gameObject);
            }
            
            obj.fuhuo_pos = pos;
            return;
        }
        
        if (obj.carddata.植物类型 == Card_data.plant_zhonglei.二类)
        {
            var heye = ter[2];
            ter[2] = obj;
            if (heye != null)
            {
                heye.is_fuhuo = true; // 让它的 OnDestroy 不走 dis_fuhuo
                Destroy(heye.gameObject);
            }

            obj.fuhuo_pos = pos;
            return;
        }

// 从索引 1 开始找：空位 → 同类型替换 → 追加
        for (int i = 3; i < ter.Count; i++)
        {
            var slot = ter[i];

            if (slot == null)
            {
                ter[i] = obj;
                obj.fuhuo_pos = pos;
                return;
            }

            if (slot.carddata.植物类型 == obj.carddata.植物类型)
            {
                if (slot.longqiujun_skill)
                {
                    obj.is_fuhuo = true;        // 让它的 OnDestroy 不走 dis_fuhuo
                    Destroy(obj.gameObject);
                }
                else
                {
                    ter[i] = obj;
                    Destroy(slot.gameObject);
                    obj.fuhuo_pos = pos;
                }
                return;
            }
        }

// 没找到：追加
        ter.Add(obj);
        obj.fuhuo_pos = pos;
    }

    public void dis_toumin(Vector3Int pos)
    {
        picture_obj[pos.x - 1, pos.y - 1].SetActive(false);
        picture_spr[pos.x - 1, pos.y - 1].sprite = null;
        terrain_infos[pos.y - 1].toumin_obj[pos.x - 1] = null;
    }

    public void dis_fuhuo(plantparent obj)
    {
        var ter = terrain_infos[obj.fuhuo_pos.y - 1].fuhuo_obj[obj.fuhuo_pos.x - 1];
        if(ter.Count <= 0)
            return;
        
        if (obj.carddata.水上植物 && obj.carddata.植物类型 != Card_data.plant_zhonglei.零类)
            ter[0] = null;
        else if (obj.carddata.植物类型 == Card_data.plant_zhonglei.零类)
            ter[1] = null;
        else if (obj.carddata.植物类型 == Card_data.plant_zhonglei.二类)
            ter[2] = null;
        else
            ter.Remove(obj);
    }

    public void make_fuhuo(Vector3Int pos)
    {
        if(pos.x < 1 || pos.x > 9 || pos.y < 1 || pos.y > global.本关行数)
            return;
        var haveplant = 0;
        var real_pos = grass_script.scr_grass(pos.x, pos.y);
        var inf = terrain_infos[pos.y - 1];
        var ter = inf.fuhuo_obj[pos.x - 1];
        if(ter.Count <= 0)
            return;
        //判断特殊地形
        var info = global.terrain.terrain_infos[pos.y - 1];
        var obs = info.terrain[pos.x - 1];
        if (obs != mood.无)
        {
            if(obs == mood.不可部署)
                return;
            else
            {
                if (inf.heye[pos.x - 1].Count <= 0 && inf.huapen[pos.x - 1].Count <= 0)
                {
                    if (obs == mood.水 && ter[0] != null)
                    {
                        fuhuo_plant(ter[0]);
                        if(ter[2] != null && ter[0].carddata.植物名字 == "猫尾草")
                            fuhuo_plant(ter[2]);
                        return;
                    }
                
                    if (ter[1] == null)
                        return;
                    else
                    {
                        fuhuo_plant(ter[1]);
                    }
                }
            }
        }

        for (int fuhuo_num = 2; fuhuo_num < ter.Count; fuhuo_num++)
        {
            if(fuhuo_num == 2)
                if(ter[2] == null)
                    continue;
            //判断障碍物
            var count = Physics.OverlapSphereNonAlloc(real_pos, 0.1f, _buffer, LayerMask.GetMask("obstancle", "zombie_obstancle", "bindao"));
            for (var i = 0; i < count; i++)
            {
                if (collision_script.obstancle_all.TryGetValue(_buffer[i], out var component))
                {
                    haveplant = 1;
                    if (ter[fuhuo_num].carddata.前提更换的类型 == Card_data.plant_zhonglei.障碍物 && ter[fuhuo_num].carddata.前提更换的植物 == component.名称)
                    {
                        haveplant = -1;
                        break;
                    }
                }
                else if (collision_script.collision_all.TryGetValue(_buffer[i], out var component2))
                {
                    if (component2 is zombie_obstancle)
                    {
                        haveplant = 1;
                        if (ter[fuhuo_num].carddata.前提更换的类型 == Card_data.plant_zhonglei.障碍物 && ter[fuhuo_num].carddata.前提更换的植物 == component.名称)
                        {
                            haveplant = -1;
                            break;
                        }
                    }
                }
            }

            if (haveplant == 0)
            {
                //透明
                var toumin_obj = info.toumin_obj[pos.x - 1];
                if (toumin_obj != null)
                {
                    if (toumin_obj != ter[fuhuo_num].plant_self_obj)
                    {
                        continue;
                    }
                    else
                    {
                        info.toumin_obj[pos.x - 1] = null;
                        fuhuo_plant(ter[fuhuo_num]);
                        break;
                    }
                }

                //植物
                var plants = info.plants[pos.x - 1];
                if (plants.Count > 0)
                {
                    foreach (var plant in plants)
                    {
                        if (ter[fuhuo_num].carddata.不能种在某种植物上 == plant.carddata.植物名字)
                        {
                            haveplant = 1;
                            break;
                        }
                        if (ter[fuhuo_num].carddata.不能种在某种类型上 == plant.carddata.植物类型)
                        {
                            haveplant = 1;
                            break;
                        }
                    }
                }

                if (haveplant != 1)
                    fuhuo_plant(ter[fuhuo_num]);
            }
        }
    }
    private void fuhuo_plant(plantparent plant)
    {
        if(plant.longqiujun_skill)
            return;

        plant.gameObject.SetActive(true);
        plant.longqiujun_skill = true;
        fuhuo_plants_now.Add(plant);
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
                var zsi = Instantiate(zombiestartidle, pos, Quaternion.identity).GetComponent<Event_zombiestart_idle>();
                zsi.zombie_data = zombie;
                zsi.Start_Init();
            }
        }
    }
}
