using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveLoad : MonoBehaviour
{
    //卡牌管理
    [System.Serializable]
    public class PlantSaveData
    {
        public string plantID;    // 对应 PlantData 的 plantID
        public bool isUnlocked;   // 是否已获得
    }
    [System.Serializable]
    public class GameSaveData
    {
        public List<PlantSaveData> plants;  // List 作为对象的成员，就可以序列化了
    }

    // 核心状态存储：植物ID -> 是否解锁
    public static Dictionary<string, bool> plantUnlockStates = new Dictionary<string, bool>();

    // 解锁某个植物
    public static void UnlockPlant(string plantID)
    {
        if (plantUnlockStates.ContainsKey(plantID))
        {
            plantUnlockStates[plantID] = true;
            Save();  // 立即保存
        }
    }

    // 检查某个植物是否解锁
    public static bool IsPlantUnlocked(string plantID)
    {
        return plantUnlockStates.TryGetValue(plantID, out bool unlocked) && unlocked;
    }

    // 存档：只保存 ID->bool 字典
    public static void Save()
    {
        // 转成可序列化的列表
        List<PlantSaveData> saveList = new List<PlantSaveData>();
        foreach (var kvp in plantUnlockStates)
        {
            saveList.Add(new PlantSaveData { plantID = kvp.Key, isUnlocked = kvp.Value });
        }

        string json = JsonUtility.ToJson(new GameSaveData { plants = saveList }, true);
        string path = Application.persistentDataPath + "/plant_unlocks.json";
        System.IO.File.WriteAllText(path, json);
    }
}
