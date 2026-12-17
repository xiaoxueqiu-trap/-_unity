using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class obj_menu : MonoBehaviour
{
    private static string SAVE_PATH => Application.persistentDataPath + "/save.json";

    // 保存所有对象
    public void SaveGame()
    {
        MonoBehaviour[] allScripts = FindObjectsOfType<MonoBehaviour>();
        List<ObjectSaveData> saveData = new List<ObjectSaveData>();

        foreach (MonoBehaviour script in allScripts)
        {
            if (script.CompareTag("world"))
                continue;
            saveData.Add(ObjectSaver.SaveObject(script));
        }

        string json = JsonUtility.ToJson(new Wrapper<ObjectSaveData> { Items = saveData }, true);
        File.WriteAllText(SAVE_PATH, json);
        Debug.Log("游戏已存档: " + SAVE_PATH);
    }

    // 读取存档
    public void LoadGame()
    {
        if (!File.Exists(SAVE_PATH)) return;

        string json = File.ReadAllText(SAVE_PATH);
        Wrapper<ObjectSaveData> wrapper = JsonUtility.FromJson<Wrapper<ObjectSaveData>>(json);

        foreach (ObjectSaveData data in wrapper.Items)
        {
            GameObject obj = GameObject.Find(data.objectName);
            if (obj == null)
                continue;

            if (Type.GetType(data.componentType) == null)
            {
                Debug.Log(data.componentType);
                Debug.Log(data.objectName);
            }

            MonoBehaviour script = obj.GetComponent(Type.GetType(data.componentType)) as MonoBehaviour;
            if (script != null)
            {
                ObjectLoader.LoadObject(script, data);
            }
        }
        Debug.Log("游戏已读档");
    }

    // 辅助类（用于序列化List）
    [System.Serializable]
    private class Wrapper<T>
    {
        public List<T> Items;
    }


}
