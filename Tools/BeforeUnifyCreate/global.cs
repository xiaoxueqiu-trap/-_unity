using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static SaveLoad;

public class global : MonoBehaviour
{
    public static int choose_nownum;
    public static float choose_space;
    public static bool ischoose;
    public static int process;
    public static int is_click = 0;
    public static bool imitate_choose = false;

    public static float grass_startx;
    public static float grass_starty;
    public static float grass_dx;
    public static float grass_dy;

    public static int comes = 0;
    public static int flag;
    public static int wave;
    public static int allflag;
    public static float zombierampage;

    public static float FPS = 30f;
    public static float zombie_first_dy;

    public static Fight_data fight_data;
    public static int 总阳光;
    public static bool 无冷却 = false;
    public static bool 无限阳光;
    public static Event_fog fog;
    public static Event_terrain terrain;
    public static int 本关行数 = 0;
    public static int 是否选择了咖啡豆 = 0;
    //睡觉中的植物数量 - 已经给出的咖啡豆卡片数量（>0 说明还需要咖啡豆）
    public static int plant_sleep_num = 0;
    //场上的墓碑数量 - 已经给出的墓碑吞噬者卡片数量（>0 说明还需要吞噬者）
    public static int tombstone_num = 0;
    public static TooltipBox 卡牌信息;
    public static Event_plantwillset plantwillset;
    public static Vector3 main_camera_pos;
    public static Event_controller main_camera;
    public static List<Zombie_data> zombie_data_all = new List<Zombie_data>();
    public static Card_data[] random_card;
    public static Zombie_data[] random_zombie_card;
    public static longcardparent longcard;
    public static Transform background;
    public static bool is_windowblack_none = false;
    //时停：为 true 时植物/植物子弹/背景统一降饱和（灰度）
    public static int is_shiting = 0;
    public static int is_win;
    public static int no_win;
    public static int infinity_flag = 0;//1真无限，2正常显示波数
    public static bool no_zombie_create = false;
    
    //游戏进度和自定义数据
    public static LayerMask plant_layer_mask_use;
    public static LayerMask zombie_layer_mask_use;
    public static bool is_get_card;
    public static Sprite[] tomstone;
    public static Sprite[] dirt;
    public static GameObject imitate_plant;
    public static GameObject imitate_zombie;
    public static Card_data hulu_card;
    public static SpineAtlasAsset[] SpineAtlasAssets;
    public static GameObject obj_partical;
    public static int[][] tomstone_num;
    public static pause_menu ui;
    //栈位
    public static int[] zhanwei_zheng_id = new int[7];
    public static int[] zhanwei_fu_id = new int[7];
    public static Stack<int>[] zhanwei_zheng_id_stack = new Stack<int>[7];
    public static Stack<int>[] zhanwei_fu_id_stack = new Stack<int>[7];
    //boss参数
    public static int boss_speedup;
    public static int boss_healthup;
    public static int boss_unbeatable;
    public static int boss_ignore_plant;
    public static int boss_7_3_bancard;
        //第一期
    public static bool boss1_bayunlan = false;
    public static bool boss1_zhenxie = false;
    public static bool boss1_lian = false;
    public static bool boss1_yaomeng = false;

    public static AnimationCurve coffeebean_scale;

    public Global_data global_data;
    [Header("跳转房间")] public int scene = 1;
    private void Awake()
    {
        plant_layer_mask_use = global_data.plant_layer_mask_use;
        zombie_layer_mask_use = global_data.zombie_layer_mask_use;
        coffeebean_scale = global_data.coffeebean_scale;
        tomstone = global_data.tomstone;
        dirt = global_data.dirt;
        zombie_first_dy = global_data.zombie_first_dy;
        imitate_plant = global_data.imitate_plant;
        imitate_zombie = global_data.imitate_zombie;
        hulu_card =  global_data.hulu_card;
        SpineAtlasAssets = global_data.SpineAtlasAssets;
        obj_partical = global_data.obj_partical;
        random_card = global_data.random_card;
        random_zombie_card = global_data.random_zombie_card;
        is_click = 0;

        zhanwei_zheng_id_stack[0] = new Stack<int>();
        zhanwei_zheng_id_stack[1] = new Stack<int>();
        zhanwei_zheng_id_stack[2] = new Stack<int>();
        zhanwei_zheng_id_stack[3] = new Stack<int>();
        zhanwei_zheng_id_stack[4] = new Stack<int>();
        zhanwei_zheng_id_stack[5] = new Stack<int>();
        zhanwei_zheng_id_stack[6] = new Stack<int>();

        zhanwei_fu_id_stack[0] = new Stack<int>();
        zhanwei_fu_id_stack[1] = new Stack<int>();
        zhanwei_fu_id_stack[2] = new Stack<int>();
        zhanwei_fu_id_stack[3] = new Stack<int>();
        zhanwei_fu_id_stack[4] = new Stack<int>();
        zhanwei_fu_id_stack[5] = new Stack<int>();
        zhanwei_fu_id_stack[6] = new Stack<int>();

        //SceneManager.LoadScene("r_shenshe2");
        
        //SceneManager.LoadScene("标题");
        //SceneManager.LoadScene(1);
        SceneManager.LoadScene(scene);
        //SceneManager.LoadScene("r_测试");
        //SceneManager.LoadScene("测试");
    }

