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
                    if (pos.x >= 1 && pos.y <= 9 && pos.y >= 1 && pos.y <= global.本关行数)
                    {
                        var plants = global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1];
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

    //随机返回指定数组内num个指定行(is_noplant每行是否可以不存在植物)
    public static List<float> boss_grassrow_get(int[] rows, Vector2Int hang_scope, int num, int noplant = 0)
    {
        List<float> plantrow = new List<float>();
        List<float> emptyrow = new List<float>();
        for (var i = 0; i < rows.Length; i++)
        {
            var realrow = grass_script.scr_grass(0, rows[i]).y;
            if (noplant == 2)
            {
                plantrow.Add(realrow);
            }
            else
            {
                bool have_plant = false;
                for (var j = hang_scope.x; j <= hang_scope.y; j++)
                {
                    var pos = new Vector3Int(j, rows[i]);
                    if (pos.x >= 1 && pos.y <= 9 && pos.y >= 1 && pos.y <= global.本关行数)
                    {
                        var plants = global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1];
                        if (plants.Count > 0)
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
    //随机返回指定数组内num个指定列(is_noplant每列是否可以不存在植物)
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
                    if (pos.x >= 1 && pos.y <= 9 && pos.y >= 1 && pos.y <= global.本关行数)
                    {
                        var plants = global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1];
                        if (plants.Count > 0)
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
    public static bool plant_kill(Vector3 pos1, Vector3 pos2,float bean_height = -1,float self_tery = -1)
    {
        Vector3Int grass_pos1 = grass_script.scr_grass_reversal(pos1.x, pos1.y,false);
        Vector3Int grass_pos2 = grass_script.scr_grass_reversal(pos2.x, pos2.y,false);
        var is_plant = false;
        for (int x = grass_pos1.x; x <= grass_pos2.x; x++)
        {
            for (int y = grass_pos1.y; y <= grass_pos2.y; y++)
            {
                var pos = new Vector3Int(x, y);
                if (pos.x >= 1 && pos.x <= 9 && pos.y >= 1 && pos.y <= global.本关行数)
                {
                    var heye = global.terrain.terrain_infos[pos.y - 1].heye[pos.x - 1];
                    foreach (var plant in heye)
                    {
                        if (bean_height > 0)
                        {
                            if (self_tery + bean_height < plant.hbullet_height + plant.main.localPosition.y)
                            {
                                plant.kill = true;
                                is_plant = true;
                            }
                        }
                        else
                        {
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
                                plant.kill = true;
                                is_plant = true;
                            }
                        }
                        else
                        {
                            plant.kill = true;
                            is_plant = true;
                        }
                    }
                    var plants = global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1];
                    foreach (var plant in plants)
                    {
                        if (bean_height > 0)
                        {
                            if (self_tery + bean_height < plant.hbullet_height + plant.main.localPosition.y)
                            {
                                plant.kill = true;
                                is_plant = true;
                            }
                        }
                        else
                        {
                            plant.kill = true;
                            is_plant = true;
                        }
                    }
                }
            }
        }
        return is_plant;
    }

    public static void plant_change_pos(List<plantparent> allplants,Vector3 pos1, Vector3 pos2, bool is_linlei_set = false)
    {
        Vector3Int grass_pos1 = grass_script.scr_grass_reversal(pos1.x, pos1.y);
        Vector3Int grass_pos2 = grass_script.scr_grass_reversal(pos2.x, pos2.y);
        if (grass_pos1.x >= 1 && grass_pos1.y <= 9 && grass_pos1.y >= 1 && grass_pos1.y <= global.本关行数)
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

        if (grass_pos2.x >= 1 && grass_pos2.y <= 9 && grass_pos2.y >= 1 && grass_pos2.y <= global.本关行数)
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
                if (pos.x >= 1 && pos.y <= 9 && pos.y >= 1 && pos.y <= global.本关行数)
                {
                    var plants = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1]);
                    foreach (var plant in plants)
                    {
                        var p = plant.place_set(des_pos + plant.end_pos, speed);
                        if(p != null && allplants != null)
                            allplants.Add(p);
                    }
                    if(!is_linlei_set)
                        continue;

                    var heye = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].heye[pos.x - 1]);
                    foreach (var plant in heye)
                    {
                        var p = plant.place_set(des_pos + plant.end_pos, speed);
                        if (p != null && allplants != null)
                            allplants.Add(p);
                    }
                    var huapen = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].huapen[pos.x - 1]);
                    foreach (var plant in huapen)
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
