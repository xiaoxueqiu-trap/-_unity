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
    //大波额外僵尸用：普通僵尸数据
    public Zombie_data 普通僵尸数据 => pujiang;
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
    //当前正在发动复活的植物（龙球菌）：判定它自己所在格时忽略它自身
    [System.NonSerialized] public plantparent fuhuo_caster;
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
        //梦魂：每格固定 5 层 —— 0 特殊地形植物 / 1 零类(底座) / 2 二类(外壳) / 3 一类(本体) / 4 三类
        public plantparent[][] fuhuo_obj = Enumerable.Range(0, 9)
            .Select(_ => new plantparent[5])
            .ToArray();
        [Header("地形")]
        public mood[] terrain;

        [Header("该行是什么路：0正常路,1屋顶路,2水路")] 
        public int line_style = 0;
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
            global.fog = global.instance_create<Event_fog>(obj_fog, new Vector3(13.5f, -6, 0), Quaternion.identity, null).return_t;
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
                                            GameWorld.sound_play(inwater_sound);
                                            var str = "layer_fight_line_bullet_" + (j + 1).ToString();
                                            global.instance_create<Event_partical>(global.obj_partical, a.view_pos, Quaternion.identity,
                                                item => { item.Play("水花"); },
                                                o => { global.sorting_set(o, str, 0); o.transform.localScale = Vector3.one * 0.6f; });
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
                                        GameWorld.sound_play(inwater_sound);
                                        var str = "layer_fight_line_bullet_" + (j + 1).ToString();
                                        global.instance_create<Event_partical>(global.obj_partical, a.view_pos, Quaternion.identity,
                                            item => { item.Play("水花"); },
                                            o => { global.sorting_set(o, str, 0); o.transform.localScale = Vector3.one * 0.6f; });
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

    //梦魂层级（固定 5 层）
    public const int FUHUO_特殊地形 = 0;
    public const int FUHUO_零类 = 1;
    public const int FUHUO_二类 = 2;
    public const int FUHUO_一类 = 3;
    public const int FUHUO_三类 = 4;
    public const int FUHUO_LAYER_NUM = 5;

    //植物对应的梦魂层级
    public static int fuhuo_layer(plantparent p)
    {
        if (p == null || p.carddata == null)
            return FUHUO_一类;

        var c = p.carddata;
        //能种在特殊地形上的植物（水上）单独一层
        if (c.水上植物 && c.植物类型 != Card_data.plant_zhonglei.零类)
            return FUHUO_特殊地形;

        switch (c.植物类型)
        {
            case Card_data.plant_zhonglei.零类: return FUHUO_零类;
            case Card_data.plant_zhonglei.二类: return FUHUO_二类;
            case Card_data.plant_zhonglei.三类: return FUHUO_三类;
            default: return FUHUO_一类;
        }
    }

    public void scr_toumin(Vector3Int pos,Sprite spr,GameObject obj)
    {
        picture_obj[pos.x-1,pos.y-1].SetActive(true);
        picture_spr[pos.x-1, pos.y-1].sprite = spr;
        terrain_infos[pos.y - 1].toumin_obj[pos.x - 1] = obj;
    }

    //把一个梦魂记进它占据的每一格的对应层级（主格 + 副格）
    private void set_fuhuo_slot(Vector3Int cell, int layer, plantparent obj)
    {
        if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
            return;
        if (cell.y - 1 >= terrain_infos.Length)
            return;

        var slot = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1];
        var old = slot[layer];
        if (old != null && old != obj)
        {
            if (old.gameObject != null && old.gameObject.activeSelf)
            {
                //同层已有“复活后还活着”的植物：只顶替这一格的梦魂记录，不销毁植物本身
                //（比如龙球菌爆炸后自己死亡，登记进待复活名单，不能把刚复活的植物顶掉）
            }
            else
            {
                //同层替换：旧梦魂主副格的记录一起清掉
                dis_fuhuo(old);
                old.is_fuhuo = true;    // 让它的 OnDestroy 不再走 dis_fuhuo
                if (old.gameObject != null)
                    Destroy(old.gameObject);
            }
        }
        slot[layer] = obj;
    }

    //找这一格里同层级、还活着的植物（找不到返回 null）
    private plantparent find_live_layer(Vector3Int cell, int layer, plantparent exclude)
    {
        var info = terrain_infos[cell.y - 1];
        var col = cell.x - 1;

        for (int i = 0; i < info.plants[col].Count; i++)
        {
            var p = info.plants[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return p;
        }
        for (int i = 0; i < info.teshu_plant[col].Count; i++)
        {
            var p = info.teshu_plant[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return p;
        }
        for (int i = 0; i < info.heye[col].Count; i++)
        {
            var p = info.heye[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return p;
        }
        for (int i = 0; i < info.huapen[col].Count; i++)
        {
            var p = info.huapen[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return p;
        }
        return null;
    }

    public void scr_fuhuo(Vector3Int pos, plantparent obj)
    {
        if (obj == null || obj.carddata == null)
            return;

        var layer = fuhuo_layer(obj);

        //当前格已有同层级、还活着的植物：自己不加入待复活名单（中间格的复活植物和周围一样保留复活状态）
        foreach (var cell in obj.grasspos_all())
        {
            if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                continue;
            if (cell.y - 1 >= terrain_infos.Length)
                continue;

            if (find_live_layer(cell, layer, obj) != null)
            {
                obj.is_fuhuo = true;
                if (obj.gameObject != null)
                    Destroy(obj.gameObject);
                return;
            }
        }

        obj.fuhuo_cells.Clear();

        //主格 + 其它占格都写同一层（多格植物占多格梦魂）
        foreach (var cell in obj.grasspos_all())
        {
            set_fuhuo_slot(cell, layer, obj);
            obj.fuhuo_cells.Add(cell);
        }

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
        if (obj == null)
            return;

        var cleared = false;

        if (obj.fuhuo_cells != null)
        {
            for (int i = 0; i < obj.fuhuo_cells.Count; i++)
            {
                var cell = obj.fuhuo_cells[i];
                if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                    continue;
                if (cell.y - 1 >= terrain_infos.Length)
                    continue;

                var slot = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1];
                for (int l = 0; l < FUHUO_LAYER_NUM; l++)
                {
                    if (slot[l] == obj)
                    {
                        slot[l] = null;
                        cleared = true;
                    }
                }
            }
            obj.fuhuo_cells.Clear();
        }

        //兼容：没有记录占格时按主格清
        if (!cleared && obj.fuhuo_pos.x >= 1 && obj.fuhuo_pos.x <= 9 &&
            obj.fuhuo_pos.y >= 1 && obj.fuhuo_pos.y <= global.本关行数)
        {
            var slot = terrain_infos[obj.fuhuo_pos.y - 1].fuhuo_obj[obj.fuhuo_pos.x - 1];
            for (int l = 0; l < FUHUO_LAYER_NUM; l++)
            {
                if (slot[l] == obj)
                    slot[l] = null;
            }
        }
    }



    public void make_fuhuo(Vector3Int pos)
    {
        if (pos.x < 1 || pos.x > 9 || pos.y < 1 || pos.y > global.本关行数)
            return;

        var info = terrain_infos[pos.y - 1];
        var slot = info.fuhuo_obj[pos.x - 1];

        bool any = false;
        for (int i = 0; i < FUHUO_LAYER_NUM; i++)
            if (slot[i] != null) { any = true; break; }
        if (!any)
            return;

        var obs = info.terrain[pos.x - 1];

        if (obs != mood.无)
        {
            if (obs == mood.不可部署)
                return;

            if (info.heye[pos.x - 1].Count <= 0 && info.huapen[pos.x - 1].Count <= 0)
            {
                //特殊地形植物层
                if (obs == mood.水 && slot[FUHUO_特殊地形] != null)
                {
                    try_fuhuo(slot[FUHUO_特殊地形]);
                    if (slot[FUHUO_二类] != null && slot[FUHUO_特殊地形].carddata.植物名字 == "猫尾草")
                        try_fuhuo(slot[FUHUO_二类]);
                    return;
                }

                //底座层
                if (slot[FUHUO_零类] == null)
                    return;
                try_fuhuo(slot[FUHUO_零类]);
            }
        }

        //本体 / 外壳层：二类、一类、三类
        for (int layer = FUHUO_二类; layer <= FUHUO_三类; layer++)
        {
            var plant = slot[layer];
            if (plant == null)
                continue;

            try_fuhuo(plant);
        }
    }

    //尝试复活一株梦魂：多格梦魂要求它占的每一格都能复活
    private bool try_fuhuo(plantparent ghost)
    {
        if (ghost == null)
            return false;

        //同帧防重：一次爆炸 3×3 会对同一株多格梦魂多次触发
        if (ghost.fuhuo_check_frame == Time.frameCount)
            return false;
        ghost.fuhuo_check_frame = Time.frameCount;

        if (ghost.gameObject != null && ghost.gameObject.activeSelf)
            return false;

        var cells = ghost.fuhuo_cells;
        if (cells != null && cells.Count > 0)
        {
            for (int i = 0; i < cells.Count; i++)
                if (!cell_can_fuhuo(ghost, cells[i]))
                    return false;
        }
        else
        {
            if (!cell_can_fuhuo(ghost, ghost.fuhuo_pos))
                return false;
        }

        fuhuo_plant(ghost);
        return true;
    }

    //这一格能不能让这株梦魂复活（条件与原 make_fuhuo 一致）
    private bool cell_can_fuhuo(plantparent ghost, Vector3Int cell)
    {
        if (ghost == null || ghost.carddata == null)
            return false;
        if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
            return false;
        if (cell.y - 1 >= terrain_infos.Length)
            return false;

        var info = terrain_infos[cell.y - 1];
        int layer = fuhuo_layer(ghost);

        //该格这一层里必须真的登记着这个梦魂
        if (info.fuhuo_obj[cell.x - 1][layer] != ghost)
            return false;

        var obs = info.terrain[cell.x - 1];
        if (obs == mood.不可部署)
            return false;

        bool has_base = info.heye[cell.x - 1].Count > 0 || info.huapen[cell.x - 1].Count > 0;

        if (obs != mood.无)
        {
            if (layer == FUHUO_特殊地形)
            {
                if (has_base)
                    return false;
                //该格已有活着的特殊地形植物（同层）时，不能再复活一个
                if (info.teshu_plant[cell.x - 1].Count > 0)
                    return false;
            }
            else if (layer == FUHUO_零类)
            {
                if (has_base)
                    return false;
                //底座上面已有其他活着的植物（猫尾草等特殊地形植物、本体植物等）时，底座不能复活
                if (info.plants[cell.x - 1].Count > 0 || info.teshu_plant[cell.x - 1].Count > 0)
                    return false;
                //水上若有特殊地形植物梦魂，先复活它而不是底座
                if (obs == mood.水 && info.fuhuo_obj[cell.x - 1][FUHUO_特殊地形] != null)
                    return false;
            }
            else
            {
                //本体/外壳：特殊地形上要有底座。
                //底座还是梦魂时，先把这一格的底座复活（try_fuhuo 同帧防重，不会复活多次），
                //否则加农炮这类占多格的梦魂会因为副格底座还没活而判成不能复活。
                if (!has_base)
                {
                    var base_ghost = info.fuhuo_obj[cell.x - 1][FUHUO_零类];
                    if (base_ghost != null)
                        try_fuhuo(base_ghost);

                    has_base = info.heye[cell.x - 1].Count > 0 || info.huapen[cell.x - 1].Count > 0;
                }

                //二类（南瓜头）只能种在猫尾草上（其它特殊地形植物如水草不行）
                bool has_maoweicao = false;
                var teshu = info.teshu_plant[cell.x - 1];
                for (int ti = 0; ti < teshu.Count; ti++)
                {
                    var tp = teshu[ti];
                    if (tp != null && tp.carddata != null && tp.carddata.植物名字 == "猫尾草")
                    {
                        has_maoweicao = true;
                        break;
                    }
                }
                bool can_stand = has_base || (layer == FUHUO_二类 && has_maoweicao);
                if (!can_stand)
                    return false;
            }
        }
        else
        {
            //普通地面：特殊地形植物层 / 底座层不参与复活
            if (layer == FUHUO_特殊地形 || layer == FUHUO_零类)
                return false;
        }

        var real_pos = grass_script.scr_grass(cell.x, cell.y);

        //障碍物
        var count = Physics.OverlapSphereNonAlloc(real_pos, 0.1f, _buffer, LayerMask.GetMask("obstancle", "zombie_obstancle", "bindao"));
        for (var i = 0; i < count; i++)
        {
            if (collision_script.obstancle_all.TryGetValue(_buffer[i], out var component))
            {
                if (!(ghost.carddata.前提更换的类型 == Card_data.plant_zhonglei.障碍物 && ghost.carddata.前提更换的植物 == component.名称))
                    return false;
                return true;
            }
            else if (collision_script.collision_all.TryGetValue(_buffer[i], out var component2))
            {
                if (component2 is zombie_obstancle obs2)
                {
                    if (!(ghost.carddata.前提更换的类型 == Card_data.plant_zhonglei.障碍物 && ghost.carddata.前提更换的植物 == obs2.名称))
                        return false;
                    return true;
                }
            }
        }

        //透明体
        var toumin_obj = info.toumin_obj[cell.x - 1];
        if (toumin_obj != null)
        {
            if (toumin_obj != ghost.plant_self_obj)
                return false;
            info.toumin_obj[cell.x - 1] = null;
            return true;
        }

        //已有植物
        var plants = info.plants[cell.x - 1];
        if (plants.Count > 0)
        {
            foreach (var plant in plants)
            {
                if (plant == null)
                    continue;
                //正在发动复活的龙球菌自身不算占位
                if (plant == fuhuo_caster)
                    continue;
                if (ghost.carddata.不能种在某种植物上 == plant.carddata.植物名字)
                    return false;
                if (ghost.carddata.不能种在某种类型上 == plant.carddata.植物类型)
                    return false;
            }
        }

        return true;
    }

    //正常死亡时：清掉同层里残留的梦魂（多格梦魂主副格一起清）
    public void clear_fuhuo_same_layer(plantparent obj)
    {
        if (obj == null || obj.carddata == null)
            return;

        var layer = fuhuo_layer(obj);
        foreach (var cell in obj.grasspos_all())
        {
            if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                continue;
            if (cell.y - 1 >= terrain_infos.Length)
                continue;

            var slot = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1];
            var ghost = slot[layer];
            if (ghost != null && ghost != obj)
            {
                //复活后还活着的植物不是梦魂，不能清
                if (ghost.gameObject != null && ghost.gameObject.activeSelf)
                    continue;
                dis_fuhuo(ghost);
                ghost.is_fuhuo = true;
                if (ghost.gameObject != null)
                    Destroy(ghost.gameObject);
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
                global.instance_create<Event_zombiestart_idle>(zombiestartidle, pos, Quaternion.identity,
                    item =>
                    {
                        item.zombie_data = zombie;
                    });
            }
        }
    }
}
