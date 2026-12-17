using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_plantwillset : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_dirt;
    [SerializeField] private GameObject obj_water;
    [SerializeField] private AudioClip[] snd_plant;
    [SerializeField] private GameObject willplant;
    
    public SpriteRenderer sr;
    public SpriteRenderer sppr;
    public cardfightparent main;
    public Event_shovel main2 = null;
    private bool use = false;
    public Card_data card_data;
    public Zombie_data zombie_data;
    private bool inscope = false;
    public bool is_imitate = false;
    private Vector3Int temp_grasspos;
    //本次升级要替换掉的植物（多格升级卡，比如玉米加农炮要吃两棵玉米投手）
    private List<plantparent> replace_plants = new List<plantparent>();
    private Vector3 real_temp_pos;
    private MaterialPropertyBlock _propBlock;
    private Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    void Awake()
    {
        sr = willplant.GetComponent<SpriteRenderer>();
        sppr = GetComponent<SpriteRenderer>();
        _propBlock = new MaterialPropertyBlock();
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition) + new Vector3(0, 0, 10);
        transform.position = pos;
        
        if (global.process != 6 || !use)
        {
            use = true;
            return;
        }

        if (Input.GetMouseButtonDown(1) && main2 == null)
        {
            unplant();
            return;
        }
        
        var temp_pos = Vector3.zero;
        if (card_data || zombie_data)
        {
            if (main != null)
            {
                if (main.firstcd > 0 || (global.总阳光 < main.cost && !global.无限阳光))
                {
                    unplant();
                    return;
                }
            }
            else if (main2 == null)
            {
                unplant();
                return;
            }

            if (card_data != null)
                temp_pos = card_data.放置显示偏移;
            else if (zombie_data != null)
                temp_pos = zombie_data.放置显示偏移;
        }

        pos -= temp_pos;
        pos -= global.terrian_set(pos);
        temp_grasspos = grass_script.scr_grass_reversal(pos.x, pos.y);
        inscope = pos.x > 2.45f && pos.x < 9.9f && pos.y < -1f && pos.y > -5.9f;

        var real_pos = grass_script.scr_grass(temp_grasspos.x, temp_grasspos.y);
        real_temp_pos = real_pos + global.terrian_set(real_pos);
        var willplant_pos = real_temp_pos + temp_pos;

        plantparent longqiujun_plant = null;
        plantparent mainplant = null;
        plantparent mainplant2 = null;
        string obstancle_text = null;
        bool is_in_water = false;
        var haveplant = 0;

        if (inscope)
        {
            if (zombie_data != null)
            {
                haveplant = -1;
            }
            else
            {
                var info = global.terrain.terrain_infos[temp_grasspos.y - 1];
                var obs = info.terrain[temp_grasspos.x - 1];
                if (obs == Event_terrain.mood.水)
                    is_in_water = true;
                do
                {
                    if (main2 == null)
                    {
                        //梦魂
                        var fuhuoplant = info.fuhuo_obj[temp_grasspos.x - 1];
                        for (var i = 0; i < fuhuoplant.Length; i++)
                        {
                            if(fuhuoplant[i])
                                if (fuhuoplant[i].longqiujun_skill)
                                {
                                    if (fuhuoplant[i].carddata.植物类型 == card_data.植物类型)
                                    {
                                        //紫卡（有前提更换的植物）不能种在复活状态的植物上升级
                                        if (!string.IsNullOrEmpty(card_data.前提更换的植物) &&
                                            fuhuoplant[i].carddata.植物名字 != card_data.植物名字)
                                            continue;

                                        //多格梦魂（如玉米加农炮）种植复活只认主格，副格不能种
                                        if (fuhuoplant[i].fuhuo_pos != temp_grasspos)
                                            continue;

                                        longqiujun_plant = fuhuoplant[i];
                                        haveplant = -1;
                                        break;
                                    }
                                }
                        }
                        
                        if (haveplant != 0)
                            break;
                        
                        //判断障碍物
                        var count = Physics.OverlapSphereNonAlloc(real_pos, 0.1f, _buffer,
                            LayerMask.GetMask("obstancle", "zombie_obstancle", "bindao"));
                        for (var i = 0; i < count; i++)
                        {
                            if (collision_script.obstancle_all.TryGetValue(_buffer[i], out var component))
                            {
                                haveplant = -1;
                                if (card_data.前提更换的类型 == Card_data.plant_zhonglei.障碍物 &&
                                    card_data.前提更换的植物 == component.名称)
                                {
                                    break;
                                }
                                else
                                {
                                    obstancle_text = component.tempt_text;
                                }
                            }
                            else if (collision_script.collision_all.TryGetValue(_buffer[i], out var component2))
                            {
                                if (component2 is zombie_obstancle obs2)
                                {
                                    haveplant = -1;
                                    if (card_data.前提更换的类型 == Card_data.plant_zhonglei.障碍物 &&
                                        card_data.前提更换的植物 == obs2.名称)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        obstancle_text = component.tempt_text;
                                    }
                                }
                            }
                        }

                        //判断特殊地形
                        if (haveplant != 0)
                            break;
                        
                        if (card_data.前提更换的植物 == "睡莲")
                        {
                            if (info.heye[temp_grasspos.x - 1].Count > 0 &&
                                info.plants[temp_grasspos.x - 1].Count <= 0)
                            {
                                haveplant = -1;
                                mainplant = info.heye[temp_grasspos.x - 1].ElementAt(0);
                            }
                            else
                                haveplant = 1;
                        }

                        if (haveplant != 0)
                            break;
                        
                        if (obs == Event_terrain.mood.水)
                        {
                            if (card_data.植物名字 == "睡莲")
                            {
                                if (info.heye[temp_grasspos.x - 1].Count > 0 ||
                                    info.huapen[temp_grasspos.x - 1].Count > 0 ||
                                    info.teshu_plant[temp_grasspos.x - 1].Count > 0||
                                    info.plants[temp_grasspos.x - 1].Count > 0 )
                                {
                                    haveplant = 1;
                                }
                                else
                                {
                                    haveplant = -1;
                                }
                            }
                            else
                            {
                                if (info.heye[temp_grasspos.x - 1].Count <= 0)
                                {
                                    if (info.teshu_plant[temp_grasspos.x - 1].Count <= 0)
                                    {
                                        if (!card_data.水上植物)
                                        {
                                            obstancle_text = "请先种睡莲";
                                            haveplant = -1;
                                        }
                                    }
                                    else
                                    {
                                        haveplant = 1;
                                        if (card_data.植物类型 == Card_data.plant_zhonglei.二类 || card_data.植物类型 == Card_data.plant_zhonglei.三类)
                                        {
                                            var teshu = info.teshu_plant[temp_grasspos.x - 1];
                                            foreach (var plant in teshu)
                                            {
                                                if (plant.carddata.植物名字 == "猫尾草" && card_data.植物类型 == Card_data.plant_zhonglei.二类)
                                                {
                                                    haveplant = 0;
                                                    break;
                                                }

                                                if (plant.sleep && card_data.植物名字 == "咖啡豆")
                                                {
                                                    haveplant = -1;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (card_data.水上植物)
                                    {
                                        haveplant = 1;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (card_data.水上植物)
                            {
                                haveplant = 1;
                            }
                        }

                        if (haveplant != 0)
                            break;

                        if (card_data.植物类型 != Card_data.plant_zhonglei.三类)
                        {
                            if (card_data.植物名字 == "花盆")
                            {
                                if (info.heye[temp_grasspos.x - 1].Count > 0 ||
                                    info.huapen[temp_grasspos.x - 1].Count > 0 ||
                                    info.plants[temp_grasspos.x - 1].Count > 0)
                                {
                                    haveplant = 1;
                                }
                                else
                                    haveplant = -1;
                            }
                            else
                            {
                                if (info.huapen[temp_grasspos.x - 1].Count <= 0)
                                {
                                    if (obs == Event_terrain.mood.瓦片)
                                    {
                                        if (!card_data.瓦片上植物)
                                            obstancle_text = "请先种花盆";
                                        haveplant = -1;
                                    }
                                    else
                                    {
                                        if (card_data.瓦片上植物)
                                        {
                                            haveplant = 1;
                                        }
                                    }
                                }
                                else
                                {
                                    if (card_data.瓦片上植物)
                                    {
                                        haveplant = 1;
                                    }
                                    else
                                        willplant_pos += new Vector3(0, 0.25f);
                                }
                            }
                        }
                        else
                            haveplant = 0;

                        if (haveplant != 0)
                            break;
                        //多格卡（非升级卡）：其余占格必须空着
                        if (card_data.占用格偏移 != null && card_data.占用格偏移.Length > 0 &&
                            card_data.前提更换的类型 == Card_data.plant_zhonglei.无)
                        {
                            var _cells2 = occupy_cells(temp_grasspos);
                            for (int _ci = 1; _ci < _cells2.Count; _ci++)
                            {
                                var _cell = _cells2[_ci];
                                if (!cell_valid(_cell))
                                {
                                    obstancle_text = "这里放不下";
                                    haveplant = 1;
                                    break;
                                }
                                var _cinfo = global.terrain.terrain_infos[_cell.y - 1];
                                if (_cinfo.plants[_cell.x - 1].Count > 0 || _cinfo.teshu_plant[_cell.x - 1].Count > 0 ||
                                    _cinfo.heye[_cell.x - 1].Count > 0 || _cinfo.huapen[_cell.x - 1].Count > 0)
                                {
                                    obstancle_text = "旁边那格已经有植物了";
                                    haveplant = 1;
                                    break;
                                }
                            }
                            if (haveplant != 0)
                                break;
                        }

                        //透明
                        var toumin_obj = info.toumin_obj[temp_grasspos.x - 1];
                        if (toumin_obj != null)
                        {
                            if (toumin_obj != card_data.对应实例)
                            {
                                haveplant = 1;
                            }

                        }

                        if (haveplant != 0)
                            break;
                        //植物
                        var plants = new HashSet<plantparent>(info.plants[temp_grasspos.x - 1]);
                        plants.UnionWith(info.teshu_plant[temp_grasspos.x - 1]);
                        if (plants.Count > 0)
                        {
                            // 1) 咖啡豆：只能种在睡觉中的一类植物上；同格已有咖啡豆则不能种
                            if (card_data.植物名字 == "咖啡豆")
                            {
                                haveplant = 1;
                                bool blocked = false;
                                foreach (var plant in plants)
                                {
                                    if (plant == null)
                                        continue;
                                    if (plant.carddata.植物名字 == "咖啡豆" ||
                                        card_data.不能种在某种植物上 == plant.carddata.植物名字 ||
                                        card_data.不能种在某种类型上 == plant.carddata.植物类型)
                                    {
                                        blocked = true;
                                        break;
                                    }
                                }
                                if (!blocked)
                                {
                                    foreach (var plant in plants)
                                    {
                                        if (plant == null)
                                            continue;
                                        if (plant.sleep && plant.carddata.植物类型 == card_data.前提更换的类型)
                                        {
                                            haveplant = -1;
                                            mainplant = plant;
                                            break;
                                        }
                                    }
                                }
                            }
                            // 2) 升级卡：按"占格"逐格找目标，每一格都要有才能升级（如玉米加农炮要两格都是玉米投手）
                            else if (card_data.前提更换的类型 != Card_data.plant_zhonglei.无)
                            {
                                haveplant = 1;
                                replace_plants.Clear();

                                var _cells = occupy_cells(temp_grasspos);
                                bool _all_ok = true;
                                for (int _ci = 0; _ci < _cells.Count; _ci++)
                                {
                                    var _cell = _cells[_ci];
                                    if (!cell_valid(_cell))
                                    {
                                        _all_ok = false;
                                        break;
                                    }

                                    var _cell_list = new List<plantparent>();
                                    cell_plants(_cell, _cell_list);

                                    plantparent _found = null;
                                    for (int _pi = 0; _pi < _cell_list.Count; _pi++)
                                    {
                                        //紫卡（有前提更换的植物）不能把复活状态的植物当作升级目标
                                        if (!string.IsNullOrEmpty(card_data.前提更换的植物) &&
                                            _cell_list[_pi].longqiujun_skill)
                                            continue;
                                        if (plant_match(_cell_list[_pi], card_data.前提更换的植物, card_data.前提更换的类型))
                                        {
                                            _found = _cell_list[_pi];
                                            break;
                                        }
                                    }

                                    if (_found == null)
                                    {
                                        _all_ok = false;
                                        break;
                                    }
                                    replace_plants.Add(_found);
                                }

                                if (_all_ok && replace_plants.Count > 0)
                                {
                                    haveplant = -1;
                                    mainplant = replace_plants[0];
                                }
                                else
                                {
                                    replace_plants.Clear();
                                    obstancle_text = "需要占的每一格都有" + (string.IsNullOrEmpty(card_data.前提更换的植物) ? "对应植物" : card_data.前提更换的植物);
                                }
                            }
                            // 3) 普通卡：只看卡面的不能种在某种植物/类型上
                            else
                            {
                                foreach (var plant in plants)
                                {
                                    if (plant == null)
                                        continue;
                                    if (card_data.不能种在某种植物上 == plant.carddata.植物名字)
                                    {
                                        haveplant = 1;
                                        break;
                                    }
                                    if (card_data.不能种在某种类型上 == plant.carddata.植物类型)
                                    {
                                        haveplant = 1;
                                        break;
                                    }
                                }
                            }
                        }
                        else if (card_data.前提更换的类型 == Card_data.plant_zhonglei.无)
                            haveplant = -1;
                        else
                            haveplant = 1;
                    }
                    else
                    {
                        var plants = info.plants[temp_grasspos.x - 1];
                        if (plants.Count > 0)
                        {
                            foreach (var plant in plants)
                            {
                                if (plant.carddata.植物类型 == Card_data.plant_zhonglei.一类)
                                    mainplant = plant;
                                else
                                    mainplant2 = plant;
                            }
                        }
                        else
                        {
                            var _plants = info.teshu_plant[temp_grasspos.x - 1];
                            if (_plants.Count > 0)
                            {
                                foreach (var plant in _plants)
                                {
                                    if (plant.carddata.植物类型 == Card_data.plant_zhonglei.一类)
                                        mainplant = plant;
                                    else
                                        mainplant2 = plant;
                                }
                            }
                            else
                            {
                                var plants2 = info.huapen[temp_grasspos.x - 1];
                                if (plants2.Count > 0)
                                {
                                    mainplant = plants2.ElementAt(0);
                                }
                                else
                                {
                                    var plants3 = info.heye[temp_grasspos.x - 1];
                                    if (plants3.Count > 0)
                                    {
                                        mainplant = plants3.ElementAt(0);
                                    }
                                }
                            }
                        }
                        
                    }
                } while (false);
            }
        }

        willplant.transform.position = willplant_pos;
        sr.enabled = haveplant <= 0 && inscope && obstancle_text == null;
        
        if(global.is_click != 1 || haveplant > 0 || pause_menu.game_is_pause == 2)
            return;
        
        if (Input.GetMouseButtonDown(0))
        {
            if (obstancle_text == null)
            {
                if (inscope)
                {
                    if (zombie_data)
                    {
                        set_zombie(real_pos, is_in_water);
                    }
                    else if (main2 == null)
                    {
                        if (longqiujun_plant == null)
                        {
                            if ((card_data.前提更换的类型 != Card_data.plant_zhonglei.无) && mainplant)
                            {
                                var use_sleep = true;
                                if (card_data.植物名字 == "咖啡豆")
                                    use_sleep = false;
                                set_plant(real_pos, is_in_water, mainplant.sleep, use_sleep);

                                if (card_data.更换的植物是否消失)
                                {
                                    //多格升级卡：把每一格里匹配到的植物都清掉（如两棵玉米投手一起消失）
                                    if (replace_plants.Count > 0)
                                    {
                                        for (int _ri = 0; _ri < replace_plants.Count; _ri++)
                                        {
                                            if (replace_plants[_ri] != null)
                                                Destroy(replace_plants[_ri].gameObject);
                                        }
                                        replace_plants.Clear();
                                    }
                                    else if (mainplant != null)
                                        Destroy(mainplant.gameObject);
                                }
                            }
                            else
                            {
                                set_plant(real_pos, is_in_water);
                            }
                        }
                        else
                        {
                            if (longqiujun_plant.carddata.植物名字 == card_data.植物名字)
                            {
                                var fuhuo_list = global.terrain.fuhuo_plants_now;
                                for (var i = 0; i < fuhuo_list.Count; i++)
                                {
                                    if (fuhuo_list[i])
                                        if (fuhuo_list[i].carddata.植物名字 == longqiujun_plant.carddata.植物名字)
                                        {
                                            fuhuo_list[i].longqiujun_skill = false;
                                            if(fuhuo_list[i].skeletonRenderTexture)
                                                fuhuo_list[i].skeletonRenderTexture.enabled = false;
                                            if (fuhuo_list[i].partRenderTextures != null)
                                            {
                                                for (int k = 0; k < fuhuo_list[i].partRenderTextures.Length; k++)
                                                    if (fuhuo_list[i].partRenderTextures[k] != null)
                                                        fuhuo_list[i].partRenderTextures[k].enabled = false;
                                            }
                                            fuhuo_list[i].is_fuhuo = true;
                                            fuhuo_list[i].unbeatable_time = 3f;
                                            global.terrain.dis_fuhuo(fuhuo_list[i]);
                                            var number = Mathf.Clamp(
                                                grass_script.scr_grass_reversal(0,
                                                    fuhuo_list[i].self_transform.position.y).y, 1, global.本关行数);
                                            var layer_id = "layer_fight_line_bullet_" + number.ToString();

                                            if (is_in_water)
                                            {
                                                global.instance_create<UnitScript>(obj_water, fuhuo_list[i].self_transform.position, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
                                            }
                                            else
                                            {
                                                global.instance_create<UnitScript>(obj_dirt, fuhuo_list[i].self_transform.position, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
                                            }
                                        }
                                }

                                if (is_in_water)
                                {
                                    GameWorld.sound_play(snd_plant[2]);
                                }
                                else
                                {
                                    GameWorld.sound_play(snd_plant[UnityEngine.Random.Range(0, 2)]);
                                }

                                if (!global.无限阳光)
                                    global.总阳光 -= main.cost;

                                if (main.is_once)
                                    Destroy(main.gameObject);
                                else
                                    main.firstcd = main.cd;
                            }
                            else
                            {
                                longqiujun_plant.kill = true;
                                if ((card_data.前提更换的类型 != Card_data.plant_zhonglei.无) && mainplant)
                                {
                                    var use_sleep = true;
                                    if (card_data.植物名字 == "咖啡豆")
                                        use_sleep = false;
                                    set_plant(real_pos, is_in_water, mainplant.sleep, use_sleep);

                                    if (card_data.更换的植物是否消失)
                                    {
                                        //多格升级卡：把每一格里匹配到的植物都清掉（如两棵玉米投手一起消失）
                                        if (replace_plants.Count > 0)
                                        {
                                            for (int _ri = 0; _ri < replace_plants.Count; _ri++)
                                            {
                                                if (replace_plants[_ri] != null)
                                                    Destroy(replace_plants[_ri].gameObject);
                                            }
                                            replace_plants.Clear();
                                        }
                                        else if (mainplant != null)
                                            Destroy(mainplant.gameObject);
                                    }
                                }
                                else
                                {
                                    set_plant(real_pos, is_in_water);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (mainplant)
                        {
                            var number = Mathf.Clamp(grass_script.scr_grass_reversal(0, real_pos.y).y, 1,
                                global.本关行数);
                            var layer_id = "layer_fight_line_bullet_" + number.ToString();
                            mainplant.scr_die(mainplant.is_fuhuo, mainplant.is_toumin);
                            if (is_in_water)
                            {
                                global.instance_create<UnitScript>(obj_water, real_temp_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
                                GameWorld.sound_play(snd_plant[2]);
                            }
                            else
                            {
                                global.instance_create<UnitScript>(obj_dirt, real_temp_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
                                GameWorld.sound_play(snd_plant[1]);
                            }
                        }
                    }
                }

                unplant();
            }
            else
                global.show_prompt(obstancle_text);
        }
        else if (Input.GetMouseButtonDown(1))
        {
            if (main2 != null)
            {
                if (inscope)
                {
                    if (mainplant2)
                    {
                        var number = Mathf.Clamp(grass_script.scr_grass_reversal(0, real_pos.y).y, 1, global.本关行数);
                        var layer_id = "layer_fight_line_bullet_" + number.ToString();
                        mainplant2.scr_die(mainplant2.is_fuhuo, mainplant2.is_toumin);
                        if (is_in_water)
                        {
                            global.instance_create<UnitScript>(obj_water, real_temp_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
                            GameWorld.sound_play(snd_plant[2]);
                        }
                        else
                        {
                            global.instance_create<UnitScript>(obj_dirt, real_temp_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
                            GameWorld.sound_play(snd_plant[1]);
                        }
                    }
                }
            }

            unplant();
        }
    }
    //卡牌占的格子：主格 + 偏移
    private List<Vector3Int> occupy_cells(Vector3Int main_pos)
    {
        var cells = new List<Vector3Int>();
        cells.Add(main_pos);
        if (card_data != null && card_data.占用格偏移 != null)
        {
            for (int i = 0; i < card_data.占用格偏移.Length; i++)
                cells.Add(new Vector3Int(main_pos.x + card_data.占用格偏移[i].x,
                                         main_pos.y + card_data.占用格偏移[i].y, 0));
        }
        return cells;
    }

    private static bool cell_valid(Vector3Int p)
    {
        return p.x >= 1 && p.x <= 9 && p.y >= 1 && p.y <= global.本关行数;
    }

    //某格里的植物（普通 + 水上/瓦片），过滤空
    private static void cell_plants(Vector3Int p, List<plantparent> out_list)
    {
        if (!cell_valid(p))
            return;
        var info = global.terrain.terrain_infos[p.y - 1];
        for (int i = 0; i < info.plants[p.x - 1].Count; i++)
        {
            var plant = info.plants[p.x - 1][i];
            if (plant != null)
                out_list.Add(plant);
        }
        for (int i = 0; i < info.teshu_plant[p.x - 1].Count; i++)
        {
            var plant = info.teshu_plant[p.x - 1][i];
            if (plant != null)
                out_list.Add(plant);
        }
    }

    private bool plant_match(plantparent plant, string name, Card_data.plant_zhonglei type)
    {
        if (plant == null || plant.carddata == null)
            return false;
        //填了名字就只认名字（避免"类型"匹配把别的植物也算进来），没填名字才按类型
        if (!string.IsNullOrEmpty(name))
            return plant.carddata.植物名字 == name;
        return type != Card_data.plant_zhonglei.无 && plant.carddata.植物类型 == type;
    }

    private plantparent set_plant(Vector3 real_pos, bool is_in_water, bool is_sleep = false, bool use_sleep = false)
    {
        var number = Mathf.Clamp(grass_script.scr_grass_reversal(0, real_pos.y).y, 1, global.本关行数);
        var layer_id = "layer_fight_line_bullet_" + number.ToString();

        if(!global.无限阳光)
            global.总阳光 -= main.cost;
        plantparent a = null;
        if (is_imitate)
        {
            var b = global.instance_create<Event_mofangzhe>(global.imitate_plant, real_pos, Quaternion.identity, item =>
            {
                item.carddata = card_data;
                item.use_sleep = use_sleep;
                item.is_sleep = is_sleep;
            }).return_t;
        }
        else
        {
            a = global.instance_create<plantparent>(card_data.对应实例, real_pos, Quaternion.identity, item =>
            {
                item.plant_self_card = card_data.图案;
                item.plant_self_obj = card_data.对应实例;
                item.carddata = card_data;
                if (use_sleep)
                {
                    item.set_sleep(is_sleep);
                }
            }).return_t;
        }
        if (is_in_water)
        {
            global.instance_create<UnitScript>(obj_water, real_temp_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
            GameWorld.sound_play(snd_plant[2]);
        }
        else
        {
            global.instance_create<UnitScript>(obj_dirt, real_temp_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
            GameWorld.sound_play(snd_plant[UnityEngine.Random.Range(0, 2)]);
        }

        if (main.is_once)
            Destroy(main.gameObject);
        else
            main.firstcd = main.cd;
        
        return a;
    }

    private zombie_normal set_zombie(Vector3 real_pos, bool is_in_water)
    {
        var number = Mathf.Clamp(grass_script.scr_grass_reversal(0, real_pos.y).y, 1, global.本关行数);
        var layer_id = "layer_fight_line_bullet_" + number.ToString();

        if (!global.无限阳光)
            global.总阳光 -= main.cost;
        zombie_normal a = null;
        if (is_imitate)
        {
            var b = global.instance_create<Event_hulu>(global.imitate_zombie, real_pos, Quaternion.identity, item =>
            {
                item.carddata = global.hulu_card;
                item.zombie_data = zombie_data;
            }).return_t;
        }
        else
        {
            a = p_and_z_script.scr_zombie_create(zombie_data, null, real_pos.x, number);
        }
        if (is_in_water)
        {
            global.instance_create<UnitScript>(obj_water, real_temp_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
            GameWorld.sound_play(snd_plant[2]);
        }
        else
        {
            if (is_imitate)
                global.instance_create<UnitScript>(obj_dirt, real_temp_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, 0); });
            GameWorld.sound_play(snd_plant[UnityEngine.Random.Range(0, 2)]);
        }

        if (main.is_once)
            Destroy(main.gameObject);
        else
            main.firstcd = main.cd;
        return a;
    }

    private void OnEnable()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition) + new Vector3(0, 0, 10);
        transform.position = pos;
        use = false;
        if (main != null)
        {
            if (card_data != null)
            {
                sppr.sprite = card_data.图案;
                sr.sprite = card_data.图案;
            }
            else if (zombie_data != null) {
                sppr.sprite = zombie_data.僵尸卡图;
                sr.sprite = zombie_data.僵尸卡图;
            }
            
            sr.GetPropertyBlock(_propBlock);
            if (is_imitate)
            {
                _propBlock.SetFloat("_isGray", 1);
                _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                if (card_data != null)
                {
                    _propBlock.SetFloat("_Grayscale", card_data.模仿灰色倍率.x);
                    _propBlock.SetFloat("GrayIntensity", card_data.模仿灰色倍率.y);
                }
                else if(zombie_data!= null)
                {
                    _propBlock.SetFloat("_Grayscale", zombie_data.模仿灰色倍率.x);
                    _propBlock.SetFloat("GrayIntensity", zombie_data.模仿灰色倍率.y);
                }
                _propBlock.SetFloat("_RValue", 0.7f);
                _propBlock.SetFloat("_GValue", 0.7f);
                _propBlock.SetFloat("_BValue", 0.2f);
            }
            else
                _propBlock.SetFloat("_isGray", 0);
            // 应用修改
            sr.SetPropertyBlock(_propBlock);

            sppr.GetPropertyBlock(_propBlock);
            if (is_imitate)
            {
                _propBlock.SetFloat("_isGray", 1);
                _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                if (card_data != null)
                {
                    _propBlock.SetFloat("_Grayscale", card_data.模仿灰色倍率.x);
                    _propBlock.SetFloat("GrayIntensity", card_data.模仿灰色倍率.y);
                }
                else if (zombie_data != null)
                {
                    _propBlock.SetFloat("_Grayscale", zombie_data.模仿灰色倍率.x);
                    _propBlock.SetFloat("GrayIntensity", zombie_data.模仿灰色倍率.y);
                }
                _propBlock.SetFloat("_RValue", 0.7f);
                _propBlock.SetFloat("_GValue", 0.7f);
                _propBlock.SetFloat("_BValue", 0.2f);
            }
            else
                _propBlock.SetFloat("_isGray", 0);
            // 应用修改
            sppr.SetPropertyBlock(_propBlock);
        }
        if (main2 != null)
        {
            transform.localScale = Vector3.one;
            sppr.sprite = main2.shovel_spr;
            willplant.transform.localScale = Vector3.one;
            sr.sprite = sppr.sprite;
        }
        else
        {
            if (card_data)
            {
                transform.localScale = Vector3.Scale(Vector3.one, card_data.放置显示大小) * 0.5f;
                willplant.transform.localScale = Vector3.Scale(Vector3.one, card_data.放置显示大小) * 0.5f;
            }
            else if (zombie_data)
            {
                transform.localScale = Vector3.Scale(Vector3.one, zombie_data.放置显示大小) * 0.5f;
                willplant.transform.localScale = Vector3.Scale(Vector3.one, zombie_data.放置显示大小) * 0.5f;
            }
        }
    }

    private void OnDisable()
    {
        global.is_click = 0;
        if (main != null)
            main.is_click = false;
        if (main2 != null)
            main2.is_click = true;
        is_imitate = false;
        main = null;
        main2 = null;
        card_data = null;
        zombie_data = null;

        if (sr != null)
        {
            sr.GetPropertyBlock(_propBlock);
            _propBlock.SetFloat("_isGray", 0);
            sr.SetPropertyBlock(_propBlock);
        }

        if (sppr != null)
        {
            sppr.GetPropertyBlock(_propBlock);
            _propBlock.SetFloat("_isGray", 0);
            sppr.SetPropertyBlock(_propBlock);
        }

    }
    public void unplant()
    {
        sr.enabled = false;
        gameObject.SetActive(false);
    }
}