    //统一的创建入口：
    //init 不为空时，先在回调里给字段赋值，赋值完自动调用物体上 UnitScript 的 Start_Init()；
    //init 为空时保持原来的纯创建行为（字段由调用方自己赋）。
    private static GameObject instance_create_raw(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth, Transform parent)
    {
        GameObject obj = Instantiate(_object, position, rotation);

        obj.transform.SetParent(parent);
        if (obj.GetComponent<SortingGroup>() != null)
        {
            obj.GetComponent<SortingGroup>().sortingLayerName = layer;
            obj.GetComponent<SortingGroup>().sortingOrder += depth;
        }
        else
            SetChildrenSortingLayer(obj, layer, depth);

        return obj;
    }

    public static GameObject instance_create(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth,
        Transform parent = null, System.Action<GameObject> init = null)
    {
        GameObject obj = instance_create_raw(_object, position, rotation, layer, depth, parent);

        if (init != null)
            init(obj);

        //物体是 UnitScript 就自动初始化（幂等，创建者不必再手动调）
        var unit = obj.GetComponent<UnitScript>();
        if (unit != null)
            unit.Start_Init();

        return obj;
    }

    //带回调的创建（返回组件）：回调里给字段赋值，赋值完自动调用 Start_Init()
    public static T instance_create_t<T>(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth,
        System.Action<T> init, Transform parent = null) where T : Component
    {
        var obj = instance_create_raw(_object, position, rotation, layer, depth, parent);
        var unit = obj.GetComponent<T>();
        if (unit == null)
            return null;
        if (init != null)
            init(unit);
        var start_unit = unit as UnitScript;
        if (start_unit != null)
            start_unit.Start_Init();
        return unit;
    }

    public static void SetChildrenSortingLayer(GameObject obj, string layerName, int depth)
    {
        // 设置当前对象的排序图层
        if (obj.GetComponent<Renderer>() != null)
        {
            obj.GetComponent<Renderer>().sortingLayerName = layerName;
            obj.GetComponent<Renderer>().sortingOrder += depth;
        }

        // 遍历所有子对象并设置其排序图层
        foreach (Transform child in obj.transform)
        {
            SetChildrenSortingLayer(child.gameObject, layerName, depth);
        }
    }
    public static void FightDefault()
    {
        collision_script.collision_all.Clear();
        Event_ladder.ladder_all.Clear();
        Event_zaboni_ice_mask.zaboni_ice_all.Clear();
        collision_script.obstancle_all.Clear();
        plantparent.plant_all.Clear();
        zombie_normal.zombie_all.Clear();
        bossparent.boss_all.Clear();
        cardfightparent.card_all.Clear();
        Event_portal.portal_all.Clear();
        zombie_data_all.Clear();
        no_win = 0;
        is_win = 0;
        Time.timeScale = 1f;   //避免上一局进家冻结后残留
        no_zombie_create = false;
        infinity_flag = 0;
        is_windowblack_none = false;
        is_shiting = 0;
        boss_speedup = 0;
        boss_healthup = 0;
        boss_unbeatable = 0;
        boss_ignore_plant = 0;
        boss_7_3_bancard = 0;
        boss1_bayunlan = false;
        boss1_zhenxie = false;
        boss1_lian = false;
        boss1_yaomeng = false;
        Event_boss9shiting.pause_num = 0;
        boss_blood_parent.blood_is_appear = false;
        imitate_choose = false;
        无限阳光 = false;
        无冷却 = false;
        是否选择了咖啡豆 = 0;
        plant_sleep_num = 0;
        tombstone_num = 0;
        plantwillset = null;
        longcard = null;

        Array.Clear(zhanwei_zheng_id, 0, zhanwei_zheng_id.Length);
        Array.Clear(zhanwei_fu_id, 0, zhanwei_fu_id.Length);
        for (int i = 0; i < zhanwei_zheng_id_stack.Length; i++)
        {
            zhanwei_zheng_id_stack[i].Clear();
        }
        for (int i = 0; i < zhanwei_fu_id_stack.Length; i++)
        {
            zhanwei_fu_id_stack[i].Clear();
        }
    }
    public static string scr_layer_change_update(Vector3 pos, string name)
    {
        //当实例所在行改变时更新深度
        var number = grass_script.scr_grass_reversal(0, pos.y).y;
        return "layer_fight_line_" + name + "_" + number.ToString();
    }

