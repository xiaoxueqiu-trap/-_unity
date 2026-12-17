using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public class VariableData
{
    public string variableName;    // 变量名
    public string variableType;    // 变量类型（如 "System.Int32"）
    public string variableValue;   // 序列化的值（JSON字符串）
}

[System.Serializable]
public class ObjectSaveData
{
    public string objectName;      // 对象名称
    public string componentType;   // 组件类型（如 "PlayerController"）
    public List<VariableData> variables = new List<VariableData>();
}

public static class ObjectSaver
{
    // 保存一个MonoBehaviour的所有变量
    public static ObjectSaveData SaveObject(MonoBehaviour obj)
    {
        ObjectSaveData data = new ObjectSaveData
        {
            objectName = obj.gameObject.name,
            componentType = obj.GetType().FullName
        };

        FieldInfo[] fields = obj.GetType().GetFields(
            BindingFlags.Public |
            BindingFlags.NonPublic |
            BindingFlags.Instance
        );

        foreach (FieldInfo field in fields)
        {
            // 跳过UnityEngine.Object（如GameObject、Transform）
            if (field.FieldType.IsSubclassOf(typeof(UnityEngine.Object))) continue;

            //Debug.Log(JsonUtility.ToJson(field.GetValue(obj)));
            VariableData varData = new VariableData
            {
                variableName = field.Name,
                variableType = field.FieldType.FullName,
                variableValue = SerializeValue(field.GetValue(obj))
            };
            data.variables.Add(varData);
        }

        return data;
    }

    // 序列化值（处理Vector3等Unity类型）
    private static string SerializeValue(object value)
    {
        if (value == null) return "null";

        // 处理Unity特有类型
        if (value is Vector3 vec3)
        {
            return JsonConvert.SerializeObject(vec3);
        }
        else if (value is Quaternion quat)
        {
            return JsonConvert.SerializeObject(quat);
        }
        // 其他类型直接转为JSON
        return JsonConvert.SerializeObject(value);
    }
}
public static class ObjectLoader
{
    // 从存档恢复变量
    public static void LoadObject(MonoBehaviour obj, ObjectSaveData data)
    {
        FieldInfo[] fields = obj.GetType().GetFields(
            BindingFlags.Public |
            BindingFlags.NonPublic |
            BindingFlags.Instance
        );

        foreach (VariableData varData in data.variables)
        {
            FieldInfo field = Array.Find(fields, f => f.Name == varData.variableName);
            if (field == null) continue;

            object value = JsonConvert.DeserializeObject(varData.variableValue, field.FieldType);
            field.SetValue(obj, value);
        }
    }

    // 反序列化值
    private static object DeserializeValue(string jsonValue, Type targetType)
    {
        if (jsonValue == "null") return null;

        // 处理Unity特有类型
        if (targetType == typeof(Vector3))
        {
            return JsonUtility.FromJson<Vector3>(jsonValue);
        }
        else if (targetType == typeof(Quaternion))
        {
            return JsonUtility.FromJson<Quaternion>(jsonValue);
        }
        // 其他类型
        return JsonUtility.FromJson(jsonValue, targetType);
    }
}
