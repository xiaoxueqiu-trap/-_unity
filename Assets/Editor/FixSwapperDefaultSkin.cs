using System;
using System.Collections.Generic;
using System.IO;
using Spine.Unity;
using UnityEditor;
using UnityEngine;

//一次性工具：把僵尸 SpineSkinSwapper.parts 里 sourceSkinName 为空的项改成 "default"
//用法：菜单 Tools/修正僵尸 swapper 皮肤为 default（运行一次后本文件可删除）
public static class FixSwapperDefaultSkin
{
    [MenuItem("Tools/修正僵尸 swapper 皮肤为 default")]
    public static void Run()
    {
        var guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Resources/物体/僵尸" });
        int changed = 0, emptyCount = 0;
        var report = new List<string>();

        foreach (var g in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            var root = PrefabUtility.LoadPrefabContents(path);
            if (root == null) continue;
            try
            {
                var swappers = root.GetComponentsInChildren<SpineSkinSwapper>(true);
                if (swappers == null || swappers.Length == 0) continue;

                bool dirty = false;
                foreach (var swapper in swappers)
                {
                    var so = new SerializedObject(swapper);
                    var parts = so.FindProperty("parts");
                    if (parts == null) continue;
                    for (int i = 0; i < parts.arraySize; i++)
                    {
                        var sn = parts.GetArrayElementAtIndex(i).FindPropertyRelative("sourceSkinName");
                        if (sn != null && string.IsNullOrEmpty(sn.stringValue))
                        {
                            sn.stringValue = "default";
                            emptyCount++;
                            dirty = true;
                        }
                    }
                    if (dirty) so.ApplyModifiedPropertiesWithoutUndo();
                }

                if (dirty)
                {
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    changed++;
                    report.Add("改为 default: " + Path.GetFileName(path));
                }
            }
            catch (Exception e)
            {
                report.Add("异常: " + path + " : " + e.Message);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        foreach (var line in report) Debug.Log("[FixSwapperSkin] " + line);
        Debug.Log("[FixSwapperSkin] 完成：修改 " + changed + " 个 prefab，共 " + emptyCount + " 项");
    }
}
