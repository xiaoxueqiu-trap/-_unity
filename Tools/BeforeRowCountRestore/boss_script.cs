using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class boss_script : MonoBehaviour
{
    //随机返回指定范围内num个指定格子(noplant 0优先植物，1优先空地，2随机)
    public static List<Vector3> boss_grass_get(Vector2Int grass_pos1, Vector2Int grass_pos2, int num, int noplant = 0, string[] unchoose_plants = null)
    {
        // 创建所有可能的坐标
        List<Vector3> plantPositions = new List<Vector3>();
        List<Vector3> emptyPositions = new List<Vector3>();
        for (int x = grass_pos1.x; x <= grass_pos2.x; x++)
        {
            for (int y = grass_pos1.y; y <= grass_pos2.y; y++)
            {
                var pos = new Vector3Int(x, y);
                var realpos = grass_script.scr_grass(pos.x, pos.y);
                if (noplant == 2)
                {
                    plantPositions.Add(realpos);
                }
                else
                {
                    bool have_plant = false;
                    bool have_name = false;
                    if (pos.x >= 1 && pos.y <= 9 && pos.y >= 1 && pos.y <= global.fight_data.行数)
                    {
                        var plants = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1]);
                        plants.UnionWith(global.terrain.terrain_infos[pos.y - 1].teshu_plant[pos.x - 1]);
                        foreach (var plant in plants)
                        {
                            if (unchoose_plants != null)
                            {
                                for (int ii = 0; ii < unchoose_plants.Length; ii++)
                                    if (plant.carddata.植物名字 == unchoose_plants[ii])
                                    {
                                        have_name = true;
                                        break;
                                    }
                                if (have_name)
                                {
                                    have_plant = false;
                                    break;
                                }
                            }
                            have_plant = true;
                        }
                    }
                    if (!have_plant)
                        emptyPositions.Add(realpos);
                    else
                        plantPositions.Add(realpos);
                }
            }
        }
        if (noplant != 1)
        {
            if (plantPositions.Count < num)
            {
                plantPositions.AddRange(emptyPositions
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num - plantPositions.Count)       // 取前n个
                .ToList()
                );

                return plantPositions;
            }
            // 使用Linq随机排序并取前n个
            return plantPositions
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num)       // 取前n个
                .ToList();
        }
        else
        {
            if (emptyPositions.Count < num)
            {
                emptyPositions.AddRange(plantPositions
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num - emptyPositions.Count)       // 取前n个
                .ToList()
                );

                return emptyPositions;
            }
            // 使用Linq随机排序并取前n个
            return emptyPositions
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num)       // 取前n个
                .ToList();
        }

    }

    //随机返回指定数组内num个指定行(noplant 0优先植物，1优先空地，2随机)
    public static List<float> boss_grassrow_get(int[] rows, Vector2Int hang_scope, int num, int noplant = 0)
    {
        List<float> plantrow = new List<float>();
        List<float> emptyrow = new List<float>();
        List<int> used_row = new List<int>();
        for (var i = 0; i < rows.Length; i++)
        {
            //非法行（定长数组里残留的 0）和重复行直接跳过：
            //否则 scr_grass 会把 0 夹成第 1 行，导致同一行被选中两次
            var row = rows[i];
            if (row < 1 || row > global.fight_data.行数)
                continue;
            if (used_row.Contains(row))
                continue;
            used_row.Add(row);
            var realrow = grass_script.scr_grass(0, row).y;
            if (noplant == 2)
            {
                plantrow.Add(realrow);
            }
            else
            {
                bool have_plant = false;
                for (var j = hang_scope.x; j <= hang_scope.y; j++)
                {
                    var pos = new Vector3Int(j, row);
                    if (pos.x >= 1 && pos.x <= 9 && pos.y >= 1 && pos.y <= global.fight_data.行数)
                    {
                        var plants = global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1];
                        var teshu = global.terrain.terrain_infos[pos.y - 1].teshu_plant[pos.x - 1];
                        if (plants.Count + teshu.Count > 0)
                        {
                            plantrow.Add(realrow);
                            have_plant = true;
                            break;
                        }
                    }
                }

                if (!have_plant)
                    emptyrow.Add(realrow);
            }
        }
        if (noplant != 1)
        {
            if (plantrow.Count < num)
            {
                plantrow.AddRange(emptyrow
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num - plantrow.Count)       // 取前n个
                .ToList()
                );

                return plantrow;
            }
            // 使用Linq随机排序并取前n个
            return plantrow
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num)       // 取前n个
                .ToList();
        }
        else
        {
            if (emptyrow.Count < num)
            {
                emptyrow.AddRange(plantrow
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num - emptyrow.Count)       // 取前n个
                .ToList()
                );

                return emptyrow;
            }
            // 使用Linq随机排序并取前n个
            return emptyrow
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num)       // 取前n个
                .ToList();
        }
    }
    //随机返回指定数组内num个指定列(noplant 0优先植物，1优先空地，2随机)
    public static List<float> boss_grasscolumn_get(int[] columns, Vector2Int line_scope, int num, int noplant = 0)
    {
        List<float> plantcolumn = new List<float>();
        List<float> emptycolumn = new List<float>();
        for (var i = 0; i < columns.Length; i++)
        {
            var realcolumn = grass_script.scr_grass(columns[i], 0).x;
            if (noplant == 2)
            {
                plantcolumn.Add(realcolumn);
            }
            else
            {
                bool have_plant = false;
                for (var j = line_scope.x; j <= line_scope.y; j++)
                {
                    var pos = new Vector3Int(columns[i], j);
                    if (pos.x >= 1 && pos.y <= 9 && pos.y >= 1 && pos.y <= global.fight_data.行数)
                    {
                        var plants = global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1];
                        var teshu = global.terrain.terrain_infos[pos.y - 1].teshu_plant[pos.x - 1];
                        if (plants.Count + teshu.Count > 0)
                        {
                            plantcolumn.Add(realcolumn);
                            have_plant = true;
                            break;
                        }
                    }
                }

                if (!have_plant)
                    emptycolumn.Add(realcolumn);
            }
        }
        if (noplant != 1)
        {
            if (plantcolumn.Count < num)
            {
                plantcolumn.AddRange(emptycolumn
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num - plantcolumn.Count)       // 取前n个
                .ToList()
                );

                return plantcolumn;
            }
            // 使用Linq随机排序并取前n个
            return plantcolumn
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num)       // 取前n个
                .ToList();
        }
        else
        {
            if (emptycolumn.Count < num)
            {
                emptycolumn.AddRange(plantcolumn
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num - emptycolumn.Count)       // 取前n个
                .ToList()
                );

                return emptycolumn;
            }
            // 使用Linq随机排序并取前n个
            return emptycolumn
                .OrderBy(x => UnityEngine.Random.value)  // 随机排序
                .Take(num)       // 取前n个
                .ToList();
        }
    }
    //随机返回指定数组内num个卡牌
    public static List<cardfightparent> boss_cards_get(int num)
    {
        var cards = cardfightparent.card_all;

        return cards
        .OrderBy(x => UnityEngine.Random.value)  // 随机排序
        .Take(num)       // 取前n个
            .ToList();
    }

    //强杀指定位置植物
    public static bool plant_kill(Vector3 pos1, Vector3 pos2,float bean_height = -1,float self_tery = -1,Action<plantparent> action = null)
    {
        return plant_kill_impl(pos1, pos2, bean_height, self_tery, action, null);
    }

    //按格子强杀：范围内每个格子只要有植物就整格杀掉，并且该格只回调一次（格子里有几棵植物都只回调一次）
    public static bool plant_kill_cell(Vector3 pos1, Vector3 pos2, Action<Vector3Int> on_cell_killed, float bean_height = -1, float self_tery = -1)
    {
        return plant_kill_impl(pos1, pos2, bean_height, self_tery, null, on_cell_killed);
    }

    static bool plant_kill_impl(Vector3 pos1, Vector3 pos2, float bean_height, float self_tery, Action<plantparent> action, Action<Vector3Int> on_cell_killed)
    {
        Vector3Int grass_pos1 = grass_script.scr_grass_reversal(pos1.x, pos1.y,false);
        Vector3Int grass_pos2 = grass_script.scr_grass_reversal(pos2.x, pos2.y,false);
        //行号越往下越大，两个角的先后顺序不固定，这里统一取 min/max，避免竖直线段反向导致内层循环一次都不执行
        int x_min = Mathf.Min(grass_pos1.x, grass_pos2.x);
        int x_max = Mathf.Max(grass_pos1.x, grass_pos2.x);
        int y_min = Mathf.Min(grass_pos1.y, grass_pos2.y);
        int y_max = Mathf.Max(grass_pos1.y, grass_pos2.y);
        var is_plant_all = false;
        for (int x = x_min; x <= x_max; x++)
        {
            for (int y = y_min; y <= y_max; y++)
            {
                var pos = new Vector3Int(x, y);
                var is_plant = false;
                if (pos.x >= 1 && pos.x <= 9 && pos.y >= 1 && pos.y <= global.fight_data.行数)
                {
                    var heye = global.terrain.terrain_infos[pos.y - 1].heye[pos.x - 1];
                    foreach (var plant in heye)
                    {
                        if (bean_height > 0)
                        {
                            if (self_tery + bean_height < plant.hbullet_height + plant.main.localPosition.y)
                            {
                                if (action != null)
                                    action?.Invoke(plant);
                                else
                                    plant.kill = true;
                                is_plant = true;
                            }
                        }
                        else
                        {
                            if (action != null)
                                action?.Invoke(plant);
                            else
                                plant.kill = true;
                            is_plant = true;
                        }
                    }
                    var huapen = global.terrain.terrain_infos[pos.y - 1].huapen[pos.x - 1];
                    foreach (var plant in huapen)
                    {
                        if (bean_height> 0)
                        {
                            if (self_tery + bean_height < plant.hbullet_height + plant.main.localPosition.y)
                            {
                                if (action != null)
                                    action?.Invoke(plant);
                                else
                                    plant.kill = true;
                                is_plant = true;
                            }
                        }
                        else
                        {
                            if (action != null)
                                action?.Invoke(plant);
                            else
                                plant.kill = true;
                            is_plant = true;
                        }
                    }

                    var plants = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1]);
                    plants.UnionWith(global.terrain.terrain_infos[pos.y - 1].teshu_plant[pos.x - 1]);
                    foreach (var plant in plants)
                    {
                        if (bean_height > 0)
                        {
                            if (self_tery + bean_height < plant.hbullet_height + plant.main.localPosition.y)
                            {
                                if (action != null)
                                    action?.Invoke(plant);
                                else
                                    plant.kill = true;
                                is_plant = true;
                            }
                        }
                        else
                        {
                            if (action != null)
                                action?.Invoke(plant);
                            else
                                plant.kill = true;
                            is_plant = true;
                        }
                    }
                }

                if (is_plant)
                {
                    is_plant_all = true;
                    if (on_cell_killed != null)
                        on_cell_killed(pos); //这一格有植物：整格只回调一次
                }
            }
        }
        return is_plant_all;
    }

    public static void plant_change_pos(List<plantparent> allplants,Vector3 pos1, Vector3 pos2, bool is_linlei_set = false)
    {
        Vector3Int grass_pos1 = grass_script.scr_grass_reversal(pos1.x, pos1.y);
        Vector3Int grass_pos2 = grass_script.scr_grass_reversal(pos2.x, pos2.y);
        if (grass_pos1.x >= 1 && grass_pos1.y <= 9 && grass_pos1.y >= 1 && grass_pos1.y <= global.fight_data.行数)
        {
            var plants = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos1.y - 1].plants[grass_pos1.x - 1]);
            foreach (var plant in plants)
            {
                var p = plant.place_set(pos2, 0);
                if (p != null)
                    allplants.Add(p);
            }
            if (is_linlei_set)
            {
                var heye = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos1.y - 1].heye[grass_pos1.x - 1]);
                foreach (var plant in heye)
                {
                    var p = plant.place_set(pos2, 0);
                    if (p != null)
                        allplants.Add(p);
                }
                var huapen = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos1.y - 1].huapen[grass_pos1.x - 1]);
                foreach (var plant in huapen)
                {
                    var p = plant.place_set(pos2, 0);
                    if (p != null)
                        allplants.Add(p);
                }
            }
        }

        if (grass_pos2.x >= 1 && grass_pos2.y <= 9 && grass_pos2.y >= 1 && grass_pos2.y <= global.fight_data.行数)
        {
            var plants = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos2.y - 1].plants[grass_pos2.x - 1]);
            foreach (var plant in plants)
            {
                var p = plant.place_set(pos1, 0);
                if (p != null)
                    allplants.Add(p);
            }
            if (is_linlei_set)
            {
                var heye = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos2.y - 1].heye[grass_pos2.x - 1]);
                foreach (var plant in heye)
                {
                    var p = plant.place_set(pos1, 0);
                    if (p != null)
                        allplants.Add(p);
                }
                var huapen = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos2.y - 1].huapen[grass_pos2.x - 1]);
                foreach (var plant in huapen)
                {
                    var p = plant.place_set(pos1, 0);
                    if (p != null)
                        allplants.Add(p);
                }
            }
        }
    }

    public static void plant_place_set(List<plantparent> allplants, Vector3Int pos1, Vector3Int pos2, Vector3 des_pos, float speed, bool is_linlei_set = false)
    {
        for (int x = pos1.x; x <= pos2.x; x++)
        {
            for (int y = pos1.y; y <= pos2.y; y++)
            {
                var pos = new Vector3Int(x, y);
                if (pos.x >= 1 && pos.y <= 9 && pos.y >= 1 && pos.y <= global.fight_data.行数)
                {
                    var plants = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1]);
                    plants.UnionWith(global.terrain.terrain_infos[pos.y - 1].teshu_plant[pos.x - 1]);
                    foreach (var plant in plants)
                    {
                        var p = plant.place_set(des_pos + plant.end_pos, speed);
                        if(p != null && allplants != null)
                            allplants.Add(p);
                    }
                    if(!is_linlei_set)
                        continue;

                    var heye = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].heye[pos.x - 1]);
                    heye.UnionWith(global.terrain.terrain_infos[pos.y - 1].huapen[pos.x - 1]);
                    foreach (var plant in heye)
                    {
                        var p = plant.place_set(des_pos + plant.end_pos, speed);
                        if (p != null && allplants != null)
                            allplants.Add(p);
                    }
                }
            }
        }
    }
}
