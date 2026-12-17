using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class SaveLoad : MonoBehaviour
{
    public static int Save_Level = -1; //指定这是哪个存档
    public static string Player_Name = "";
    public static bool[] play_mod = new bool[] { true, false, false, false };  // 全局数据引用
    //卡牌管理
    [System.Serializable]
    public class PlantSaveData
    {
        public string plantID;    // 对应 PlantData 的 plantID
        public bool isUnlocked;   // 是否已获得
    }
    [System.Serializable]
    public class SaveMetadata
    {
        public int plant_num;  //获得植物
        public float lastSaveTime;  //上次存档时间
        public string playername; //玩家名字
        // ★ 在这里加显示新存储数据↓
    }

    [System.Serializable]
    public class GameSaveData
    {
        public SaveMetadata meta;
        public List<PlantSaveData> plants;  //获得植物
        public int gold_num;  //金币数量
        public bool[] play_mod;
        // ★ 在这里加非显示新存储数据↓
    }

    public class VolumeSaveData
    {
        public float musicVolume;
        public float soundVolume;
    }

    // 核心状态存储：植物ID -> 是否解锁
    public static Dictionary<string, bool> plantUnlockStates = new Dictionary<string, bool>();

    // 解锁某个植物
    public static void UnlockPlant(string plantID)
    {
        if (plantUnlockStates.ContainsKey(plantID))
        {
            plantUnlockStates[plantID] = true;
            SaveGame();  // 立即保存
        }
    }

    // 检查某个植物是否解锁
    public static bool IsPlantUnlocked(string plantID)
    {
        return plantUnlockStates.TryGetValue(plantID, out bool unlocked) && unlocked;
    }

    // 存档路径：Application.persistentDataPath 是各平台可读写路径
    private static string SaveFolder => Path.Combine(Application.persistentDataPath, "Saves");

    // 三个存档槽的文件名
    private static string[] SlotFileNames = { "savedata0.json", "savedata1.json", "savedata2.json" };

    // ---------- 1. 游戏刚开始：读取所有存档的元数据显示在选界面 ----------
    public static List<SaveMetadata> LoadAllMetadata()
    {
        string path = Application.persistentDataPath + "/volume.json";
        if (System.IO.File.Exists(path))
        {
            string json = System.IO.File.ReadAllText(path);
            VolumeSaveData data = JsonUtility.FromJson<VolumeSaveData>(json);
            GameWorld.Instance.globalmusic_volumn = data.musicVolume;
            GameWorld.Instance.globalsound_volumn = data.soundVolume;
        }

        List<SaveMetadata> metadatas = new List<SaveMetadata>();

        foreach (string fileName in SlotFileNames)
        {
            string fullPath = Path.Combine(SaveFolder, fileName);

            if (File.Exists(fullPath))
            {
                string json = File.ReadAllText(fullPath);
                GameSaveData fullData = JsonUtility.FromJson<GameSaveData>(json);
                metadatas.Add(fullData.meta);  // 只提取元数据
            }
            else
            {
                // 没有存档就返回空数据，UI上显示"空槽位"
                metadatas.Add(null);
            }
        }

        return metadatas;
    }

    // ---------- 2. 点入存档：完整加载某个槽位的数据 ----------
    public static void LoadFullData(int now_save_num,Global_data global_Data)
    {
        Save_Level = now_save_num;
        string fullPath = Path.Combine(SaveFolder, SlotFileNames[Save_Level]);

        if (!File.Exists(fullPath))
        {
            Debug.LogWarning($"存档 {Save_Level} 不存在，创建新存档");
            CreateSaveData(global_Data,null);
            return;
        }

        string json = File.ReadAllText(fullPath);
        var gamesavedata = JsonUtility.FromJson<GameSaveData>(json);
        CreateSaveData(global_Data, gamesavedata);
    }

    // ---------- 3. 结束游戏时：保存当前进度 ----------
    public static void SaveGame()
    {
        //声音存档
        var volumeData = new VolumeSaveData
        {
            musicVolume = GameWorld.Instance.globalmusic_volumn,
            soundVolume = GameWorld.Instance.globalsound_volumn
        };

        string volumeJson = JsonUtility.ToJson(volumeData, true);
        string volumePath = Application.persistentDataPath + "/volume.json";
        File.WriteAllText(volumePath, volumeJson);

        if(Save_Level < 0)
        {
            Debug.LogWarning("未指定存档槽位，无法保存");
            return;
        }

        // 更新元数据中的时间戳
        var gamesavedata = new GameSaveData();
        gamesavedata.meta = new SaveMetadata();
        gamesavedata.meta.lastSaveTime = GameWorld.Instance.timerAccumulator;
        gamesavedata.meta.playername = Player_Name;

        // ★ 在这里加meta新存储数据↓

        // 植物数据储存
        List<PlantSaveData> saveList = new List<PlantSaveData>();
        int unlockedCount = 0;
        foreach (var kvp in plantUnlockStates)
        {
            if(kvp.Value)
                unlockedCount++;
            saveList.Add(new PlantSaveData { plantID = kvp.Key, isUnlocked = kvp.Value });
        }
        gamesavedata.meta.plant_num = unlockedCount;
        gamesavedata.plants = saveList;
        gamesavedata.play_mod = play_mod;
        // ★ 在这里加新存储数据↓

        // 确保文件夹存在
        if (!Directory.Exists(SaveFolder))
            Directory.CreateDirectory(SaveFolder);

        string fullPath = Path.Combine(SaveFolder, SlotFileNames[Save_Level]);
        string json = JsonUtility.ToJson(gamesavedata, true);  // true表示格式化，方便调试

        File.WriteAllText(fullPath, json);
        Debug.Log($"游戏已保存到槽位 {Save_Level}");
    }

    // 创建新存档（初始数据）
    private static void CreateSaveData(Global_data global_data,GameSaveData gamesavedata)
    {
        if (gamesavedata != null)
        {
            GameWorld.Instance.timerAccumulator = gamesavedata.meta.lastSaveTime;

            foreach (var plant in gamesavedata.plants)
            {
                plantUnlockStates[plant.plantID] = plant.isUnlocked;
            }

            Player_Name = gamesavedata.meta.playername;
            play_mod = gamesavedata.play_mod;
            // ★ 在这里加读取数据↓
        }
        else
        {
            // 初始化：默认都未解锁，或从存档加载
            foreach (var plant in global_data.normal_card)
                plantUnlockStates[plant.植物名字] = plant.植物名字 == "豌豆射手";
            foreach (var plant in global_data.pink_card)
                plantUnlockStates[plant.植物名字] = false;
            foreach (var plant in global_data.white_card)
                plantUnlockStates[plant.植物名字] = false;

            Player_Name = "无名人";

            // ★ 在这里加默认数据↓
        }
    }
}
