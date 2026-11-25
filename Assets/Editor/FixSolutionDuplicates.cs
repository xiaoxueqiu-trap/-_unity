#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Unity 生成工程文件时会同时产出 XXX.csproj 和 XXX.Player.csproj，
/// 但 .sln 里这两个项目的显示名是一样的（都叫 XXX），
/// Visual Studio 遇到重复项目名会直接报「未知错误」打不开。
///
/// 这个脚本把 .sln 里所有 .Player.csproj 项目（连同它们的配置行）剔除。
/// 每次 Unity 加载后自动跑一次，也可以从菜单 Tools 手动执行。
/// </summary>
public static class FixSolutionDuplicates
{
    private static readonly Regex ProjectLine = new Regex(
        "^Project\\(\"\\{[^}]+\\}\"\\)\\s*=\\s*\"([^\"]+)\",\\s*\"([^\"]+)\",\\s*\"\\{([^}]+)\\}\"",
        RegexOptions.Compiled);

    private static readonly Regex ConfigLine = new Regex(
        "^\\s*\\{([^}]+)\\}\\.",
        RegexOptions.Compiled);

    [MenuItem("Tools/修复解决方案(.sln 重复项目)")]
    public static void FixManually()
    {
        int n = FixAll();
        if (n > 0)
            Debug.Log("[FixSolutionDuplicates] 已从 .sln 移除 " + n + " 个重复的 Player 项目，现在可以用 VS 打开了");
        else
            Debug.Log("[FixSolutionDuplicates] .sln 里没有重复项目，无需处理");
    }

    /// <summary>给生成回调用的静默版本</summary>
    public static int FixSilent()
    {
        return FixAll();
    }

    [InitializeOnLoadMethod]
    private static void AutoFixOnLoad()
    {
        EditorApplication.delayCall += () =>
        {
            int n = FixAll();
            if (n > 0)
                Debug.Log("[FixSolutionDuplicates] 自动移除了 " + n + " 个重复的 Player 项目（否则 VS 打不开）");
        };
    }

    private static int FixAll()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        string[] slns;
        try
        {
            slns = Directory.GetFiles(root, "*.sln");
        }
        catch (Exception)
        {
            return 0;
        }

        int total = 0;
        for (int i = 0; i < slns.Length; i++)
        {
            try
            {
                total += FixOne(slns[i]);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[FixSolutionDuplicates] 处理 " + slns[i] + " 失败: " + e.Message);
            }
        }
        return total;
    }

    private static int FixOne(string slnPath)
    {
        string[] lines = File.ReadAllLines(slnPath, Encoding.UTF8);

        HashSet<string> drop = new HashSet<string>();
        List<string> kept = new List<string>();

        int i = 0;
        while (i < lines.Length)
        {
            string line = lines[i];
            Match m = ProjectLine.Match(line);
            if (m.Success && m.Groups[2].Value.ToLowerInvariant().EndsWith(".player.csproj"))
            {
                drop.Add(m.Groups[3].Value);
                // 跳过这个 Project 块
                int j = i + 1;
                while (j < lines.Length && !lines[j].StartsWith("EndProject"))
                    j++;
                i = j + 1;
                continue;
            }

            kept.Add(line);
            i++;
        }

        if (drop.Count == 0)
            return 0;

        List<string> final = new List<string>(kept.Count);
        for (int k = 0; k < kept.Count; k++)
        {
            Match cm = ConfigLine.Match(kept[k]);
            if (cm.Success && drop.Contains(cm.Groups[1].Value))
                continue;
            final.Add(kept[k]);
        }

        File.WriteAllLines(slnPath, final.ToArray(), new UTF8Encoding(true));
        return drop.Count;
    }
}

/// <summary>
/// Unity 每次重新生成工程文件后（比如点「Assets → Open C# Project」会先生成再打开），
/// 立刻把 .sln 里的重复项目剔掉，保证交给 VS 的那个文件是干净的。
/// </summary>
public class FixSolutionDuplicatesPostprocessor : AssetPostprocessor
{
    private static void OnGeneratedCSProjectFiles()
    {
        int n = FixSolutionDuplicates.FixSilent();
        if (n > 0)
            Debug.Log("[FixSolutionDuplicates] 生成工程后已移除 " + n + " 个重复的 Player 项目");
    }
}
#endif