    public static void out_view_to_destroy(GameObject obj, float width = 0.2f)
    {
        Camera mainCamera = Camera.main;
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(obj.transform.position);
        // 简单检查：是否在扩展边界外
        if (viewportPos.x < -width ||
            viewportPos.x > 1 + width ||
            viewportPos.y < -width ||
            viewportPos.y > 1 + width)
        {
            Destroy(obj.gameObject);
        }
    }
    public static void show_prompt(string text)
    {
        if (ui != null)
        {
            ui.show_prompt(text);
        }
    }

    public static Vector3 terrian_set(Vector3 pos,bool is_bindao = false)
    {
        if (process > 7)
            return Vector3.zero;
        var dy = 0f;
        if (is_bindao)
            dy = 0.02f;
        return new Vector3(0, fight_data.terrain.Evaluate(Mathf.InverseLerp(grass_startx, 14, pos.x) + dy));
    }
    public static float terrian_rot_get(Vector3 pos)
    {
        if (process > 7)
            return 0;
        var terrain = fight_data.terrain;
        var t1 = Mathf.InverseLerp(grass_startx, 14, pos.x);
        var t2 = Mathf.InverseLerp(grass_startx, 14, pos.x + 0.01f);
        var v1 = terrain.Evaluate(t1);
        var v2 = terrain.Evaluate(t2);
        return Mathf.Atan2(v2 - v1 , 0.01f) * Mathf.Rad2Deg;
    }

    public static int zhanwei_add(int zhanwei_select)
    {
        var value = 0;
        switch (zhanwei_select)
        {
            case >= 0:
                if (zhanwei_zheng_id_stack[zhanwei_select].Count > 0)
                {
                    value = zhanwei_zheng_id_stack[zhanwei_select].Pop();
                }
                else
                {
                    zhanwei_zheng_id[zhanwei_select] += 1;
                    value = zhanwei_zheng_id[zhanwei_select];
                }
                break;
            case < 0:
                if (zhanwei_fu_id_stack[-zhanwei_select - 1].Count > 0)
                {
                    value = zhanwei_fu_id_stack[-zhanwei_select - 1].Pop();
                }
                else
                {
                    zhanwei_fu_id[-zhanwei_select - 1] -= 1;
                    value = zhanwei_fu_id[-zhanwei_select - 1];
                }
                break;
        }
        Debug.Log("分配了" + value + ",等级" + zhanwei_select);
        return value;
    }

    public static void zhanwei_remove(int zhanwei_select, int zhanwei_id)
    {
        Debug.Log("回收了" + zhanwei_id + ",等级" + zhanwei_select);
        switch (zhanwei_select)
        {
            case >= 0:
                zhanwei_zheng_id_stack[zhanwei_select].Push(zhanwei_id);
                break;
            case < 0:
                zhanwei_fu_id_stack[-zhanwei_select - 1].Push(zhanwei_id);
                break;
        }
    }

    public static int zhanwei_calculate(int zhanwei_select, int zhanwei_id)
    {
        var value = 0;
        switch (zhanwei_select)
        {
            case >= 0:

                for (int i = 0; i < zhanwei_select; i++)
                {
                    value += zhanwei_zheng_id[i];
                }
                return value + zhanwei_id;
            case < 0:
                for (int i = 0; i < -zhanwei_select - 1; i++)
                {
                    value += zhanwei_fu_id[i];
                }
                return value + zhanwei_id;
        }
    }
}
